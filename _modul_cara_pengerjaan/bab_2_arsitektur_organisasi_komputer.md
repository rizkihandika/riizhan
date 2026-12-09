# Arsitektur dan Organisasi Komputer

Bab ini menjelaskan cara mengerjakan UTS mata kuliah **Arsitektur dan Organisasi Komputer** (dosen: Dr. Ir. Dwi Prasetyo, Dipl.Inf, S.Kom, M.Si. IPM). Lembar jawabannya **sudah selesai disusun** di repo. Tugas Anda tinggal tiga: memahami isinya, mengisi identitas, lalu mengumpulkan PDF dengan nama file yang benar.

## Ringkasan Tugas

UTS ini berisi **3 soal esai**. Semuanya dijawab dalam satu lembar jawaban.

| No | Inti soal | Materi RPS yang dipakai | Bentuk jawaban di lembar jawaban |
|---|---|---|---|
| 1 | Jelaskan apa itu organisasi dan arsitektur komputer | Sesi 1: konsep dasar organisasi & arsitektur, struktur & fungsi komputer | 3 paragraf: definisi arsitektur, definisi organisasi, contoh |
| 2 | Buat langkah *fetch* dan *execute* dari tabel memori sampai diketahui nilai akhir yang disimpan ke memori, dengan penjelasan tertulis | Sesi 3–4: komponen & fungsi komputer (siklus instruksi), bus | Asumsi, tabel 6 langkah, penjelasan per langkah, kesimpulan |
| 3 | Berdasarkan 3 sesi tentang memori internal dan eksternal, jelaskan perbedaan kedua pembahasan itu | Sesi 5–6: memori internal; Sesi 7: memori eksternal | Tabel perbandingan 9 aspek + 1 paragraf penutup |

Ketentuan penting dari kotak petunjuk di lembar soal:

| Ketentuan | Isi |
|---|---|
| Batas waktu | Senin, 7 Des 2026 s/d **Minggu, 20 Des 2026 pukul 23.59 WIB**. Lewat batas waktu, jawaban tidak diterima. |
| Cara mengerjakan | **Mandiri**. Dilarang copy-paste atau plagiat tugas teman. Meta file dan *history file* akan dicek. Jika plagiat, nilai 0. |
| Tempat jawaban | Ditulis di **Lembar Jawaban Ujian**, dengan identitas lengkap. |
| Format file | **PDF** |
| Nama file | `NAMA(spasi)NIM`, contoh: `NAMA LENGKAP 26xxxxxxxx.pdf` |
| Tempat kumpul | Halaman ujian di LMS. |
| File terlalu besar | Unggah ke media lain (Google Drive, OneDrive, dll.), sisipkan link di Lembar Jawaban, dan buka aksesnya. Jika tidak bisa diakses, nilai 0. |

::: catatan
Lembar jawaban di repo hanya 3 halaman berisi teks dan tabel. Ukurannya kecil, jadi kemungkinan besar Anda **tidak** perlu memakai link Google Drive. Cukup unggah PDF langsung ke LMS.
:::

## Yang Perlu Disiapkan

**Aplikasi:**

- **Microsoft Word** (disarankan). Alternatif: LibreOffice Writer (gratis) atau Google Docs.
- **Pembaca PDF** untuk mengecek hasil, misalnya Adobe Acrobat Reader atau browser (Chrome/Edge).
- **Browser** untuk membuka LMS dan mengunggah jawaban.

**File di repo:**

| File | Fungsi |
|---|---|
| `UTS_ArsitekturOrganisasiKomputer/Jawaban_UTS_AOK.docx` | Lembar jawaban siap pakai (A4, Times New Roman 12, 3 halaman). Kelas, Nama, dan NIM masih kosong (titik-titik). |
| `UTS_ArsitekturOrganisasiKomputer/bahan/Soal_UTS_AOK.pdf` | Lembar soal asli. Tabel soal 2 ada di sini (berupa gambar). |
| `UTS_ArsitekturOrganisasiKomputer/bahan/RPS_AOK.pdf` | RPS mata kuliah, untuk melihat materi tiap sesi. |
| `UTS_ArsitekturOrganisasiKomputer/CATATAN_PROGRES.md` | Catatan pengerjaan: asumsi, keputusan, dan sisa tugas Anda. |

