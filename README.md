# riizhan – UTS Semester Ganjil 2026/2027 (Informatika PJJ UNSIA)

Batas pengumpulan semua UTS: **Minggu, 20 Desember 2026 pukul 23.59 WIB**.

Satu folder = satu mata kuliah. Konteks, rencana, keputusan, dan progres tiap mata kuliah
ada di `CATATAN_PROGRES.md` di dalam folder masing-masing, jadi catatannya tidak tercampur.

## Daftar mata kuliah

| Folder | Mata kuliah | Dosen | Isi | Format kumpul | Status |
|---|---|---|---|---|---|
| `UTS_PemrogramanVisual/` | Pemrograman Visual | – | Project VB.NET + lembar jawaban + video | lihat catatan | ✅ Selesai, dicek singkat 8 Des (tinggal screenshot, video, identitas) |
| `UTS_ArsitekturOrganisasiKomputer/` | Arsitektur & Organisasi Komputer | Dr. Dwi Prasetyo | 3 soal esai (konsep, fetch-execute, memori) | PDF `NAMA NIM` | ✅ Selesai & direview 8 Des – kop disamakan dgn soal (tinggal kelas/nama/NIM & PDF `NAMA NIM.pdf`) |
| `UTS_DasarPemrograman/` | Pemrograman Dasar | Dr. Tri Wahyu W. | 4 algoritma + 1 flowchart | PDF `UTS_PD_Nama.pdf` | ✅ Selesai & direview 8 Des – tanpa temuan (tinggal nama/NIM & PDF `UTS_PD_Nama.pdf`) |
| `UTS_AljabarLinier/` | Aljabar Linier | Ir. Endah Tri Esthi H. | 5 soal matriks (butuh NIM) | PDF `Nama_NIM_jenis soal`, maks 2 hal, TNR 12, spasi 1 | ✅ Selesai & direview 8 Des – set Ganjil, 2 hal., tanpa temuan (tinggal nama & PDF) |
| `UTS_AlgoritmaPemrograman/` | Algoritma & Pemrograman | Yunan Fauzi Wijaya | 5 program C++ + screenshot | PDF `UTS_Nama MK_NAMA_NIM` | ✅ Selesai & direview 8 Des – tanpa temuan (tinggal 7 screenshot, identitas, PDF) |
| `UTS_PTKI/` | Pengantar Teknologi Komunikasi & Informatika | Winarsih | 4 studi kasus + video | PDF `UTS_PTKI_NIM_NAMA.pdf` | 🟡 Direview 8 Des – panduan + lembar kosong (kini memuat teks soal) siap; menunggu jawaban mahasiswa (mode bimbingan, soal melarang Generative AI) |

## Struktur tiap folder

```
UTS_<Matkul>/
├── CATATAN_PROGRES.md   ← baca ini dulu di setiap sesi (konteks + rencana + status)
├── bahan/               ← soal & RPS asli (jangan diubah)
├── program/             ← kode program, jika ada
└── Jawaban_UTS_<...>.docx / .pdf   ← hasil akhir
```

## Cara mulai sesi (1 sesi = 1 mata kuliah)

Ketik perintah seperti ini di sesi baru:

> Kerjakan UTS **Arsitektur dan Organisasi Komputer** (folder `UTS_ArsitekturOrganisasiKomputer`).

Keputusan umum (berlaku semua matkul): identitas dikosongkan dan diisi sendiri; lembar jawaban dibuat
sederhana (tidak ada template LMS); PTKI dikerjakan dengan mode bimbingan.

Claude akan membaca `CATATAN_PROGRES.md` folder itu saja, mengerjakan sesuai rencana,
lalu memperbarui catatan progres dan tabel status di atas.

Semua mata kuliah sudah dikerjakan dan direview (8 Des 2026; hasil review di bagian "Review" tiap catatan). Sisa pekerjaan mahasiswa ada di bagian "Tugas mahasiswa"
tiap `CATATAN_PROGRES.md`. PTKI: tulis jawaban sendiri di `UTS_PTKI/jawaban_saya.docx`, lalu minta Claude memeriksanya.

## Modul cara pengerjaan (PDF)

`_modul_cara_pengerjaan/Modul_Cara_Pengerjaan_UTS.pdf` – panduan langkah demi langkah semua tugas UTS
(1 bab per mata kuliah: maksud soal, cara menyusun jawaban, sisa pekerjaan mahasiswa, checklist).
Sumber per bab ada di `_modul_cara_pengerjaan/bab_*.md`; bangun ulang dengan `./_modul_cara_pengerjaan/build_modul.sh`
(butuh pandoc, graphviz, Playwright/Chromium).
