# Catatan Progres – UTS Algoritma dan Pemrograman (AlgoPro)

Catatan ini dipakai agar pengerjaan bisa dilanjutkan di sesi baru. Hanya untuk mata kuliah ini.

## Info ujian
- Dosen: Yunan Fauzi Wijaya, S.Kom., MMSI · Kelas IF102 · Sifat: Mandiri – Questions Base
- Waktu: 7 – **20 Des 2026** · Materi sesi 1 s/d 7
- Format kumpul tidak disebut di soal → default PDF (`UTS_AlgoPro_<NIM>_<Nama>.pdf`), sesuaikan bila ada info di LMS.

## Bahan
- `bahan/Soal_UTS_AlgoPro.docx` – soal
- `bahan/RPS_AlgoPro.pdf` – RPS (bahasa **C/C++**, tools: **cpp.sh** atau **Dev-C++**)

## Ringkasan soal → materi RPS
| No | Inti soal | Bobot | Materi RPS |
|---|---|---|---|
| 1 | Beda `cin >>` vs `getline(cin, …)`, fungsi `endl`; program nama lengkap (boleh spasi) + umur → sapaan + umur tahun depan | 15 | Sesi 3: input & output |
| 2 | Nilai akhir = 30% tugas + 30% UTS + 40% UAS; grade A ≥85, B 70–<85, C 55–<70, D <55; D = tidak lulus; 2 data uji | 20 | Sesi 2 (tipe data), 3 (I/O), 4 (if) |
| 3 | Cari ≥5 kesalahan program (lihat soal), jelaskan, tulis versi benar + output | 20 | Sesi 1 (struktur dasar), 3, 4 |
| 4 | Input n, lalu n bilangan dengan `for`; tampilkan jumlah, rata-rata, terbesar | 20 | Sesi 5: perulangan for |
| 5 | Pola segitiga terbalik dengan nested loop, angka genap diganti `*`; uji n = 5 dan n = 3 | 25 | Sesi 6: nested loop (hint: if + `%`) |

Contoh pola soal 5 (n = 5):
```
1 * 3 * 5
1 * 3 *
1 * 3
1 *
1
```

## Rencana jawaban
- Kode: `program/soal1.cpp` … `program/soal5.cpp`, **C++98** (aman untuk Dev-C++ lama & cpp.sh),
  dikompilasi & diuji di server dengan `g++ -std=c++98 -Wall`.
- `program/output_uji.txt`: contoh output tiap program (data uji yang dipakai), sebagai acuan saat screenshot.
- Lembar jawaban `Jawaban_UTS_AlgoPro.docx`: per soal → penjelasan singkat, kode, data uji,
  dan **kotak kosong untuk screenshot**.
- No 1: penjelasan 3 poin singkat + catatan `cin.ignore()` sebelum `getline` bila diperlukan.
- No 2: dua data uji (satu lulus, satu grade D).
- No 3: tabel "baris – kesalahan – perbaikan" (bahasa sendiri), lalu kode yang benar.
- Program pendek, komentar seperlunya, gaya sesuai materi.

## Keputusan (disetujui pengguna, 8 Des 2026)
- Identitas (nama/NIM) **dikosongkan**, diisi sendiri oleh mahasiswa.
- Lembar jawaban sederhana: kop (Mata Kuliah, Kelas, Dosen, Nama: …, NIM: … kosong), lalu jawaban per nomor.
- Nama file default `UTS_AlgoPro_<NIM>_<Nama>.pdf` (ganti bila LMS menetapkan lain).

## Pertanyaan terbuka
- Tidak ada.

## Status
- [x] Bahan disalin, rencana dibuat
- [ ] Kode soal 1–5 + uji g++
- [ ] Lembar jawaban `.docx` (dengan kotak screenshot)

## Tugas mahasiswa (tidak bisa dikerjakan di server)
1. Jalankan tiap program di Dev-C++ atau cpp.sh dengan data uji di `program/output_uji.txt`.
2. Screenshot kode + output (soal 2: dua data uji; soal 5: n = 5 dan n = 3) → tempel di lembar jawaban.
3. Isi identitas, ekspor PDF, unggah ke LMS.

## Modul belajar
- `Modul_AlgoritmaPemrograman.pdf` (sumber `modul/Modul_AlgoritmaPemrograman.md`): modul berbasis RPS, fokus sesi 1–7 + prasyarat + gambaran sesi 9–15. Dibuat 9 Des 2026; tidak berisi jawaban soal UTS.
