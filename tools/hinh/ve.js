// Dựng lại mọi hình trong game/art từ hình gốc (goc/), hình phác (phac/) và mã vẽ. Chạy: node tools/hinh/ve.js, rồi mở Godot để nhập hình.
// nan.js: nhà tranh, cây, cỏ, đường đất. nguoi.js: người chơi. lang.js: mọi thứ còn lại. mau.js: bảng màu mục 4 của ART_UI_SPEC.md.
for (const file of ['nan.js', 'nguoi.js', 'lang.js']) require('child_process').execFileSync(process.execPath, [file], { cwd: __dirname, stdio: 'inherit' });
