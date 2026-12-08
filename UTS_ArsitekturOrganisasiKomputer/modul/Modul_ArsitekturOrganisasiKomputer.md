---
title: "Arsitektur dan Organisasi Komputer"
subtitle: "Modul Belajar Lengkap Berbasis RPS: Fokus Sesi 1–7 (Bahan UTS) dan Gambaran Sesi 9–15"
matkul: "Mata Kuliah: Arsitektur dan Organisasi Komputer (2 SKS)"
dosen: "Dr. Dwi Prasetyo, Dipl.Inf, S.Kom, M.Si."
semester: "Informatika PJJ UNSIA · Semester Ganjil 2026/2027"
sumber: "Disusun berdasarkan RPS mata kuliah"
---

<style>
/* modul AOK: kotak panjang boleh terpotong antarhalaman agar tidak banyak ruang kosong */
.contoh, .latihan, .ringkasan, .peringatan, .catatan, .prasyarat, pre { break-inside: auto; }
th, td { padding: 3px 6px; }
</style>

# Pendahuluan: Peta Mata Kuliah

## Identitas mata kuliah

| Butir | Keterangan (menurut RPS) |
|---|---|
| Nama mata kuliah | Organisasi dan Arsitektur Komputer (di kelas disebut *Arsitektur dan Organisasi Komputer*, AOK) |
| Beban | 2 SKS |
| Semester (tertulis di RPS) | 2 |
| Program studi (tertulis di RPS) | Sistem Informasi (dokumen RPS ini juga dipakai untuk kelas Informatika PJJ) |
| Kode mata kuliah | tidak dicantumkan di RPS |
| Dosen pengampu | Dr. Dwi Prasetyo, Dipl.Inf, S.Kom, M.Si. |
| Metode | Kuliah, *Discovery Learning* (DL), 2 × 50 menit per pertemuan |
| Level kognitif | C2 (memahami) untuk semua sesi |
| Referensi utama | [1] Stallings, *Computer Organization and Architecture*; [2] Hamacher dkk., *Organisasi Komputer*; [3] Carpinelli, *Computer Systems Organization & Architecture* |

**Deskripsi (RPS).** Mata kuliah ini memberikan pengetahuan, keterampilan, dan kemampuan analisis dalam organisasi dan arsitektur komputer. Setelah pengenalan konsep struktur dan fungsi komputer, materi membahas dasar-dasar organisasi dan arsitektur komputer dan menghubungkan keduanya dengan masalah-masalah rancangan komputer kontemporer.

**Capaian Pembelajaran Mata Kuliah (CPMK), ringkas.** Mahasiswa mampu:

1. menjelaskan prinsip dasar struktur dan organisasi komputer;
2. mengidentifikasi dan memahami evolusi serta kinerja komputer;
3. memahami dan "mengimplementasikan" konsep bus sistem;
4. memahami memori (internal dan eksternal);
5. memahami dukungan sistem operasi (penjadwalan, manajemen memori);
6. menjelaskan fungsi dan peran struktur organisasi komputer;
7. memanfaatkan pengetahuan arsitektur dan organisasi komputer untuk memahami pengembangan sistem (misalnya sistem operasi).

## Rencana 16 sesi

| Sesi | Topik (materi pembelajaran) | Kemampuan akhir yang diharapkan | Ref. |
|---|---|---|---|
| 1 | Konsep dasar organisasi dan arsitektur komputer; struktur dan fungsi komputer | Menjelaskan konsep dasar organisasi & arsitektur; memahami struktur dan fungsi komputer | 1 |
| 2 | Evolusi dan kinerja komputer: sejarah singkat, perancangan kinerja, evolusi Pentium dan PowerPC | Memahami evolusi dan kinerja komputer | 1 |
| 3 | Konsep bus sistem: komponen komputer, fungsi komputer, struktur interkoneksi | Memahami komponen, fungsi komputer, dan struktur interkoneksi bus | 1 |
| 4 | Konsep bus sistem: interkoneksi bus, PCI, Futurebus | Memahami interkoneksi bus, PCI, Futurebus | 2 |
| 5 | Memori internal: ikhtisar sistem memori, memori utama semikonduktor | Mengidentifikasi sistem memori dan memori semikonduktor | 2 |
| 6 | Memori internal: *cache memory*, organisasi DRAM tingkat lanjut | Memahami cache dan DRAM lanjut | 1, 2 |
| 7 | Memori eksternal: *magnetic disk* dan RAID | Menjelaskan disk magnetik dan RAID | 3 |
| 8 | **UTS** (materi sesi 1–7) | – | – |
| 9 | Memori eksternal: memori optik, pita magnetik | Menjelaskan memori optik dan pita | 2 |
| 10 | Input/output: perangkat eksternal, modul I/O | Menjelaskan perangkat eksternal dan modul I/O | 1, 2 |
| 11 | Input/output: *interrupt-driven* I/O, DMA, interface eksternal | Menjelaskan teknik I/O dan interface | 1, 3 |
| 12 | Dukungan sistem operasi: alasan singkat SO, penjadwalan | Menganalisis mengapa penjadwalan dibutuhkan | 1, 3 |
| 13 | Dukungan sistem operasi: manajemen memori | Menganalisis manajemen memori | 1, 2 |
| 14 | Aritmetika komputer: ALU, representasi integer, aritmetika integer | Memahami ALU dan aritmetika integer | 1, 3 |
| 15 | Aritmetika komputer: representasi dan aritmetika *floating-point* | Memahami *floating-point* | 1, 2, 3 |
| 16 | **UAS** (materi sesi 9–15, presentasi) | – | – |

## Bobot penilaian (RPS)

| Komponen | Bobot | Keterangan |
|---|---|---|
| Sikap/perilaku | 10% | kehadiran, keaktifan diskusi, etika |
| Tugas individu/kelompok | 30% | 4 tugas: 2 sebelum UTS, 2 sesudah UTS |
| UTS | 30% | pertemuan 8, materi sesi 1–7 (tertulis/praktik/mini project) |
| UAS | 30% | pertemuan 16, materi sesi 9–15 (presentasi) |

## Cara memakai modul

1. Mulai dari **Materi Prasyarat** bila Anda belum lancar sistem bilangan heksadesimal, satuan data, dan logika Boolean. Hampir semua contoh di modul memakai bilangan heksadesimal.
2. Pelajari Sesi 1–7 berurutan. Tiap bab berisi tujuan belajar, penjelasan bertahap, contoh, kotak **KESALAHAN UMUM**, **RINGKASAN**, dan **LATIHAN**.
3. Kerjakan latihan **sebelum** membuka Kunci Jawaban. Untuk soal hitungan, tulis langkahnya, bukan hanya hasil akhir.
4. Menjelang UTS, baca bab **Persiapan UTS** (lembar ringkas, tabel rumus, strategi menjawab) dan kerjakan soal campuran di sana.
5. Semua angka pada contoh (siklus *fetch–execute*, pemetaan cache, waktu akses disk, RAID, kode Hamming) sudah diperiksa dengan skrip simulasi Python.

::: catatan
Modul ini mengikuti istilah buku Stallings (referensi [1]). Istilah bahasa Inggris dipertahankan bila sudah baku (misalnya *cache*, *bus*, *fetch*, *hit*, *miss*) dan dicetak miring pada pemakaian pertama. Angka heksadesimal ditulis tanpa awalan bila konteksnya jelas (misalnya alamat `A10`), atau dengan akhiran h / awalan `0x` bila perlu dibedakan.
:::

## Keterkaitan materi

```dot "Gambar 1. Peta keterkaitan materi mata kuliah"
digraph G {
  rankdir=TB; size="6.5,6.2"; nodesep=0.3; ranksep=0.35;
  node [fontname="Liberation Sans", fontsize=10, shape=box, style="rounded,filled", fillcolor="#eef3f9", color="#5b7aa0"];
  edge [color="#5b7aa0"];
  pra [label="Prasyarat\nbilangan, satuan,\nBoolean, von Neumann", fillcolor="#fff6dd"];
  s1 [label="S1 Arsitektur vs\norganisasi;\nstruktur & fungsi"];
  s2 [label="S2 Evolusi &\nkinerja"];
  s3 [label="S3 Komponen, siklus\ninstruksi, interupsi,\ninterkoneksi"];
  s4 [label="S4 Bus: desain,\nPCI, Futurebus+"];
  s5 [label="S5 Sistem memori,\nmemori semikonduktor"];
  s6 [label="S6 Cache,\nDRAM lanjut"];
  s7 [label="S7 Disk magnetik,\nRAID"];
  uts [label="UTS", shape=ellipse, fillcolor="#fde3e3"];
  s9 [label="S9 Optik, pita", fillcolor="#f2f2f2"];
  s10 [label="S10-11 I/O,\ninterupsi, DMA", fillcolor="#f2f2f2"];
  s12 [label="S12-13 Dukungan SO:\npenjadwalan, memori", fillcolor="#f2f2f2"];
  s14 [label="S14-15 Aritmetika\ninteger & floating", fillcolor="#f2f2f2"];
  {rank=same; s1; s2;} {rank=same; s4; s5;} {rank=same; s6; s7;} {rank=same; s9; s10; s12; s14;}
  pra -> s1 -> s3; s1 -> s2; s2 -> s3 -> s4; s3 -> s5; s5 -> s6; s5 -> s7;
  s4 -> uts; s6 -> uts; s7 -> uts;
  s7 -> s9; s3 -> s10; s4 -> s10; s6 -> s12; s10 -> s12; pra -> s14;
}
```

Alurnya: konsep dasar (Sesi 1) dan sejarah/kinerja (Sesi 2) menjelaskan **mengapa** komputer dirancang seperti sekarang. Sesi 3–4 menjelaskan **bagaimana CPU menjalankan instruksi** dan bagaimana komponen saling terhubung lewat bus. Sesi 5–7 membahas **tempat data disimpan**, dari register yang sangat cepat hingga disk yang besar namun lambat. Setelah UTS, materi I/O, dukungan sistem operasi, dan aritmetika komputer melengkapi gambaran tersebut.

# Materi Prasyarat

Bab ini merangkum bekal yang dipakai terus-menerus di Sesi 1–7: sistem bilangan (terutama heksadesimal), satuan data dan waktu, logika Boolean, sejarah singkat komputer, dan konsep program tersimpan.

## Sistem bilangan: desimal, biner, oktal, heksadesimal

Komputer menyimpan semua data sebagai **bit** (0 atau 1). Manusia lebih mudah membaca kelompok bit dalam bentuk oktal atau heksadesimal.

| Sistem | Basis | Digit | Contoh |
|---|---|---|---|
| Desimal | 10 | 0–9 | 156 |
| Biner | 2 | 0, 1 | 1001 1100 |
| Oktal | 8 | 0–7 | 234 |
| Heksadesimal (hex) | 16 | 0–9, A(10), B(11), C(12), D(13), E(14), F(15) | 9C |

Nilai sebuah bilangan basis $b$ dengan digit $d_{n-1}\dots d_1 d_0$ adalah
$$N = \sum_{i=0}^{n-1} d_i \times b^{i}.$$

**Tabel bantu 4 bit = 1 digit hex** (wajib hafal):

| Hex | Biner | Hex | Biner | Hex | Biner | Hex | Biner |
|---|---|---|---|---|---|---|---|
| 0 | 0000 | 4 | 0100 | 8 | 1000 | C | 1100 |
| 1 | 0001 | 5 | 0101 | 9 | 1001 | D | 1101 |
| 2 | 0010 | 6 | 0110 | A | 1010 | E | 1110 |
| 3 | 0011 | 7 | 0111 | B | 1011 | F | 1111 |

::: contoh
**Desimal 156 ke biner, oktal, hex** (bagi berulang, sisa dibaca dari bawah):

```text
156 : 2 = 78 sisa 0      156 : 16 = 9 sisa 12 (C)
 78 : 2 = 39 sisa 0        9 : 16 = 0 sisa 9
 39 : 2 = 19 sisa 1      -> 156 = 9C (hex)
 19 : 2 =  9 sisa 1
  9 : 2 =  4 sisa 1      156 : 8 = 19 sisa 4
  4 : 2 =  2 sisa 0       19 : 8 =  2 sisa 3
  2 : 2 =  1 sisa 0        2 : 8 =  0 sisa 2
  1 : 2 =  0 sisa 1      -> 156 = 234 (oktal)
-> 156 = 1001 1100 (biner)
```

**Hex 2F7 ke desimal:** $2\times16^2 + 15\times16 + 7 = 512 + 240 + 7 = 759$.

**Biner 1101 0110 1011 ke hex dan oktal:** kelompokkan 4 bit dari kanan: `1101 0110 1011` = D 6 B, jadi `D6B` hex. Kelompokkan 3 bit dari kanan: `110 101 101 011` = 6 5 5 3, jadi `6553` oktal.
:::

**Penjumlahan heksadesimal.** Jumlahkan per digit; bila hasil $\ge 16$, kurangi 16 dan bawa 1 ke digit berikutnya. Contoh $7 + B + 14$: digit satuan $7 + 11 + 4 = 22 = 16 + 6$, tulis 6 simpan 1; digit puluhan $0 + 0 + 1 + 1 = 2$. Hasil `26` hex $= 38$ desimal. (Perhitungan ini muncul lagi di contoh siklus instruksi Sesi 3.)

::: peringatan
- Membaca `10` hex sebagai sepuluh. `10` hex = 16 desimal.
- Mengelompokkan bit dari kiri saat konversi biner ke hex/oktal. Kelompokkan **dari kanan**, lalu tambahkan nol di depan bila kurang.
- Lupa bahwa satu digit hex selalu tepat 4 bit, sehingga instruksi 4 digit hex = 16 bit.
:::

## Satuan data, frekuensi, dan waktu

| Satuan | Arti | Catatan |
|---|---|---|
| bit | 0 atau 1 | satuan terkecil |
| byte (B) | 8 bit | satuan alamat pada kebanyakan komputer modern |
| *word* (kata) | ukuran data "alami" prosesor | 16, 32, atau 64 bit, tergantung mesin |
| KB, MB, GB, TB | $10^3, 10^6, 10^9, 10^{12}$ byte (SI, desimal) | dipakai produsen disk dan laju data |
| KiB, MiB, GiB, TiB | $2^{10}, 2^{20}, 2^{30}, 2^{40}$ byte (biner, IEC) | dipakai untuk ukuran memori |
| Hz, MHz, GHz | siklus per detik: $1, 10^6, 10^9$ | frekuensi *clock* |
| ms, µs, ns, ps | $10^{-3}, 10^{-6}, 10^{-9}, 10^{-12}$ detik | waktu akses, periode *clock* |

Hubungan penting:

- Periode *clock* $\tau = 1/f$. Prosesor 3 GHz memiliki $\tau = 1/(3\times 10^9)\ \text{s} \approx 0{,}333$ ns.
- Dengan $n$ bit alamat, jumlah lokasi yang dapat dialamati $= 2^n$. Contoh: 20 bit alamat → $2^{20} = 1.048.576$ lokasi (1 Mi lokasi). 4 GiB $= 4 \times 2^{30} = 4.294.967.296$ byte butuh 32 bit alamat.
- Disk "500 GB" (desimal) $= 500\times10^9 / 2^{30} \approx 465{,}66$ GiB. Inilah sebabnya sistem operasi menampilkan kapasitas yang "lebih kecil".
- Laju data biasanya desimal dan dalam **bit** per detik (bps) atau **byte** per detik (B/s). Perhatikan huruf b kecil (bit) dan B besar (byte).

## Logika Boolean dan gerbang logika

Rangkaian digital di dalam CPU dibangun dari gerbang logika. Aljabar Boolean memakai nilai 0 (salah) dan 1 (benar).

| A | B | NOT A | A AND B ($A\cdot B$) | A OR B ($A+B$) | A XOR B ($A\oplus B$) | NAND | NOR |
|---|---|---|---|---|---|---|---|
| 0 | 0 | 1 | 0 | 0 | 0 | 1 | 1 |
| 0 | 1 | 1 | 0 | 1 | 1 | 1 | 0 |
| 1 | 0 | 0 | 0 | 1 | 1 | 1 | 0 |
| 1 | 1 | 0 | 1 | 1 | 0 | 0 | 0 |

Hukum yang sering dipakai: identitas ($A\cdot 1 = A$, $A + 0 = A$), komplemen ($A\cdot\overline{A} = 0$, $A + \overline{A} = 1$), distributif ($A\cdot(B+C) = A\cdot B + A\cdot C$), dan **De Morgan**: $\overline{A\cdot B} = \overline{A} + \overline{B}$, $\overline{A+B} = \overline{A}\cdot\overline{B}$.

::: contoh
Sederhanakan $F = A\cdot B + A\cdot\overline{B} + \overline{A}\cdot B$.

$A\cdot B + A\cdot\overline{B} = A\cdot(B + \overline{B}) = A$. Maka $F = A + \overline{A}\cdot B = (A + \overline{A})\cdot(A + B) = A + B$. (Dicek dengan tabel kebenaran: keempat baris cocok dengan OR.)

**Penjumlah setengah (*half adder*)** menjumlahkan dua bit: *Sum* $= A\oplus B$, *Carry* $= A\cdot B$. Rangkaian seperti ini adalah bahan dasar ALU (Sesi 14). Sifat XOR juga dipakai untuk **paritas** (kode Hamming di Sesi 5 dan RAID di Sesi 7): XOR dari sekumpulan bit bernilai 1 bila jumlah bit 1 ganjil.
:::

```dot "Gambar 2. Half adder: dua gerbang menghasilkan Sum dan Carry"
digraph G { rankdir=LR; size="4.5,1.8"; node [fontname="Liberation Sans", fontsize=10];
  A [shape=plaintext]; B [shape=plaintext]; S [shape=plaintext, label="Sum"]; C [shape=plaintext, label="Carry"];
  x [shape=box, style="rounded,filled", fillcolor="#eef3f9", label="XOR"]; a [shape=box, style="rounded,filled", fillcolor="#eef3f9", label="AND"];
  A -> x; B -> x; A -> a; B -> a; x -> S; a -> C; }
```

## Sejarah singkat dan konsep program tersimpan (von Neumann)

Komputer elektronik awal (ENIAC, 1946) diprogram dengan **mengubah kabel dan sakelar**. Gagasan **program tersimpan** (*stored-program concept*), yang dipopulerkan John von Neumann (1945) dan diwujudkan pada komputer IAS (Princeton), mengubah segalanya: **instruksi program disimpan di memori yang sama dengan data**, sehingga program dapat diganti cukup dengan memuat isi memori baru.

Ciri mesin von Neumann:

1. Data dan instruksi disimpan dalam satu memori baca-tulis.
2. Isi memori dapat dialamati berdasarkan lokasi (alamat), tanpa memedulikan jenis datanya.
3. Eksekusi berjalan berurutan (sekuensial) dari satu instruksi ke instruksi berikutnya, kecuali diubah secara eksplisit (misalnya lompatan).

```dot "Gambar 3. Struktur mesin von Neumann (IAS)"
digraph G { rankdir=LR; size="6,2.6"; nodesep=0.3; node [fontname="Liberation Sans", fontsize=10, shape=box, style="rounded,filled", fillcolor="#eef3f9", color="#5b7aa0"];
  subgraph cluster_cpu { label="CPU"; fontname="Liberation Sans"; fontsize=10; color="#9aaecb"; style=rounded;
    alu [label="Aritmetika & Logika\n(ALU)"]; cu [label="Unit Kendali\n(Program Control Unit)"]; }
  mm [label="Memori Utama\n(instruksi + data)", fillcolor="#fff6dd"];
  io [label="Peralatan I/O", fillcolor="#eaf6ec"];
  cu -> alu [dir=both]; alu -> mm [dir=both]; cu -> mm [dir=both]; mm -> io [dir=both]; cu -> io [style=dashed, label=" kendali", fontsize=9]; }
```

| Era (perkiraan) | Teknologi | Contoh | Kecepatan khas |
|---|---|---|---|
| 1946–1957 | tabung hampa | ENIAC, IAS | 40 ribu operasi/s |
| 1958–1964 | transistor | IBM 7094 | 200 ribu operasi/s |
| 1965–1971 | IC skala kecil–menengah | IBM System/360, DEC PDP-8 | 1 juta operasi/s |
| 1972–1977 | LSI | Intel 8080 | 10 juta operasi/s |
| 1978–1991 | VLSI | Intel 80386, 80486 | 100 juta operasi/s |
| 1991–kini | ULSI, multicore | Pentium, Core, ARM | miliaran operasi/s |

(Rincian sejarah dibahas di Sesi 2.)

::: ringkasan
- 1 digit hex = 4 bit; konversi biner ↔ hex/oktal dilakukan per kelompok bit dari kanan.
- KB/MB/GB desimal ($10^3$…), KiB/MiB/GiB biner ($2^{10}$…); $n$ bit alamat → $2^n$ lokasi; $\tau = 1/f$.
- Gerbang dasar: NOT, AND, OR, XOR, NAND, NOR; De Morgan; XOR untuk penjumlahan dan paritas.
- Konsep program tersimpan: instruksi dan data di memori yang sama, dieksekusi berurutan.
:::

::: latihan
1. Konversikan 203 (desimal) ke biner, oktal, dan heksadesimal.
2. Konversikan `1F4` hex ke desimal.
3. Konversikan biner `101101110` ke oktal dan heksadesimal.
4. Hitung `3C + 2E` dalam heksadesimal, lalu periksa dengan desimal.
5. Memori 8 GiB yang dialamati per byte: berapa byte tepatnya, dan berapa bit alamat yang dibutuhkan?
6. Buktikan dengan tabel kebenaran bahwa $A\cdot B + A\cdot\overline{B} + \overline{A}\cdot B = A + B$.
7. Berapa periode *clock* prosesor 2,4 GHz (dalam ns)?
:::

# Sesi 1: Konsep Dasar Organisasi dan Arsitektur Komputer; Struktur dan Fungsi Komputer

::: catatan
**Tujuan belajar.** Setelah sesi ini Anda mampu: (1) menjelaskan pengertian arsitektur komputer dan organisasi komputer serta membedakannya dengan contoh; (2) menjelaskan pandangan hierarkis terhadap komputer (struktur dan fungsi); (3) menyebutkan empat fungsi dasar komputer dan empat komponen struktural utamanya; (4) menjelaskan mengapa mempelajari organisasi komputer itu penting.
:::

## Arsitektur komputer vs organisasi komputer

**Definisi (Stallings).**

- **Arsitektur komputer** (*computer architecture*) adalah atribut sistem yang **terlihat oleh programmer**, atau dengan kata lain atribut yang **berpengaruh langsung terhadap eksekusi logis sebuah program**. Contoh atribut arsitektur: set instruksi, jumlah bit untuk merepresentasikan tipe data (misalnya bilangan bulat dan karakter), mekanisme I/O, dan teknik pengalamatan memori.
- **Organisasi komputer** (*computer organization*) adalah **unit-unit operasional dan interkoneksinya** yang **mewujudkan** spesifikasi arsitektur. Contoh atribut organisasi: detail perangkat keras yang **transparan** (tidak terlihat) bagi programmer, seperti sinyal kendali, antarmuka antara komputer dan periferal, serta teknologi memori yang dipakai.

**Intuisi.** Arsitektur menjawab pertanyaan "**apa** yang dapat dilakukan mesin ini, dilihat dari program?", sedangkan organisasi menjawab "**bagaimana** mesin ini melakukannya secara fisik?". Analogi rumah: denah dan fungsi ruangan (ada dapur, ada tiga kamar) adalah "arsitektur"; jenis bata, ukuran pipa, dan jalur kabel listrik adalah "organisasi". Penghuni (programmer) cukup tahu denahnya.

::: contoh
**Instruksi perkalian.**