Isi kop lembar jawaban sudah disamakan dengan kop soal: "Semester Ganjil Tahun Ajaran 2026", Mata Kuliah, Prodi "S1 PJJ Informatika", dan nama dosen. Anda hanya perlu mengisi **Kelas, Nama, NIM**.

## Soal 1: Arsitektur dan Organisasi Komputer

### Apa yang diminta

"Berdasar pemahaman anda dari materi yang telah diberikan, jelaskan apa itu organisasi dan arsitektur komputer." Ini soal konsep dari **Sesi 1** RPS. Yang dinilai adalah ketepatan menjelaskan dua istilah itu dan perbedaannya.

### Konsep yang dipakai

Dua istilah ini sering tertukar, padahal artinya berbeda:

- **Arsitektur komputer** = sifat komputer yang *terlihat oleh pemrogram*. Contohnya: instruksi apa saja yang tersedia (*set instruksi*), berapa bit untuk menyimpan data (32 atau 64 bit), cara input/output, dan cara menunjuk alamat memori (*pengalamatan*). Arsitektur menjawab pertanyaan **"apa"** yang bisa dilakukan komputer.
- **Organisasi komputer** = cara arsitektur itu *diwujudkan di dalam mesin*. Contohnya: sinyal kontrol, bus (jalur data), antarmuka ke perangkat luar, dan teknologi memori. Bagian ini biasanya tidak terlihat oleh pemrogram. Organisasi menjawab pertanyaan **"bagaimana"** komputer melakukannya.

::: contoh
**Analogi mobil.** Setir, pedal gas, pedal rem, dan tuas persneling adalah "arsitektur" mobil: itu yang dipakai pengemudi. Mesinnya bensin atau listrik, jumlah silinder, jenis transmisi adalah "organisasi": pengemudi tidak perlu tahu, mobil tetap dikendarai dengan cara yang sama. Begitu juga program: ia hanya "melihat" arsitektur, tidak peduli organisasi di baliknya.
:::

### Langkah menyusun jawaban

1. Tulis definisi **arsitektur**: atribut yang terlihat pemrogram, beri 3–4 contoh atribut, tutup dengan kata kunci "apa".
2. Tulis definisi **organisasi**: unit operasional dan hubungan antarunitnya, beri contoh (sinyal kontrol, bus, antarmuka periferal, teknologi memori), tutup dengan kata kunci "bagaimana".
3. Beri **satu contoh pembeda** yang konkret. Contoh klasik dari buku Stallings (referensi utama RPS) adalah instruksi perkalian.
4. Tambahkan alasan mengapa pembedaan ini penting: satu arsitektur bisa dibuat dengan banyak organisasi.
5. Kaitkan dengan **struktur dan fungsi komputer** (masih materi Sesi 1) dalam satu kalimat.

### Inti jawaban akhir

Lembar jawaban berisi 3 paragraf. Poin pentingnya:

- Arsitektur: set instruksi, jumlah bit data, mekanisme I/O, cara pengalamatan memori → *apa*.
- Organisasi: sinyal kontrol, antarmuka periferal, bus, teknologi memori → *bagaimana*.
- Contoh: "ada atau tidaknya instruksi perkalian adalah keputusan arsitektur, sedangkan apakah perkalian itu dikerjakan oleh rangkaian pengali khusus atau dengan penjumlahan berulang adalah keputusan organisasi."
- Satu arsitektur (misalnya keluarga x86) bisa punya banyak organisasi, sehingga program lama tetap jalan di komputer baru.
- Struktur komputer: CPU, memori utama, I/O, interkoneksi (bus). Fungsinya: mengolah, menyimpan, memindahkan data, dan mengontrol ketiganya.

