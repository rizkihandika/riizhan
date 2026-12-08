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

### Keputusan tambahan saat pengerjaan (8 Des 2026, diputuskan sendiri sesuai arahan pengguna)
- Baris **Kelas** di kop juga dikosongkan (titik-titik), karena soal mencantumkan beberapa kelas
  (tertulis "IF101, IF101 & IF103") dan kelas mahasiswa tidak diketahui.
- Tabel soal 2 menampilkan keadaan register/memori **setelah** tiap langkah; nilai yang berubah ditebalkan.
- Soal 3 dijawab per *pembahasan* (sesi 5–6 vs sesi 7), bukan sekadar perbedaan jenis memori,
  karena soal menanyakan "perbedaan antara kedua pembahasan tersebut".
- Metadata penulis bawaan python-docx dikosongkan, agar meta file nanti berisi data mahasiswa sendiri.

## Pertanyaan terbuka
- Tidak ada.

## Status
- [x] Bahan disalin, rencana dibuat
- [x] Jawaban no 1–3 (trace no 2 diverifikasi dengan skrip Python)
- [x] Lembar jawaban `.docx` → `Jawaban_UTS_AOK.docx` (A4, TNR 12, margin 2,5 cm, 3 halaman; tata letak dicek lewat render PDF)
- [ ] Ekspor PDF (setelah identitas diisi) – oleh mahasiswa

## Ringkasan hasil
- **No 1**: arsitektur = atribut yang terlihat pemrogram (*apa*: set instruksi, bit data, I/O, pengalamatan);
  organisasi = unit operasional & interkoneksinya (*bagaimana*); contoh instruksi perkalian; + struktur & fungsi komputer.
- **No 2**: 6 langkah (3 × fetch–execute), PC awal 300:
  1945 → AC = 0004 (load M[945]); 5946 → AC = 0004 + 0005 = 0009 (add M[946]); 2946 → M[946] = 0009 (store).
  **Nilai akhir = 0009, disimpan di alamat 946** (menggantikan 0005); PC akhir 303.
- **No 3**: tabel 9 aspek (materi, letak/akses CPU, teknologi, metode akses, volatilitas, kecepatan,
  kapasitas & biaya, fokus masalah, contoh) + paragraf penutup: internal = fokus kecepatan, eksternal = fokus
  kapasitas & keandalan (RAID); saling melengkapi dalam hierarki memori.

## Tugas mahasiswa
1. Buka `Jawaban_UTS_AOK.docx` di Word, isi **Kelas, Nama, NIM** di kop.
2. Baca ulang dan sesuaikan kalimatnya dengan bahasa sendiri (ada aturan anti-plagiat; meta file & history
   dicek). Pastikan paham trace no 2 karena bisa ditanyakan.
3. Ekspor ke PDF dengan nama file `NAMA NIM.pdf` (contoh: `NAMA LENGKAP 26xxxxxxxx.pdf`), cek hasilnya.
4. Unggah PDF ke LMS sebelum **Minggu, 20 Des 2026 23.59 WIB**.

## Review (8 Des 2026)
- **Kelengkapan:** soal 1, 2, 3 semua dijawab; data tabel soal 2 (dicek dari render gambar soal) dan opcode
  sesuai. Lembar jawaban tidak menyalin teks soal (cukup judul "Soal 1–3"); dibiarkan, tidak diwajibkan soal.
- **Kebenaran:** trace soal 2 diverifikasi ulang secara independen dengan skrip Python (PC, IR, AC, M[945],
  M[946] tiap langkah) → cocok seluruhnya; nilai akhir 0009 di alamat 946, PC akhir 303. Tabel soal 3 sesuai
  Stallings (akses acak vs akses langsung, volatilitas, kecepatan ns vs ms).
- **RPS:** no 1 = sesi 1, no 2 = sesi 3–4, no 3 = sesi 5–6 & 7; materi sesi 9 hanya disebut sekilas. Panjang wajar.
- **Format – diperbaiki:** kop "Tahun Ajaran 2026/2027" → "Tahun Ajaran 2026" dan Prodi "Informatika PJJ S1"
  → "S1 PJJ Informatika", agar sama persis dengan kop soal. Nama/NIM/Kelas tetap kosong; metadata penulis kosong.
- **Tata letak:** dikonversi ke PDF (3 halaman) dan dicek per halaman: tabel utuh, tidak ada teks terpotong.
- Tidak ada perubahan pada tugas mahasiswa.