- Pertanyaan **arsitektur**: apakah komputer ini **memiliki** instruksi perkalian? Programmer perlu tahu, karena bila tidak ada ia harus menulis perkalian sebagai rangkaian penjumlahan.
- Pertanyaan **organisasi**: instruksi perkalian itu diwujudkan dengan **unit perkalian khusus** (cepat, mahal), atau dengan **penjumlahan berulang** di unit penjumlah (lambat, murah)? Programmer tidak melihat perbedaannya selain dari kecepatan.

**Keluarga komputer.** IBM System/370 (1970) dan keluarga Intel x86 memakai **arsitektur yang sama** di banyak model, tetapi **organisasinya berbeda** antar model (harga dan kinerja berbeda). Program yang ditulis untuk model lama tetap berjalan di model baru: inilah keuntungan memisahkan arsitektur dari organisasi. Arsitektur dasar x86 bertahan puluhan tahun, sementara organisasinya berubah total (dari 8086 berisi 29 ribu transistor sampai prosesor multicore berisi miliaran transistor).
:::

| Aspek | Arsitektur | Organisasi |
|---|---|---|
| Sudut pandang | programmer / perangkat lunak | perancang perangkat keras |
| Pertanyaan kunci | **apa** yang tersedia | **bagaimana** diwujudkan |
| Contoh atribut | set instruksi, format & tipe data, mode pengalamatan, jumlah register yang terlihat, mekanisme I/O | sinyal kendali, teknologi memori (SRAM/DRAM), lebar bus internal, ada/tidaknya unit perkalian khusus, ukuran cache, frekuensi *clock* |
| Umur | panjang (bertahan lintas generasi) | berubah mengikuti teknologi |
| Dampak perubahan | program mungkin harus ditulis ulang | program lama tetap jalan, hanya kecepatan/biaya berubah |

::: peringatan
- Menganggap "arsitektur = gambar susunan komponen". Di buku Stallings, susunan komponen dan interkoneksinya justru termasuk **organisasi**. Arsitektur adalah "kontrak" yang terlihat oleh program.
- Menganggap cache termasuk arsitektur. Cache pada umumnya **transparan** bagi programmer, sehingga termasuk organisasi.
- Menjawab perbedaan hanya dengan definisi. Selalu sertakan contoh konkret (misalnya instruksi perkalian).
:::

## Struktur dan fungsi: pandangan hierarkis

Komputer adalah sistem yang **sangat kompleks**. Cara memahaminya adalah memandangnya sebagai **sistem hierarkis**: kumpulan subsistem yang saling berhubungan, masing-masing juga hierarkis, sampai ke tingkat komponen elementer. Pada setiap tingkat, perancang memperhatikan dua hal:

- **Struktur**: cara komponen saling berhubungan.
- **Fungsi**: operasi tiap komponen sebagai bagian dari struktur.

Stallings membahas komputer secara **top-down**: mulai dari komputer secara keseluruhan, lalu CPU, lalu unit kendali.

### Fungsi: empat fungsi dasar

Semua komputer, dari ponsel sampai superkomputer, hanya menjalankan empat fungsi dasar:

1. **Pengolahan data** (*data processing*): menghitung, membandingkan, mengubah data.
2. **Penyimpanan data** (*data storage*): jangka pendek (data yang sedang diolah) dan jangka panjang (berkas).
3. **Pemindahan data** (*data movement*): antara komputer dan dunia luar. Bila perangkat terhubung langsung disebut **I/O** dan perangkatnya disebut periferal; bila jarak jauh disebut **komunikasi data**.
4. **Kendali** (*control*): mengatur ketiga fungsi di atas; dijalankan oleh unit kendali sesuai instruksi program.

| Kemungkinan operasi | Contoh nyata |
|---|---|
| Pemindahan data saja | menyalin berkas dari *flashdisk* ke laptop (keyboard → layar juga) |
| Penyimpanan data | menyimpan dokumen ke disk, membaca kembali |
| Pengolahan data di memori | menghitung ulang kolom pada *spreadsheet* |
| Pengolahan data antara penyimpanan dan I/O | memproses data sensor lalu mencatatnya ke log |

### Struktur: empat komponen utama

```dot "Gambar 4. Struktur tingkat atas (top-level) komputer dan isi CPU"
digraph G { rankdir=TB; size="6.5,5"; compound=true; nodesep=0.35; ranksep=0.4;
  node [fontname="Liberation Sans", fontsize=10, shape=box, style="rounded,filled", fillcolor="#eef3f9", color="#5b7aa0"];
  edge [color="#5b7aa0"];
  subgraph cluster_k { label="KOMPUTER"; fontname="Liberation Sans"; fontsize=11; color="#12355b"; style=rounded;
    cpu [label="CPU\n(Central Processing Unit)", fillcolor="#d7e4f3"];
    bus [label="Interkoneksi sistem\n(bus sistem)", fillcolor="#fff6dd", shape=box];
    mm [label="Memori utama"];
    io [label="I/O\n(modul + perangkat)"];
    cpu -> bus [dir=both]; mm -> bus [dir=both]; io -> bus [dir=both];
  }
  subgraph cluster_cpu { label="CPU"; fontname="Liberation Sans"; fontsize=11; color="#12355b"; style=rounded;
    reg [label="Register"]; alu [label="ALU"]; cu [label="Unit kendali\n(Control Unit)"];
    ib [label="Interkoneksi\ninternal CPU", fillcolor="#fff6dd"];
    reg -> ib [dir=both]; alu -> ib [dir=both]; cu -> ib [dir=both];
  }
  cpu -> ib [lhead=cluster_cpu, style=dashed, label=" diperbesar", fontsize=9];
}
```

| Komponen | Fungsi |
|---|---|
| **CPU** (prosesor) | mengendalikan operasi komputer dan menjalankan pengolahan data |
| **Memori utama** | menyimpan data dan program yang sedang dipakai |
| **I/O** | memindahkan data antara komputer dan lingkungan luarnya |
| **Interkoneksi sistem** | mekanisme komunikasi antara CPU, memori, dan I/O; contoh paling umum adalah **bus sistem** |

Komponen utama di dalam CPU:

| Komponen CPU | Fungsi |
|---|---|
| **Unit kendali** (*control unit*, CU) | mengendalikan operasi CPU dan seluruh komputer: mengambil instruksi, menerjemahkannya, membangkitkan sinyal kendali |
| **ALU** (*arithmetic and logic unit*) | melaksanakan operasi aritmetika (tambah, kurang, …) dan logika (AND, OR, …) |
| **Register** | penyimpanan internal CPU yang sangat cepat (misalnya PC, IR, AC) |
| **Interkoneksi CPU** | jalur yang menghubungkan CU, ALU, dan register |

Unit kendali sendiri dapat diuraikan lagi menjadi *sequencing logic*, register dan dekoder unit kendali, serta memori kendali (pada unit kendali bermikroprogram). Pada prosesor modern (**multicore**), satu keping (*chip*) berisi beberapa **core**, masing-masing setara satu CPU, ditambah beberapa tingkat cache (L1, L2 per core, L3 bersama).

## Mengapa mempelajari organisasi dan arsitektur komputer?

- **Memilih perangkat** dengan tepat: memahami arti spesifikasi (frekuensi, jumlah core, ukuran cache, jenis memori, bus/antarmuka) dan dampaknya terhadap kinerja.
- **Menulis program yang efisien**: program yang memanfaatkan lokalitas data (misalnya menelusuri larik secara berurutan) memanfaatkan cache jauh lebih baik.
- **Memahami sistem operasi** (Sesi 12–13): penjadwalan, interupsi, dan memori virtual bergantung pada dukungan perangkat keras.
- **Sistem tertanam** (*embedded*) dan IoT: perancang perlu memilih prosesor, memori, dan antarmuka dengan kendala biaya dan daya.

::: ringkasan
- **Arsitektur**: atribut yang terlihat programmer (set instruksi, tipe data, I/O, pengalamatan). **Organisasi**: unit operasional dan interkoneksinya yang mewujudkan arsitektur (sinyal kendali, teknologi memori, antarmuka).
- Satu arsitektur dapat diwujudkan dengan banyak organisasi (keluarga komputer: System/370, x86).
- Komputer dipandang hierarkis: struktur (hubungan komponen) dan fungsi (operasi komponen).
- Fungsi dasar: pengolahan, penyimpanan, pemindahan data, kendali. Struktur: CPU, memori utama, I/O, interkoneksi sistem. CPU: CU, ALU, register, interkoneksi internal.
:::

::: latihan
1. Klasifikasikan sebagai atribut **arsitektur** atau **organisasi**: (a) ada/tidaknya instruksi perkalian; (b) teknologi memori utama DDR4 atau DDR5; (c) panjang *word* 64 bit untuk integer; (d) sinyal kendali yang mengaktifkan ALU; (e) jumlah mode pengalamatan; (f) ukuran cache L2.
2. Mengapa produsen menjaga arsitektur tetap sama di satu keluarga prosesor, padahal organisasinya terus berubah? Jelaskan keuntungannya bagi pengguna.
3. Sebutkan empat fungsi dasar komputer, masing-masing dengan satu contoh kegiatan sehari-hari saat memakai laptop.
4. Gambarkan (sketsa) struktur tingkat atas komputer dan isi CPU, lalu jelaskan fungsi setiap komponen dalam satu kalimat.
5. Apa yang dimaksud "pandangan hierarkis" terhadap komputer? Mengapa pendekatan ini berguna untuk sistem yang kompleks?
:::

# Sesi 2: Evolusi dan Kinerja Komputer

::: catatan
**Tujuan belajar.** Setelah sesi ini Anda mampu: (1) menjelaskan sejarah singkat komputer dari generasi tabung hampa sampai mikroprosesor; (2) menjelaskan prinsip perancangan untuk kinerja (teknik percepatan prosesor dan keseimbangan kinerja); (3) menghitung ukuran kinerja dasar (CPI, waktu eksekusi, MIPS, hukum Amdahl); (4) menjelaskan evolusi Pentium (x86) dan PowerPC.
:::

## Sejarah singkat komputer

### Generasi pertama: tabung hampa

- **ENIAC** (*Electronic Numerical Integrator And Computer*, Universitas Pennsylvania, selesai 1946): dibuat untuk menghitung tabel balistik. Berbobot sekitar 30 ton, memakai lebih dari 18.000 tabung hampa, konsumsi daya sekitar 140 kW, mampu sekitar 5.000 penjumlahan per detik. ENIAC adalah mesin **desimal**, dan diprogram dengan **memasang kabel dan sakelar**, sehingga mengganti program sangat lama.
- **Komputer IAS** (Princeton, rancangan 1946, selesai 1952): perwujudan **konsep program tersimpan** von Neumann. Memori 1000 *word* × 40 bit. Satu *word* dapat berisi satu bilangan atau **dua instruksi** 20 bit (8 bit opcode + 12 bit alamat).

Register CPU IAS (cikal bakal register yang kita pakai di Sesi 3):

| Register | Fungsi |
|---|---|
| MBR (*memory buffer register*) | menampung *word* yang akan ditulis ke / baru dibaca dari memori atau I/O |
| MAR (*memory address register*) | menampung alamat memori yang akan diakses |
| IR (*instruction register*) | menampung opcode instruksi yang sedang dieksekusi |
| IBR (*instruction buffer register*) | menampung sementara instruksi kanan dari sebuah *word* |
| PC (*program counter*) | menampung alamat pasangan instruksi berikutnya |
| AC dan MQ (*accumulator*, *multiplier quotient*) | menampung operan dan hasil ALU sementara |

```dot "Gambar 5. Struktur komputer IAS (disederhanakan)"
digraph G { rankdir=LR; size="6.5,3.2"; nodesep=0.2; ranksep=0.35;
  node [fontname="Liberation Sans", fontsize=9.5, shape=box, style="rounded,filled", fillcolor="#eef3f9", color="#5b7aa0"]; edge [color="#5b7aa0"];
  subgraph cluster_alu { label="Unit aritmetika-logika"; fontname="Liberation Sans"; fontsize=9.5; style=rounded; color="#9aaecb";
    ac [label="AC"]; mq [label="MQ"]; alc [label="Sirkuit\naritmetika-logika"]; ac -> alc [dir=both]; mq -> alc [dir=both]; }
  subgraph cluster_pc { label="Unit kendali program"; fontname="Liberation Sans"; fontsize=9.5; style=rounded; color="#9aaecb";
    ibr [label="IBR"]; pc [label="PC"]; ir [label="IR"]; mar [label="MAR"]; cc [label="Sirkuit\nkendali"]; ibr -> ir; ir -> cc; }
  mbr [label="MBR", fillcolor="#d7e4f3"];
  mm [label="Memori utama\n(1000 x 40 bit)", fillcolor="#fff6dd"]; io [label="I/O", fillcolor="#eaf6ec"];
  mbr -> ac [dir=both]; mbr -> ibr; mbr -> ir; mbr -> mar; pc -> mar; mar -> mm [label="alamat", fontsize=8]; mm -> mbr [dir=both, label="data/instruksi", fontsize=8]; mm -> io [dir=both];
}
```

### Generasi kedua sampai sekarang

| Generasi | Teknologi | Ciri penting |
|---|---|---|
| II (1958–1964) | **transistor** | lebih kecil, murah, hemat daya; muncul ALU dan unit kendali lebih kompleks, bahasa pemrograman tingkat tinggi, perangkat lunak sistem; contoh IBM 7094 |
| III (1965–1971) | **sirkuit terpadu** (IC) skala kecil–menengah | banyak transistor dalam satu keping silikon; **IBM System/360** (keluarga komputer pertama yang terencana, arsitektur sama, organisasi berbeda); **DEC PDP-8** (minikomputer, memakai bus tunggal *Omnibus*) |
| Selanjutnya | LSI, VLSI, ULSI | memori semikonduktor menggantikan memori inti magnetik (1970); **mikroprosesor** Intel 4004 (1971, 4 bit), 8008 (8 bit), 8080 (1974, 8 bit serba guna), 8086 (16 bit), 80386 (32 bit), dst. |

**Hukum Moore** (Gordon Moore, 1965): jumlah transistor dalam satu keping berlipat dua kira-kira setiap tahun, lalu (sejak 1970-an) setiap **18–24 bulan**. Akibatnya: harga per transistor turun drastis; jarak antar komponen makin pendek sehingga kecepatan naik; komputer makin kecil; kebutuhan daya dan pendinginan per fungsi turun; keandalan naik karena sambungan antar keping berkurang. Bila jumlah transistor berlipat dua setiap 2 tahun, dalam 10 tahun bertambah $2^{5} = 32$ kali dan dalam 20 tahun $2^{10} = 1024$ kali.

## Perancangan untuk kinerja

Daya olah mikroprosesor naik sangat cepat, tetapi kinerja nyata hanya tercapai jika prosesor **selalu diberi pekerjaan**. Teknik yang dipakai prosesor modern:

| Teknik | Penjelasan singkat |
|---|---|
| **Pipelining** | beberapa instruksi dikerjakan bertumpang tindih pada tahap berbeda (ambil, dekode, eksekusi, …), seperti ban berjalan di pabrik |
| **Prediksi cabang** (*branch prediction*) | prosesor menebak cabang/lompatan mana yang akan diambil dan mengambil instruksi di sana lebih dahulu |
| **Superskalar** | lebih dari satu instruksi dikeluarkan per siklus *clock* dengan beberapa *pipeline* paralel |
| **Analisis aliran data** (*data flow analysis*) | prosesor menganalisis ketergantungan antar instruksi lalu menyusun jadwal eksekusi optimal, bahkan berbeda urutan dari program asli |
| **Eksekusi spekulatif** | memakai prediksi cabang dan analisis aliran data untuk mengeksekusi instruksi lebih dahulu dan menyimpan hasil sementara |

### Keseimbangan kinerja (*performance balance*)

Kecepatan prosesor naik jauh lebih cepat daripada kecepatan akses memori utama (DRAM) dan I/O. Akibatnya prosesor sering **menunggu** data. Solusi organisasi yang dibahas di sesi-sesi berikutnya:

- memperbanyak bit yang diambil sekaligus (DRAM lebih "lebar", bus data lebih lebar) → Sesi 4 dan 6;
- antarmuka DRAM yang lebih efisien (SDRAM, DDR) dan cache di dalam keping DRAM → Sesi 6;
- **cache** bertingkat antara prosesor dan memori → Sesi 6;
- bus berkecepatan tinggi dan hierarki bus → Sesi 4;
- untuk I/O: *buffering*, bus lebih cepat, dan konfigurasi multiprosesor → Sesi 10–11.

### Perbaikan organisasi keping dan arsitektur

Tiga cara meningkatkan kecepatan prosesor: (1) **menaikkan kecepatan perangkat keras** (transistor lebih kecil → *clock* lebih tinggi); (2) **menambah ukuran dan kecepatan cache**; (3) **mengubah organisasi dan arsitektur** (paralelisme). Menaikkan *clock* terhambat oleh **daya dan panas** (kerapatan daya naik), **delay RC** (resistansi-kapasitansi kabel makin besar ketika kabel makin tipis), dan **latensi memori**. Karena itu sejak sekitar 2005 industri beralih ke **multicore**: beberapa prosesor dalam satu keping, masing-masing dengan cache sendiri, ditambah cache bersama.

## Ukuran kinerja dasar

Prosesor digerakkan oleh *clock* dengan frekuensi $f$ (periode $\tau = 1/f$). Setiap instruksi membutuhkan sejumlah siklus *clock*; rata-ratanya disebut **CPI** (*cycles per instruction*).

$$\text{CPI} = \sum_i \text{CPI}_i \times p_i \qquad T = I_c \times \text{CPI} \times \tau = \frac{I_c \times \text{CPI}}{f} \qquad \text{MIPS} = \frac{f}{\text{CPI}\times 10^{6}}$$

dengan $I_c$ = jumlah instruksi yang dieksekusi, $p_i$ = proporsi instruksi jenis $i$, $T$ = waktu eksekusi program.

::: contoh
**Menghitung CPI, waktu, dan MIPS.** Program berisi $I_c = 2$ juta instruksi berjalan di prosesor 2 GHz. Campuran instruksi:

| Jenis | Proporsi | CPI |
|---|---|---|
| ALU | 60% | 1 |
| Load/store | 25% | 3 |
| Cabang | 15% | 2 |

1. $\text{CPI} = 0{,}60(1) + 0{,}25(3) + 0{,}15(2) = 0{,}60 + 0{,}75 + 0{,}30 = 1{,}65$.
2. $T = \dfrac{2\times10^6 \times 1{,}65}{2\times10^9} = 1{,}65\times10^{-3}$ s $= 1{,}65$ ms.
3. $\text{MIPS} = \dfrac{2\times10^9}{1{,}65\times10^6} \approx 1212{,}1$.

Prosesor B (2,5 GHz) dengan CPI 2,2 untuk program yang sama: $T = 2\times10^6\times2{,}2/(2{,}5\times10^9) = 1{,}76$ ms, MIPS $\approx 1136{,}4$. **Walaupun *clock* B lebih tinggi, B lebih lambat**, karena CPI-nya lebih besar.
:::

**Hukum Amdahl.** Jika sebagian $f$ dari waktu eksekusi program dapat dipercepat $N$ kali (misalnya dibagi ke $N$ core), sedangkan bagian $(1-f)$ tetap serial, maka percepatan (*speedup*) total adalah

$$\text{Speedup} = \frac{1}{(1-f) + \dfrac{f}{N}}, \qquad \lim_{N\to\infty}\text{Speedup} = \frac{1}{1-f}.$$

::: contoh
Program dengan $f = 0{,}6$ bagian paralel dijalankan di 4 core: $\text{Speedup} = 1/(0{,}4 + 0{,}6/4) = 1/0{,}55 \approx 1{,}82$. Dengan core tak terhingga pun percepatan maksimum hanya $1/0{,}4 = 2{,}5$. Jika $f = 0{,}9$ dan $N = 8$: $1/(0{,}1 + 0{,}1125) \approx 4{,}71$; batasnya 10.

Pelajaran: **bagian serial membatasi manfaat paralelisme**. Bagian yang paling sering dipakai itulah yang paling layak dipercepat.
:::

Ukuran lain: **MFLOPS** (juta operasi *floating-point* per detik) untuk komputasi ilmiah, dan **benchmark** seperti SPEC CPU (kumpulan program nyata; hasil dibandingkan dengan mesin acuan, lalu dirata-rata secara geometris). MIPS saja kurang adil untuk membandingkan prosesor berbeda arsitektur, karena satu instruksi di arsitektur A bisa setara beberapa instruksi di arsitektur B.

## Evolusi Pentium (x86) dan PowerPC

Stallings memakai dua keluarga prosesor sebagai contoh berulang: **Intel x86/Pentium** (mewakili rancangan **CISC**, *complex instruction set computer*) dan **PowerPC** (mewakili rancangan **RISC**, *reduced instruction set computer*).

| Tahun | Prosesor Intel | Catatan |
|---|---|---|
| 1971 | 4004 | mikroprosesor pertama, 4 bit |
| 1978 | 8086 | 16 bit, cache instruksi awal (*prefetch queue*); awal arsitektur x86 |
| 1982 | 80286 | memori 16 MB, mode terproteksi |
| 1985 | 80386 | 32 bit pertama Intel, mendukung *multitasking* |
| 1989 | 80486 | cache dan *pipelining* instruksi di dalam keping, koprosesor matematika terintegrasi |
| 1993 | Pentium | **superskalar** (beberapa instruksi paralel) |
| 1995 | Pentium Pro | *register renaming*, prediksi cabang, analisis aliran data, eksekusi spekulatif; cache L2 dalam kemasan |
| 1997 | Pentium II | teknologi MMX (grafis, video, audio) |
| 1999 | Pentium III | instruksi SSE untuk grafis 3D |
| 2000 | Pentium 4 | *pipeline* sangat panjang, perbaikan floating-point dan multimedia |
| 2006 | Core 2 | 64 bit, **multicore** |
| 2008–kini | Core i3/i5/i7/i9 dan seterusnya | banyak core, cache L3 bersama, kendali memori dan grafis terintegrasi |

**PowerPC** lahir dari aliansi IBM, Motorola, dan Apple (1991), berakar pada IBM 801 (1975, mesin RISC eksperimental pertama) dan arsitektur POWER (RS/6000).

| Prosesor | Catatan |
|---|---|
| 601 | PowerPC pertama, 32 bit, membawa arsitektur ke pasar |
| 603 | untuk desktop dan laptop berdaya rendah |
| 604 | desktop dan server kecil, teknik superskalar lebih maju |
| 620 | kelas atas, implementasi 64 bit penuh |
| 740/750 (G3) | dua tingkat cache di dalam keping |
| G4 | paralelisme lebih tinggi, unit vektor (AltiVec) |
| G5 | 64 bit, banyak unit eksekusi paralel |

Dalam perkembangan selanjutnya, arsitektur POWER tetap dipakai di server IBM, sedangkan Apple beralih ke x86 (2006) dan kemudian ke ARM (2020). Pelajaran utamanya: **perbaikan organisasi (cache dalam keping, *pipeline*, superskalar, multicore) adalah sumber utama kenaikan kinerja**, sementara arsitektur set instruksi dipertahankan demi kompatibilitas.

::: peringatan
- Menyamakan kinerja dengan frekuensi *clock*. Waktu eksekusi bergantung pada $I_c$, CPI, **dan** $f$ sekaligus.
- Lupa mengubah satuan: 2 GHz = $2\times10^9$ Hz; hasil MIPS sudah dibagi $10^6$.
- Menganggap $N$ core memberi percepatan $N$ kali. Hukum Amdahl menunjukkan bagian serial membatasi percepatan.
- Menyebut ENIAC sebagai mesin program tersimpan. ENIAC diprogram dengan kabel; IAS-lah yang memakai konsep program tersimpan.
:::

