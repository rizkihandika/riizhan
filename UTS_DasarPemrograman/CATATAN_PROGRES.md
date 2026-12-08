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
- Keputusan saat pengerjaan (8 Des 2026, diputuskan sendiri sesuai instruksi pengguna "putuskan sendiri, catat"):
  - No 2: variabel bertipe `integer`; trace memakai baris "Awal" (jumlah = 0) lalu i = 1..5.
  - No 3: selain `diskon`, juga dihitung `bayar ← total − diskon` (tambahan kecil, memperjelas hasil).
  - No 4: asumsi tambahan nilai UTS/UAS/Tugas berskala 0–100 (ditulis satu kalimat bersama asumsi `>=`).
  - Di bawah tiap heading "Soal n" ditulis ulang inti soal (miring) agar mudah dinilai.
  - Pseudocode: tabel 1 sel berlatar abu muda, Courier New 10,5, kata kunci (`if`, `then`, `for`, `read`, …) tebal.
  - Flowchart dibuat dengan graphviz (layout `neato`, posisi simbol dikunci) agar semua garis lurus; cabang
    A/B/C bergabung lewat garis kanan ke satu titik sebelum Output. Ditaruh di halaman sendiri (hal. 4).

## Pertanyaan terbuka
- Tidak ada.

## Status
- [x] Bahan disalin, rencana dibuat
- [x] Jawaban no 1–4 (hitungan dicek skrip)
- [x] Flowchart no 5 (gambar) → `program/flowchart_soal5.png` + sumber `program/flowchart_soal5.dot`
- [x] Lembar jawaban `.docx` → `Jawaban_UTS_DasarPemrograman.docx` (4 halaman A4, tata letak dicek lewat PDF)
- [ ] Ekspor PDF (setelah nama diisi) – oleh mahasiswa

## Ringkasan hasil (8 Des 2026)
- No 1: satu paragraf (fokus ke masalah tanpa sintaks, kesalahan logika ketahuan lewat tracing, tidak terikat bahasa,
  jadi dokumentasi).
- No 2: `PROGRAM JumlahKuadrat`, perulangan `for i ← 1 to 5`. Trace 1..5: jumlah 0 → 1 → 5 → 14 → 30 → **55** (dicek skrip).
- No 3: `PROGRAM HitungDiskon`, if–else bertingkat. Contoh: 500.000 → 10% → diskon 50.000, bayar 450.000;
  1.000.000 → 15% → diskon 150.000, bayar 850.000.
- No 4: `PROGRAM NilaiMahasiswa`, if–else bertingkat 3 lapis. Contoh: (80, 90, 85) → 85,5 → A; (70, 65, 80) → 71 → C.
- No 5: flowchart dari no 4 (Mulai → Input → proses nilai → 3 decision Ya/Tidak → grade A/B/C/D → Output → Selesai).
- Catatan: PDF uji di server memakai font pengganti (Liberation), jadi panah ← tampak kecil; di Word dengan
  Times New Roman/Courier New asli tampil normal. Skrip pembuat docx tidak disimpan di repo (ada di scratchpad sesi).

## Tugas mahasiswa
1. Buka `Jawaban_UTS_DasarPemrograman.docx`, isi **Nama** dan **NIM** di kop (ganti titik-titik).
2. Baca sekilas jawaban (4 halaman); pastikan flowchart di halaman 4 tampil utuh.
3. Ekspor ke PDF (Word: File → Save As / Export → PDF) dengan nama **`UTS_PD_<Nama>.pdf`**,
   contoh `UTS_PD_RiadSahara.pdf` (nama tanpa spasi).
4. Unggah PDF ke LMS sebelum **Minggu, 20 Des 2026 23.59 WIB** (tidak ada perpanjangan).
5. (Opsional) Bila ingin mengubah flowchart: edit `program/flowchart_soal5.dot`, render ulang dengan
   `dot -Tpng -Gdpi=200 flowchart_soal5.dot -o flowchart_soal5.png`, lalu ganti gambar di docx.

## Review (8 Des 2026)
Tidak ada temuan yang perlu diperbaiki; berkas jawaban tidak diubah.
- Kesesuaian soal: no 1–5 terjawab; transkrip inti soal di bawah tiap heading cocok dengan PDF soal (hal. 2 soal hanya
  lembar pengesahan/tanda tangan). Kop (mata kuliah, prodi, kelas, dosen) sesuai soal; Nama/NIM kosong.
- Kebenaran (dicek ulang dengan skrip Python): trace no 2 → 1, 5, 14, 30, **55**; no 3 → 500.000: diskon 50.000/bayar
  450.000, 1.000.000: 150.000/850.000 (batas 199.999 → 0%, 200.000 → 10%); no 4 → (80,90,85) = 85,5 A, (70,65,80) = 71 C.
- Flowchart no 5: alur sama dengan pseudocode no 4 (3 decision ≥85/≥75/≥60, cabang Ya → A/B/C, Tidak terakhir → D, semua
  bergabung sebelum Output); simbol benar (terminator bulat, I/O jajargenjang, proses persegi, keputusan belah ketupat).
  Gambar di docx identik (md5) dengan `program/flowchart_soal5.png`.
- RPS: materi sesi 1–6 (algoritma, struktur dasar & bentuk penulisan, flowchart, pseudocode, variabel/tipe, operator);
  percabangan/perulangan dipakai sebatas struktur dasar algoritma (sesi 2) dan memang diminta soal. Panjang jawaban wajar.
- Format: konversi ke PDF 4 halaman A4, tabel/gambar utuh, tidak ada teks terpotong. Nama file kumpul `UTS_PD_<Nama>.pdf`
  sudah tercatat di Tugas mahasiswa.