::: peringatan
Menukar definisi (arsitektur disebut "bagian dalam", organisasi disebut "yang terlihat programmer"). Ingat kuncinya: **arsitektur = apa (terlihat pemrogram)**, **organisasi = bagaimana (di balik layar)**. Kesalahan lain: hanya menulis definisi tanpa contoh, sehingga tidak tampak bahwa Anda paham bedanya.
:::

## Soal 2: Langkah Fetch dan Execute

### Apa yang diminta

Soal memberi gambar tabel berisi isi memori dan register CPU (PC, AC, IR) yang masih kosong. Anda diminta membuat **langkah-langkah proses *fetch* dan *execute*** sampai diketahui **nilai akhir yang disimpan ke memori**, disertai **penjelasan tertulis**. Soal menyebut materi ini dibahas pada **sesi ke-4**.

Data dari gambar soal (disalin apa adanya):

| Alamat memori | Isi |
|---|---|
| 300 | 1945 |
| 301 | 5946 |
| 302 | 2946 |
| 945 | 0004 |
| 946 | 0005 |

Keterangan opcode di gambar: `0001 = load AC from Memory`, `0010 = Store AC to Memory`, `0101 = Add to AC to Memory`.

### Konsep yang dipakai

**Tiga register CPU.** Register adalah tempat simpan kecil yang sangat cepat di dalam CPU.

| Register | Kepanjangan | Fungsi |
|---|---|---|
| PC | *Program Counter* | Menyimpan **alamat** instruksi berikutnya yang akan diambil. |
| IR | *Instruction Register* | Menyimpan **instruksi** yang sedang dikerjakan. |
| AC | *Accumulator* | Tempat menyimpan **data sementara** (hasil hitung). |

**Siklus instruksi.** Setiap instruksi dikerjakan dalam dua tahap:

- **Fetch (ambil):** CPU mengambil instruksi dari memori pada alamat yang ditunjuk PC, memasukkannya ke IR, lalu PC dinaikkan 1.
- **Execute (jalankan):** CPU membaca kode operasi (*opcode*) di IR, lalu menjalankan perintahnya (memuat data, menjumlah, atau menyimpan).

```dot "Gambar 1. Siklus fetch-execute yang dipakai pada soal 2"
digraph G {
  size="6.5,6"; rankdir=LR;
  node[fontname="Liberation Sans", fontsize=11, shape=box, style="rounded,filled", fillcolor="#eef5ff"];
  edge[fontname="Liberation Sans", fontsize=10];
  mulai[label="Mulai\nPC = 300", shape=oval, fillcolor="#f2f4f7"];
  fetch[label="FETCH\nIR <- M[PC]\nPC <- PC + 1"];
  exec[label="EXECUTE\nbaca opcode di IR\nlalu jalankan"];
  cek[label="Masih ada\ninstruksi?", shape=diamond, fillcolor="#fff8e6"];
  selesai[label="Selesai", shape=oval, fillcolor="#f2f4f7"];
  mulai -> fetch -> exec -> cek;
  cek -> fetch[label="ya"];
  cek -> selesai[label="tidak"];
}
```

::: contoh
**Analogi koki dan resep.** Memori adalah buku resep. PC adalah jari yang menunjuk baris resep berikutnya. IR adalah baris resep yang sedang dibaca koki. AC adalah mangkuk kerja. Koki membaca satu baris (fetch), langsung menggeser jari ke baris berikutnya, lalu mengerjakan perintah di baris itu (execute). Begitu terus sampai resep habis.
:::

**Format instruksi.** Tiap instruksi terdiri dari 4 digit heksadesimal (basis 16): **1 digit pertama = opcode**, **3 digit sisanya = alamat memori**. Ini format contoh dalam buku Stallings. Satu digit heksadesimal setara 4 bit biner, jadi keterangan opcode di soal (yang ditulis 4 bit) bisa diterjemahkan begini:

