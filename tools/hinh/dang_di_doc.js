// Dáng đi xuống và đi lên của một người, tám hình một vòng. Chạy qua dang_di.js. Đề bài: art_src/de_bai/dang_di_doc.md
// frames: bốn hình 24 x 32 đang có của hướng đó, hình đầu là đứng yên. build: số đo của người đó trong bảng PEOPLE. back: quay lưng.
module.exports = (frames, build, back) => [0, 1, 2, 3, 4, 5, 6, 7].map(k => frames[k >> 1]);