::: ringkasan
- Generasi: tabung hampa (ENIAC, IAS) → transistor → IC (System/360, PDP-8) → LSI/VLSI (mikroprosesor) → multicore.
- IAS: register MBR, MAR, IR, IBR, PC, AC, MQ; memori 1000 × 40 bit; program tersimpan.
- Teknik kinerja: *pipelining*, prediksi cabang, superskalar, analisis aliran data, eksekusi spekulatif; masalah keseimbangan kinerja diatasi dengan cache, bus cepat, DRAM yang lebih efisien.
- $T = I_c\times\text{CPI}/f$; MIPS $= f/(\text{CPI}\times10^6)$; Amdahl: $1/((1-f)+f/N)$.
- Pentium (CISC) dan PowerPC (RISC): arsitektur dipertahankan, organisasi terus diperbaiki.
:::

::: latihan
1. Jelaskan perbedaan cara memprogram ENIAC dan komputer IAS, serta mengapa perbedaan itu penting.
2. Sebutkan fungsi register MAR, MBR, PC, dan IR pada komputer IAS.
3. Prosesor 3 GHz menjalankan program 5 juta instruksi dengan campuran: 50% CPI 1, 30% CPI 2, 20% CPI 4. Hitung CPI rata-rata, waktu eksekusi, dan MIPS.
4. Sebuah program 75% dapat diparalelkan. Berapa percepatan bila dijalankan di 6 core? Berapa batas maksimumnya?
5. Jelaskan dengan bahasa sendiri prediksi cabang, analisis aliran data, dan eksekusi spekulatif.
6. Apa yang dimaksud masalah "keseimbangan kinerja"? Sebutkan tiga solusinya.
:::

# Sesi 3: Konsep Bus Sistem: Komponen Komputer, Fungsi Komputer, dan Struktur Interkoneksi

::: catatan
**Tujuan belajar.** Setelah sesi ini Anda mampu: (1) menjelaskan komponen komputer berdasarkan konsep von Neumann beserta register CPU (PC, IR, AC, MAR, MBR); (2) menjelaskan siklus instruksi (*fetch* dan *execute*) dan menelusuri isi register serta memori langkah demi langkah; (3) menjelaskan interupsi dan siklus instruksi dengan interupsi, termasuk interupsi bertingkat; (4) menjelaskan struktur interkoneksi dan bus (jalur data, alamat, kendali).
:::

## Komponen komputer

Rancangan hampir semua komputer modern masih berdasarkan konsep von Neumann: data dan instruksi di satu memori, dialamati per lokasi, dieksekusi berurutan. Komputer dapat dibuat "umum" (*general purpose*) karena **perangkat kerasnya tetap**, sedangkan **urutan kode instruksi (perangkat lunak)** yang berubah. Setiap kode instruksi diterjemahkan oleh unit kendali menjadi **sinyal kendali** bagi ALU dan komponen lain.

Komponen utama (Stallings Fig. 3.2): **CPU** (unit kendali + ALU + register), **memori utama**, **modul I/O**, dan **bus sistem** yang menghubungkannya. Register yang menghubungkan CPU dengan dunia luar:

| Register | Nama lengkap | Isi / fungsi |
|---|---|---|
| **PC** | *Program Counter* | alamat instruksi **berikutnya** yang akan diambil |
| **IR** | *Instruction Register* | instruksi yang **sedang** dieksekusi (hasil *fetch*) |
| **AC** | *Accumulator* | penyimpan sementara data/hasil ALU |
| **MAR** | *Memory Address Register* | alamat memori untuk operasi baca/tulis berikutnya (terhubung ke jalur alamat) |
| **MBR** | *Memory Buffer Register* | data yang akan ditulis ke memori atau yang baru dibaca dari memori (terhubung ke jalur data) |
| I/O AR, I/O BR | *I/O address/buffer register* | alamat perangkat I/O dan data yang dipertukarkan dengan modul I/O |

```dot "Gambar 6. Komponen komputer: pandangan tingkat atas beserta register CPU"
digraph G { rankdir=TB; size="6.5,3.6"; nodesep=0.25; ranksep=0.35; newrank=true;
  node [fontname="Liberation Sans", fontsize=10, shape=box, style="rounded,filled", fillcolor="#eef3f9", color="#5b7aa0"]; edge [color="#5b7aa0"];
  subgraph cluster_cpu { label="CPU"; fontname="Liberation Sans"; fontsize=10; style=rounded; color="#12355b";
    pc [label="PC"]; ir [label="IR"]; ac [label="AC"]; eu [label="Unit eksekusi (ALU)"];
    mar [label="MAR", fillcolor="#d7e4f3"]; mbr [label="MBR", fillcolor="#d7e4f3"]; ioar [label="I/O AR", fillcolor="#d7e4f3"]; iobr [label="I/O BR", fillcolor="#d7e4f3"];
    {rank=same; pc; ir; ac; eu;} {rank=same; mar; mbr; ioar; iobr;}
    pc -> mar [style=invis]; ir -> mbr [style=invis]; ac -> ioar [style=invis]; eu -> iobr [style=invis]; }
  bus [label="BUS SISTEM (saluran data, alamat, kendali)", shape=box, style=filled, fillcolor="#fff6dd", width=6];
  subgraph cluster_mem { label="Memori utama"; fontname="Liberation Sans"; fontsize=10; style=rounded; color="#12355b";
    mem [shape=plaintext, style="", label=<<table border="0" cellborder="1" cellspacing="0" cellpadding="3"><tr><td>0</td><td>instruksi</td></tr><tr><td>1</td><td>instruksi</td></tr><tr><td>...</td><td>data</td></tr><tr><td>n-1</td><td>data</td></tr></table>>]; }
  subgraph cluster_io { label="Modul I/O"; fontname="Liberation Sans"; fontsize=10; style=rounded; color="#12355b";
    buf [label="Buffer\n(ke perangkat)"]; }
  mar -> bus; mbr -> bus [dir=both]; ioar -> bus; iobr -> bus [dir=both];
  bus -> mem [dir=both]; bus -> buf [dir=both];
}
```

## Fungsi komputer: siklus instruksi

Fungsi dasar komputer adalah **menjalankan program**, yaitu sekumpulan instruksi di memori. Dalam bentuk paling sederhana, pemrosesan satu instruksi terdiri atas dua tahap:

1. **Siklus ambil (*fetch cycle*)**: CPU membaca instruksi dari memori pada alamat yang ditunjuk PC, memuatnya ke IR, lalu **PC dinaikkan** (bertambah satu) agar menunjuk instruksi berikutnya.
2. **Siklus eksekusi (*execute cycle*)**: CPU menafsirkan instruksi di IR dan melakukan tindakan yang diminta.

```dot "Gambar 7. Siklus instruksi dasar"
digraph G { rankdir=LR; size="6,1.4"; node [fontname="Liberation Sans", fontsize=10, style="rounded,filled", fillcolor="#eef3f9", color="#5b7aa0"]; edge [color="#5b7aa0"];
  s [label="Mulai", shape=oval, fillcolor="#eaf6ec"]; f [label="Ambil instruksi\nberikutnya\n(FETCH)", shape=box]; e [label="Eksekusi\ninstruksi\n(EXECUTE)", shape=box]; h [label="Berhenti", shape=oval, fillcolor="#fde3e3"];
  s -> f -> e; e -> f [label=" siklus\n berikutnya", fontsize=9]; e -> h; }
```

Tindakan pada siklus eksekusi dapat dikelompokkan menjadi empat kategori: **prosesor–memori** (pindah data antara CPU dan memori), **prosesor–I/O** (pindah data ke/dari periferal), **pengolahan data** (operasi aritmetika/logika), dan **kendali** (mengubah urutan eksekusi, misalnya lompatan: PC diisi alamat baru).

### Mesin hipotetis Stallings

Untuk latihan, Stallings memakai mesin sederhana dengan karakteristik:

- *word* 16 bit; memori dialamati per *word*;
- **format instruksi**: 4 bit pertama = **opcode** (kode operasi), 12 bit berikutnya = **alamat** operan. Dalam heksadesimal: **1 digit opcode + 3 digit alamat**. Jadi ada hingga $2^4 = 16$ opcode dan $2^{12} = 4096$ *word* yang dapat dialamati langsung (alamat `000` sampai `FFF`);
- **format integer**: 1 bit tanda + 15 bit nilai;
- register: PC, IR, AC (ditambah MAR dan MBR untuk akses memori).

```dot "Gambar 8. Format instruksi dan integer mesin hipotetis (16 bit)"
digraph G { size="6.5,1.6"; node [fontname="Liberation Sans", fontsize=13, shape=plaintext];
  i [label=<<table border="0" cellborder="1" cellspacing="0" cellpadding="6"><tr><td bgcolor="#d7e4f3" width="90">Opcode<br/>(4 bit)</td><td bgcolor="#eef3f9" width="260">Alamat (12 bit)</td></tr><tr><td colspan="2" border="0"><font point-size="11">Format instruksi: 5A11 = opcode 5, alamat A11</font></td></tr></table>>];
  n [label=<<table border="0" cellborder="1" cellspacing="0" cellpadding="6"><tr><td bgcolor="#fff6dd" width="40">S</td><td bgcolor="#fffbe9" width="310">Magnitudo (15 bit)</td></tr><tr><td colspan="2" border="0"><font point-size="11">Format integer: S = bit tanda</font></td></tr></table>>];
}
```

Daftar opcode yang dipakai di modul ini:

| Opcode (biner) | Hex | Mnemonik | Arti | Operasi |
|---|---|---|---|---|
| 0001 | 1 | LOAD X | muat AC dari memori | AC ← M[X] |
| 0010 | 2 | STORE X | simpan AC ke memori | M[X] ← AC |
| 0101 | 5 | ADD X | tambahkan isi memori ke AC | AC ← AC + M[X] |
| 0110 | 6 | SUB X | kurangkan isi memori dari AC (*tambahan untuk latihan modul ini*) | AC ← AC − M[X] |

Tiga opcode pertama berasal dari contoh Stallings; opcode 6 ditambahkan di modul ini agar latihan lebih bervariasi. Pada soal ujian, **selalu gunakan daftar opcode yang diberikan di soal**.

### Rincian operasi mikro *fetch* dan *execute*

Akses memori selalu melewati MAR (alamat) dan MBR (data). Karena itu satu siklus dapat diuraikan menjadi langkah-langkah kecil (**operasi mikro**, ditulis dalam notasi transfer register, tanda ← berarti "diisi dengan"):

| Siklus | Langkah | Operasi mikro | Penjelasan |
|---|---|---|---|
| Fetch | F1 | MAR ← PC | alamat instruksi dikirim ke jalur alamat |
| | F2 | MBR ← M[MAR]; PC ← PC + 1 | memori dibaca (sinyal *memory read*); PC menunjuk instruksi berikutnya |
| | F3 | IR ← MBR | instruksi masuk IR, lalu didekode unit kendali |
| Execute LOAD X | E1–E3 | MAR ← IR(alamat); MBR ← M[MAR]; AC ← MBR | ambil operan, isi AC |
| Execute ADD X | E1–E3 | MAR ← IR(alamat); MBR ← M[MAR]; AC ← AC + MBR | ALU menjumlahkan |
| Execute STORE X | E1–E3 | MAR ← IR(alamat); MBR ← AC; M[MAR] ← MBR | data ditulis (sinyal *memory write*) |

### Contoh lengkap: menjumlahkan tiga bilangan

::: contoh
**Soal.** PC awal = `200`. Isi memori (heksadesimal):

| Alamat | Isi | Arti |
|---|---|---|
| 200 | 1A10 | LOAD A10 |
| 201 | 5A11 | ADD A11 |
| 202 | 5A12 | ADD A12 |
| 203 | 2A13 | STORE A13 |
| A10 | 0007 | data 7 |
| A11 | 000B | data 11 |
| A12 | 0014 | data 20 |
| A13 | 0000 | tempat hasil |

Program menghitung M[A13] ← M[A10] + M[A11] + M[A12]. Telusuri siklus *fetch–execute* sampai hasil tersimpan.

**Langkah 1 – dekode tiap instruksi.** Pisahkan digit pertama (opcode) dan tiga digit sisanya (alamat): `1A10` → opcode 1 (LOAD), alamat A10; `5A11` → opcode 5 (ADD), alamat A11; `5A12` → ADD A12; `2A13` → opcode 2 (STORE), alamat A13.

**Langkah 2 – penelusuran gaya Stallings** (keadaan register dan memori data setelah setiap tahap):

| Tahap | PC | IR | AC | M[A10] | M[A11] | M[A12] | M[A13] |
|---|---|---|---|---|---|---|---|
| awal | 200 | – | – | 0007 | 000B | 0014 | 0000 |
| 1 fetch | 201 | 1A10 | – | 0007 | 000B | 0014 | 0000 |
| 1 execute (LOAD A10) | 201 | 1A10 | 0007 | 0007 | 000B | 0014 | 0000 |
| 2 fetch | 202 | 5A11 | 0007 | 0007 | 000B | 0014 | 0000 |
| 2 execute (ADD A11) | 202 | 5A11 | 0012 | 0007 | 000B | 0014 | 0000 |
| 3 fetch | 203 | 5A12 | 0012 | 0007 | 000B | 0014 | 0000 |
| 3 execute (ADD A12) | 203 | 5A12 | 0026 | 0007 | 000B | 0014 | 0000 |
| 4 fetch | 204 | 2A13 | 0026 | 0007 | 000B | 0014 | 0000 |
| 4 execute (STORE A13) | 204 | 2A13 | 0026 | 0007 | 000B | 0014 | 0026 |

**Penjelasan per siklus.**

1. *Fetch* 1: PC = 200, instruksi `1A10` dibaca ke IR, PC naik menjadi 201. *Execute* 1: opcode 1 berarti LOAD; isi M[A10] = `0007` dimuat ke AC.
2. *Fetch* 2: instruksi di 201 (`5A11`) masuk IR, PC = 202. *Execute* 2: ADD; AC = 0007 + 000B = `0012` (7 + 11 = 18 desimal = 12 hex).
3. *Fetch* 3: `5A12` masuk IR, PC = 203. *Execute* 3: ADD; AC = 0012 + 0014 = `0026` (18 + 20 = 38 desimal = 26 hex).
4. *Fetch* 4: `2A13` masuk IR, PC = 204. *Execute* 4: STORE; isi AC (`0026`) ditulis ke alamat A13.

**Hasil akhir:** M[A13] = `0026` hex = 38 desimal; PC = 204 (menunjuk instruksi berikutnya); AC = `0026`. Isi M[A10], M[A11], M[A12] tidak berubah.

**Langkah 3 – penelusuran rinci dengan MAR dan MBR** (setiap baris adalah keadaan **setelah** operasi mikro dijalankan; "–" berarti belum terisi):

| Langkah | Operasi mikro | PC | MAR | MBR | IR | AC | Tulis memori |
|---|---|---|---|---|---|---|---|
| 0 | kondisi awal | 200 | – | – | – | – |  |
| 1.F1 | MAR ← PC | 200 | 200 | – | – | – |  |
| 1.F2 | MBR ← M[MAR]; PC ← PC + 1 | 201 | 200 | 1A10 | – | – |  |
| 1.F3 | IR ← MBR | 201 | 200 | 1A10 | 1A10 | – |  |
| 1.E1 | MAR ← IR(alamat) | 201 | A10 | 1A10 | 1A10 | – |  |
| 1.E2 | MBR ← M[MAR] | 201 | A10 | 0007 | 1A10 | – |  |
| 1.E3 | AC ← MBR | 201 | A10 | 0007 | 1A10 | 0007 |  |
| 2.F1 | MAR ← PC | 201 | 201 | 0007 | 1A10 | 0007 |  |
| 2.F2 | MBR ← M[MAR]; PC ← PC + 1 | 202 | 201 | 5A11 | 1A10 | 0007 |  |
| 2.F3 | IR ← MBR | 202 | 201 | 5A11 | 5A11 | 0007 |  |
| 2.E1 | MAR ← IR(alamat) | 202 | A11 | 5A11 | 5A11 | 0007 |  |
| 2.E2 | MBR ← M[MAR] | 202 | A11 | 000B | 5A11 | 0007 |  |
| 2.E3 | AC ← AC + MBR | 202 | A11 | 000B | 5A11 | 0012 |  |
| 3.F1 | MAR ← PC | 202 | 202 | 000B | 5A11 | 0012 |  |
| 3.F2 | MBR ← M[MAR]; PC ← PC + 1 | 203 | 202 | 5A12 | 5A11 | 0012 |  |
| 3.F3 | IR ← MBR | 203 | 202 | 5A12 | 5A12 | 0012 |  |
| 3.E1 | MAR ← IR(alamat) | 203 | A12 | 5A12 | 5A12 | 0012 |  |
| 3.E2 | MBR ← M[MAR] | 203 | A12 | 0014 | 5A12 | 0012 |  |
| 3.E3 | AC ← AC + MBR | 203 | A12 | 0014 | 5A12 | 0026 |  |
| 4.F1 | MAR ← PC | 203 | 203 | 0014 | 5A12 | 0026 |  |
| 4.F2 | MBR ← M[MAR]; PC ← PC + 1 | 204 | 203 | 2A13 | 5A12 | 0026 |  |
| 4.F3 | IR ← MBR | 204 | 203 | 2A13 | 2A13 | 0026 |  |
| 4.E1 | MAR ← IR(alamat) | 204 | A13 | 2A13 | 2A13 | 0026 |  |
| 4.E2 | MBR ← AC | 204 | A13 | 0026 | 2A13 | 0026 |  |
| 4.E3 | M[MAR] ← MBR | 204 | A13 | 0026 | 2A13 | 0026 | M[A13] ← 0026 |

Perhatikan pola yang selalu berulang: pada setiap *fetch*, MAR diisi PC, MBR menerima instruksi, PC bertambah 1, dan IR menerima isi MBR. Pada *execute* LOAD/ADD, MBR menerima **data**; pada STORE, MBR menerima isi **AC** lalu dituliskan ke memori.
:::

::: peringatan
- **Lupa menaikkan PC saat *fetch*.** PC naik di siklus *fetch*, bukan di akhir *execute*. Setelah *fetch* instruksi di alamat 200, PC sudah 201.
- **Menjumlahkan dalam desimal tanpa konversi.** `0007 + 000B` adalah 7 + 11 = 18 = `0012` hex, bukan `0018`.
- **Mengira IR berisi alamat data.** IR berisi seluruh instruksi (opcode + alamat); alamat data adalah tiga digit terakhir IR.
- **Mengira STORE mengubah AC.** STORE hanya menyalin AC ke memori; AC tetap.
- **Lupa menyatakan asumsi**, misalnya nilai PC awal atau arti opcode yang ambigu. Tuliskan asumsi dalam satu kalimat.
:::

### Diagram keadaan siklus instruksi

Secara lebih rinci, satu siklus instruksi dapat melewati keadaan berikut (Stallings Fig. 3.6): **iac** (perhitungan alamat instruksi), **if** (ambil instruksi), **iod** (dekode operasi), **oac** (perhitungan alamat operan), **of** (ambil operan), **do** (operasi data), **os** (simpan operan). Sebuah instruksi bisa memiliki lebih dari satu operan atau hasil, sehingga beberapa keadaan dapat berulang; keadaan tertentu bisa juga dilewati (misalnya instruksi tanpa operan memori).

```dot "Gambar 9. Diagram keadaan siklus instruksi dengan interupsi"
digraph G { rankdir=TB; size="6.5,3.6"; nodesep=0.3; ranksep=0.55;
  node [fontname="Liberation Sans", fontsize=10, shape=ellipse, style=filled, fillcolor="#eef3f9", color="#5b7aa0"]; edge [color="#5b7aa0", fontsize=9, fontname="Liberation Sans"];
  iac [label="iac\nhitung alamat\ninstruksi"]; if_ [label="if\nambil\ninstruksi", fillcolor="#d7e4f3"]; iod [label="iod\ndekode\noperasi"];
  oac [label="oac\nhitung alamat\noperan"]; of [label="of\nambil\noperan", fillcolor="#d7e4f3"];
  do_ [label="do\noperasi\ndata"]; oac2 [label="oac\nhitung alamat\nhasil"]; os [label="os\nsimpan\noperan", fillcolor="#d7e4f3"];
  ic [label="ic\ncek\ninterupsi", fillcolor="#fff6dd"]; intr [label="i\ninterupsi", fillcolor="#fde3e3"];
  {rank=same; iac; if_; iod; oac; of;} {rank=same; intr; ic; os; oac2; do_;}
  iac -> if_ -> iod -> oac -> of; of -> do_; do_ -> oac2 -> os -> ic [constraint=false];
  of -> oac [label="operan ganda", constraint=false]; os -> oac2 [label="hasil ganda", constraint=false];
  ic -> intr [label="ada", constraint=false]; intr -> iac; ic -> iac [label="tidak ada"];
}
```

## Interupsi

**Interupsi** adalah mekanisme yang memungkinkan modul lain (I/O, memori, timer) **menyela** urutan pemrosesan normal CPU. Tujuan utamanya adalah **efisiensi**: perangkat I/O jauh lebih lambat daripada CPU; tanpa interupsi CPU harus menunggu (diam) sampai I/O selesai.

| Kelas interupsi | Penyebab |
|---|---|
| Program | akibat eksekusi instruksi: *overflow* aritmetika, pembagian dengan nol, instruksi ilegal, akses memori di luar wilayah |
| Timer | dibangkitkan pewaktu di dalam prosesor; memungkinkan sistem operasi menjalankan fungsi berkala (misalnya penjadwalan) |
| I/O | dibangkitkan pengendali I/O: operasi selesai, minta layanan, atau terjadi kesalahan |
| Kegagalan perangkat keras | misalnya listrik padam atau kesalahan paritas memori |

**Siklus interupsi.** Setelah siklus eksekusi, CPU **memeriksa** apakah ada sinyal interupsi. Jika tidak ada, CPU melanjutkan *fetch* instruksi berikutnya. Jika ada (dan interupsi diizinkan), CPU:

1. menunda eksekusi program yang sedang berjalan dan **menyimpan konteksnya** (minimal PC, biasanya juga register lain, ke *stack*);
2. mengisi PC dengan **alamat awal rutin penanganan interupsi** (*interrupt service routine*/ISR, *interrupt handler*);
3. menjalankan ISR (bagian dari sistem operasi);
4. setelah selesai, **memulihkan konteks** dan melanjutkan program semula pada instruksi berikutnya.

```dot "Gambar 10. Siklus instruksi dengan siklus interupsi"
digraph G { rankdir=LR; size="6.4,1.9"; node [fontname="Liberation Sans", fontsize=9.5, style="rounded,filled", fillcolor="#eef3f9", color="#5b7aa0", shape=box]; edge [color="#5b7aa0", fontsize=8.5, fontname="Liberation Sans"];
  s [label="Mulai", shape=oval, fillcolor="#eaf6ec"]; f [label="Fetch"]; e [label="Execute"]; d [label="Interupsi\ndiizinkan &\nada sinyal?", shape=diamond, fillcolor="#fff6dd"]; i [label="Siklus interupsi:\nsimpan konteks,\nPC <- alamat ISR", fillcolor="#fde3e3"]; h [label="Berhenti", shape=oval, fillcolor="#fde3e3"];
  s -> f -> e -> d; d -> f [label="tidak"]; d -> i [label="ya"]; i -> f; e -> h [style=dashed]; }
```

**Interupsi bertingkat (*multiple interrupts*).** Ada dua pendekatan:

- **Menonaktifkan interupsi** (*disable interrupts*) selama ISR berjalan; interupsi baru ditunda dan diproses berurutan setelah ISR selesai. Sederhana, tetapi tidak memperhatikan prioritas atau kebutuhan waktu kritis.
- **Prioritas**: interupsi berprioritas lebih tinggi boleh menyela ISR berprioritas lebih rendah (*nested interrupt*).