| Opcode di soal (biner) | Digit hex | Arti |
|---|---|---|
| `0001` | 1 | *Load*: AC ← isi memori |
| `0010` | 2 | *Store*: isi memori ← AC |
| `0101` | 5 | *Add*: AC ← AC + isi memori |

::: catatan
Soal menulis opcode 0101 sebagai "Add to AC **to** Memory". Ini kemungkinan salah ketik dari "Add to AC **from** Memory" seperti di buku Stallings. Lembar jawaban memakai arti Stallings (AC ← AC + isi memori) dan **menyebut asumsi ini** dalam satu kalimat. Menyebut asumsi itu penting agar dosen tahu cara Anda membaca soal.
:::

### Langkah menyusun jawaban

1. **Tulis penjelasan singkat siklus instruksi** (fetch dan execute) di awal jawaban.
2. **Tulis asumsi:** PC awal = 300 (karena instruksi pertama ada di alamat 300), format 1 digit opcode + 3 digit alamat, dan arti tiap opcode.
3. **Pecah tiap instruksi** menjadi opcode dan alamat:

    | Alamat | Instruksi | Opcode | Alamat operand | Artinya |
    |---|---|---|---|---|
    | 300 | 1945 | 1 | 945 | AC ← M[945] |
    | 301 | 5946 | 5 | 946 | AC ← AC + M[946] |
    | 302 | 2946 | 2 | 946 | M[946] ← AC |

    (`M[945]` dibaca "isi memori alamat 945".)

4. **Jalankan siklus pertama.** Fetch: ambil isi alamat 300 (1945) ke IR, PC jadi 301. Execute: opcode 1 = load, maka AC ← M[945] = 0004.
5. **Jalankan siklus kedua.** Fetch: IR ← 5946, PC jadi 302. Execute: opcode 5 = add, AC ← 0004 + 0005 = 0009.
6. **Jalankan siklus ketiga.** Fetch: IR ← 2946, PC jadi 303. Execute: opcode 2 = store, M[946] ← 0009 (nilai lama 0005 tertimpa).
7. **Rangkum dalam tabel** keadaan PC, IR, AC, M[945], M[946] setelah tiap langkah. Di lembar jawaban, nilai yang berubah pada langkah itu dicetak tebal.
8. **Tulis penjelasan per langkah** (6 butir), lalu **kesimpulan** yang menyebut nilai akhir dan alamatnya.

Ringkasan tabel langkah (versi lengkap ada di lembar jawaban):

| Langkah | Siklus | PC | IR | AC | M[945] | M[946] |
|---|---|---|---|---|---|---|
| Awal | – | 300 | – | – | 0004 | 0005 |
| 1 | Fetch 1 | 301 | 1945 | – | 0004 | 0005 |
| 2 | Execute 1 (load) | 301 | 1945 | 0004 | 0004 | 0005 |
| 3 | Fetch 2 | 302 | 5946 | 0004 | 0004 | 0005 |
| 4 | Execute 2 (add) | 302 | 5946 | 0009 | 0004 | 0005 |
| 5 | Fetch 3 | 303 | 2946 | 0009 | 0004 | 0005 |
| 6 | Execute 3 (store) | 303 | 2946 | 0009 | 0004 | 0009 |

Hasil penelusuran ini sudah dicek ulang dengan skrip Python dan cocok di semua langkah.

### Inti jawaban akhir

::: ringkasan
Nilai hasil akhir yang disimpan ke memori adalah **0009** (hasil 4 + 5), disimpan di **alamat 946** menggantikan nilai lama 0005. Isi alamat 945 tetap 0004, dan PC akhir menunjuk ke 303.
:::

::: contoh
**Latihan mandiri (bukan soal UTS).** Coba telusuri sendiri dengan pola yang sama: alamat 300 = 1940, 301 = 5941, 302 = 2942, 940 = 0003, 941 = 0002, PC awal = 300. Jawabannya: AC = 0003 lalu AC = 0005, kemudian 0005 disimpan di alamat 942. Jika Anda bisa mendapatkan hasil ini sendiri, berarti Anda sudah paham soal 2.
:::

