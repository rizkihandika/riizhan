# Spesifikasi modul belajar (berlaku semua mata kuliah)

Tujuan: modul lengkap berbasis RPS, dalam Bahasa Indonesia yang jelas dan ramah mahasiswa PJJ semester awal.
Fokus mendalam pada materi **sesi 1–7 (bahan UTS)**; sesi 9–15 cukup **gambaran besar** agar paham alurnya;
tambahkan **materi prasyarat** yang relevan (yang dibutuhkan untuk memahami sesi 1–7).

## Struktur wajib (bab = heading `#`, subbab = `##`)
1. `# Pendahuluan: Peta Mata Kuliah` – identitas MK dari RPS, deskripsi, CPL/CPMK ringkas, tabel 16 sesi
   (sesi, topik, kemampuan akhir), bobot penilaian, cara memakai modul, diagram alur keterkaitan materi (graphviz).
2. `# Materi Prasyarat` – konsep dasar yang harus dikuasai dulu (beri contoh & latihan singkat).
3. `# Sesi 1: <judul dari RPS>` … `# Sesi 7: …` – satu bab per sesi, judul & cakupan mengikuti RPS. Tiap bab:
   - Tujuan belajar (dari kemampuan akhir/indikator RPS)
   - Penjelasan materi lengkap dan bertahap (definisi → intuisi → detail → contoh)
   - Contoh berlimpah (contoh hitung langkah demi langkah / kode lengkap + output / kasus nyata)
   - Kotak `peringatan` (kesalahan umum), `ringkasan`, dan `latihan` (3–6 soal, campuran konsep & hitungan/praktik)
4. `# Gambaran Besar Setelah UTS (Sesi 9–15)` – ringkasan tiap sesi 1–3 paragraf + kaitannya dengan sesi 1–7.
5. `# Persiapan UTS` – ringkasan padat (cheat sheet) seluruh sesi 1–7, tabel rumus/sintaks/istilah kunci,
   strategi menjawab tipe soal (esai, hitungan, program), soal latihan campuran ala ujian.
6. `# Kunci Jawaban Latihan` – jawaban/pembahasan singkat semua latihan.
7. `# Glosarium` dan `# Daftar Pustaka` (referensi dari RPS + referensi umum yang kredibel).

## Aturan isi
- Ikuti topik, urutan, dan referensi di RPS. Jangan mengarang info administratif (nama dosen, kode, bobot) yang tidak ada di RPS.
- **Jangan mengerjakan soal UTS yang sebenarnya** di modul. Contoh & latihan dibuat sendiri (boleh mirip tipenya,
  angka/kasus berbeda). Tujuannya pemahaman, bukan bocoran jawaban.
- Semua perhitungan diverifikasi dengan skrip Python (di scratchpad, bukan di repo). Semua kode program dikompilasi
  dan dijalankan (C/C++: `g++ -std=c++98 -Wall`), output di modul = output asli.
- Panjang target: ±35–60 halaman PDF. Padat isi, tidak bertele-tele, tanpa emoji.

## Format teknis (Markdown pandoc)
- Front matter YAML: `title`, `subtitle`, `matkul`, `kode` (jika ada di RPS), `dosen` (pengampu di RPS jika ada),
  `semester: "Informatika PJJ UNSIA · Semester Ganjil 2026/2027"`, `sumber: "Disusun berdasarkan RPS mata kuliah"`, `toc: true`.
- Rumus: `$...$` dan `$$...$$` (LaTeX; dirender MathML). Matriks pakai `\begin{bmatrix}...\end{bmatrix}`.
- Diagram: blok kode berpagar ```` ```dot "Gambar n. Keterangan" ```` berisi graphviz (gunakan `fontname="Liberation Sans"`,
  ukuran wajar, mis. `size="6.5,6"`). Bisa juga tabel atau inline SVG sederhana.
- Kotak: `::: catatan`, `::: prasyarat`, `::: contoh`, `::: latihan`, `::: ringkasan`, `::: peringatan` (tutup dengan `:::`).
- Kode: ```` ```cpp ```` / ```` ```text ```` dsb. Tabel: pipe table.
- Bangun PDF: `python3 /home/user/riizhan/_modul_tools/build.py <file.md> <file.pdf>`
  Lalu cek tampilan: `pdftoppm -r 50 -png -f <hal> -l <hal> file.pdf /scratchpad/prefix` dan lihat beberapa halaman
  (sampul, halaman berisi rumus, diagram, tabel, kode) dengan Read. Perbaiki bila ada yang rusak/terpotong.
- Contoh format: `/home/user/riizhan/_modul_tools/contoh_format.md`.

## Dependensi sistem untuk build ulang
- `pandoc`, `graphviz` (`dot`), Playwright + Chromium.
- Modul Aljabar Linier memakai font matematika `fonts-texgyre-math` (`apt-get install -y fonts-texgyre-math`);
  tanpa font itu kurung matriks tidak memanjang.
