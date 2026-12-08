# Catatan Progres – UTS Pemrograman Visual

Catatan ini dipakai agar pengerjaan bisa dilanjutkan di sesi baru.

## Keputusan
- Tema: **Program Kasir Restoran** (VB.NET Windows Forms, .NET Framework 4.8, Visual Studio 2019/2022).
- Cakupan: materi RPS sesi 1–6 (+ sesi 7: variabel, konstanta, operator, enum). Tanpa database.
- Identitas (nama/NIM) dikosongkan di lembar jawaban, diisi sendiri.
- Jawaban dibuat singkat, seperlunya.

## Status
- [x] Kode project `KasirRestoran/` (FormUtama, FormBayar, FormStruk, ModulUtil) – dilaporkan lolos kompilasi oleh sesi sebelumnya (pengaturan project: Option Strict Off, bawaan Visual Studio).
- [x] Lembar jawaban `Jawaban_UTS_Pemrograman_Visual.docx` (kotak screenshot & link video masih kosong).
- [x] Naskah video `Naskah_Video.md`.
- [ ] Pratinjau tampilan form belum dilakukan (server Linux tidak bisa menjalankan WinForms) – cek langsung di Visual Studio.

## Tugas mahasiswa (tidak bisa dikerjakan di server)
1. Buka `KasirRestoran/KasirRestoran.sln` di Visual Studio, jalankan (F5).
   Jika diminta .NET Framework 4.8 targeting pack: Visual Studio Installer → workload ".NET desktop development".
2. Ambil 5 screenshot (lihat Soal 2) → tempel di lembar jawaban.
3. Rekam video sesuai `Naskah_Video.md` → unggah → tempel link di Soal 3.
4. Isi nama dan NIM.

## Review (8 Des 2026)
Cek singkat (soal asli tidak ada di `bahan/`, jadi tidak dibandingkan dengan soal).
- Lembar jawaban dikonversi ke PDF (4 halaman): kop, tabel struktur project, tabel materi sesi 1–6, 5 kotak screenshot, dan bagian link video tampil rapi.
- Semua fitur yang disebut di lembar jawaban ada di kode (HScrollBar, event Paint, MessageBox Yes/No, Open/Save/Color/Font/FolderBrowserDialog, FormBayar sebagai custom dialog, Const PAJAK, Enum MetodeBayar).
- Temuan: catatan menyebut "Option Strict On", padahal `KasirRestoran.vbproj` memakai `OptionStrict Off`. Teks catatan dikoreksi; kode tidak diubah (tidak ada compiler VB.NET di server untuk menguji Option Strict On).
- Tugas mahasiswa tidak berubah.