::: peringatan
- Menaikkan PC saat *execute*. Yang benar: PC naik **saat fetch**, tepat setelah instruksi diambil.
- Menganggap 1945 sebagai angka data. Itu **instruksi**: 1 = opcode, 945 = alamat.
- Memasukkan angka 945 ke AC. Yang dimuat adalah **isi** alamat 945, yaitu 0004.
- Hanya menulis "hasilnya 9" tanpa langkah. Soal meminta langkah dan penjelasan tertulis, serta di alamat mana nilai itu disimpan.
- Data di soal berbentuk heksadesimal. Di soal ini 4 + 5 = 9 sama saja di desimal dan heksadesimal. Hati-hati pada soal lain: misalnya 0008 + 0008 dalam heksadesimal = 0010, bukan 0016.
:::

Pastikan Anda benar-benar paham penelusuran ini. Soal hitungan seperti ini mudah ditanyakan ulang oleh dosen.

## Soal 3: Memori Internal dan Memori Eksternal

### Apa yang diminta

"Berdasar pada 3 sesi pembahasan *memory internal* dan *memory eksternal* pada mata kuliah ini, jelaskan perbedaan antara kedua pembahasan tersebut." Kata kuncinya **"3 sesi"** dan **"kedua pembahasan"**. Jadi yang dibandingkan bukan hanya jenis memorinya, tetapi juga **isi materi** yang dibahas di sesi-sesi itu.

### Konsep yang dipakai

Menurut RPS, tiga sesi itu adalah:

| Sesi | Topik di RPS |
|---|---|
| 5 | Memori internal: ikhtisar sistem memori komputer, memori utama semikonduktor |
| 6 | Memori internal: *cache memory*, organisasi DRAM tingkat lanjut |
| 7 | Memori eksternal: *magnetic disk*, RAID |

Beberapa istilah singkat:

- **Memori internal** = memori yang langsung diakses CPU: register, *cache* (memori kecil super cepat di dekat CPU), dan memori utama (RAM).
- **Memori eksternal** = penyimpanan di luar, diakses lewat modul I/O, misalnya *hard disk*.
- ***Volatile*** = data hilang saat listrik mati (contoh: RAM). ***Non-volatile*** = data tetap tersimpan (contoh: ROM, hard disk).
- **RAID** (*Redundant Array of Independent Disks*) = beberapa disk digabung agar lebih cepat dan/atau lebih aman (dengan *striping*, *mirroring*, atau paritas).
- **Hierarki memori** = susunan memori dari yang paling cepat-kecil-mahal sampai yang paling lambat-besar-murah.

```dot "Gambar 2. Hierarki memori: makin ke atas makin cepat dan mahal, makin ke bawah makin besar dan murah"
digraph H {
  size="6.5,6"; ratio=compress; rankdir=TB; nodesep=0.15; ranksep=0.08; margin=0;
  node[fontname="Liberation Sans", fontsize=10, shape=box, style="filled", width=3.2, height=0.3];
  edge[style=invis];
  r[label="Register", fillcolor="#cfe0f5", width=1.6];
  c[label="Cache (L1/L2/L3)", fillcolor="#dbe8f7", width=2.2];
  m[label="Memori utama (RAM, DDR)", fillcolor="#e6effa", width=2.9];
  d[label="Magnetic disk / RAID", fillcolor="#f3ead6", width=3.6];
  o[label="Optik & pita magnetik (sesi 9)", fillcolor="#f7f1e3", width=4.3];
  r -> c -> m -> d -> o;
  subgraph cluster_i { label="Memori internal (sesi 5-6)"; fontname="Liberation Sans"; fontsize=10; color="#8aa4c2"; r; c; m; }
  subgraph cluster_e { label="Memori eksternal (sesi 7, 9)"; fontname="Liberation Sans"; fontsize=10; color="#c9a85b"; d; o; }
}
```

