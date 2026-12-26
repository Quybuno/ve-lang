// Đọc, ghi, sửa PNG 8 bit không cần thư viện ngoài.
const fs = require('fs'), zlib = require('zlib');
const T = Array.from({ length: 256 }, (_, n) => { for (let k = 0; k < 8; k++) n = n & 1 ? 0xedb88320 ^ (n >>> 1) : n >>> 1; return n >>> 0; });
const crc = b => { let c = ~0 >>> 0; for (const x of b) c = T[(c ^ x) & 255] ^ (c >>> 8); return (~c) >>> 0; };
const chunk = (t, d) => { const h = Buffer.alloc(4), e = Buffer.alloc(4), b = Buffer.concat([Buffer.from(t), d]); h.writeUInt32BE(d.length); e.writeUInt32BE(crc(b)); return Buffer.concat([h, b, e]); };
class Pic {
  constructor(w, h, d) { this.w = w; this.h = h; this.d = d || Buffer.alloc(w * h * 4); }
  get(x, y) { if (x < 0 || y < 0 || x >= this.w || y >= this.h) return null; const i = (y * this.w + x) * 4; return this.d[i + 3] < 128 ? null : '#' + this.d.toString('hex', i, i + 3).toUpperCase(); }
  set(x, y, c) { if (x < 0 || y < 0 || x >= this.w || y >= this.h) return this; const i = (y * this.w + x) * 4; if (!c) { this.d.fill(0, i, i + 4); return this; } this.d[i] = parseInt(c.slice(1, 3), 16); this.d[i + 1] = parseInt(c.slice(3, 5), 16); this.d[i + 2] = parseInt(c.slice(5, 7), 16); this.d[i + 3] = 255; return this; }
  rect(x, y, w, h, c) { for (let j = y; j < y + h; j++) for (let i = x; i < x + w; i++) this.set(i, j, c); return this; }
  put(o, x, y, sx = 0, sy = 0, w = o.w, h = o.h) { for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) { const c = o.get(sx + i, sy + j); if (c) this.set(x + i, y + j, c); } return this; }
  crop(x, y, w, h) { return new Pic(w, h).put(this, 0, 0, x, y, w, h); }
  scale(k) { const o = new Pic(this.w * k, this.h * k); for (let y = 0; y < o.h; y++) for (let x = 0; x < o.w; x++) o.set(x, y, this.get(Math.floor(x / k), Math.floor(y / k))); return o; }
  flip() { const o = new Pic(this.w, this.h); for (let y = 0; y < this.h; y++) for (let x = 0; x < this.w; x++) o.set(this.w - 1 - x, y, this.get(x, y)); return o; }
  box() { let a = 1e9, b = 1e9, c = -1, e = -1; for (let y = 0; y < this.h; y++) for (let x = 0; x < this.w; x++) if (this.get(x, y)) { a = Math.min(a, x); b = Math.min(b, y); c = Math.max(c, x); e = Math.max(e, y); } return { x: a, y: b, w: c - a + 1, h: e - b + 1 }; }
  colors() { const m = new Map(); for (let y = 0; y < this.h; y++) for (let x = 0; x < this.w; x++) { const c = this.get(x, y); if (c) m.set(c, (m.get(c) || 0) + 1); } return m; }
  save(f) { const raw = Buffer.alloc(this.h * (this.w * 4 + 1)); for (let y = 0; y < this.h; y++) this.d.copy(raw, y * (this.w * 4 + 1) + 1, y * this.w * 4, (y + 1) * this.w * 4); const h = Buffer.alloc(13); h.writeUInt32BE(this.w); h.writeUInt32BE(this.h, 4); h[8] = 8; h[9] = 6; fs.writeFileSync(f, Buffer.concat([Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]), chunk('IHDR', h), chunk('IDAT', zlib.deflateSync(raw, { level: 9 })), chunk('IEND', Buffer.alloc(0))])); return this; }
  static load(f) { const b = fs.readFileSync(f); let p = 8, w, h, ct, z = [], pal, tr; while (p < b.length) { const n = b.readUInt32BE(p), t = b.toString('latin1', p + 4, p + 8), d = b.subarray(p + 8, p + 8 + n); if (t === 'IHDR') { w = d.readUInt32BE(0); h = d.readUInt32BE(4); ct = d[9]; if (d[8] !== 8) throw new Error('chỉ đọc PNG 8 bit'); } if (t === 'PLTE') pal = d; if (t === 'tRNS') tr = d; if (t === 'IDAT') z.push(d); p += 12 + n; }
    const k = { 0: 1, 2: 3, 3: 1, 4: 2, 6: 4 }[ct], s = w * k, r = zlib.inflateSync(Buffer.concat(z)), o = Buffer.alloc(h * s), q = new Pic(w, h);
    for (let y = 0; y < h; y++) { const f = r[y * (s + 1)]; for (let x = 0; x < s; x++) { const v = r[y * (s + 1) + 1 + x], a = x >= k ? o[y * s + x - k] : 0, u = y ? o[(y - 1) * s + x] : 0, c = y && x >= k ? o[(y - 1) * s + x - k] : 0; let e = 0; if (f === 1) e = a; else if (f === 2) e = u; else if (f === 3) e = (a + u) >> 1; else if (f === 4) { const g = a + u - c, i = Math.abs(g - a), j = Math.abs(g - u), l = Math.abs(g - c); e = i <= j && i <= l ? a : j <= l ? u : c; } o[y * s + x] = (v + e) & 255; } }
    for (let i = 0; i < w * h; i++) { const c = o.subarray(i * k, i * k + k); let R, G, B, A = 255; if (ct === 3) { [R, G, B] = pal.subarray(c[0] * 3, c[0] * 3 + 3); A = tr && c[0] < tr.length ? tr[c[0]] : 255; } else if (ct === 0 || ct === 4) { R = G = B = c[0]; if (ct === 4) A = c[1]; } else { [R, G, B] = c; if (ct === 6) A = c[3]; } q.d.set([R, G, B, A], i * 4); } return q; }
}
module.exports = Pic;
