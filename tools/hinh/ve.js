// Dựng lại các hình lô Làng cũ trong game/art từ hình gốc (goc/), hình phác (phac/) và mã vẽ, rồi phải mở Godot để nhập hình.
// Lệnh này GHI ĐÈ lên game/art, kể cả hình đã được vẽ lại sau đó, nên phải ghi rõ: node tools/hinh/ve.js --ghi-de
// nan.js: nhà tranh, cây, cỏ, đường đất. nguoi.js: người chơi. lang.js: mọi thứ còn lại. mau.js: bảng màu mục 4 của ART_UI_SPEC.md.
if (!process.argv.includes('--ghi-de')) { console.log('Lệnh này ghi đè hình trong game/art. Chắc chắn thì thêm --ghi-de.'); process.exit(1); }
for (const file of ['nan.js', 'nguoi.js', 'lang.js']) require('child_process').execFileSync(process.execPath, [file], { cwd: __dirname, stdio: 'inherit' });
