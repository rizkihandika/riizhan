# riizhan – UTS Semester Ganjil 2026/2027 (Informatika PJJ UNSIA)

Batas pengumpulan semua UTS: **Minggu, 20 Desember 2026 pukul 23.59 WIB**.

Satu folder = satu mata kuliah. Konteks, rencana, keputusan, dan progres tiap mata kuliah
ada di `CATATAN_PROGRES.md` di dalam folder masing-masing, jadi catatannya tidak tercampur.

## Daftar mata kuliah

| Folder | Mata kuliah | Dosen | Isi | Format kumpul | Status |
|---|---|---|---|---|---|
| `UTS_PemrogramanVisual/` | Pemrograman Visual | – | Project VB.NET + lembar jawaban + video | lihat catatan | ✅ Selesai (tinggal screenshot, video, identitas) |
| `UTS_ArsitekturOrganisasiKomputer/` | Arsitektur & Organisasi Komputer | Dr. Dwi Prasetyo | 3 soal esai (konsep, fetch-execute, memori) | PDF `NAMA NIM` | ⏳ Rencana siap |
| `UTS_DasarPemrograman/` | Pemrograman Dasar | Dr. Tri Wahyu W. | 4 algoritma + 1 flowchart | PDF `UTS_PD_Nama.pdf` | ⏳ Rencana siap |
| `UTS_AljabarLinier/` | Aljabar Linier | Ir. Endah Tri Esthi H. | 5 soal matriks (butuh NIM) | PDF `Nama_NIM_jenis soal`, maks 2 hal, TNR 12, spasi 1 | ⏳ Rencana siap (set Ganjil, X = 6, Y = 1) |
| `UTS_AlgoritmaPemrograman/` | Algoritma & Pemrograman | Yunan Fauzi Wijaya | 5 program C++ + screenshot | PDF (tidak ditentukan) | ⏳ Rencana siap |
| `UTS_PTKI/` | Pengantar Teknologi Komunikasi & Informatika | Winarsih | 4 studi kasus + video | PDF `UTS_PTKI_NIM_NAMA.pdf` | ⏳ Rencana siap – mode bimbingan (soal melarang Generative AI) |

## Modul belajar (PDF, berbasis RPS)

Modul lengkap per mata kuliah: peta MK, materi prasyarat, materi mendalam sesi 1–7 (bahan UTS),
gambaran besar sesi 9–15, persiapan UTS, latihan + kunci, glosarium. Contoh/latihan tidak memakai soal UTS.

| Mata kuliah | File | Halaman |
|---|---|---|
| Algoritma & Pemrograman | `UTS_AlgoritmaPemrograman/Modul_AlgoritmaPemrograman.pdf` | 89 |
| Aljabar Linier | `UTS_AljabarLinier/Modul_AljabarLinier.pdf` | 57 |
| Arsitektur & Organisasi Komputer | `UTS_ArsitekturOrganisasiKomputer/Modul_ArsitekturOrganisasiKomputer.pdf` | 71 |
| Dasar Pemrograman | `UTS_DasarPemrograman/Modul_DasarPemrograman.pdf` | 72 |
| PTKI | `UTS_PTKI/Modul_PTKI.pdf` | 64 |
| Pemrograman Visual | – (RPS belum ada di repo) | – |

Sumber Markdown ada di `UTS_<Matkul>/modul/`; build ulang: `python3 _modul_tools/build.py <modul.md> <modul.pdf>`
(lihat `_modul_tools/SPEK_MODUL.md`).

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

Urutan yang disarankan (dari yang paling ringan): AOK → Dasar Pemrograman → Aljabar Linier → Algoritma & Pemrograman → PTKI.