::: contoh
**Interupsi bertingkat dengan prioritas.** Tiga perangkat: *printer* (prioritas 2, ISR 10 satuan waktu), *komunikasi* (prioritas 5, ISR 6 satuan), *disk* (prioritas 4, ISR 5 satuan). Program pengguna mulai pada t = 0; interupsi printer datang t = 5, komunikasi t = 8, disk t = 10. Abaikan waktu simpan/pulihkan konteks.

| Waktu | Yang berjalan | Alasan |
|---|---|---|
| 0–5 | program pengguna | belum ada interupsi |
| 5–8 | ISR printer | prioritas 2 > program pengguna (0) |
| 8–14 | ISR komunikasi | prioritas 5 > 2, menyela printer (printer sisa 7) |
| 14–19 | ISR disk | datang t = 10 tetapi prioritas 4 < 5, menunggu; setelah komunikasi selesai, disk (4) > printer (2) |
| 19–26 | ISR printer (lanjutan) | sisa 7 satuan |
| 26– | program pengguna | semua ISR selesai |

(Urutan ini diperiksa dengan simulasi penjadwalan prioritas sederhana.)
:::

## Struktur interkoneksi

Komputer adalah jaringan modul dasar (prosesor, memori, I/O) yang harus saling terhubung. Rancangan interkoneksi bergantung pada **jenis pertukaran** yang dibutuhkan tiap modul:

| Modul | Masukan | Keluaran |
|---|---|---|
| Memori ($N$ *word*) | alamat, data, sinyal *read*, *write* | data |
| Modul I/O ($M$ port) | alamat (port), data internal, data eksternal, *read*, *write* | data internal/eksternal, **sinyal interupsi** |
| Prosesor | instruksi, data, sinyal interupsi | alamat, data, sinyal kendali |

Jenis transfer yang harus didukung struktur interkoneksi: **memori → prosesor** (baca instruksi atau data), **prosesor → memori** (tulis data), **I/O → prosesor**, **prosesor → I/O**, dan **I/O ↔ memori** langsung tanpa melewati prosesor (*direct memory access*/DMA, Sesi 11).

## Interkoneksi bus

**Bus** adalah jalur komunikasi yang menghubungkan dua perangkat atau lebih, dan merupakan **media transmisi bersama** (*shared*): sinyal yang dikirim satu perangkat dapat diterima semua perangkat lain. Karena itu, **hanya satu perangkat yang boleh mengirim pada satu saat**. Bus yang menghubungkan komponen utama (prosesor, memori, I/O) disebut **bus sistem**. Sebuah bus terdiri atas puluhan sampai ratusan saluran (*line*) yang dikelompokkan menjadi tiga:

| Kelompok saluran | Fungsi | Dampak desain |
|---|---|---|
| **Saluran data** (*data bus*) | memindahkan data antar modul | **lebar** bus data (8, 16, 32, 64 bit, …) menentukan berapa bit dipindahkan sekaligus → kinerja |
| **Saluran alamat** (*address bus*) | menunjukkan sumber/tujuan data (alamat memori atau port I/O) | lebar bus alamat menentukan **kapasitas memori maksimum**: $n$ bit → $2^n$ lokasi |
| **Saluran kendali** (*control bus*) | mengendalikan akses dan pemakaian saluran data dan alamat | membawa perintah dan sinyal waktu |

Sinyal kendali yang umum: *memory write*, *memory read*, *I/O write*, *I/O read*, *transfer ACK* (data telah diterima/ditaruh di bus), *bus request* dan *bus grant* (meminta dan memberi hak memakai bus), *interrupt request* dan *interrupt ACK*, *clock* (sinkronisasi), dan *reset*.

```dot "Gambar 11. Skema interkoneksi bus"
digraph G { rankdir=TB; size="6.4,2.6"; nodesep=0.35; ranksep=0.35; node [fontname="Liberation Sans", fontsize=10, shape=box, style="rounded,filled", fillcolor="#eef3f9", color="#5b7aa0"]; edge [color="#5b7aa0", dir=both];
  {rank=same; cpu [label="CPU"]; m1 [label="Memori"]; m2 [label="Memori"]; io1 [label="I/O"]; io2 [label="I/O"];}
  bus [shape=record, style=filled, fillcolor="#fff6dd", label="{Saluran kendali|Saluran alamat|Saluran data}", width=6];
  cpu -> bus; m1 -> bus; m2 -> bus; io1 -> bus; io2 -> bus; }
```

**Operasi bus dasar.** Jika sebuah modul ingin **mengirim data**, ia harus (1) memperoleh hak pakai bus, lalu (2) memindahkan data lewat bus. Jika ingin **meminta data** dari modul lain, ia harus (1) memperoleh hak pakai bus, (2) mengirim permintaan (alamat + sinyal kendali *read*) ke modul tujuan, lalu (3) menunggu modul tujuan mengirim data.

::: contoh
**Kaitan bus dengan siklus *fetch*.** Pada langkah F1–F2 contoh di atas: isi MAR (`200`) diletakkan di **bus alamat**, unit kendali mengaktifkan sinyal ***memory read*** di **bus kendali**, memori meletakkan isi lokasi 200 (`1A10`) di **bus data**, lalu nilai itu masuk ke MBR. Pada STORE (E2–E3), alamat `A13` di bus alamat, data `0026` dari MBR di bus data, dan sinyal ***memory write*** aktif.

**Kapasitas dari lebar bus alamat.** Bus alamat 24 bit dapat mengalamati $2^{24} = 16.777.216$ lokasi (16 Mi lokasi); jika tiap lokasi 1 byte, kapasitas maksimum 16 MiB. Bus alamat 32 bit → $2^{32}$ byte = 4 GiB.
:::

::: ringkasan
- Register kunci: PC (alamat instruksi berikutnya), IR (instruksi saat ini), AC (akumulator), MAR (alamat memori), MBR (data memori).
- Siklus instruksi = *fetch* (MAR ← PC; MBR ← M[MAR]; PC ← PC + 1; IR ← MBR) + *execute* (sesuai opcode).
- Mesin hipotetis: instruksi 16 bit = 4 bit opcode + 12 bit alamat (hex: 1 digit + 3 digit). 1 = LOAD, 2 = STORE, 5 = ADD.
- Interupsi: program, timer, I/O, kegagalan perangkat keras; siklus interupsi menyimpan konteks lalu lompat ke ISR. Interupsi ganda: dinonaktifkan atau berprioritas.
- Bus = media bersama; saluran data (lebar → kinerja), alamat (lebar → kapasitas), kendali (perintah & waktu).
:::

::: latihan
1. PC awal = `150`. Memori: `150: 1B20`, `151: 6B21`, `152: 2B22`, `B20: 0030`, `B21: 0012`, `B22: 0000`. Gunakan tabel opcode modul ini (1 = LOAD, 2 = STORE, 5 = ADD, 6 = SUB). Buat tabel penelusuran (PC, IR, AC, dan memori) setiap *fetch* dan *execute*, lalu sebutkan nilai akhir yang disimpan dan alamatnya.
2. Mengapa akses memori harus melalui MAR dan MBR? Jelaskan peran keduanya dalam satu siklus *fetch*.
3. Instruksi `2F0C` pada mesin hipotetis: tentukan opcode, alamat, dan operasi yang terjadi. Berapa banyak *word* memori yang dapat dialamati langsung oleh format instruksi ini?
4. Tiga interupsi: printer (prioritas 2, ISR 8 satuan) datang t = 4; disk (prioritas 4, ISR 4 satuan) datang t = 6; komunikasi (prioritas 5, ISR 3 satuan) datang t = 12. Program pengguna berjalan sejak t = 0. Buat urutan waktu eksekusi dengan skema prioritas.
5. Sebuah sistem memiliki bus alamat 24 bit dan bus data 32 bit. Berapa kapasitas maksimum memori (dialamati per byte)? Berapa byte yang dipindahkan dalam satu transfer bus?
6. Sebutkan lima jenis transfer yang harus didukung struktur interkoneksi dan beri satu contoh untuk transfer I/O ↔ memori.
:::

# Sesi 4: Konsep Bus Sistem: Interkoneksi Bus, PCI, dan Futurebus

::: catatan
**Tujuan belajar.** Setelah sesi ini Anda mampu: (1) menjelaskan struktur bus bertingkat (*multiple-bus hierarchy*) dan alasannya; (2) menjelaskan elemen-elemen perancangan bus (jenis, arbitrase, pewaktuan, lebar, jenis transfer); (3) menghitung laju transfer (*bandwidth*) bus sederhana; (4) menjelaskan bus PCI (saluran, perintah, transaksi, arbitrase) dan Futurebus+.
:::

## Mengapa bus perlu bertingkat?

Bila terlalu banyak perangkat dipasang pada **satu** bus, kinerja turun karena:

1. **Delay propagasi** bertambah: bus makin panjang dan makin banyak perangkat yang harus berkoordinasi; waktu untuk mengatur siapa yang memakai bus juga bertambah.
2. **Bus menjadi leher botol** (*bottleneck*): total permintaan transfer mendekati kapasitas bus. Menaikkan laju (bus lebih lebar/cepat) membantu, tetapi kebutuhan perangkat (grafis, jaringan) juga terus naik.

Solusinya adalah **hierarki bus**: perangkat dikelompokkan menurut kecepatannya.

```dot "Gambar 12. Hierarki bus: tradisional (kiri) dan berkinerja tinggi (kanan)"
digraph G { rankdir=TB; size="6.6,4.2"; nodesep=0.18; ranksep=0.32; newrank=true;
  node [fontname="Liberation Sans", fontsize=9, shape=box, style="rounded,filled", fillcolor="#eef3f9", color="#5b7aa0"]; edge [color="#5b7aa0", dir=both, arrowsize=0.6];
  subgraph cluster_a { label="Tradisional"; fontname="Liberation Sans"; fontsize=10; style=rounded; color="#9aaecb";
    p1 [label="Prosesor"]; c1 [label="Cache"]; lb1 [label="Bus lokal", fillcolor="#fff6dd"]; sb1 [label="Bus sistem", fillcolor="#fff6dd"]; mm1 [label="Memori utama"];
    ei1 [label="Antarmuka\nbus ekspansi"]; xb1 [label="Bus ekspansi", fillcolor="#fff6dd"]; d1 [label="Jaringan, SCSI,\nmodem, serial"];
    p1 -> lb1; c1 -> lb1; c1 -> sb1; mm1 -> sb1; sb1 -> ei1; ei1 -> xb1; xb1 -> d1; }
  subgraph cluster_b { label="Berkinerja tinggi (mezzanine)"; fontname="Liberation Sans"; fontsize=10; style=rounded; color="#9aaecb";
    p2 [label="Prosesor"]; c2 [label="Cache /\njembatan"]; sb2 [label="Bus sistem\n(lokal)", fillcolor="#fff6dd"]; mm2 [label="Memori utama"];
    hb [label="Bus kecepatan tinggi", fillcolor="#fde3e3"]; d2 [label="Grafis, video,\nLAN, SCSI"];
    ei2 [label="Antarmuka\nbus ekspansi"]; xb2 [label="Bus ekspansi", fillcolor="#fff6dd"]; d3 [label="Serial, modem,\nFAX"];
    p2 -> sb2; c2 -> sb2; mm2 -> sb2; c2 -> hb; hb -> d2; hb -> ei2; ei2 -> xb2; xb2 -> d3; }
}
```

- **Tradisional**: bus lokal menghubungkan prosesor dan cache; pengendali cache juga terhubung ke bus sistem tempat memori utama berada; perangkat I/O lambat dipasang di **bus ekspansi** melalui antarmuka, sehingga lalu lintas I/O tidak mengganggu prosesor–memori.
- **Arsitektur *mezzanine***: ditambah **bus kecepatan tinggi** (misalnya PCI pada masanya) yang dihubungkan ke bus prosesor oleh **jembatan** (*bridge*). Perangkat cepat (grafis, LAN) dekat dengan prosesor, perangkat lambat di bus ekspansi.

Pada komputer modern, bus bersama makin digantikan oleh **sambungan titik-ke-titik** (*point-to-point*) berkecepatan tinggi, misalnya **PCI Express** (PCIe) dan sambungan antarprosesor (QPI/UPI pada Intel). Konsep hierarki tetap sama: yang cepat dekat prosesor.

## Elemen perancangan bus

| Elemen | Pilihan |
|---|---|
| **Jenis** | khusus (*dedicated*) atau termultipleks (*multiplexed*) |
| **Metode arbitrase** | terpusat (*centralized*) atau terdistribusi (*distributed*) |
| **Pewaktuan** (*timing*) | sinkron atau asinkron |
| **Lebar bus** | lebar alamat, lebar data |
| **Jenis transfer data** | *read*, *write*, *read-modify-write*, *read-after-write*, blok |

**Jenis saluran.** Saluran *dedicated* memiliki satu fungsi tetap (misalnya saluran alamat terpisah dari saluran data). Saluran *multiplexed* dipakai bergantian: alamat dan data lewat saluran yang sama, dibedakan oleh sinyal kendali *address valid*. Keuntungan multipleks: **saluran lebih sedikit** (hemat ruang dan biaya); kerugiannya: rangkaian lebih rumit dan **kinerja turun** karena alamat dan data tidak bisa dikirim bersamaan.

**Arbitrase.** Karena hanya satu modul boleh mengirim pada satu saat, perlu cara menentukan pemakai bus:

- **Terpusat**: satu perangkat (*bus controller* / *arbiter*) mengalokasikan waktu pemakaian bus.
- **Terdistribusi**: tidak ada pengendali pusat; setiap modul memiliki logika kendali akses, dan semua modul bersama-sama menentukan pemenang.

