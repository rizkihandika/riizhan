# Catatan Progres – UTS Algoritma dan Pemrograman (AlgoPro)

Catatan ini dipakai agar pengerjaan bisa dilanjutkan di sesi baru. Hanya untuk mata kuliah ini.

## Info ujian
- Dosen: Yunan Fauzi Wijaya, S.Kom., MMSI · Kelas IF102 · Sifat: Mandiri – Questions Base
- Waktu: 7 – **20 Des 2026** · Materi sesi 1 s/d 7
- Format kumpul **ada di Petunjuk soal** (kotak teks, tidak terbaca pandoc): PDF dengan nama file `UTS_Nama MK_NAMA_NIM`,
  identitas ditulis lengkap, dilarang copy-paste/plagiat (meta file & history file dicek), file besar dikompres.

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
  → **Diganti** (8 Des 2026): Petunjuk soal menetapkan `UTS_Nama MK_NAMA_NIM`, jadi pakai
  `UTS_Algoritma dan Pemrograman_<NAMA>_<NIM>.pdf`.

## Keputusan pengerjaan (diambil sendiri sesuai arahan pengguna "putuskan sendiri", 8 Des 2026)
- Kop: Prodi ditulis "Informatika PJJ S1" (soal menulis "Informatika PJJ IF"); Dosen "Yunan Fauzi Wijaya, S.Kom., MMSI".
- Soal 1: nama dibaca dulu dengan `getline`, baru umur dengan `cin >>` → `cin.ignore()` tidak perlu (dijelaskan di catatan).
- Soal 2: tipe `float`, rumus `0.3*tugas + 0.3*uts + 0.4*uas`, tampil 2 desimal (`<iomanip>`). Sudah dicek skrip:
  semua kombinasi nilai bulat 0–100 menghasilkan grade yang benar di batas 85/70/55.
- Soal 4: tanpa array (array baru sesi 11) → jumlah & terbesar dihitung di dalam `for`; bilangan pertama jadi
  patokan terbesar; n ≤ 0 → pesan lalu berhenti; rata-rata `(float) jumlah / n`.
- Soal 5: spasi hanya di antara karakter (tanpa spasi di akhir baris); output identik dengan contoh soal.
- Soal 3: 6 kesalahan (bukan hanya 5) + catatan tambahan `endl`; kode asli ditampilkan dengan nomor baris.
- `output_uji.txt` direkam dari eksekusi nyata lewat pseudo-terminal, jadi input yang diketik ikut tampil seperti di konsol.
- Metadata docx (author dll.) dikosongkan.

## Pertanyaan terbuka
- Tidak ada.

## Status
- [x] Bahan disalin, rencana dibuat
- [x] Kode soal 1–5 + uji g++ (`g++ -std=c++98 -Wall -Wextra -pedantic`: tanpa error/warning)
- [x] `program/output_uji.txt` (hasil eksekusi nyata)
- [x] Lembar jawaban `Jawaban_UTS_AlgoPro.docx` (9 hal. A4, 7 kotak screenshot; lolos validasi OOXML, dicek via render PDF)
- [ ] Screenshot, identitas, PDF, unggah (tugas mahasiswa)

## Ringkasan hasil
- Soal 3, kesalahan (nomor baris kode soal): (1) b2 `using namespace std` tanpa `;` · (2) b5 `int angka` tanpa `;` ·
  (3) b7 `cin << angka` → `cin >> angka` · (4) b8 `if (angka > 0);` titik koma membuat if kosong & `else` b12 yatim ·
  (5) b12 `angka = 0` penugasan → `==` · (6) b15 `cout << "Negatif"` tanpa `;` · tambahan: output tanpa `endl`.
  Semua dikonfirmasi dengan mengompilasi kode asli.
- Hasil uji: S1 "Andi Pratama Putra", 19 → umur tahun depan 20 · S2 (80, 75, 90) → 82.50 B LULUS; (50, 45, 60) → 52.50 D
  TIDAK LULUS · S3 7 → Positif, 0 → Nol, -3 → Negatif · S4 n=5 (12, -4, 25, 7, 18) → jumlah 58, rata-rata 11.60,
  terbesar 25; n=0 → pesan · S5 n=5 dan n=3 sama persis dengan contoh soal.

## Tugas mahasiswa (tidak bisa dikerjakan di server)
1. Pahami penjelasan tiap jawaban, lalu ketik/jalankan `program/soal1.cpp` … `soal5.cpp` di Dev-C++ atau cpp.sh
   dengan data uji di `program/output_uji.txt` (soal 3: input 7, 0, -3).
2. Screenshot kode + output → tempel di 7 kotak putus-putus pada `Jawaban_UTS_AlgoPro.docx`
   (soal 1; soal 2 data uji 1 & 2; soal 3; soal 4; soal 5 n = 5 & n = 3).
3. Isi Nama dan NIM di kop.
4. Ekspor PDF dengan nama `UTS_Algoritma dan Pemrograman_<NAMA>_<NIM>.pdf` (kompres bila terlalu besar),
   unggah ke LMS sebelum **Minggu, 20 Des 2026 pukul 23.59 WIB**.

## Review (8 Des 2026)
Hasil: **tidak ada temuan yang perlu diperbaiki**; tidak ada file kode/docx yang diubah.
- Kesesuaian soal: no 1–5 lengkap dijawab (penjelasan, kode, data uji, output, kotak screenshot). Transkrip kode
  soal 3 (17 baris) identik dengan soal asli; prompt & pola soal 5 ("Masukkan Jumlah Baris : 5") sama dengan contoh soal.
- Kebenaran: kelima program dikompilasi ulang `g++ -std=c++98 -Wall -Wextra -pedantic` → tanpa warning; dijalankan
  lewat pseudo-terminal dengan data uji → output identik dengan `program/output_uji.txt`. Hitungan dicek manual
  (82,50 B; 52,50 D; jumlah 58, rata-rata 11,60, terbesar 25). Kasus tepi: soal 2 semua kombinasi nilai bulat 0–100
  cocok dengan grade harapan (hitung integer 3a+3b+4c), batas 85/85/85 → A, 70/70/70 → B; soal 4 semua negatif
  (-5, -2, -9 → terbesar -2), n = 1, n = 0; soal 5 n = 1 dan n = 6 benar, n ≤ 0 tidak mencetak pola (wajar).
- Kode di lembar jawaban identik teks dengan `soal1.cpp` … `soal5.cpp`.
- RPS: konstruksi dalam sesi 1–7 (I/O, if-else, for, nested loop, `%`). Catatan: tipe `string` (sesi 12–13 RPS)
  tetap dipakai di soal 1 karena `getline(cin, …)` yang diminta soal memerlukannya — tidak bisa dihindari.
- Format: kop konsisten, Nama/NIM kosong, metadata author kosong, 7 kotak screenshot putus-putus berisi instruksi;
  9 halaman dirender ke PNG, kode tidak terpotong dan font monospace terbaca. Nama file kumpul
  `UTS_Algoritma dan Pemrograman_<NAMA>_<NIM>.pdf` sudah tercatat sesuai Petunjuk soal.
- Status & tugas mahasiswa di atas tetap berlaku.
