# Catatan Progres – UTS Pemrograman Dasar (Dasar Pemrograman)

Catatan ini dipakai agar pengerjaan bisa dilanjutkan di sesi baru. Hanya untuk mata kuliah ini.

## Info ujian
- Nama di soal: **Pemrograman Dasar** (di RPS: Dasar Pemrograman) · Kelas IF102 · Sifat: Mandiri
- Dosen: Dr. Tri Wahyu Widyaningsih, S.Kom., MMSI
- Waktu: Senin 7 Des 2026 08.00 s/d **Minggu, 20 Des 2026 23.59 WIB** (tidak ada perpanjangan)
- Kumpul: **PDF**, nama file `UTS_PD_Nama.pdf` (contoh `UTS_PD_RiadSahara.pdf`). Individu.

## Bahan
- `bahan/Soal_UTS_DasarPemrograman.pdf` – soal
- `bahan/RPS_DasarPemrograman.pdf` – RPS (software: Dev-C++; ref. utama Rinaldi Munir, Antony Pranata)

## Ringkasan soal → materi RPS
| No | Inti soal | Poin | Materi RPS |
|---|---|---|---|
| 1 | Mengapa perancangan algoritma perlu sebelum merancang program | 5% | Sesi 1 (logika pemecahan masalah), Sesi 2 (terminologi algoritma) |
| 2 | Algoritma menjumlahkan 5 bilangan yang dikuadratkan dulu + penelusuran untuk 1,2,3,4,5 | 25% | Sesi 2 (struktur dasar & bentuk penulisan algoritma), Sesi 4 (pseudocode), Sesi 5–6 (variabel, operator) |
| 3 | Algoritma diskon: <200.000 → 0%; 200.000–1.000.000 → 10%; ≥1.000.000 → 15% | 25% | Sesi 2, 4, 6 (operator perbandingan); percabangan |
| 4 | Algoritma nilai = 30% UTS + 40% UAS + 30% Tugas; grade A 85–100, B 75–84,99, C 60–74,99, D <60 | 25% | Sesi 2, 4, 5–6 |
| 5 | Flowchart dari algoritma no 4 | 20% | Sesi 3 (simbol flowchart) |

## Rencana jawaban
- Output: `Jawaban_UTS_DasarPemrograman.docx` → PDF `UTS_PD_<Nama>.pdf`.
- Bentuk algoritma: format **Judul – Deklarasi – Deskripsi** (pseudocode, gaya Rinaldi Munir) sesuai sesi 2 & 4.
- No 1: 1 paragraf singkat (alasan: logika teruji dulu, mudah dicek/diperbaiki, tidak terikat bahasa, dsb.).
- No 2: algoritma dengan perulangan sederhana + **tabel penelusuran** (i, bilangan, kuadrat, jumlah) untuk 1–5.
- No 3 & 4: algoritma dengan percabangan if–else bertingkat; sertakan 1 contoh hitung singkat.
- No 5: flowchart sebagai gambar PNG (simbol standar: terminator, input/output, proses, decision),
  dibuat dengan graphviz (perlu `apt-get install graphviz` / `pip install graphviz`) lalu disisipkan ke docx.
- Semua hitungan (trace, contoh) dicek dengan skrip dulu.

## Keputusan / asumsi
- No 3: batas 1.000.000 tumpang tindih antara aturan b dan c → dianggap **≥ 1.000.000 dapat 15%**,
  jadi 10% berlaku untuk 200.000 ≤ total < 1.000.000. Asumsi ini ditulis di jawaban.
- No 4: grade memakai perbandingan `>=` (A jika ≥85, B jika ≥75, C jika ≥60, selain itu D), sesuai rentang soal.
- Identitas (nama/NIM) **dikosongkan**, diisi sendiri oleh mahasiswa (disetujui pengguna, 8 Des 2026).
- Lembar jawaban sederhana: kop (Mata Kuliah, Kelas, Dosen, Nama: …, NIM: … kosong), lalu jawaban per nomor.

## Pertanyaan terbuka
- Tidak ada.

## Status
- [x] Bahan disalin, rencana dibuat
- [ ] Jawaban no 1–4
- [ ] Flowchart no 5 (gambar)
- [ ] Lembar jawaban `.docx`
- [ ] Ekspor PDF (setelah nama diisi)

## Tugas mahasiswa
1. Isi nama (dan NIM bila perlu), ekspor PDF `UTS_PD_<Nama>.pdf`, unggah ke LMS.

## Modul belajar
- `Modul_DasarPemrograman.pdf` (sumber `modul/Modul_DasarPemrograman.md`): modul berbasis RPS, fokus sesi 1–7 + prasyarat + gambaran sesi 9–15. Dibuat 9 Des 2026; tidak berisi jawaban soal UTS.