Dalam kedua cara, perangkat yang memulai transfer disebut **master** (pemula/*initiator*), dan perangkat tujuan disebut **slave** (*target*).

**Pewaktuan.**

- **Sinkron**: setiap kejadian di bus ditentukan oleh **clock**. Semua perangkat membaca saluran *clock* yang sama; satu transaksi berlangsung dalam sejumlah siklus *clock*. Sederhana dan mudah diuji, tetapi semua perangkat terikat pada laju *clock* tetap, sehingga perangkat cepat tidak bisa memanfaatkan kecepatannya.
- **Asinkron**: kejadian ditentukan oleh kejadian sebelumnya (jabat tangan/*handshake*, misalnya master menaikkan sinyal *read*, slave menaikkan *acknowledge* setelah data siap). Perangkat lambat dan cepat, teknologi lama dan baru, dapat berbagi bus.

**Jenis transfer data.** Selain *read* dan *write* biasa, ada *read-modify-write* (baca lalu langsung tulis ke alamat yang sama tanpa diselingi master lain; berguna untuk melindungi sumber daya bersama), *read-after-write* (tulis lalu baca untuk memeriksa), dan **transfer blok** (satu alamat diikuti beberapa data berurutan).

## Menghitung laju transfer bus

Laju transfer puncak bus sederhana:

$$\text{Laju (byte/s)} = \text{lebar data (byte)} \times \text{frekuensi bus (Hz)} \times \text{transfer per siklus}$$

::: contoh
1. Bus data 64 bit (8 byte), 100 MHz, satu transfer per siklus: $8 \times 100\times10^6 = 800$ MB/s.
2. **PCI** 32 bit pada 33,33 MHz: $4 \times 33{,}33\times10^6 \approx 133$ MB/s. PCI 64 bit pada 66,66 MHz: $8\times66{,}66\times10^6 \approx 533$ MB/s.
3. **Pengaruh overhead.** Pada transaksi PCI (disederhanakan), satu fase alamat dan satu siklus *turnaround* diikuti $n$ fase data, sehingga $n$ data butuh kira-kira $n + 2$ siklus. Untuk PCI 32 bit/33,33 MHz:

| Data per transaksi ($n$) | Siklus | Laju efektif |
|---|---|---|
| 1 | 3 | 44,4 MB/s |
| 4 | 6 | 88,9 MB/s |
| 8 | 10 | 106,7 MB/s |
| 16 | 18 | 118,5 MB/s |

Kesimpulan: **transfer blok (burst) yang panjang mendekati laju puncak**; transfer tunggal boros karena overhead alamat. Inilah alasan cache mengambil memori per **blok**.

4. **PCI Express 3.0**: 8 GT/s per jalur (*lane*) dengan pengodean 128b/130b, sehingga per arah $8\times10^9 \times \frac{128}{130} / 8 \approx 985$ MB/s per lane; slot x16 ≈ 15,75 GB/s per arah.
:::

## Bus PCI

**PCI** (*Peripheral Component Interconnect*) dikembangkan Intel (1990) untuk sistem berbasis Pentium dan dilepas ke domain publik, sehingga diadopsi luas (dikelola PCI-SIG). Ciri utama: *bandwidth* tinggi, independen terhadap prosesor, cocok sebagai bus *mezzanine*; lebar 32 atau 64 bit; **sinkron**; alamat dan data **termultipleks**; arbitrase **terpusat**.

```dot "Gambar 13. Contoh konfigurasi PCI pada sistem desktop"
digraph G { rankdir=TB; size="6.2,3"; nodesep=0.25; ranksep=0.35;
  node [fontname="Liberation Sans", fontsize=9.5, shape=box, style="rounded,filled", fillcolor="#eef3f9", color="#5b7aa0"]; edge [color="#5b7aa0", dir=both, arrowsize=0.6];
  cpu [label="Prosesor"]; br [label="Jembatan/cache\n(bridge, kendali memori)", fillcolor="#d7e4f3"]; mm [label="DRAM"]; au [label="Audio"]; vid [label="Video"];
  pci [label="Bus PCI", fillcolor="#fff6dd", width=5]; lan [label="LAN"]; scsi [label="SCSI"]; eb [label="Jembatan ke\nbus ekspansi"]; xb [label="Bus ekspansi", fillcolor="#fff6dd"];
  cpu -> br; br -> mm; br -> pci; au -> pci; vid -> pci; pci -> lan; pci -> scsi; pci -> eb; eb -> xb; }
```

**Saluran PCI** (49 saluran wajib), dikelompokkan:

| Kelompok | Contoh sinyal | Fungsi |
|---|---|---|
| Sistem | CLK, RST# | *clock* (semua transaksi sinkron terhadap tepi naik CLK) dan *reset* |
| Alamat & data | AD[31:0], C/BE[3:0]#, PAR | 32 saluran alamat/data termultipleks; perintah bus atau *byte enable*; paritas |
| Kendali antarmuka | FRAME#, IRDY#, TRDY#, STOP#, IDSEL, DEVSEL# | mengatur awal/akhir transaksi dan kesiapan master (IRDY#) serta target (TRDY#) |
| Arbitrase | REQ#, GNT# | permintaan dan pemberian bus; tiap master punya pasangan sendiri ke arbiter pusat |
| Pelaporan kesalahan | PERR#, SERR# | kesalahan paritas data dan kesalahan sistem |

Saluran opsional: interupsi (INTA#–INTD#), dukungan cache, perluasan 64 bit (AD[63:32], C/BE[7:4]#, REQ64#, ACK64#, PAR64), dan JTAG untuk pengujian. Tanda # berarti **aktif rendah**.

**Perintah PCI** (dikirim lewat C/BE# pada fase alamat): *Interrupt Acknowledge*, *Special Cycle*, *I/O Read*, *I/O Write*, *Memory Read*, *Memory Read Line*, *Memory Read Multiple*, *Memory Write*, *Memory Write and Invalidate*, *Configuration Read*, *Configuration Write*, *Dual Address Cycle* (alamat 64 bit).

**Transaksi baca PCI (garis besar).**

1. Master memperoleh bus, lalu mengaktifkan **FRAME#** (awal transaksi), meletakkan **alamat** di AD dan **perintah baca** di C/BE#.
2. Pada siklus berikutnya target mengenali alamatnya; master berhenti mengendalikan AD (**siklus *turnaround***) dan mengganti C/BE# menjadi *byte enable*; master mengaktifkan **IRDY#** (siap menerima).
3. Target mengaktifkan **DEVSEL#** (sudah mengenali alamat), meletakkan data di AD, lalu mengaktifkan **TRDY#** (data valid). Master membaca data pada tepi *clock* berikutnya.
4. Fase data dapat berulang (transfer blok). Bila target belum siap, ia menonaktifkan TRDY# (*wait state*).
5. Master menonaktifkan FRAME# sebelum fase data terakhir, lalu IRDY#; target melepas TRDY# dan DEVSEL#. Bus kembali bebas.

**Arbitrase PCI** bersifat **terpusat dan sinkron**: setiap master memiliki sinyal REQ# dan GNT# sendiri ke arbiter. Algoritma arbitrasi (prioritas, *round-robin*, dll.) ditentukan perancang sistem. PCI mendukung **arbitrase tersembunyi** (*hidden arbitration*): arbitrase untuk transaksi berikutnya dilakukan saat transaksi sekarang masih berlangsung, sehingga tidak ada siklus terbuang.

## Futurebus+

**Futurebus+** adalah standar bus IEEE (keluarga IEEE 896) yang dirancang sebagai bus berkinerja tinggi untuk generasi sistem berikutnya pada awal 1990-an. Tujuannya: **independen terhadap arsitektur, prosesor, dan teknologi**, sehingga dapat dipakai lintas generasi. Ciri pentingnya:

- protokol **asinkron** dasar (jabat tangan), sehingga laju tidak dibatasi *clock* tertentu; perangkat cepat dapat bekerja secepat kemampuannya;
- alamat dan data **termultipleks**; lebar data dapat diskalakan (32 sampai 256 bit);
- dukungan **arbitrase terdistribusi** (paralel/kompetisi) maupun terpusat;
- dukungan sistem **multiprosesor**: protokol koherensi cache dan *split transaction* (permintaan dan jawaban dipisah sehingga bus tidak menganggur selama menunggu);
- ditujukan bagi sistem dengan banyak modul (server, sistem *real-time*, telekomunikasi).

**Arbitrase kompetisi paralel (terdistribusi).** Setiap modul memiliki **nomor arbitrase** unik. Modul yang ingin memakai bus menuliskan nomornya ke saluran arbitrase (sifat *wired-OR*: saluran bernilai 1 jika ada modul yang menulis 1). Mulai dari bit paling signifikan, modul yang menulis 0 tetapi melihat 1 di saluran itu **mundur** (berhenti menulis bit-bit di bawahnya). Pada akhirnya saluran berisi nomor **terbesar**, dan pemiliknya menjadi pemenang.

::: contoh
Tiga modul bersaing dengan nomor `0101`, `0110`, dan `0011`. Bit ke-3 (paling kiri): semua 0. Bit ke-2: `0101` dan `0110` menulis 1, sehingga `0011` mundur. Bit ke-1: `0110` menulis 1, `0101` menulis 0 lalu mundur. Pemenang: `0110` (nilai terbesar). Hasil ini sama dengan memilih nilai maksimum, dan dicapai tanpa pengendali pusat.
:::

| Aspek | PCI (konvensional) | Futurebus+ |
|---|---|---|
| Pewaktuan | sinkron (33/66 MHz) | asinkron (jabat tangan) |
| Lebar data | 32/64 bit | 32–256 bit |
| Alamat/data | termultipleks | termultipleks |
| Arbitrase | terpusat (REQ#/GNT#) | terdistribusi (kompetisi) atau terpusat |
| Sasaran | PC dan server, bus *mezzanine* | sistem multiprosesor berkinerja tinggi, lintas teknologi |
| Status kini | digantikan PCI Express | jarang dipakai; idenya hidup di bus/sambungan modern |

::: peringatan
- Menganggap bus lebih lebar selalu lebih cepat tanpa melihat *clock* dan overhead transaksi.
- Tertukar: lebar **bus alamat** menentukan kapasitas memori; lebar **bus data** menentukan banyaknya bit per transfer.
- Menyebut PCI asinkron. PCI konvensional **sinkron**; Futurebus+ yang berbasis asinkron.
- Lupa satuan: MB/s (byte) vs Mb/s (bit); GT/s pada PCIe adalah transfer per detik, bukan byte.
:::

::: ringkasan
- Satu bus untuk semua perangkat → delay propagasi dan leher botol; solusinya hierarki bus (lokal, sistem, kecepatan tinggi, ekspansi) dan kini sambungan titik-ke-titik.
- Elemen desain: jenis (dedicated/multiplexed), arbitrase (terpusat/terdistribusi), pewaktuan (sinkron/asinkron), lebar, jenis transfer.
- Laju puncak = lebar × frekuensi × transfer per siklus; overhead alamat mengurangi laju efektif, transfer blok menguranginya.
- PCI: sinkron, AD termultipleks, perintah lewat C/BE#, FRAME#/IRDY#/TRDY#/DEVSEL#, arbitrase terpusat REQ#/GNT#, *hidden arbitration*.
- Futurebus+: IEEE, asinkron, lebar 32–256 bit, arbitrase terdistribusi, dukungan multiprosesor.
:::

::: latihan
1. Buat tabel elemen perancangan bus beserta pilihannya, dan beri satu kelebihan serta kekurangan bus termultipleks.
2. Bus data 64 bit berjalan pada 200 MHz dengan satu transfer per siklus. Hitung laju puncaknya. Jika bus itu termultipleks sehingga setiap 4 transfer data membutuhkan 1 siklus alamat tambahan, berapa laju efektifnya?
3. Jelaskan perbedaan bus sinkron dan asinkron, serta kapan asinkron lebih menguntungkan.
4. Urutkan sinyal yang aktif pada transaksi baca PCI dan jelaskan arti FRAME#, IRDY#, TRDY#, dan DEVSEL#.
5. Pada arbitrase kompetisi terdistribusi, tiga modul bernomor `1010`, `0111`, dan `1001` bersaing. Modul mana yang menang? Tunjukkan langkahnya per bit.
6. Hitung *bandwidth* per arah slot PCIe 3.0 x8.
:::

# Sesi 5: Memori Internal: Ikhtisar Sistem Memori dan Memori Utama Semikonduktor

::: catatan
**Tujuan belajar.** Setelah sesi ini Anda mampu: (1) menjelaskan karakteristik sistem memori (lokasi, kapasitas, satuan transfer, metode akses, kinerja, jenis fisik, sifat fisik, organisasi); (2) menjelaskan hierarki memori dan prinsip lokalitas, serta menghitung waktu akses rata-rata memori dua tingkat; (3) membedakan jenis memori semikonduktor (DRAM, SRAM, ROM, PROM, EPROM, EEPROM, flash); (4) menjelaskan organisasi keping memori dan modul; (5) menjelaskan koreksi kesalahan dengan kode Hamming.
:::

## Karakteristik sistem memori

| Karakteristik | Pilihan / penjelasan |
|---|---|
| **Lokasi** | internal (register prosesor, cache, memori utama) atau eksternal (disk, pita, optik; diakses lewat modul I/O) |
| **Kapasitas** | dinyatakan dalam byte atau *word* (8, 16, 32 bit) |
| **Satuan transfer** | memori internal: sebanyak saluran data ke/dari modul memori (*word* atau lebih); memori eksternal: **blok** (jauh lebih besar dari *word*) |
| **Metode akses** | sekuensial, langsung (*direct*), acak (*random*), asosiatif (lihat tabel berikut) |
| **Kinerja** | waktu akses (latensi), waktu siklus memori, laju transfer |
| **Jenis fisik** | semikonduktor, magnetik, optik, magneto-optik |
| **Sifat fisik** | *volatile*/nonvolatile, dapat dihapus/tidak dapat dihapus |
| **Organisasi** | susunan fisik bit menjadi *word* |

| Metode akses | Cara kerja | Contoh |
|---|---|---|
| **Sekuensial** | data diakses berurutan dari awal; waktu akses sangat bervariasi | pita magnetik |
| **Langsung** (*direct*) | tiap blok punya alamat unik berdasarkan lokasi fisik; akses dengan lompat ke sekitar lokasi lalu mencari berurutan | disk magnetik |
| **Acak** (*random*) | tiap lokasi punya mekanisme pengalamatan sendiri; waktu akses **konstan**, tidak bergantung urutan sebelumnya | memori utama (RAM), sebagian cache |
| **Asosiatif** | akses acak berdasarkan **isi**: sebagian bit *word* dibandingkan dengan pola, semua lokasi sekaligus | cache (pemetaan asosiatif) |

**Parameter kinerja.**

- **Waktu akses** (*latency*): untuk memori akses acak, waktu dari alamat diberikan sampai data siap disimpan/dipakai. Untuk memori non-acak, waktu untuk memposisikan mekanisme baca/tulis.
- **Waktu siklus memori**: waktu akses ditambah waktu tambahan sebelum akses berikutnya dapat dimulai (misalnya untuk pemulihan sinyal atau *refresh*).
- **Laju transfer**: kecepatan data dapat dipindahkan. Untuk memori akses acak = 1/(waktu siklus). Untuk memori non-acak: $T_N = T_A + N/R$ dengan $T_N$ waktu rata-rata membaca/menulis $N$ bit, $T_A$ waktu akses rata-rata, $R$ laju transfer (bit/s).

## Hierarki memori

Tiga pertanyaan desain memori: **berapa banyak** (kapasitas), **seberapa cepat**, dan **berapa mahal**. Hubungannya saling bertentangan:

- waktu akses lebih cepat → biaya per bit lebih mahal;
- kapasitas lebih besar → biaya per bit lebih murah;
- kapasitas lebih besar → waktu akses lebih lambat.

Jalan keluarnya adalah **hierarki memori**: makin ke bawah, biaya per bit turun, kapasitas naik, waktu akses naik, dan **frekuensi akses oleh prosesor turun**.

```dot "Gambar 14. Hierarki memori"
digraph G { rankdir=TB; size="6.3,4"; nodesep=0.1; ranksep=0.08;
  node [fontname="Liberation Sans", fontsize=10, shape=box, style="filled", color="#ffffff", fontcolor="#12355b"]; edge [style=invis];
  r [label="Register", width=1.2, fillcolor="#bcd0ea"];
  c [label="Cache (L1, L2, L3)", width=2.1, fillcolor="#c9daf0"];
  m [label="Memori utama (DRAM)", width=3.0, fillcolor="#d6e3f4"];
  d [label="Disk magnetik / SSD", width=3.9, fillcolor="#e3ecf8"];
  o [label="Pita magnetik, disk optik (off-line)", width=4.8, fillcolor="#eef3fb"];
  r -> c -> m -> d -> o;
  a1 [shape=plaintext, label="lebih cepat,\nlebih mahal/bit,\nlebih kecil", fillcolor="#ffffff", fontsize=9]; a2 [shape=plaintext, label="lebih lambat,\nlebih murah/bit,\nlebih besar", fillcolor="#ffffff", fontsize=9];
  {rank=same; r; a1;} {rank=same; o; a2;}
}
```

| Tingkat | Contoh teknologi | Waktu akses khas | Kapasitas khas | Lokasi | Volatil? |
|---|---|---|---|---|---|
| Register | flip-flop di CPU | < 1 ns | ratusan byte | di dalam CPU | ya |
| Cache | SRAM | 1–10 ns | KiB–puluhan MiB | di keping CPU | ya |
| Memori utama | DRAM | 50–100 ns | GiB | papan induk (modul DIMM) | ya |
| Penyimpanan sekunder | SSD (flash), disk magnetik | 0,1 ms (SSD) – 10 ms (HDD) | ratusan GB–TB | lewat modul I/O | tidak |
| Penyimpanan tersier | pita, optik | detik–menit | TB–PB | *off-line* | tidak |

**Mengapa hierarki berhasil? Prinsip lokalitas referensi.** Selama eksekusi program, rujukan memori oleh prosesor cenderung **mengelompok**:

- **Lokalitas temporal**: lokasi yang baru diakses kemungkinan besar diakses lagi dalam waktu dekat (misalnya variabel di dalam *loop*).
- **Lokalitas spasial**: lokasi di sekitar lokasi yang baru diakses kemungkinan besar segera diakses (misalnya elemen larik berurutan, instruksi berurutan).

Karena itu, data yang sedang aktif dapat ditaruh di tingkat atas yang kecil dan cepat, dan sebagian besar akses prosesor terlayani di sana.

### Memori dua tingkat

Misalkan tingkat 1 (cepat, waktu akses $T_1$) dan tingkat 2 (lambat, $T_2$). **Rasio *hit*** $H$ adalah proporsi akses yang ditemukan di tingkat 1. Jika tidak ditemukan (*miss*), data dipindahkan dulu dari tingkat 2 ke tingkat 1 lalu diakses, sehingga

$$T_s = H\cdot T_1 + (1-H)(T_1 + T_2) = T_1 + (1-H)\,T_2.$$

::: contoh
$T_1 = 2$ ns (cache), $T_2 = 60$ ns (DRAM).

| $H$ | $T_s = T_1 + (1-H)T_2$ |
|---|---|
| 0,90 | $2 + 0{,}10\times60 = 8$ ns |
| 0,95 | $2 + 0{,}05\times60 = 5$ ns |

Dengan $H = 0{,}95$, waktu akses rata-rata 5 ns, jauh lebih dekat ke kecepatan cache daripada ke DRAM (60 ns): rata-rata 12 kali lebih cepat daripada tanpa cache.

**Mencari $H$ minimum.** Dengan $T_1 = 1$ ns, $T_2 = 60$ ns, target $T_s \le 2$ ns: $(1-H)\times60 \le 1 \Rightarrow H \ge 1 - \tfrac{1}{60} \approx 0{,}9833$.
:::

## Memori utama semikonduktor

Sejak sekitar 1970 memori utama dibuat dari semikonduktor (sebelumnya memori inti magnetik). Elemen dasarnya adalah **sel memori**, yang memiliki tiga sifat: punya dua keadaan stabil (mewakili 0 dan 1), dapat ditulis (paling tidak sekali), dan dapat dibaca. Sel memiliki tiga terminal fungsional: **pilih** (*select*), **kendali** (baca/tulis), dan **data**.

| Jenis memori | Kategori | Cara hapus | Cara tulis | Volatil? |
|---|---|---|---|---|
| **RAM** (DRAM, SRAM) | baca-tulis | elektrik, per byte | elektrik | **ya** |
| **ROM** | hanya-baca | tidak bisa | *mask* (saat fabrikasi) | tidak |
| **PROM** | hanya-baca | tidak bisa | elektrik (sekali, oleh pengguna) | tidak |
| **EPROM** | sebagian besar dibaca | **sinar ultraviolet**, seluruh keping | elektrik | tidak |
| **EEPROM** | sebagian besar dibaca | elektrik, **per byte** | elektrik | tidak |
| **Flash** | sebagian besar dibaca | elektrik, **per blok** | elektrik | tidak |

**DRAM vs SRAM.**

| Aspek | DRAM (dinamis) | SRAM (statis) |
|---|---|---|
| Penyimpan bit | muatan pada **kapasitor** (1 transistor + 1 kapasitor) | **flip-flop** (biasanya 6 transistor) |
| *Refresh* | **perlu** (muatan bocor), berkala | tidak perlu selama ada daya |
| Kerapatan, biaya/bit | lebih rapat, lebih murah | kurang rapat, lebih mahal |
| Kecepatan | lebih lambat | lebih cepat |
| Sifat | analog (level muatan dibandingkan ambang) | digital |
| Pemakaian | **memori utama** | **cache** |

Keduanya **volatil** (data hilang jika daya mati).

::: contoh
**Laju *refresh*.** DRAM memiliki 8192 baris yang masing-masing harus di-*refresh* setiap 64 ms. Jika *refresh* disebar merata, satu baris harus di-*refresh* setiap $64\ \text{ms} / 8192 = 7{,}8125$ µs.
:::

### Organisasi keping (chip)

Keping memori tersusun sebagai **larik sel** berbentuk baris × kolom. Contoh klasik Stallings: DRAM **16 Mbit** diorganisasi sebagai **4M × 4** (4 Mi lokasi, masing-masing 4 bit), dengan larik fisik 2048 × 2048 × 4.

- Untuk 4M lokasi dibutuhkan $\log_2(4\times2^{20}) = 22$ bit alamat.
- Agar jumlah pin sedikit, alamat **dimultipleks**: 11 bit alamat **baris** dikirim dulu (disertai sinyal **RAS**, *row address strobe*), lalu 11 bit alamat **kolom** (dengan **CAS**, *column address strobe*). Hanya 11 pin alamat yang dibutuhkan.
- Setiap tambahan 1 pin alamat (baris dan kolom) menggandakan baris dan kolom, sehingga kapasitas naik **4 kali**. Itulah sebabnya generasi DRAM naik berlipat empat (1K, 4K, 16K, …).

```dot "Gambar 15. Organisasi keping DRAM (disederhanakan)"
digraph G { rankdir=LR; size="6.4,2.8"; nodesep=0.25; ranksep=0.4;
  node [fontname="Liberation Sans", fontsize=9.5, shape=box, style="rounded,filled", fillcolor="#eef3f9", color="#5b7aa0"]; edge [color="#5b7aa0"];
  a [label="Pin alamat\nA0-A10\n(dimultipleks)", fillcolor="#fff6dd"]; ras [label="RAS / CAS\nWE, OE", fillcolor="#fff6dd"];
  rb [label="Buffer alamat\nbaris"]; cb [label="Buffer alamat\nkolom"]; rd [label="Dekoder\nbaris"]; arr [label="Larik sel\n2048 x 2048 x 4", fillcolor="#d7e4f3", height=1.2]; cd [label="Penguat & dekoder\nkolom"]; d [label="Buffer data\nD1-D4", fillcolor="#eaf6ec"];
  t [label="Kendali waktu\n+ refresh"];
  a -> rb; a -> cb; ras -> t; t -> rb [style=dashed]; t -> cb [style=dashed]; rb -> rd -> arr; cb -> cd; arr -> cd [dir=both]; cd -> d [dir=both]; }
```

::: contoh
**Menyusun modul.** Modul memori dengan jalur data 64 bit dibuat dari 8 keping DRAM 4 Gbit yang masing-masing diorganisasi **512M × 8**. Setiap keping menyumbang 8 bit data, sehingga 8 keping × 8 bit = 64 bit lebar data. Jumlah lokasi tetap 512M $= 2^{29}$ (29 bit alamat *word* 64 bit). Kapasitas modul $= 8 \times 4\ \text{Gbit} = 32$ Gbit $= 4$ GiB.
:::

**Kemasan keping**: misalnya EPROM 8 Mbit 1M × 8 memiliki 20 pin alamat (A0–A19), 8 pin data, catu daya, *ground*, dan pin *chip enable* (CE); DRAM 16 Mbit 4M × 4 memiliki 11 pin alamat, 4 pin data, RAS, CAS, *write enable* (WE), dan *output enable* (OE). Keping disusun dalam **modul** (SIMM, lalu DIMM); bila kapasitas modul melebihi satu baris keping, beberapa baris (*rank/bank*) dipilih oleh bit alamat tingkat tinggi.

## Koreksi kesalahan (kode Hamming)

Memori semikonduktor dapat mengalami kesalahan:

- **kesalahan keras** (*hard failure*): cacat fisik permanen (sel selalu 0 atau 1);
- **kesalahan lunak** (*soft error*): kejadian acak tidak merusak yang mengubah isi sel, misalnya akibat partikel radiasi atau gangguan catu daya.

Saat data $M$ bit ditulis, dihitung **$K$ bit periksa** dengan fungsi $f$ dan disimpan bersama data. Saat dibaca, bit periksa dihitung ulang dari data yang dibaca, lalu dibandingkan (XOR) dengan bit periksa tersimpan. Hasil perbandingan disebut **sindrom** (*syndrome word*):

- sindrom semua 0 → tidak ada kesalahan;
- sindrom bukan 0 → ada kesalahan; untuk kode **SEC** (*single-error-correcting*), nilai sindrom menunjukkan **posisi bit yang salah**, sehingga bit itu dapat dibalik.

Agar $K$ bit sindrom dapat menunjuk "tidak ada kesalahan" atau salah satu dari $M + K$ posisi, harus berlaku

$$2^{K} - 1 \ge M + K.$$

| Bit data $M$ | $K$ (SEC) | Overhead | $K$ (SEC-DED) | Overhead |
|---|---|---|---|---|
| 8 | 4 | 50% | 5 | 62,5% |
| 16 | 5 | 31,25% | 6 | 37,5% |
| 32 | 6 | 18,75% | 7 | 21,88% |
| 64 | 7 | 10,94% | 8 | 12,5% |

**SEC-DED** (*single-error-correcting, double-error-detecting*) menambah 1 bit paritas keseluruhan agar kesalahan dua bit dapat dideteksi. Modul memori server (ECC) umumnya memakai 64 bit data + 8 bit periksa.

**Susunan bit (8 bit data, Stallings).** 12 posisi bit diberi nomor 1–12. Bit periksa ditaruh di posisi pangkat dua (1, 2, 4, 8), bit data di posisi lain:

| Posisi | 12 | 11 | 10 | 9 | 8 | 7 | 6 | 5 | 4 | 3 | 2 | 1 |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Biner posisi | 1100 | 1011 | 1010 | 1001 | 1000 | 0111 | 0110 | 0101 | 0100 | 0011 | 0010 | 0001 |
| Isi | D8 | D7 | D6 | D5 | C8 | D4 | D3 | D2 | C4 | D1 | C2 | C1 |

Setiap bit periksa adalah XOR dari bit data yang nomor posisinya memuat bit 1 pada kedudukan yang sama:

$$\begin{aligned} C1 &= D1 \oplus D2 \oplus D4 \oplus D5 \oplus D7 \\ C2 &= D1 \oplus D3 \oplus D4 \oplus D6 \oplus D7 \\ C4 &= D2 \oplus D3 \oplus D4 \oplus D8 \\ C8 &= D5 \oplus D6 \oplus D7 \oplus D8 \end{aligned}$$

::: contoh
**Data** `1011 0110` (D8 … D1), jadi D8 = 1, D7 = 0, D6 = 1, D5 = 1, D4 = 0, D3 = 1, D2 = 1, D1 = 0.

- $C1 = 0\oplus1\oplus0\oplus1\oplus0 = 0$
- $C2 = 0\oplus1\oplus0\oplus1\oplus0 = 0$
- $C4 = 1\oplus1\oplus0\oplus1 = 1$
- $C8 = 1\oplus1\oplus0\oplus1 = 1$

Kata tersimpan (posisi 12 … 1): `1011 1011 1000`.

**Terjadi kesalahan**: D5 berubah dari 1 menjadi 0, sehingga data terbaca `1010 0110`. Bit periksa dihitung ulang: C8 = 0, C4 = 1, C2 = 0, C1 = 1. Sindrom = bit periksa tersimpan XOR bit periksa baru, dalam urutan C8 C4 C2 C1: `1100` XOR `0101` = `1001` = **9**. Posisi 9 adalah **D5**, jadi bit D5 dibalik kembali menjadi 1. (Diverifikasi dengan skrip.)
:::

::: peringatan
- Menyebut DRAM tidak volatil karena "dinamis". DRAM **dan** SRAM sama-sama volatil; "dinamis" berarti perlu *refresh*.
- Tertukar pemakaian: SRAM untuk cache, DRAM untuk memori utama.
- Rumus $T_s$: lupa bahwa saat *miss* waktu $T_1$ tetap terpakai ($T_1 + T_2$, bukan hanya $T_2$) menurut model Stallings.
- Menghitung jumlah pin alamat DRAM tanpa memperhitungkan multipleks baris/kolom.
- Pada kode Hamming, salah menempatkan bit periksa. Bit periksa selalu di posisi 1, 2, 4, 8.
:::

::: ringkasan
- Karakteristik memori: lokasi, kapasitas, satuan transfer, metode akses (sekuensial, langsung, acak, asosiatif), kinerja (waktu akses, waktu siklus, laju transfer), jenis & sifat fisik, organisasi.
- Hierarki memori: makin ke bawah makin murah/bit, besar, lambat, jarang diakses. Berhasil karena lokalitas temporal & spasial.
- $T_s = T_1 + (1-H)T_2$.
- RAM (DRAM: kapasitor, perlu *refresh*, memori utama; SRAM: flip-flop, cepat, cache) volatil; ROM, PROM, EPROM (UV), EEPROM (per byte), flash (per blok) nonvolatil.
- Keping DRAM: larik baris × kolom, alamat dimultipleks dengan RAS/CAS.
- Kode Hamming SEC: $2^K - 1 \ge M + K$; sindrom menunjukkan posisi bit salah.
:::

::: latihan
1. Jelaskan empat metode akses memori dan beri satu contoh perangkat untuk masing-masing.
2. Cache dengan $T_1 = 3$ ns dan memori utama $T_2 = 80$ ns, $H = 0{,}97$. Hitung $T_s$. Berapa $H$ minimum agar $T_s \le 4$ ns?
3. Jelaskan tiga hubungan (tarik-ulur) antara kapasitas, waktu akses, dan biaya, lalu jelaskan bagaimana hierarki memori dan lokalitas menyelesaikannya.
4. Keping DRAM 64 Mbit diorganisasi 16M × 4 dalam larik persegi. Berapa bit alamat yang dibutuhkan? Berapa pin alamat bila alamat baris dan kolom dimultipleks?
5. Hitung bit periksa Hamming (C8, C4, C2, C1) untuk data `0101 1001`. Jika saat dibaca sindromnya `0110`, bit mana yang salah?
6. Bandingkan EPROM, EEPROM, dan flash dari cara penghapusan dan pemakaiannya.
:::

# Sesi 6: Memori Internal: Cache Memory dan Organisasi DRAM Tingkat Lanjut

::: catatan
**Tujuan belajar.** Setelah sesi ini Anda mampu: (1) menjelaskan prinsip kerja cache dan operasi bacanya; (2) menjelaskan elemen perancangan cache; (3) menghitung pembagian alamat (field tag, line/set, word) pada pemetaan langsung, asosiatif, dan asosiatif set; (4) menelusuri *hit/miss* untuk deretan akses dan membandingkan algoritma penggantian; (5) menjelaskan kebijakan tulis, cache bertingkat, dan organisasi DRAM lanjut (SDRAM, DDR, RDRAM, CDRAM).
:::

## Prinsip cache

**Cache** adalah memori kecil dan cepat (SRAM) yang diletakkan **di antara prosesor dan memori utama**. Cache menyimpan **salinan** sebagian isi memori utama. Ketika prosesor membaca sebuah *word*, cache diperiksa dulu:

- jika *word* ada di cache (**hit**), *word* dikirim ke prosesor dengan cepat;
- jika tidak ada (**miss**), satu **blok** memori utama yang memuat *word* itu dibaca ke cache, lalu *word* dikirim ke prosesor.

Karena lokalitas referensi, *word* lain di blok yang sama kemungkinan segera dipakai, sehingga akses berikutnya menjadi *hit*.

**Struktur.** Memori utama berisi $2^n$ *word* yang dialamati, dibagi menjadi $M = 2^n/K$ **blok** berukuran $K$ *word*. Cache terdiri atas $m$ **line** (baris); setiap line memuat satu blok ($K$ *word*) ditambah **tag** (penanda blok mana yang sedang ditempati) dan bit kendali (misalnya *valid bit*, *dirty bit*). Selalu $m \ll M$, sehingga sebuah line tidak dapat dipakai permanen oleh satu blok.

```dot "Gambar 16. Alur operasi baca cache"
digraph G { rankdir=TB; size="5.6,4.6"; nodesep=0.3; ranksep=0.28;
  node [fontname="Liberation Sans", fontsize=9.5, shape=box, style="rounded,filled", fillcolor="#eef3f9", color="#5b7aa0"]; edge [color="#5b7aa0", fontname="Liberation Sans", fontsize=9];
  s [label="Mulai: terima alamat (RA)\ndari CPU", shape=oval, fillcolor="#eaf6ec"]; q [label="Blok yang memuat RA\nada di cache?", shape=diamond, fillcolor="#fff6dd"];
  h [label="Ambil word RA,\nkirim ke CPU"]; m1 [label="Akses memori utama\nuntuk blok yang memuat RA"]; m2 [label="Pilih line cache\n(ganti bila perlu)"]; m3 [label="Muat blok ke line cache\n& kirim word RA ke CPU"]; e [label="Selesai", shape=oval, fillcolor="#fde3e3"];
  s -> q; q -> h [label=" ya (hit)"]; q -> m1 [label=" tidak (miss)"]; m1 -> m2 -> m3 -> e; h -> e; }
```

## Elemen perancangan cache

| Elemen | Pilihan |
|---|---|
| Alamat cache | logis (virtual) atau fisik |
| Ukuran cache | cukup kecil agar murah dan cepat, cukup besar agar rasio *hit* tinggi |
| **Fungsi pemetaan** | langsung (*direct*), asosiatif (*fully associative*), asosiatif set (*set associative*) |
| **Algoritma penggantian** | LRU, FIFO, LFU, acak |
| **Kebijakan tulis** | *write-through*, *write-back*, (*write-once*) |
| Ukuran line | ukuran blok yang dipindahkan per *miss* |
| Jumlah cache | satu atau bertingkat (L1, L2, L3); terpadu (*unified*) atau terpisah (*split*: instruksi dan data) |

## Fungsi pemetaan

Fungsi pemetaan menentukan **di line mana** sebuah blok memori boleh ditempatkan, dan karenanya bagaimana alamat memori ditafsirkan oleh cache. Semua contoh berikut memakai parameter yang sama:

::: contoh
**Parameter contoh.** Memori utama 1 MiB dialamati per byte → alamat $\log_2 2^{20} = 20$ bit. Ukuran blok/line 16 byte → field ***word*** $= \log_2 16 = 4$ bit. Cache 8 KiB → jumlah line $m = 8192/16 = 512$. Jumlah blok memori $M = 2^{20}/16 = 65.536$.
:::

### Pemetaan langsung (*direct mapping*)

Setiap blok memori hanya boleh menempati **satu line tertentu**:

$$i = j \bmod m$$

dengan $i$ nomor line, $j$ nomor blok, $m$ jumlah line. Alamat dibagi menjadi tiga field:

| Tag ($s - r$ bit) | Line ($r$ bit) | Word ($w$ bit) |
|---|---|---|

Pada contoh: $w = 4$; line $r = \log_2 512 = 9$; tag $= 20 - 9 - 4 = 7$ bit.

```dot "Gambar 17. Format alamat 20 bit untuk tiga fungsi pemetaan (cache 8 KiB, blok 16 byte)"
digraph G { size="6.5,2.4"; node [fontname="Liberation Sans", fontsize=13, shape=plaintext];
  d [label=<<table border="0" cellborder="1" cellspacing="0" cellpadding="6"><tr><td border="0" width="190" align="left">Langsung</td><td bgcolor="#d7e4f3" width="100">Tag 7</td><td bgcolor="#fff6dd" width="130">Line 9</td><td bgcolor="#eaf6ec" width="70">Word 4</td></tr></table>>];
  a [label=<<table border="0" cellborder="1" cellspacing="0" cellpadding="6"><tr><td border="0" width="190" align="left">Asosiatif penuh</td><td bgcolor="#d7e4f3" width="230">Tag 16</td><td bgcolor="#eaf6ec" width="70">Word 4</td></tr></table>>];
  s [label=<<table border="0" cellborder="1" cellspacing="0" cellpadding="6"><tr><td border="0" width="190" align="left">Asosiatif set 4-way</td><td bgcolor="#d7e4f3" width="130">Tag 9</td><td bgcolor="#fde3e3" width="100">Set 7</td><td bgcolor="#eaf6ec" width="70">Word 4</td></tr></table>>];
  d -> a -> s [style=invis]; }
```

::: contoh
**Alamat `3A7C5` (hex) pada pemetaan langsung.**

1. Tulis dalam biner 20 bit: `3A7C5` = `0011 1010 0111 1100 0101`.
2. Potong dari kanan: word = 4 bit terakhir `0101` = **5**; line = 9 bit berikutnya `0 0111 1100` = `07C` = **124**; tag = 7 bit teratas `0011101` = **1D**.
3. Periksa: nomor blok $j$ = alamat tanpa field word = `3A7C` = 14.972; $14.972 \bmod 512 = 124$. Cocok dengan field line.

Artinya: byte ini (jika ada di cache) berada di **line 124**, **byte ke-5** di dalam line, dan line tersebut harus memiliki **tag 1D**.

**Konflik.** Alamat `0A7C9` = `0000 1010 0111 1100 1001`: tag `0000101` = **05**, line **124**, word **9**. Alamat ini juga dipetakan ke line 124, tetapi tagnya berbeda. Jika program bergantian mengakses `3A7C5` dan `0A7C9`, kedua blok saling mengusir dari line 124 dan setiap akses menjadi *miss* (*thrashing*), walaupun 511 line lain mungkin kosong.

**Overhead tag:** 512 line × 7 bit = 3.584 bit = 448 byte memori tag (ditambah bit valid).
:::

Kelebihan pemetaan langsung: **sederhana dan murah** (cukup satu pembanding tag). Kekurangan: lokasi blok tetap, sehingga rentan konflik seperti di atas.

### Pemetaan asosiatif (*fully associative*)

Blok boleh ditempatkan di **line mana saja**. Alamat hanya dibagi menjadi **tag** dan **word**; tag adalah nomor blok lengkap. Untuk memeriksa *hit*, tag alamat harus dibandingkan dengan **tag semua line secara serentak**, sehingga rangkaiannya mahal (perlu banyak pembanding).

Pada contoh: tag $= 20 - 4 = 16$ bit. Alamat `3A7C5` → tag `3A7C`, word **5**.

Kelebihan: fleksibel, tidak ada konflik penempatan; penggantian ditentukan algoritma (misalnya LRU). Kekurangan: rangkaian pembanding paralel yang kompleks dan mahal.

### Pemetaan asosiatif set (*set associative*)

Kompromi keduanya. Cache dibagi menjadi $v$ **set**, masing-masing berisi $k$ line ($m = v \times k$), disebut **$k$-way set associative**. Blok $j$ dipetakan ke **satu set tertentu**, tetapi boleh menempati **line mana saja di dalam set itu**:

$$i = j \bmod v.$$

Alamat dibagi menjadi tag, **set** ($d = \log_2 v$ bit), dan word.

::: contoh
**4-way set associative**, parameter sama: $v = 512/4 = 128$ set → field set 7 bit; tag $= 20 - 7 - 4 = 9$ bit.

Alamat `3A7C5` = `001110100 1111100 0101`: tag `001110100` = **074**, set `1111100` = **124**, word **5**. (Periksa: $14.972 \bmod 128 = 124$.)

Alamat `0A7C9` = `000010100 1111100 1001`: tag **014**, set **124**, word **9**.

Kedua blok masuk ke set yang sama, tetapi set itu punya 4 line, sehingga **keduanya dapat berada di cache bersamaan**: konflik pada pemetaan langsung hilang.

**Ringkasan field untuk parameter contoh:**

| Pemetaan | Tag | Line/Set | Word | Pembanding tag per akses |
|---|---|---|---|---|
| Langsung | 7 | line 9 | 4 | 1 |
| 2-way set associative (256 set) | 8 | set 8 | 4 | 2 |
| 4-way set associative (128 set) | 9 | set 7 | 4 | 4 |
| Asosiatif penuh | 16 | – | 4 | 512 |

(Semua nilai diverifikasi dengan skrip.) Perhatikan polanya: setiap kali *associativity* dilipatgandakan, field set berkurang 1 bit dan tag bertambah 1 bit.
:::

## Algoritma penggantian dan simulasi *hit/miss*

Pada pemetaan langsung tidak ada pilihan: blok baru selalu menggantikan isi line tujuannya. Pada pemetaan asosiatif dan asosiatif set, perlu algoritma:

| Algoritma | Blok yang diganti | Catatan |
|---|---|---|
| **LRU** (*least recently used*) | yang paling lama **tidak dipakai** | paling efektif dan paling populer; pada 2-way cukup 1 bit USE per line |
| **FIFO** (*first-in first-out*) | yang paling lama **berada** di cache | mudah (antrean melingkar) |
| **LFU** (*least frequently used*) | yang paling **jarang** dipakai | perlu pencacah per line |
| **Acak** | dipilih acak | ternyata hanya sedikit lebih buruk dari LRU |

::: contoh
**Simulasi.** Cache kecil 4 line; deretan nomor blok yang diakses: 0, 4, 0, 4, 1, 0, 4, 1, 8, 0. Bandingkan pemetaan langsung (line = blok mod 4), 2-way set associative LRU (set = blok mod 2), dan asosiatif penuh LRU. Isi set ditulis dari yang paling lama tidak dipakai ke yang paling baru dipakai.

| No | Blok | Direct | Isi cache direct | 2-way | Isi cache 2-way | Asosiatif | Isi cache asosiatif |
|---|---|---|---|---|---|---|---|
| 1 | 0 | L0 Miss | L0:0 L1:– L2:– L3:– | S0 Miss | S0:{0} S1:{} | Miss | {0} |
| 2 | 4 | L0 Miss | L0:4 L1:– L2:– L3:– | S0 Miss | S0:{0,4} S1:{} | Miss | {0,4} |
| 3 | 0 | L0 Miss | L0:0 L1:– L2:– L3:– | S0 **Hit** | S0:{4,0} S1:{} | **Hit** | {4,0} |
| 4 | 4 | L0 Miss | L0:4 L1:– L2:– L3:– | S0 **Hit** | S0:{0,4} S1:{} | **Hit** | {0,4} |
| 5 | 1 | L1 Miss | L0:4 L1:1 L2:– L3:– | S1 Miss | S0:{0,4} S1:{1} | Miss | {0,4,1} |
| 6 | 0 | L0 Miss | L0:0 L1:1 L2:– L3:– | S0 **Hit** | S0:{4,0} S1:{1} | **Hit** | {4,1,0} |
| 7 | 4 | L0 Miss | L0:4 L1:1 L2:– L3:– | S0 **Hit** | S0:{0,4} S1:{1} | **Hit** | {1,0,4} |
| 8 | 1 | L1 **Hit** | L0:4 L1:1 L2:– L3:– | S1 **Hit** | S0:{0,4} S1:{1} | **Hit** | {0,4,1} |
| 9 | 8 | L0 Miss | L0:8 L1:1 L2:– L3:– | S0 Miss | S0:{4,8} S1:{1} | Miss | {0,4,1,8} |
| 10 | 0 | L0 Miss | L0:0 L1:1 L2:– L3:– | S0 Miss | S0:{8,0} S1:{1} | **Hit** | {4,1,8,0} |

**Hasil:** langsung 1 *hit*, 2-way 5 *hit*, asosiatif penuh 6 *hit* dari 10 akses. Blok 0, 4, dan 8 semuanya dipetakan ke line 0 pada pemetaan langsung, sehingga saling mengusir terus. Makin tinggi *associativity*, makin sedikit *miss* akibat konflik (dengan biaya rangkaian yang lebih mahal). (Diverifikasi dengan skrip simulasi.)
:::

## Kebijakan tulis

Jika *word* di cache diubah, isi memori utama menjadi berbeda (tidak konsisten). Dua kebijakan utama:

| Kebijakan | Cara kerja | Kelebihan | Kekurangan |
|---|---|---|---|
| **Write-through** | setiap penulisan dilakukan ke cache **dan** memori utama | memori utama selalu valid; sederhana | lalu lintas memori tinggi → leher botol |
| **Write-back** | penulisan hanya ke cache; line diberi tanda **dirty** (*UPDATE bit*); ditulis ke memori **hanya saat line diganti** | lalu lintas memori minimal | memori utama sementara tidak valid; I/O harus lewat cache; rangkaian lebih rumit |

Pada sistem multiprosesor (beberapa cache berbagi satu memori), diperlukan **koherensi cache**: *bus watching* (*snooping*) dengan *write-through*, *hardware transparency*, atau memori *noncacheable*.

## Ukuran line dan jumlah cache

- **Ukuran line**: makin besar line, rasio *hit* awalnya naik (lokalitas spasial), tetapi bila terlalu besar jumlah line berkurang dan data yang jauh dari *word* yang dirujuk jarang terpakai, sehingga rasio *hit* turun lagi. Ukuran umum 32–128 byte (64 byte pada prosesor modern).
- **Cache bertingkat**: L1 di dalam *core* (sangat cepat, kecil), L2 (lebih besar), L3 bersama antar *core*. *Miss* di L1 dilayani L2 tanpa harus ke DRAM.
- **Terpadu vs terpisah**: cache terpadu (instruksi + data) memiliki rasio *hit* lebih tinggi dan desainnya sederhana; cache **terpisah** (L1-I dan L1-D) menghilangkan perebutan cache antara unit pengambil instruksi dan unit eksekusi, sangat penting untuk *pipeline* superskalar. Prosesor modern memakai L1 terpisah dan L2/L3 terpadu.

::: contoh
**Waktu akses rata-rata tiga tingkat.** L1 = 1 ns dengan rasio *hit* 0,9; L2 = 5 ns dengan rasio *hit* lokal 0,8 (dari akses yang *miss* di L1); DRAM = 60 ns.

$T = 1 + 0{,}1\times\big(5 + 0{,}2\times60\big) = 1 + 0{,}1\times17 = 2{,}7$ ns.
:::

**Contoh nyata.**

| Prosesor | Organisasi cache (ringkas) |
|---|---|
| Intel 80486 | satu cache 8 KB dalam keping, line 16 byte, 4-way |
| Pentium | dua cache L1 terpisah (instruksi dan data), masing-masing 8 KB |
| Pentium 4 | L1 data 8 KB (4-way, line 64 byte), *trace cache* untuk instruksi terdekode, L2 256 KB (8-way, line 128 byte) |
| PowerPC 601 | satu cache 32 KB, 8-way |
| PowerPC G4 | L1 terpisah 32 KB instruksi + 32 KB data (8-way), L2 256 KB dalam keping |
| Prosesor multicore modern | L1-I dan L1-D per *core*, L2 per *core*, L3 bersama (puluhan MiB) |

## Organisasi DRAM tingkat lanjut

DRAM konvensional bersifat **asinkron**: prosesor memberi alamat lalu menunggu selama waktu akses. Untuk mengurangi leher botol prosesor–memori, dikembangkan beberapa organisasi:

| Jenis | Ide utama |
|---|---|
| **SDRAM** (*synchronous DRAM*) | bertukar data **sinkron dengan *clock* eksternal**; prosesor tahu kapan data siap sehingga bebas mengerjakan hal lain; **mode burst** (sederet data dikirim sekali alamat); **multi-bank** sehingga akses dapat tumpang tindih; register mode mengatur panjang burst dan *CAS latency* |
| **DDR SDRAM** (*double data rate*) | data dikirim pada **tepi naik dan tepi turun *clock*** (dua kali per siklus); generasi DDR2, DDR3, DDR4, DDR5 menaikkan laju dengan *prefetch buffer* lebih besar dan *clock* bus lebih tinggi |
| **RDRAM** (Rambus) | bus sempit berkecepatan sangat tinggi (paket permintaan, banyak keping dalam satu kanal); dipakai Intel untuk Pentium 4 awal, kemudian ditinggalkan |
| **CDRAM** (*cache DRAM*) | menambahkan cache SRAM kecil di dalam keping DRAM sebagai cache atau *buffer* baris |

**Laju transfer modul DDR** (lebar 64 bit = 8 byte): laju puncak = (juta transfer per detik) × 8 byte.

| Modul | Transfer/s | Laju puncak |
|---|---|---|
| SDRAM PC133 | 133 juta | ≈ 1,06 GB/s |
| DDR-400 | 400 juta | 3,2 GB/s |
| DDR2-800 | 800 juta | 6,4 GB/s |
| DDR3-1600 | 1600 juta | 12,8 GB/s |
| DDR4-3200 | 3200 juta | 25,6 GB/s |
| DDR5-4800 | 4800 juta | 38,4 GB/s |

::: peringatan
- Menghitung field dari kiri. Selalu mulai dari **kanan**: word dulu (dari ukuran blok), lalu line/set (dari jumlah line/set), sisanya tag.
- Memakai jumlah **byte** cache sebagai jumlah line. Jumlah line = ukuran cache / ukuran line.
- Pada *set associative*, memakai jumlah line untuk field set. Field set = $\log_2(\text{jumlah set})$, dengan jumlah set = jumlah line / $k$.
- Mengira asosiatif penuh tidak punya tag. Justru tagnya paling panjang (seluruh nomor blok).
- Menyebut DDR "dua kali *clock*". Yang benar: dua **transfer** per siklus *clock* (tepi naik dan turun).
:::

::: ringkasan
- Cache (SRAM) menyimpan salinan blok memori utama; *hit* cepat, *miss* → blok dimuat.
- Langsung: $i = j \bmod m$, field tag | line | word. Asosiatif: tag | word, semua tag dibandingkan. $k$-way: $i = j \bmod v$, field tag | set | word.
- Penggantian: LRU, FIFO, LFU, acak. Tulis: *write-through* vs *write-back* (dirty bit).
- Cache bertingkat (L1/L2/L3), terpisah vs terpadu; ukuran line umum 64 byte.
- DRAM lanjut: SDRAM (sinkron, burst, bank), DDR (dua transfer per siklus), RDRAM, CDRAM. Laju modul = transfer/s × 8 byte.
:::

::: latihan
1. Memori utama 4 MiB (dialamati per byte), cache 16 KiB, ukuran blok 32 byte. Hitung jumlah line dan panjang field tag/line/word untuk pemetaan langsung, field tag/set/word untuk 2-way set associative, dan field tag/word untuk asosiatif penuh.
2. Dengan parameter soal 1, tentukan nilai field (dalam hex) untuk alamat `2B6E7` pada pemetaan langsung dan 2-way set associative.
3. Cache 4 line. Deretan blok: 2, 6, 2, 10, 6, 2, 3, 7, 3. Tentukan *hit/miss* untuk pemetaan langsung, 2-way set associative LRU, dan asosiatif penuh LRU. Berapa *hit* masing-masing?
4. Bandingkan *write-through* dan *write-back*. Kebijakan mana yang lebih hemat lalu lintas bus untuk program yang menulis variabel yang sama berulang kali di dalam *loop*?
5. Hitung laju puncak modul DDR4-2666 (64 bit).
6. Jelaskan perbedaan SDRAM dan DDR SDRAM, dan mengapa SDRAM disebut "sinkron".
:::

# Sesi 7: Memori Eksternal: Magnetic Disk dan RAID

::: catatan
**Tujuan belajar.** Setelah sesi ini Anda mampu: (1) menjelaskan mekanisme baca/tulis dan organisasi data pada disk magnetik (track, sektor, silinder, CAV, *multiple zone recording*); (2) menjelaskan karakteristik fisik disk; (3) menghitung waktu akses disk (seek, rotasi, transfer) dan kapasitas disk; (4) menjelaskan RAID level 0–6 beserta kelebihan, kekurangan, dan kapasitas efektifnya; (5) menghitung paritas XOR untuk rekonstruksi data.
:::

## Disk magnetik

**Disk magnetik** adalah piringan (*platter*) dari bahan nonmagnetik (dulu aluminium, kini kaca) yang dilapisi bahan yang dapat dimagnetisasi. Data ditulis dan dibaca oleh **kepala** (*head*) berupa kumparan konduktif, sementara piringan berputar di bawahnya.

- **Menulis**: arus listrik berpola melewati kumparan kepala → menghasilkan medan magnet → pola magnetisasi tercetak di permukaan (arah magnetisasi berbeda untuk arus positif dan negatif).
- **Membaca**: cara tradisional memakai kepala yang sama (medan magnet yang bergerak menginduksi arus). Disk modern memakai **kepala baca magnetoresistif (MR)** terpisah dari kepala tulis: hambatan sensor berubah mengikuti arah magnetisasi, sehingga kerapatan data dan kecepatan dapat jauh lebih tinggi.

### Organisasi data

```dot "Gambar 18. Organisasi data disk: track, sektor, silinder"
digraph G { rankdir=TB; size="6.5,3"; nodesep=0.4; ranksep=0.45;
  node [fontname="Liberation Sans", fontsize=10, shape=box, style="rounded,filled", fillcolor="#eef3f9", color="#5b7aa0"]; edge [color="#5b7aa0", fontname="Liberation Sans", fontsize=9];
  disk [label="Unit disk\n(beberapa platter\npada satu poros)", fillcolor="#d7e4f3"]; pl [label="Platter\n(2 permukaan)"]; sf [label="Permukaan\n(1 kepala baca/tulis\npada lengan)"];
  tr [label="Track\n(lingkaran konsentris,\ndipisah gap)"]; sc [label="Sektor\n(512 B / 4096 B,\ndipisah gap)", fillcolor="#fff6dd"];
  cyl [label="Silinder = semua track\npada posisi lengan\nyang sama", fillcolor="#eaf6ec"];
  {rank=same; disk; pl; sf;} {rank=same; cyl; tr; sc;}
  disk -> pl -> sf; sf -> tr; tr -> sc; tr -> cyl [style=dashed, label="sejajar di\nsemua permukaan"]; }
```

- **Track**: cincin konsentris tempat data disimpan; lebarnya sama dengan lebar kepala. Antar-track dipisahkan **gap** untuk mencegah interferensi.
- **Sektor**: bagian track; data dipindahkan **per sektor** (blok), umumnya 512 byte (disk modern 4096 byte, *Advanced Format*). Antar-sektor juga ada gap.
- **Silinder**: kumpulan track pada posisi lengan yang sama di semua permukaan. Data yang sering diakses bersama sebaiknya di satu silinder agar tidak perlu menggerakkan lengan.
- **CAV** (*constant angular velocity*): disk berputar dengan kecepatan sudut konstan, setiap track memiliki jumlah sektor yang sama; data mudah dialamati (track + sektor), tetapi track luar yang lebih panjang menyimpan data sama banyak dengan track dalam → kerapatan di luar terbuang.
- ***Multiple zone recording***: permukaan dibagi menjadi beberapa **zona**; track di zona luar memiliki lebih banyak sektor. Kapasitas naik, tetapi rangkaian lebih rumit (laju data berbeda antarzona).
- **Format**: setiap sektor memuat informasi tambahan (sinkronisasi, ID track/kepala/sektor, kode deteksi kesalahan). Contoh format disk Winchester: sektor 600 byte, 512 byte di antaranya data.

### Karakteristik fisik

| Karakteristik | Pilihan |
|---|---|
| Gerakan kepala | kepala tetap (satu kepala per track) atau **kepala bergerak** (satu kepala per permukaan, pada lengan) |
| Portabilitas | tidak dapat dilepas (*non-removable*) atau dapat dilepas (*removable*) |
| Sisi | satu sisi atau dua sisi |
| Jumlah platter | satu atau banyak |
| Mekanisme kepala | kontak (disket), celah tetap, atau celah aerodinamis (**Winchester**: kepala "melayang" di atas bantalan udara, unit tertutup rapat) |

### Parameter kinerja disk

Untuk membaca/menulis, kepala harus berada di track yang benar dan di awal sektor yang benar:

1. **Waktu *seek*** ($T_s$): waktu menggerakkan lengan ke track yang dituju (rata-rata beberapa ms).
2. **Delay rotasi** (*rotational latency*): waktu menunggu sektor yang dituju lewat di bawah kepala. Rata-rata = **setengah putaran** = $\dfrac{1}{2r}$, dengan $r$ = putaran per detik.
3. **Waktu transfer**: $T = \dfrac{b}{rN}$, dengan $b$ = byte yang dipindahkan, $N$ = byte per track.

$$T_a = T_s + \frac{1}{2r} + \frac{b}{rN}$$

::: contoh
**Disk:** *seek* rata-rata 6 ms, 7200 rpm, sektor 512 byte, 400 sektor per track. Baca berkas 1600 sektor (= 4 track penuh).

- Satu putaran: $60.000/7200 = 8{,}333$ ms; delay rotasi rata-rata $= 4{,}167$ ms.
- **Akses berurutan** (berkas menempati 4 track bersebelahan): track pertama $6 + 4{,}167 + 8{,}333 = 18{,}5$ ms; tiap track berikutnya tanpa *seek* (anggap perpindahan track diabaikan) $4{,}167 + 8{,}333 = 12{,}5$ ms. Total $18{,}5 + 3\times12{,}5 = 56$ ms.
- **Akses acak** (sektor tersebar): tiap sektor $6 + 4{,}167 + 8{,}333/400 = 10{,}1875$ ms; total $1600 \times 10{,}1875 = 16.300$ ms $= 16{,}3$ detik.

Kesimpulan: urutan akses sangat menentukan; akses acak hampir **300 kali** lebih lambat. Inilah alasan *defragmentasi*, *caching* disk, dan penjadwalan permintaan disk.

**Waktu akses satu blok 4 KiB** (disk yang sama, $N = 400\times512 = 204.800$ byte, $r = 120$ putaran/s): $T_a = 6 + 4{,}167 + \frac{4096}{120\times204.800}\times1000 = 6 + 4{,}167 + 0{,}167 = 10{,}33$ ms.

**Kapasitas:** disk 2 platter (4 permukaan), 50.000 track per permukaan, rata-rata 800 sektor per track, 512 byte per sektor: $4\times50.000\times800\times512 = 81{,}92\times10^9$ byte $= 81{,}92$ GB $\approx 76{,}29$ GiB.
:::

::: catatan
**SSD** (*solid state drive*) memakai memori flash NAND, tanpa bagian bergerak: tidak ada *seek* maupun delay rotasi, sehingga akses acak jauh lebih cepat. Namun sel flash memiliki batas jumlah tulis dan harus dihapus per blok, sehingga pengendali SSD melakukan *wear leveling*. Pada hierarki memori, SSD berada di tingkat yang sama dengan disk magnetik.
:::

## RAID

**RAID** (*Redundant Array of Independent Disks*, awalnya *Inexpensive*; Patterson, Gibson, Katz, 1988) memakai **banyak disk paralel** untuk meningkatkan kinerja dan/atau keandalan. Semua level RAID memiliki tiga ciri:

1. sekumpulan disk fisik yang dilihat sistem operasi sebagai **satu drive logis**;
2. data **didistribusikan** ke disk-disk tersebut (*striping*);
3. kapasitas **redundan** dipakai untuk menyimpan informasi paritas, sehingga data dapat dipulihkan bila disk rusak (kecuali RAID 0).

Banyak disk meningkatkan kinerja I/O, tetapi juga **menaikkan peluang kegagalan** (makin banyak disk, makin besar kemungkinan salah satu rusak). Redundansi mengimbanginya.

| Level | Kategori | Cara kerja | Disk dibutuhkan ($N$ disk data) | Ketersediaan data |
|---|---|---|---|---|
| **0** | *striping* | data dibagi menjadi *strip* dan disebar bergiliran; **tanpa redundansi** | $N$ | lebih rendah dari satu disk |
| **1** | *mirroring* | setiap disk punya **cermin** (salinan identik) | $2N$ | sangat tinggi; baca bisa dari salah satu |
| **2** | akses paralel | *strip* sangat kecil (bit/byte), kode koreksi **Hamming** di disk tambahan | $N + m$ | tinggi; jarang dipakai |
| **3** | akses paralel | *strip* sangat kecil, satu disk **paritas** (bit-interleaved) | $N + 1$ | tinggi; laju transfer besar, hanya satu permintaan per saat |
| **4** | akses independen | *strip* besar (blok), satu disk **paritas** khusus | $N + 1$ | tinggi; disk paritas menjadi leher botol penulisan |
| **5** | akses independen | seperti RAID 4 tetapi **paritas disebar** bergiliran di semua disk | $N + 1$ | tinggi; paling populer untuk server |
| **6** | akses independen | **dua** perhitungan paritas berbeda disebar di semua disk | $N + 2$ | sangat tinggi; tahan **dua** disk rusak bersamaan, tetapi penulisan lebih lambat |

```dot "Gambar 19. Tata letak RAID 0, RAID 1, dan RAID 5 (empat atau lima disk)"
digraph G { rankdir=TB; size="6.6,3.6"; nodesep=0.5; ranksep=0.25;
  node [fontname="Liberation Sans", fontsize=10, shape=plaintext];
  r0 [label=<<table border="0" cellborder="1" cellspacing="2" cellpadding="3"><tr><td border="0" colspan="4"><b>RAID 0 (striping)</b></td></tr><tr><td bgcolor="#e6edf5">Disk 0</td><td bgcolor="#e6edf5">Disk 1</td><td bgcolor="#e6edf5">Disk 2</td><td bgcolor="#e6edf5">Disk 3</td></tr><tr><td>strip 0</td><td>strip 1</td><td>strip 2</td><td>strip 3</td></tr><tr><td>strip 4</td><td>strip 5</td><td>strip 6</td><td>strip 7</td></tr><tr><td>strip 8</td><td>strip 9</td><td>strip 10</td><td>strip 11</td></tr></table>>];
  r1 [label=<<table border="0" cellborder="1" cellspacing="2" cellpadding="3"><tr><td border="0" colspan="4"><b>RAID 1 (mirroring)</b></td></tr><tr><td bgcolor="#e6edf5">Disk 0</td><td bgcolor="#e6edf5">Disk 1</td><td bgcolor="#eaf6ec">Cermin 0</td><td bgcolor="#eaf6ec">Cermin 1</td></tr><tr><td>strip 0</td><td>strip 1</td><td bgcolor="#f3faf4">strip 0</td><td bgcolor="#f3faf4">strip 1</td></tr><tr><td>strip 2</td><td>strip 3</td><td bgcolor="#f3faf4">strip 2</td><td bgcolor="#f3faf4">strip 3</td></tr><tr><td>strip 4</td><td>strip 5</td><td bgcolor="#f3faf4">strip 4</td><td bgcolor="#f3faf4">strip 5</td></tr></table>>];
  r5 [label=<<table border="0" cellborder="1" cellspacing="2" cellpadding="3"><tr><td border="0" colspan="5"><b>RAID 5 (paritas tersebar)</b></td></tr><tr><td bgcolor="#e6edf5">Disk 0</td><td bgcolor="#e6edf5">Disk 1</td><td bgcolor="#e6edf5">Disk 2</td><td bgcolor="#e6edf5">Disk 3</td><td bgcolor="#e6edf5">Disk 4</td></tr><tr><td>strip 0</td><td>strip 1</td><td>strip 2</td><td>strip 3</td><td bgcolor="#fde3e3">P(0-3)</td></tr><tr><td>strip 4</td><td>strip 5</td><td>strip 6</td><td bgcolor="#fde3e3">P(4-7)</td><td>strip 7</td></tr><tr><td>strip 8</td><td>strip 9</td><td bgcolor="#fde3e3">P(8-11)</td><td>strip 10</td><td>strip 11</td></tr><tr><td>strip 12</td><td bgcolor="#fde3e3">P(12-15)</td><td>strip 13</td><td>strip 14</td><td>strip 15</td></tr></table>>];
  {rank=same; r0; r1;} r0 -> r5 [style=invis]; r1 -> r5 [style=invis]; }
```

### Paritas XOR dan rekonstruksi

Pada RAID 3, 4, dan 5, *strip* paritas adalah **XOR** dari *strip-strip* data pada baris yang sama. Karena $X \oplus X = 0$, isi disk yang rusak dapat dihitung ulang dengan XOR semua disk yang tersisa.

::: contoh
Empat *strip* data (8 bit, untuk ilustrasi): D0 = `10110010`, D1 = `01101100`, D2 = `11100001`, D3 = `00011111`.

$P = D0 \oplus D1 \oplus D2 \oplus D3$:

```text
D0 = 1011 0010
D1 = 0110 1100   D0 xor D1          = 1101 1110
D2 = 1110 0001   ... xor D2         = 0011 1111
D3 = 0001 1111   ... xor D3 = P     = 0010 0000
```

**Disk 2 rusak.** $D2 = D0 \oplus D1 \oplus D3 \oplus P$ = `1011 0010` ⊕ `0110 1100` ⊕ `0001 1111` ⊕ `0010 0000` = `1110 0001`. Sama dengan D2 semula.

**Penalti penulisan kecil (*small write*) RAID 4/5.** Jika hanya D1 diubah menjadi D1' = `01111100`, paritas baru tidak perlu membaca semua disk:
$P' = P \oplus D1 \oplus D1'$ = `0010 0000` ⊕ `0110 1100` ⊕ `0111 1100` = `0011 0000`.
Namun tetap butuh **2 baca** (D1 lama, P lama) dan **2 tulis** (D1', P'). Pada RAID 4 semua tulis paritas menuju satu disk yang sama (leher botol); RAID 5 menyebarnya. (Semua nilai diverifikasi skrip.)
:::

::: contoh
**Kapasitas efektif** 6 disk × 2 TB:

| Konfigurasi | Kapasitas data | Tahan kerusakan |
|---|---|---|
| RAID 0 | 12 TB | tidak ada (1 disk rusak = semua data hilang) |
| RAID 1 (3 pasang cermin) | 6 TB | 1 disk per pasang |
| RAID 5 | $(6-1)\times2 = 10$ TB | 1 disk |
| RAID 6 | $(6-2)\times2 = 8$ TB | 2 disk |
| RAID 10 (1+0, gabungan cermin dan *striping*) | 6 TB | 1 disk per pasang |

Efisiensi RAID 5 dengan $n$ disk $= (n-1)/n$ (misalnya 4 disk 75%, 8 disk 87,5%); RAID 6 $= (n-2)/n$.
:::

::: peringatan
- Menganggap RAID 0 memberi keamanan data. RAID 0 **tidak** redundan; keandalannya malah turun.
- Menganggap RAID pengganti *backup*. RAID melindungi dari kerusakan disk, bukan dari penghapusan tidak sengaja, virus, atau bencana.
- Lupa bahwa delay rotasi rata-rata adalah **setengah** putaran.
- Satuan: rpm harus diubah ke putaran per detik atau ms per putaran ($60.000/\text{rpm}$ ms).
- Tertukar RAID 4 dan 5: RAID 4 paritas di **satu** disk khusus; RAID 5 paritas **tersebar**.
:::

::: ringkasan
- Disk: platter berlapis magnetik, kepala tulis induktif, kepala baca MR; track, sektor, silinder; CAV vs *multiple zone recording*.
- $T_a = T_s + 1/(2r) + b/(rN)$; akses berurutan jauh lebih cepat daripada acak.
- RAID: satu drive logis, data di-*strip*, redundansi paritas. 0 *striping*; 1 cermin; 2 Hamming; 3 paritas bit; 4 paritas blok di satu disk; 5 paritas tersebar; 6 paritas ganda.
- Paritas = XOR; disk rusak = XOR sisanya; *small write* RAID 4/5 = 2 baca + 2 tulis.
:::

::: latihan
1. Disk: *seek* rata-rata 4 ms, 10.000 rpm, 500 sektor per track. Berkas 2000 sektor disimpan di 4 track bersebelahan. Hitung waktu baca berurutan dan waktu baca bila sektornya tersebar acak.
2. Disk 3 platter (6 permukaan), 60.000 track per permukaan, rata-rata 600 sektor per track, sektor 512 byte. Hitung kapasitas dalam GB dan GiB.
3. Jelaskan perbedaan CAV dan *multiple zone recording* beserta kelebihan dan kekurangannya.
4. Delapan disk 4 TB. Hitung kapasitas efektif untuk RAID 0, RAID 1, RAID 5, dan RAID 6.
5. D0 = `11001010`, D1 = `00110110`, D2 = `10011001`. Hitung *strip* paritas P. Jika disk D1 rusak, tunjukkan cara memulihkannya.
6. Sebuah server basis data banyak melakukan penulisan kecil dan butuh tahan terhadap kerusakan satu disk. Bandingkan RAID 1, RAID 4, dan RAID 5 untuk kasus ini.
:::

# Gambaran Besar Setelah UTS (Sesi 9–15)

Bagian ini cukup dibaca untuk memahami alur; pendalaman dilakukan setelah UTS.

## Sesi 9: Memori eksternal: memori optik dan pita magnetik

**Memori optik** menyimpan data sebagai pola *pit* dan *land* yang dibaca dengan sinar laser: **CD** (≈ 650–700 MB), **DVD** (4,7 GB per lapis), dan **Blu-ray** (25 GB per lapis, laser biru-ungu dengan panjang gelombang lebih pendek sehingga lebih rapat). Varian CD-R/DVD-R (tulis sekali) dan RW (tulis ulang). Berbeda dengan disk magnetik CAV, CD memakai **CLV** (*constant linear velocity*): kecepatan putar berubah agar kecepatan linear konstan, sehingga data tersimpan dalam satu spiral panjang. **Pita magnetik** memakai akses **sekuensial** dengan perekaman serpentin (bolak-balik beberapa track paralel); lambat untuk akses acak tetapi sangat murah per bit, sehingga dipakai untuk *backup* dan arsip (misalnya standar LTO).

**Kaitan:** melengkapi Sesi 5 (metode akses sekuensial, tingkat terbawah hierarki memori) dan Sesi 7 (perbandingan dengan disk magnetik).

## Sesi 10: Input/output: perangkat eksternal dan modul I/O

Perangkat eksternal dibagi menjadi perangkat untuk manusia (keyboard, layar, printer), untuk mesin (sensor, disk), dan komunikasi (jaringan). Perangkat tidak dihubungkan langsung ke bus sistem karena variasinya besar, lajunya jauh berbeda dari CPU, dan formatnya berbeda. Karena itu dipakai **modul I/O** dengan fungsi: kendali dan pewaktuan, komunikasi dengan prosesor (dekode perintah, data, laporan status, pengenalan alamat), komunikasi dengan perangkat, *buffering* data, dan deteksi kesalahan.

**Kaitan:** modul I/O adalah salah satu dari empat komponen struktural (Sesi 1) dan terhubung melalui bus (Sesi 3–4).

## Sesi 11: *Interrupt-driven* I/O, DMA, dan interface eksternal

Tiga teknik I/O: (1) **I/O terprogram**: prosesor terus memeriksa status modul I/O (*polling*), boros waktu prosesor; (2) **I/O berbasis interupsi**: prosesor mengeluarkan perintah lalu mengerjakan hal lain; modul I/O menginterupsi ketika siap (menerapkan siklus interupsi Sesi 3); (3) **DMA** (*direct memory access*): modul DMA memindahkan **blok** data langsung antara I/O dan memori tanpa melewati prosesor; prosesor hanya diinterupsi di akhir blok. DMA "mencuri" siklus bus (*cycle stealing*). Interface eksternal: paralel vs serial, titik-ke-titik vs multipoint, contohnya USB, Thunderbolt, FireWire, dan InfiniBand.

**Kaitan:** langsung memakai konsep interupsi dan jenis transfer I/O ↔ memori (Sesi 3) serta arbitrase bus (Sesi 4).

## Sesi 12: Dukungan sistem operasi: alasan singkat dan penjadwalan

Sistem operasi (SO) adalah program yang mengendalikan eksekusi program aplikasi dan menjadi antarmuka antara aplikasi dan perangkat keras. Tujuannya: **kenyamanan** (memudahkan pemakaian) dan **efisiensi** (memakai sumber daya sebaik mungkin). Evolusi: sistem batch sederhana → **multiprogramming** (beberapa program di memori; saat satu menunggu I/O, prosesor menjalankan yang lain) → *time-sharing*. **Penjadwalan** menentukan proses mana yang mendapat prosesor: jangka panjang (menerima proses baru), jangka menengah (*swapping*), jangka pendek (*dispatcher*, misalnya setiap interupsi timer). Penjadwalan dibutuhkan agar prosesor tidak menganggur saat menunggu I/O yang lambat dan agar semua proses mendapat giliran secara adil.

**Kaitan:** penjadwalan memerlukan interupsi timer dan I/O (Sesi 3) serta perbedaan kecepatan CPU vs I/O (Sesi 2).

## Sesi 13: Dukungan sistem operasi: manajemen memori

Agar banyak proses muat di memori, SO memakai **swapping**, **partisi** (tetap/dinamis), dan **paging**: memori dibagi menjadi *frame* berukuran sama, program dibagi menjadi *page*; tabel page memetakan alamat logis ke alamat fisik. **Memori virtual** (*demand paging*) hanya memuat page yang dibutuhkan, sehingga program boleh lebih besar dari memori fisik. **TLB** (*translation lookaside buffer*) adalah cache khusus untuk entri tabel page. **Segmentasi** membagi program menjadi segmen berukuran bervariasi sesuai struktur logis program.

**Kaitan:** paging dan TLB menerapkan prinsip hierarki memori, lokalitas, dan cache (Sesi 5–6); page disimpan di disk (Sesi 7).

## Sesi 14: Aritmetika komputer: ALU, representasi dan aritmetika integer

ALU menerima operan dari register, melakukan operasi, dan mengatur **flag** (misalnya *overflow*, nol, tanda). Integer bertanda dapat direpresentasikan sebagai **sign-magnitude** atau **komplemen dua** (*two's complement*), yang dipakai hampir semua komputer karena penjumlahan dan pengurangan cukup memakai satu rangkaian penjumlah: $A - B = A + (\overline{B} + 1)$. Contoh 8 bit: $-5$ = komplemen dua dari `00000101` = `11111011`. Perkalian memakai algoritma geser-tambah dan **algoritma Booth**; pembagian memakai geser-kurang berulang.

**Kaitan:** memakai sistem bilangan biner dan gerbang logika (Materi Prasyarat); format integer mesin hipotetis (Sesi 3) adalah sign-magnitude.

## Sesi 15: Aritmetika komputer: representasi dan aritmetika *floating-point*

Bilangan real direpresentasikan sebagai $\pm\, S \times B^{\pm E}$ (tanda, *significand*/mantisa, eksponen). Standar **IEEE 754** mendefinisikan format 32 bit (1 tanda, 8 eksponen bias 127, 23 fraksi) dan 64 bit (1, 11 bias 1023, 52), beserta nilai khusus (nol, tak hingga, NaN, bilangan denormal). Aritmetika: penjumlahan memerlukan penyamaan eksponen, penjumlahan *significand*, normalisasi, dan pembulatan; perkalian menjumlahkan eksponen dan mengalikan *significand*. Muncul masalah *overflow*, *underflow*, dan kesalahan pembulatan.

**Kaitan:** kelanjutan Sesi 14; ukuran kinerja MFLOPS (Sesi 2).

# Persiapan UTS

## Lembar ringkas Sesi 1–7

| Sesi | Inti yang wajib dikuasai |
|---|---|
| 1 | Arsitektur = atribut yang terlihat programmer (set instruksi, tipe data, I/O, pengalamatan); organisasi = unit operasional & interkoneksi yang mewujudkannya (sinyal kendali, antarmuka, teknologi memori). Contoh instruksi perkalian; keluarga System/370 dan x86. Fungsi: olah, simpan, pindah data, kendali. Struktur: CPU, memori utama, I/O, interkoneksi; CPU: CU, ALU, register, interkoneksi internal. |
| 2 | ENIAC (kabel, desimal) → IAS (program tersimpan; MBR, MAR, IR, IBR, PC, AC, MQ) → transistor → IC (System/360, PDP-8) → mikroprosesor → multicore. Hukum Moore. Teknik kinerja: pipelining, prediksi cabang, superskalar, analisis aliran data, eksekusi spekulatif. Keseimbangan kinerja. Pentium (CISC), PowerPC (RISC). |
| 3 | PC, IR, AC, MAR, MBR. Fetch: MAR ← PC; MBR ← M[MAR]; PC ← PC + 1; IR ← MBR. Execute sesuai opcode (1 LOAD, 2 STORE, 5 ADD). Interupsi (program, timer, I/O, hardware failure), siklus interupsi, ISR, prioritas. Bus: data, alamat, kendali. |
| 4 | Hierarki bus, *mezzanine*. Elemen desain: jenis, arbitrase, pewaktuan, lebar, jenis transfer. PCI: sinkron, AD termultipleks, FRAME#/IRDY#/TRDY#/DEVSEL#, REQ#/GNT#. Futurebus+: asinkron, arbitrase terdistribusi, 32–256 bit. |
| 5 | Karakteristik memori; metode akses; hierarki & lokalitas; $T_s$. RAM (DRAM/SRAM), ROM, PROM, EPROM, EEPROM, flash. Keping DRAM, RAS/CAS. Hamming SEC. |
| 6 | Cache: blok, line, tag. Pemetaan langsung/asosiatif/asosiatif set. LRU, FIFO, LFU, acak. Write-through/back. Cache bertingkat. SDRAM, DDR, RDRAM, CDRAM. |
| 7 | Disk: track, sektor, silinder, CAV, *multiple zone*; $T_a$. RAID 0–6, paritas XOR. |

## Tabel rumus dan aturan cepat

| Besaran | Rumus / aturan |
|---|---|
| Jumlah lokasi dari $n$ bit alamat | $2^n$ |
| Periode *clock* | $\tau = 1/f$ |
| CPI rata-rata | $\sum \text{CPI}_i \times p_i$ |
| Waktu eksekusi | $T = I_c \times \text{CPI} / f$ |
| MIPS | $f / (\text{CPI}\times10^6)$ |
| Hukum Amdahl | $1/\big((1-f) + f/N\big)$; maksimum $1/(1-f)$ |
| Instruksi mesin hipotetis | 16 bit = opcode 4 bit (1 hex) + alamat 12 bit (3 hex) |
| Laju bus | lebar (byte) × frekuensi × transfer/siklus |
| Memori dua tingkat | $T_s = T_1 + (1-H)T_2$ |
| Laju transfer memori non-acak | $T_N = T_A + N/R$ |
| Kode Hamming SEC | $2^K - 1 \ge M + K$ |
| Cache: field word | $\log_2(\text{ukuran blok})$ |
| Cache langsung | line $= \log_2(\text{jumlah line})$, tag = sisa; $i = j \bmod m$ |
| Cache $k$-way | set $= \log_2(\text{jumlah line}/k)$, tag = sisa; $i = j \bmod v$ |
| Cache asosiatif penuh | tag = alamat − word |
| Waktu akses disk | $T_a = T_s + 1/(2r) + b/(rN)$; 1 putaran $= 60.000/\text{rpm}$ ms |
| Kapasitas disk | permukaan × track × sektor/track × byte/sektor |
| RAID kapasitas | 0: $n$; 1: $n/2$; 5: $n-1$; 6: $n-2$ (× kapasitas per disk) |
| Paritas RAID | $P = D_0 \oplus D_1 \oplus \dots$; disk hilang = XOR sisanya |

## Strategi menjawab

**Soal esai/konsep.**

1. Mulai dengan **definisi** singkat dan tepat (pakai istilah baku).
2. Beri **penjelasan** dengan bahasa sendiri (apa fungsinya, mengapa perlu).
3. Beri **contoh konkret** (misalnya instruksi perkalian untuk arsitektur vs organisasi).
4. Bila soal meminta "perbedaan", buat **tabel perbandingan** dengan aspek yang sama di kedua sisi (lokasi, kecepatan, kapasitas, biaya, volatilitas, contoh), lalu tutup dengan satu kalimat kesimpulan.
5. Jangan menyalin modul atau jawaban teman; tulis dengan kalimat sendiri.

**Soal penelusuran siklus *fetch–execute*.**

1. Tuliskan **asumsi** (nilai PC awal; arti opcode, terutama bila ada yang ambigu).
2. **Dekode** setiap instruksi: digit pertama opcode, tiga digit berikutnya alamat.
3. Buat **tabel** untuk setiap *fetch* dan *execute*: PC, IR, AC, (MAR, MBR bila diminta), dan isi memori yang berubah.
4. Hitung dalam **heksadesimal** (cek dengan desimal).
5. Tutup dengan **kesimpulan**: nilai akhir apa, disimpan di alamat mana, nilai akhir PC dan AC.

**Soal hitungan (cache, disk, kinerja).** Tulis **diketahui** (dengan satuan), **rumus**, **substitusi**, **hasil + satuan**, lalu interpretasi singkat. Untuk cache, gambarkan kotak field alamat dan periksa bahwa jumlah bitnya sama dengan panjang alamat.

## Soal latihan campuran ala ujian

::: latihan
1. Prosesor model "Lite" dan "Pro" dari satu keluarga dapat menjalankan program yang sama tanpa kompilasi ulang, tetapi model Pro memiliki unit perkalian khusus, cache L2 lebih besar, dan DRAM DDR5, sedangkan Lite melakukan perkalian dengan penjumlahan berulang dan memakai DDR4. Jelaskan, dengan konsep arsitektur dan organisasi, mengapa hal ini mungkin.
2. PC awal = `400`. Memori: `400: 1C00`, `401: 5C01`, `402: 2C02`, `403: 5C02`, `404: 2C03`, `C00: 0009`, `C01: 0016`, `C02: 0000`, `C03: 0000`. Opcode: 1 = LOAD, 2 = STORE, 5 = ADD. Telusuri seluruh siklus dan tentukan isi akhir `C02` dan `C03`.
3. Memori utama 16 MiB (dialamati per byte), cache 32 KiB, blok 8 byte. (a) Tentukan format alamat untuk pemetaan langsung dan 4-way set associative. (b) Uraikan alamat `5C3A1E` menurut kedua format.
4. Cache $T_1 = 2$ ns, memori utama $T_2 = 50$ ns, rasio *hit* 0,9. Hitung waktu akses rata-rata.
5. Disk 5400 rpm, *seek* rata-rata 9 ms, 300 sektor per track. Hitung waktu akses rata-rata untuk membaca satu sektor.
6. Lima disk 4 TB dirangkai sebagai RAID 5, lalu dibandingkan dengan RAID 6. Hitung kapasitas efektif keduanya dan jelaskan kapan RAID 6 lebih tepat.
7. Jelaskan langkah yang dilakukan CPU ketika menerima sinyal interupsi di akhir siklus eksekusi, dan mengapa interupsi meningkatkan efisiensi.
8. Jelaskan perbedaan SRAM dan DRAM, dan mengapa cache memakai SRAM sedangkan memori utama memakai DRAM.
9. Jelaskan dua alasan perlunya hierarki bus, dan beri contoh perangkat yang diletakkan pada bus kecepatan tinggi serta pada bus ekspansi.
10. Mengapa komputer IAS dianggap tonggak penting dibandingkan ENIAC? Sebutkan dua register IAS yang masih kita temui pada model register Sesi 3.
:::

# Kunci Jawaban Latihan

## Materi Prasyarat

1. 203 = `11001011` (biner) = `313` (oktal) = `CB` (hex).
2. `1F4` = $1\times256 + 15\times16 + 4 = 500$.
3. `101 101 110` = `556` oktal; `1 0110 1110` = `16E` hex.
4. `3C + 2E`: $C + E = 12 + 14 = 26 = 16 + 10$ → tulis A simpan 1; $3 + 2 + 1 = 6$. Hasil `6A` = 106 (= 60 + 46).
5. $8\times2^{30} = 8.589.934.592$ byte $= 2^{33}$ → 33 bit alamat.
6. Tabel: (A,B) = (0,0) → 0; (0,1) → $\overline{A}B = 1$; (1,0) → $A\overline{B} = 1$; (1,1) → $AB = 1$. Sama dengan $A + B$.
7. $\tau = 1/(2{,}4\times10^9) \approx 0{,}4167$ ns.

## Sesi 1

1. (a) arsitektur; (b) organisasi; (c) arsitektur; (d) organisasi; (e) arsitektur; (f) organisasi.
2. Agar perangkat lunak yang sudah ada tetap berjalan (kompatibilitas), pengguna dapat memilih model sesuai harga/kinerja dan meningkatkan ke model baru tanpa menulis ulang program; produsen bebas memperbaiki organisasi mengikuti teknologi.
3. Pengolahan (menghitung rumus *spreadsheet*), penyimpanan (menyimpan dokumen), pemindahan (mengunduh berkas, mencetak), kendali (unit kendali menjalankan instruksi aplikasi).
4. Lihat Gambar 4: CPU (kendali dan pengolahan), memori utama (menyimpan program dan data), I/O (pertukaran dengan luar), interkoneksi sistem (komunikasi antar komponen); di dalam CPU: CU, ALU, register, interkoneksi internal.
5. Sistem dipandang sebagai subsistem bertingkat; pada tiap tingkat cukup memahami struktur dan fungsi komponen di tingkat itu. Kompleksitas menjadi terkendali karena perancang dapat fokus pada satu tingkat.

## Sesi 2

1. ENIAC diprogram dengan memasang kabel/sakelar (lama, rawan salah); IAS menyimpan program di memori seperti data, sehingga program dapat diganti dengan memuat isi memori baru. Ini dasar komputer serba guna modern.
2. MAR: alamat memori yang diakses; MBR: data yang dibaca/ditulis; PC: alamat instruksi berikutnya; IR: opcode instruksi yang sedang dieksekusi.
3. CPI $= 0{,}5(1) + 0{,}3(2) + 0{,}2(4) = 1{,}9$; $T = 5\times10^6\times1{,}9/(3\times10^9) \approx 3{,}167$ ms; MIPS $= 3000/1{,}9 \approx 1578{,}9$.
4. $1/(0{,}25 + 0{,}75/6) = 1/0{,}375 \approx 2{,}67$; maksimum $1/0{,}25 = 4$.
5. Prediksi cabang: menebak arah lompatan lalu mengambil instruksi lebih awal; analisis aliran data: menyusun ulang urutan eksekusi berdasarkan ketergantungan data; eksekusi spekulatif: mengeksekusi instruksi sebelum pasti dibutuhkan dan menyimpan hasilnya sementara.
6. Prosesor jauh lebih cepat daripada memori dan I/O sehingga sering menunggu. Solusi: cache bertingkat, DRAM/bus yang lebih lebar, antarmuka DRAM sinkron (SDRAM/DDR), bus berkecepatan tinggi dan hierarki bus.

## Sesi 3

**1.** Dekode: `1B20` LOAD B20; `6B21` SUB B21; `2B22` STORE B22.

| Tahap | PC | IR | AC | M[B20] | M[B21] | M[B22] |
|---|---|---|---|---|---|---|
| awal | 150 | – | – | 0030 | 0012 | 0000 |
| 1 fetch | 151 | 1B20 | – | 0030 | 0012 | 0000 |
| 1 execute (LOAD B20) | 151 | 1B20 | 0030 | 0030 | 0012 | 0000 |
| 2 fetch | 152 | 6B21 | 0030 | 0030 | 0012 | 0000 |
| 2 execute (SUB B21) | 152 | 6B21 | 001E | 0030 | 0012 | 0000 |
| 3 fetch | 153 | 2B22 | 001E | 0030 | 0012 | 0000 |
| 3 execute (STORE B22) | 153 | 2B22 | 001E | 0030 | 0012 | 001E |

Hasil: AC = 30h − 12h = `001E` (48 − 18 = 30 desimal) disimpan di **B22**; PC akhir 153.

2. CPU tidak terhubung langsung ke sel memori; MAR menahan alamat yang dikirim ke bus alamat, MBR menahan data dari/ke bus data. Pada *fetch*: MAR ← PC, memori dibaca ke MBR, lalu MBR disalin ke IR.
3. Opcode 2 (STORE), alamat `F0C`: M[F0C] ← AC. Alamat 12 bit → $2^{12} = 4096$ *word*.
4. 0–4 pengguna; 4–6 printer; 6–10 disk (menyela printer); 10–12 printer; 12–15 komunikasi (menyela printer); 15–19 printer (sisa); 19– pengguna.
5. $2^{24}$ byte = 16 MiB; 32 bit = 4 byte per transfer.
6. Memori → prosesor, prosesor → memori, I/O → prosesor, prosesor → I/O, I/O ↔ memori (DMA, misalnya pengendali disk menyalin blok langsung ke memori).

## Sesi 4

1. Lihat tabel elemen desain. Multipleks: kelebihan saluran lebih sedikit (murah, hemat ruang); kekurangan rangkaian lebih rumit dan kinerja turun karena alamat dan data tidak dapat dikirim bersamaan.
2. $8\times200\times10^6 = 1600$ MB/s; efektif $1600\times4/5 = 1280$ MB/s.
3. Sinkron: kejadian mengikuti *clock* bersama, sederhana, tetapi semua perangkat terikat laju *clock*. Asinkron: jabat tangan, perangkat cepat dan lambat dapat berbagi bus; menguntungkan bila perangkat sangat beragam atau teknologinya berbeda generasi.
4. FRAME# (awal/akhir transaksi, alamat + perintah di AD dan C/BE#) → *turnaround*, IRDY# (master siap) → DEVSEL# (target mengenali alamat) → TRDY# (data valid) → data dibaca → FRAME# dilepas sebelum data terakhir → IRDY#, TRDY#, DEVSEL# dilepas.
5. Bit 3: `1010` dan `1001` menulis 1, `0111` melihat 1 → mundur. Bit 2: keduanya 0. Bit 1: `1010` menulis 1, `1001` menulis 0 dan melihat 1 → mundur. Pemenang `1010`.
6. $8\times985$ MB/s ≈ 7,88 GB/s per arah.

## Sesi 5

1. Sekuensial (pita), langsung (disk magnetik), acak (RAM), asosiatif (cache).
2. $T_s = 3 + 0{,}03\times80 = 5{,}4$ ns; $(1-H)\times80 \le 1 \Rightarrow H \ge 0{,}9875$.
3. Lebih cepat → lebih mahal/bit; lebih besar → lebih murah/bit; lebih besar → lebih lambat. Hierarki menaruh data aktif di tingkat cepat dan kecil; karena lokalitas, sebagian besar akses terlayani di sana, sehingga sistem terasa secepat tingkat atas dengan biaya mendekati tingkat bawah.
4. 16M = $2^{24}$ → 24 bit; larik 4096 × 4096 → 12 pin alamat (baris dan kolom dimultipleks).
5. C8 = 0, C4 = 1, C2 = 1, C1 = 0. Sindrom `0110` = 6 → posisi 6 = **D3**.
6. EPROM: dihapus sinar UV (seluruh keping, dilepas dari rangkaian), untuk firmware jarang berubah; EEPROM: dihapus elektrik per byte, untuk data konfigurasi kecil; flash: dihapus elektrik per blok, rapat dan murah, untuk *flashdisk*, SSD, BIOS/UEFI.

## Sesi 6

1. Alamat $\log_2 4\text{Mi} = 22$ bit; word $\log_2 32 = 5$; line $16384/32 = 512$ → 9 bit. Langsung: tag 8 | line 9 | word 5. 2-way: 256 set → tag 9 | set 8 | word 5. Asosiatif: tag 17 | word 5.
2. `2B6E7` dalam 22 bit = `00 0010 1011 0110 1110 0111`. Langsung: `00001010` | `110110111` | `00111` → tag `0A`, line `1B7` (439), word `07`. 2-way: `000010101` | `10110111` | `00111` → tag `15`, set `B7` (183), word `07`.
3. Langsung (line = blok mod 4): M M M M M M M M M → **0 *hit*** (2, 6, 10 berebut line 2; 3 dan 7 berebut line 3). 2-way LRU (set = blok mod 2): M M H M M M M M H → **2 *hit*** (2, 6, 10 berebut 2 line di set 0). Asosiatif penuh LRU: M M H M H H M M H → **4 *hit***. (H = *hit*, M = *miss*; diverifikasi simulasi.)

4. Write-through menulis ke memori setiap kali (lalu lintas tinggi, memori selalu valid); write-back hanya menandai *dirty* dan menulis saat line diganti. Untuk penulisan berulang ke variabel yang sama, **write-back** jauh lebih hemat.
5. $2666\times8 \approx 21{,}3$ GB/s.
6. SDRAM bertukar data mengikuti *clock* sistem (sinkron), mendukung burst dan multi-bank; DDR SDRAM mentransfer dua kali per siklus (tepi naik dan turun), sehingga lajunya dua kali SDRAM pada *clock* yang sama.

## Sesi 7

1. Putaran 6 ms, delay rotasi 3 ms. Berurutan: $4 + 3 + 6 = 13$ ms (track 1) $+ 3\times(3+6) = 27$ ms → **40 ms**. Acak: $4 + 3 + 6/500 = 7{,}012$ ms per sektor × 2000 = **14.024 ms ≈ 14,0 s**.
2. $6\times60.000\times600\times512 = 110{,}592\times10^9$ byte ≈ 110,59 GB ≈ 103,0 GiB.
3. CAV: kecepatan sudut tetap, jumlah sektor per track sama, pengalamatan sederhana, tetapi track luar boros. *Multiple zone*: zona luar lebih banyak sektor, kapasitas lebih besar, tetapi rangkaian lebih rumit karena laju data berbeda antarzona.
4. RAID 0: 32 TB; RAID 1: 16 TB; RAID 5: 28 TB; RAID 6: 24 TB.
5. P = `11001010` ⊕ `00110110` ⊕ `10011001` = `01100101`. D1 = D0 ⊕ D2 ⊕ P = `00110110`.
6. RAID 1: tulis cepat (cukup tulis ke dua cermin), kapasitas 50%; RAID 4: setiap tulis kecil membebani satu disk paritas (leher botol); RAID 5: paritas tersebar, lebih baik dari RAID 4 tetapi tetap 2 baca + 2 tulis per penulisan kecil. Untuk beban tulis kecil yang berat, RAID 1 (atau RAID 10) biasanya paling cocok; RAID 5 bila kapasitas lebih diutamakan.

## Persiapan UTS (soal campuran)

1. Kedua model memiliki **arsitektur** yang sama (set instruksi, tipe data, pengalamatan sama, termasuk adanya instruksi perkalian), sehingga program kompatibel. Perbedaannya ada pada **organisasi**: cara perkalian diwujudkan (unit khusus vs penjumlahan berulang), ukuran cache, dan teknologi memori. Hasilnya sama, hanya kecepatan dan harga yang berbeda.
2. Penelusuran (diverifikasi simulasi):

| Tahap | PC | IR | AC | M[C00] | M[C01] | M[C02] | M[C03] |
|---|---|---|---|---|---|---|---|
| awal | 400 | – | – | 0009 | 0016 | 0000 | 0000 |
| 1 fetch | 401 | 1C00 | – | 0009 | 0016 | 0000 | 0000 |
| 1 execute (LOAD C00) | 401 | 1C00 | 0009 | 0009 | 0016 | 0000 | 0000 |
| 2 fetch | 402 | 5C01 | 0009 | 0009 | 0016 | 0000 | 0000 |
| 2 execute (ADD C01) | 402 | 5C01 | 001F | 0009 | 0016 | 0000 | 0000 |
| 3 fetch | 403 | 2C02 | 001F | 0009 | 0016 | 0000 | 0000 |
| 3 execute (STORE C02) | 403 | 2C02 | 001F | 0009 | 0016 | 001F | 0000 |
| 4 fetch | 404 | 5C02 | 001F | 0009 | 0016 | 001F | 0000 |
| 4 execute (ADD C02) | 404 | 5C02 | 003E | 0009 | 0016 | 001F | 0000 |
| 5 fetch | 405 | 2C03 | 003E | 0009 | 0016 | 001F | 0000 |
| 5 execute (STORE C03) | 405 | 2C03 | 003E | 0009 | 0016 | 001F | 003E |

Akhir: M[C02] = `001F` (9 + 22 = 31), M[C03] = `003E` (31 + 31 = 62); PC = 405, AC = `003E`.

3. (a) Alamat 24 bit; word 3 bit; line $32768/8 = 4096$ → 12 bit; langsung: tag 9 | line 12 | word 3. 4-way: 1024 set → tag 11 | set 10 | word 3. (b) `5C3A1E` = `0101 1100 0011 1010 0001 1110`. Langsung: tag `0B8`, line `743`, word 6. 4-way: tag `2E1`, set `343`, word 6.
4. $T_s = 2 + 0{,}1\times50 = 7$ ns.
5. Putaran $60.000/5400 = 11{,}11$ ms; $T_a = 9 + 5{,}556 + 11{,}11/300 \approx 14{,}59$ ms.
6. RAID 5: $(5-1)\times4 = 16$ TB, tahan 1 disk rusak. RAID 6: $(5-2)\times4 = 12$ TB, tahan 2 disk rusak; tepat bila disk besar (waktu pembangunan ulang lama sehingga risiko disk kedua rusak tinggi) atau data sangat kritis.
7. Simpan konteks (PC dan register) → PC diisi alamat ISR → jalankan ISR → pulihkan konteks → lanjutkan program. Efisien karena CPU tidak menunggu I/O yang lambat; CPU mengerjakan instruksi lain dan hanya dilayani saat I/O siap.
8. SRAM: flip-flop, cepat, tanpa *refresh*, mahal, kurang rapat; DRAM: kapasitor, perlu *refresh*, lebih lambat, murah dan rapat. Cache kecil dan harus sangat cepat → SRAM; memori utama besar dan harus murah → DRAM.
9. Banyak perangkat pada satu bus → delay propagasi naik dan bus menjadi leher botol. Bus kecepatan tinggi: grafis/video, LAN cepat; bus ekspansi: port serial, modem, perangkat lambat.
10. IAS mewujudkan konsep program tersimpan (program di memori, bukan kabel), dasar arsitektur von Neumann. Register yang masih ada: PC, IR, MAR, MBR, AC.

# Glosarium

| Istilah | Arti |
|---|---|
| AC (*accumulator*) | register penyimpan sementara operan/hasil ALU |
| ALU | unit aritmetika dan logika di dalam CPU |
| Arbitrase bus | cara menentukan modul mana yang boleh memakai bus |
| Arsitektur komputer | atribut sistem yang terlihat programmer dan memengaruhi eksekusi logis program |
| Asosiatif set ($k$-way) | pemetaan cache: blok ke set tertentu, bebas di antara $k$ line dalam set |
| Blok | satuan data yang dipindahkan antara memori utama dan cache (atau dari disk) |
| Bus | jalur komunikasi bersama yang menghubungkan beberapa perangkat |
| Cache | memori kecil cepat (SRAM) berisi salinan sebagian memori utama |
| CAV | *constant angular velocity*; disk berputar dengan kecepatan sudut tetap |
| CPI | rata-rata siklus *clock* per instruksi |
| Delay rotasi | waktu menunggu sektor tujuan lewat di bawah kepala (rata-rata setengah putaran) |
| DDR SDRAM | DRAM sinkron yang mentransfer data pada kedua tepi *clock* |
| DMA | *direct memory access*; transfer I/O ↔ memori tanpa melewati CPU |
| DRAM | RAM dinamis; bit disimpan di kapasitor, perlu *refresh* |
| EEPROM, EPROM | ROM yang dapat dihapus secara elektrik (per byte) atau dengan sinar UV |
| *Fetch* | tahap mengambil instruksi dari memori ke IR |
| Flash | memori nonvolatil yang dihapus elektrik per blok |
| Futurebus+ | standar bus IEEE berbasis asinkron dengan arbitrase terdistribusi |
| Hierarki memori | susunan memori bertingkat dari cepat-mahal-kecil ke lambat-murah-besar |
| *Hit*/*miss* | data ditemukan/tidak ditemukan di cache |
| Hukum Amdahl | batas percepatan akibat bagian program yang tetap serial |
| Hukum Moore | jumlah transistor per keping berlipat dua kira-kira tiap 18–24 bulan |
| Interupsi | sinyal yang menyela urutan eksekusi normal CPU |
| IR | *instruction register*; berisi instruksi yang sedang dieksekusi |
| ISR | *interrupt service routine*; rutin penanganan interupsi |
| Kode Hamming | kode koreksi kesalahan yang menunjukkan posisi bit salah melalui sindrom |
| Lokalitas | kecenderungan akses memori mengelompok (temporal dan spasial) |
| LRU | algoritma penggantian: buang blok yang paling lama tidak dipakai |
| MAR | *memory address register*; alamat memori yang akan diakses |
| MBR | *memory buffer register*; data yang dibaca dari/ditulis ke memori |
| Multiplexed bus | bus yang memakai saluran sama bergantian untuk alamat dan data |
| *Multiple zone recording* | disk dengan zona; track luar berisi lebih banyak sektor |
| Opcode | bagian instruksi yang menyatakan operasi |
| Organisasi komputer | unit operasional dan interkoneksinya yang mewujudkan arsitektur |
| PC | *program counter*; alamat instruksi berikutnya |
| PCI | bus *mezzanine* sinkron 32/64 bit dengan arbitrase terpusat |
| Pemetaan langsung | pemetaan cache: blok $j$ ke line $j \bmod m$ |
| Program tersimpan | konsep von Neumann: instruksi dan data di memori yang sama |
| RAID | larik disk yang dilihat sebagai satu drive logis, dengan *striping* dan redundansi |
| Rasio *hit* ($H$) | proporsi akses yang ditemukan di tingkat memori atas |
| Sektor | satuan data terkecil yang dibaca/ditulis pada track disk |
| *Seek time* | waktu memindahkan lengan kepala ke track tujuan |
| Silinder | kumpulan track pada posisi lengan sama di semua permukaan |
| Sindrom | hasil XOR bit periksa tersimpan dan hasil hitung ulang |
| SRAM | RAM statis berbasis flip-flop; cepat, tanpa *refresh* |
| *Striping* | membagi data menjadi *strip* yang disebar ke beberapa disk |
| Tag | bagian alamat yang disimpan di line cache untuk menandai blok |
| Track | lintasan melingkar konsentris pada permukaan disk |
| Write-back / write-through | kebijakan tulis cache: tunda hingga diganti / tulis langsung ke memori |

# Daftar Pustaka

**Referensi dari RPS**

1. Stallings, W. (2000). *Computer Organization and Architecture: Designing for Performance* (5th ed.). Prentice Hall.
2. Hamacher, V. C., dkk. (1993). *Organisasi Komputer*. Erlangga.
3. Carpinelli, J. D. (2001). *Computer Systems Organization & Architecture*. Addison-Wesley.
4. Deitel, H. M. (1990). *Operating Systems* (2nd ed.). Addison-Wesley.
5. Stallings, W. (2001). *Operating Systems* (4th ed.). Prentice Hall.
6. Samik-Ibrahim, R. (2001). *Ujian Mid Test 2001*. Fakultas Ilmu Komputer, Universitas Indonesia.

**Referensi umum pendukung**

7. Stallings, W. (2019). *Computer Organization and Architecture: Designing for Performance* (11th ed.). Pearson.
8. Patterson, D. A., & Hennessy, J. L. (2020). *Computer Organization and Design: The Hardware/Software Interface* (RISC-V ed., 2nd ed.). Morgan Kaufmann.
9. Tanenbaum, A. S., & Austin, T. (2013). *Structured Computer Organization* (6th ed.). Pearson.
10. Patterson, D. A., Gibson, G., & Katz, R. H. (1988). A Case for Redundant Arrays of Inexpensive Disks (RAID). *Proceedings of ACM SIGMOD*, 109–116.
11. Hamming, R. W. (1950). Error Detecting and Error Correcting Codes. *Bell System Technical Journal*, 29(2), 147–160.