::: contoh
**Analogi belajar di rumah.** Register dan cache seperti buku yang terbuka di meja: langsung dibaca, tapi mejanya sempit. RAM seperti rak di samping meja: masih cepat dijangkau, isinya lebih banyak. Hard disk seperti gudang: muat sangat banyak dan barang tidak hilang, tapi perlu waktu untuk mengambilnya. RAID seperti menyimpan barang penting di dua gudang sekaligus, supaya aman kalau satu gudang rusak.
:::

### Langkah menyusun jawaban

1. **Sebutkan dulu sesi yang dimaksud:** sesi 5 dan 6 (memori internal), sesi 7 (memori eksternal). Ini menunjukkan Anda membaca soal dengan teliti.
2. **Pilih aspek pembanding.** Lembar jawaban memakai 9 aspek: materi yang dibahas, letak & akses oleh CPU, teknologi, metode akses & satuan transfer, sifat penyimpanan, kecepatan, kapasitas & biaya per bit, fokus masalah, dan contoh.
3. **Isi tabel dua kolom** (internal vs eksternal) untuk tiap aspek. Bentuk tabel membuat perbedaan mudah dibaca dosen.
4. **Sebut materi sesi berikutnya hanya sekilas.** Optik dan pita magnetik baru dibahas di sesi 9, jadi cukup disebut dalam kurung.
5. **Tutup dengan satu paragraf kesimpulan**: inti perbedaan fokus kedua pembahasan dan kaitannya dalam hierarki memori.

### Inti jawaban akhir

Beberapa baris penting dari tabel di lembar jawaban:

| Aspek | Memori internal (sesi 5–6) | Memori eksternal (sesi 7) |
|---|---|---|
| Letak & akses | Di dalam/dekat CPU; diakses langsung lewat bus sistem | Perangkat periferal; diakses lewat modul I/O |
| Teknologi | Semikonduktor | Permukaan magnetik pada piringan berputar |
| Metode akses | Akses acak (*random access*) | Akses langsung (*direct access*) per sektor/blok |
| Sifat | Umumnya *volatile* (ROM non-volatile) | Non-volatile |
| Kecepatan | Orde nanodetik | Orde milidetik (*seek time* + *rotational delay*) |
| Kapasitas & biaya | Kecil, mahal per bit | Besar, murah per bit |
| Fokus masalah | Mempercepat akses CPU (cache hit, refresh DRAM, koreksi error) | Kapasitas, kinerja disk, keandalan (RAID) |

Paragraf penutupnya: pembahasan memori internal berpusat pada **kecepatan**, sedangkan pembahasan memori eksternal berpusat pada **kapasitas dan ketahanan data**. Keduanya saling melengkapi dalam hierarki memori.

::: peringatan
Menjawab terlalu umum, misalnya "memori internal itu RAM, memori eksternal itu flashdisk", tanpa merujuk materi sesi 5–7. Soal meminta perbedaan **kedua pembahasan**, jadi sebutkan juga apa yang dibahas di tiap sesi (cache, DRAM, magnetic disk, RAID).
:::

## Langkah Penyelesaian Akhir

Jawaban sudah lengkap. Ikuti langkah berikut sampai file terkirim.

1. **Buka lembar jawaban.** Buka file `UTS_ArsitekturOrganisasiKomputer/Jawaban_UTS_AOK.docx` dengan Microsoft Word. Jika muncul pita kuning "Protected View", klik **Enable Editing** (Aktifkan Pengeditan).
2. **Isi identitas di kop.**
    a. Pada baris **Kelas :**, blok titik-titiknya dengan mouse, lalu ketik kelas Anda sendiri (soal ditujukan untuk kelas IF101/IF102/IF103; tulis kelas yang Anda ikuti).
    b. Pada baris **Nama :**, blok titik-titiknya, ketik nama lengkap.
    c. Pada baris **NIM :**, blok titik-titiknya, ketik NIM.
