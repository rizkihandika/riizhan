# Catatan Progres – UTS Arsitektur dan Organisasi Komputer (AOK)

Catatan ini dipakai agar pengerjaan bisa dilanjutkan di sesi baru. Hanya untuk mata kuliah ini.

## Info ujian
- Dosen: Dr. Ir. Dwi Prasetyo, Dipl.Inf, S.Kom, M.Si. IPM · Kelas IF101/IF102/IF103 · Ujian Online
- Waktu: 7 Des 2026 s/d **Minggu, 20 Des 2026 23.59 WIB**
- Aturan penting (dari kotak petunjuk soal):
  - Kerjakan mandiri; dilarang copy-paste/plagiat tugas rekan (dicek meta file & history) → nilai 0.
  - Jawaban ditulis di **Lembar Jawaban Ujian**, tulis identitas lengkap.
  - Simpan **PDF**, nama file: `NAMA(spasi)NIM` → mis. `NAMA LENGKAP 26xxxxxxxx.pdf`.
  - Jika file terlalu besar: unggah ke Drive dsb., sisipkan link (akses terbuka).

## Bahan
- `bahan/Soal_UTS_AOK.pdf` – soal (1 halaman; tabel soal 2 berupa gambar, sudah disalin di bawah)
- `bahan/RPS_AOK.pdf` – RPS (referensi utama: Stallings, *Computer Organization and Architecture*)

## Ringkasan soal → materi RPS
| No | Inti soal | Materi RPS |
|---|---|---|
| 1 | Jelaskan apa itu organisasi dan arsitektur komputer | Sesi 1: konsep dasar organisasi & arsitektur, struktur & fungsi komputer |
| 2 | Langkah fetch & execute dari tabel sampai nilai akhir yang disimpan ke memori + penjelasan tertulis | Sesi 3–4: komponen & fungsi komputer (siklus instruksi), interkoneksi bus |
| 3 | Perbedaan pembahasan memori internal vs memori eksternal (3 sesi) | Sesi 5–6: internal (iktisar sistem memori, memori utama semikonduktor, cache, DRAM lanjut); Sesi 7: eksternal (magnetic disk, RAID) |

### Data tabel soal 2 (disalin dari gambar)
| Alamat memori | Isi |
|---|---|
| 300 | 1945 |
| 301 | 5946 |
| 302 | 2946 |
| 945 | 0004 |
| 946 | 0005 |

Register CPU: PC, AC, IR (kosong di gambar). Keterangan opcode di gambar (ditulis apa adanya):
`0001 = load AC from Memory`, `0010 = Store AC to Memory`, `0101 = Add to AC to Memory`.
Format instruksi 4 digit hex: 1 digit opcode + 3 digit alamat (seperti contoh Stallings).

Catatan: "Add to AC to Memory" kemungkinan salah ketik dari "Add to AC from Memory" (versi Stallings).
Jawaban memakai arti Stallings (AC ← AC + isi memori) dan menyebut asumsi ini satu kalimat.

## Rencana jawaban
- Output: `Jawaban_UTS_AOK.docx` (lalu PDF setelah identitas diisi).
- No 1: definisi arsitektur (atribut yang terlihat programmer: set instruksi, bit data, I/O, pengalamatan) vs
  organisasi (unit operasional & interkoneksinya), + 1 contoh singkat. 1–2 paragraf.
- No 2: asumsi PC awal = 300. Tabel langkah per siklus (fetch → isi IR, PC naik; execute → AC/memori berubah),
  3 siklus instruksi, lalu kalimat kesimpulan nilai akhir & alamat penyimpanannya. Hitungan dicek dulu.
- No 3: tabel perbandingan singkat (lokasi/akses CPU, jenis, volatilitas, kecepatan, kapasitas, biaya, contoh)
  + 1 paragraf penutup. Pita magnetik & optical (sesi 9) cukup disebut sekilas.
- Gaya: singkat, seperlunya, bahasa sendiri (bukan salinan modul).

## Keputusan (disetujui pengguna, 8 Des 2026)
- Identitas (nama/NIM) **dikosongkan**, diisi sendiri oleh mahasiswa.
- Tidak ada template dari LMS → buat **lembar jawaban sederhana**: kop (Mata Kuliah, Kelas, Dosen,
  Nama: …, NIM: … kosong), lalu jawaban per nomor.
- Asumsi opcode 0101 = "Add to AC from Memory" dipakai dan disebut di jawaban.

## Pertanyaan terbuka
- Tidak ada.

## Status
- [x] Bahan disalin, rencana dibuat
- [ ] Jawaban no 1–3
- [ ] Lembar jawaban `.docx`
- [ ] Ekspor PDF (setelah identitas diisi)

## Tugas mahasiswa
1. Isi nama & NIM, ekspor PDF dengan nama `NAMA NIM.pdf`, unggah ke LMS.

## Modul belajar
- `Modul_ArsitekturOrganisasiKomputer.pdf` (sumber `modul/Modul_ArsitekturOrganisasiKomputer.md`): modul berbasis RPS, fokus sesi 1–7 + prasyarat + gambaran sesi 9–15. Dibuat 9 Des 2026; tidak berisi jawaban soal UTS.