3. **Baca ulang seluruh jawaban dan sesuaikan dengan bahasa Anda sendiri.** Soal melarang plagiat, dan meta file serta *history file* dicek. Ubah susunan kalimat bila perlu, tetapi **jangan mengubah angka** di soal 2 (0004, 0005, 0009, alamat 945/946, PC 300–303).
4. **Cek nama penulis file (meta file).** Klik **File > Info**. Di panel kanan, bagian **Related People > Author**, pastikan tertulis nama Anda. Jika kosong, klik **Add an author** dan ketik nama Anda. (Metadata penulis di file repo sengaja dikosongkan agar terisi data Anda sendiri.)
5. **Simpan file Word** dengan **Ctrl + S**.
6. **Ekspor ke PDF** dengan nama file yang benar. Pilih salah satu cara:
    - **Word (Windows):** **File > Save As > Browse**. Di kotak **Save as type**, pilih **PDF (\*.pdf)**. Di kotak **File name**, ketik nama lengkap, spasi, lalu NIM (contoh pola: `NAMA LENGKAP 26xxxxxxxx`). Klik **Save**.
    - **Word (Windows), cara lain:** **File > Export > Create PDF/XPS Document > Create PDF/XPS**, isi nama file, klik **Publish**.
    - **Word (Mac):** **File > Save As**, pada **File Format** pilih **PDF**, isi nama file, klik **Export**.
    - **LibreOffice Writer:** **File > Export As > Export as PDF...**, klik **Export**, isi nama file, klik **Save**.
    - **Google Docs:** unggah file .docx ke Google Drive, buka dengan Google Docs, lalu **File > Download > PDF Document (.pdf)**. Ganti nama file hasil unduhan sesuai pola.
7. **Periksa PDF hasilnya.** Buka PDF dan pastikan: identitas terisi, tabel soal 2 dan soal 3 utuh (tidak terpotong), jumlah halaman sekitar 3, dan nama file sudah `NAMA NIM.pdf`.
8. **Unggah ke LMS.** Buka halaman ujian UTS Arsitektur dan Organisasi Komputer di LMS, pilih unggah file, pilih PDF Anda, lalu kirim/simpan. Pastikan statusnya sudah terkirim. Lakukan **sebelum Minggu, 20 Des 2026 pukul 23.59 WIB**, sebaiknya jangan menunggu hari terakhir.

::: peringatan
- Nama file salah pola, misalnya `Jawaban_UTS_AOK.pdf` atau `NAMA_NIM.pdf`. Pola yang diminta soal adalah **NAMA(spasi)NIM**, jadi ada **satu spasi** antara nama dan NIM, tanpa garis bawah.
- Mengunggah file `.docx`. Yang diminta adalah **PDF**.
- Lupa mengisi Kelas, padahal soal meminta identitas lengkap.
:::

## Checklist Sebelum Kumpul

- [ ] Kelas, Nama, dan NIM di kop lembar jawaban sudah terisi (tidak ada titik-titik tersisa).
- [ ] Saya paham perbedaan arsitektur (apa) dan organisasi (bagaimana) beserta contohnya (soal 1).
- [ ] Saya bisa menelusuri sendiri soal 2: PC 300 → 301 → 302 → 303, AC 0004 → 0009, dan 0009 disimpan di alamat 946.
- [ ] Asumsi opcode 0101 (add, AC ← AC + isi memori) tetap tertulis di jawaban soal 2.
- [ ] Soal 3 menyebut sesi 5–6 (internal) dan sesi 7 (eksternal), dengan tabel perbandingan dan paragraf penutup.
- [ ] Kalimat jawaban sudah saya baca ulang dan sesuaikan dengan bahasa sendiri.
- [ ] Author di File > Info sudah nama saya.
- [ ] File berformat PDF, nama file `NAMA NIM.pdf` (satu spasi, tanpa garis bawah).
- [ ] PDF sudah dibuka dan dicek: tabel utuh, identitas terlihat.
- [ ] PDF sudah diunggah ke LMS dan statusnya terkirim, sebelum Minggu, 20 Des 2026 pukul 23.59 WIB.
