---
title: "Algoritma dan Pemrograman"
subtitle: "Modul Belajar Bahasa C/C++: Fokus Sesi 1–7 (Bahan UTS) dan Gambaran Sesi 9–15"
matkul: "Mata Kuliah Algoritma & Pemrograman (3 SKS)"
kode: "Kode MK 200301201"
dosen: "Cian Ramadhona Hassolthine, S.Kom., M.Kom"
semester: "Informatika PJJ UNSIA · Semester Ganjil 2026/2027"
sumber: "Disusun berdasarkan RPS mata kuliah"
toc: true
---

<style>
/* penyesuaian tata letak modul ini: kotak dan blok kode panjang boleh terpotong antarhalaman agar tidak ada ruang kosong besar */
.contoh { break-inside: auto; }
pre { break-inside: auto; orphans: 4; widows: 4; font-size: 8.4pt; line-height: 1.3; padding: 6px 9px; margin: 0.5em 0; }
html { font-size: 10.6pt; line-height: 1.45; }
nav#TOC > ul { columns: 2; column-gap: 8mm; font-size: 9.6pt; line-height: 1.35; }
nav#TOC > ul > li { break-inside: avoid-column; }
table { font-size: 9.3pt; } th, td { padding: 3px 6px; }
</style>

# Pendahuluan: Peta Mata Kuliah

## Identitas Mata Kuliah

| Komponen | Keterangan (dari RPS) |
|---|---|
| Program Studi | Informatika |
| Mata Kuliah | Algoritma & Pemrograman |
| Kode Mata Kuliah | 200301201 |
| Semester / Beban | Semester 1 / 3 SKS |
| Ranah Topik | Bahasa Pemrograman |
| Dosen Pengampu (Koordinator) | Cian Ramadhona Hassolthine, S.Kom., M.Kom |
| Media Pembelajaran | Moodle (LMS), LMS edlink |
| Perangkat praktik | Tools berbasis web **cpp.sh** atau berbasis desktop **Dev-C++** |
| Modus | Full Online Learning (asinkron dan sinkron, sebagian dengan video conference) |

**Deskripsi mata kuliah (RPS).** Mata kuliah ini mempelajari dasar pemrograman bahasa C/C++, di antaranya operator logika, perulangan, array, struktur, dan pemrograman berbasis objek.

## Capaian Pembelajaran

**CPL yang dibebankan (ringkas).** Dari sisi pengetahuan, mahasiswa menerapkan konsep dan teori dasar pemrograman dengan bahasa C/C++ untuk memecahkan masalah proses bisnis. Dari sisi keterampilan, mahasiswa mampu membuat program sederhana dalam C/C++ dan menjelaskan perintah-perintah yang dipakai di dalam program. Sikap yang ditekankan: bertanggung jawab atas pekerjaan secara mandiri, mampu bekerja sama dalam tim, dan menjunjung etika akademik.

**CPMK (Capaian Pembelajaran Mata Kuliah).** Mahasiswa mengetahui dan mampu menggunakan dalam program: (1) sejarah, lembar kerja, dan struktur bahasa C/C++; (2) tipe data dan variabel; (3) input dan output; (4) percabangan; (5) perulangan; (6) perulangan bersarang; (7) perintah `continue`, `break`, dan `goto`; (9) fungsi; (10) fungsi rekursif; (11) array; (12–13) pointer dan string; (14) struct; (15) konsep pemrograman berbasis objek. Butir 8 dan 16 adalah UTS dan UAS.

## Rencana 16 Sesi

| Sesi | Topik (materi pembelajaran) | Kemampuan akhir yang diharapkan |
|---|---|---|
| 1 | Sejarah C/C++, lembar kerja C/C++, struktur dasar bahasa C/C++ | Menjelaskan sejarah dan struktur dasar bahasa C/C++ |
| 2 | Tipe data C/C++, variabel, konstanta | Menjelaskan tipe data, variabel, dan konstanta di C/C++ |
| 3 | Operasi input dan operasi output dalam C/C++ | Menjelaskan dan mengimplementasikan input dan output |
| 4 | Struktur kontrol, kondisi `if`, perintah `switch case` | Menjelaskan struktur logika (percabangan) di C++ |
| 5 | Perulangan `while`, `do..while`, `for` | Menjelaskan logika perulangan dan membuat programnya |
| 6 | Perulangan bersarang (*nested loop*) | Menjelaskan logika perulangan bersarang |
| 7 | Perintah `continue`, `break`, `go to` | Menjelaskan logika `continue`, `break`, dan `goto` |
| 8 | **UTS** (materi sesi 1–7) | |
| 9 | Fungsi tanpa parameter, fungsi dengan parameter | Menjelaskan logika fungsi dan membuat program dengan fungsi |
| 10 | Fungsi rekursif | Menjelaskan logika fungsi rekursif |
| 11 | Pengenalan array, array multidimensi, array sebagai parameter | Menjelaskan array dan jenis-jenisnya |
| 12 | Pengenalan struktur fungsi string | Membuat program menggunakan fungsi string |
| 13 | Pengenalan dan penggunaan pointer | Menjelaskan dan membuat program menggunakan pointer |
| 14 | Pengenalan perintah struktur (`struct`) | Menjelaskan dan mengimplementasikan `struct` |
| 15 | Pengenalan OOP, class dan object | Menjelaskan konsep OOP dan mengimplementasikannya |
| 16 | **UAS** (materi sesi 9–15) | |

Seluruh sesi 1–7 berada pada level taksonomi Bloom **C2 (memahami)**: Anda diharapkan mampu *menjelaskan* konsep dan *menunjukkannya* dalam program. Setiap sesi dirancang 2 × 50 menit dengan metode *Blended Learning* (video e-learning, diskusi forum, dan video conference).

## Komponen Penilaian

| Komponen | Bobot | Keterangan (RPS) |
|---|---|---|
| Tugas individu/kelompok | 30% | Minimal 2 tugas: 1 sebelum UTS, 1 sesudah UTS |
| UTS | 30% | Minggu ke-8, materi sesi 1–7 |
| UAS | 30% | Minggu ke-16, materi sesi 9–15 |
| Sikap dan perilaku | 10% | Kehadiran, keaktifan diskusi, etika |

Rubrik nilai huruf di RPS: A (80–100), A- (77–79,99), B+ (74–76,99), B (71–73,99), B- (68–70,99), C+ (64–67,99), C (56–63,99), D (46–55,99), E ($\le$ 45,99).

## Cara Memakai Modul Ini

1. **Mulai dari Materi Prasyarat** bila Anda belum pernah memprogram. Bagian ini menjelaskan cara kerja komputer dan kompilasi, notasi algoritma, sistem bilangan, pembagian bulat dan modulo, logika boolean, serta cara memakai Dev-C++ dan cpp.sh.
2. **Pelajari Sesi 1–7 berurutan.** Setiap sesi dibangun di atas sesi sebelumnya. Ketik ulang (jangan salin-tempel) setiap contoh program, jalankan, lalu cocokkan hasilnya dengan output di modul. Semua program di modul ini ditulis dalam standar **C++98** (aman untuk Dev-C++ versi lama maupun cpp.sh) dan sudah diuji dengan kompilator `g++ -std=c++98 -Wall`; output yang ditampilkan adalah output asli. Pada output, teks yang Anda ketik sebagai input ikut tampil seperti di layar konsol.
3. **Isi tabel tracing sendiri** sebelum melihat tabel di modul. Kemampuan menelusuri nilai variabel baris demi baris adalah kunci memahami percabangan dan perulangan.
4. **Kerjakan kotak Latihan**, lalu cocokkan dengan Kunci Jawaban di akhir modul.
5. **Menjelang UTS**, gunakan bab Persiapan UTS sebagai ringkasan dan bahan latihan campuran.

Arti kotak-kotak di modul: **Materi Prasyarat** (konsep dasar yang perlu diingat), **Contoh**, **Catatan** (informasi tambahan), **Kesalahan Umum** (jebakan yang sering terjadi), **Ringkasan**, dan **Latihan**.

```dot "Gambar 1. Alur keterkaitan materi Algoritma & Pemrograman"
digraph G {
  rankdir=LR; size="6.6,4.2"; nodesep=0.25; ranksep=0.35;
  node [fontname="Liberation Sans", fontsize=10, shape=box, style="rounded,filled", fillcolor="#e6edf5", color="#12355b"];
  edge [color="#555555", arrowsize=0.7];
  P [label="Prasyarat\n(komputer, algoritma,\nbilangan, logika, tools)", fillcolor="#fff8e6"];
  S1 [label="S1 Sejarah &\nstruktur dasar"]; S2 [label="S2 Tipe data,\nvariabel, konstanta"];
  S3 [label="S3 Input &\noutput"]; S4 [label="S4 Percabangan\nif / switch"];
  S5 [label="S5 Perulangan\nwhile / do / for"]; S6 [label="S6 Perulangan\nbersarang"];
  S7 [label="S7 break,\ncontinue, goto"];
  UTS [label="UTS", shape=ellipse, fillcolor="#fdeeee"];
  S9 [label="S9 Fungsi", fillcolor="#f2f4f7"]; S10 [label="S10 Rekursif", fillcolor="#f2f4f7"];
  S11 [label="S11 Array", fillcolor="#f2f4f7"]; S12 [label="S12 String", fillcolor="#f2f4f7"];
  S13 [label="S13 Pointer", fillcolor="#f2f4f7"]; S14 [label="S14 Struct", fillcolor="#f2f4f7"];
  S15 [label="S15 OOP:\nclass & object", fillcolor="#f2f4f7"];
  UAS [label="UAS", shape=ellipse, fillcolor="#fdeeee"];
  P -> S1 -> S2 -> S3 -> S4 -> S5 -> S6 -> S7 -> UTS;
  S4 -> S7 [style=dashed];
  UTS -> S9 -> S10; S9 -> S11 -> S12; S11 -> S13; S12 -> S14 -> S15 -> UAS; S13 -> S14;
  {rank=same; S1; S9}
}
```

Sesi 1–3 membangun "kerangka" program yang berjalan lurus (sekuensial): struktur program, data, serta masukan-keluaran. Sesi 4–7 menambahkan **kendali alur**: memilih (percabangan), mengulang (perulangan), dan melompat (`break`/`continue`/`goto`). Setelah UTS, program mulai dipecah menjadi bagian (fungsi), data mulai dikelompokkan (array, string, struct), dan akhirnya dibungkus dalam objek (OOP).

# Materi Prasyarat

Bab ini merangkum konsep dasar yang dipakai terus-menerus di sesi 1–7. Bila Anda sudah menguasainya, cukup kerjakan latihannya sebagai pemanasan.

## P.1 Cara Kerja Komputer dan Program

Komputer bekerja dengan pola **Input → Proses → Output (IPO)**, ditambah **penyimpanan**:

| Komponen | Fungsi | Contoh |
|---|---|---|
| Perangkat input | Memasukkan data | Keyboard, mouse |
| CPU (prosesor) | Menjalankan instruksi: menghitung, membandingkan, memindah data | Intel Core, AMD Ryzen |
| Memori utama (RAM) | Menyimpan program yang sedang berjalan dan datanya (variabel) | 8 GB RAM |
| Penyimpanan | Menyimpan file secara permanen | SSD, harddisk |
| Perangkat output | Menampilkan hasil | Monitor, printer |

CPU hanya memahami **bahasa mesin**, yaitu deretan kode biner (0 dan 1). Manusia menulis program dalam **bahasa tingkat tinggi** seperti C/C++ yang mudah dibaca. Agar bisa dijalankan, kode sumber (*source code*) harus diterjemahkan. C/C++ memakai **kompilator (compiler)**: seluruh kode diterjemahkan sekaligus menjadi file program yang dapat dieksekusi (di Windows berupa `.exe`).

```dot "Gambar 2. Dari kode sumber menjadi program yang berjalan"
digraph G {
  rankdir=LR; size="6.6,2"; node [fontname="Liberation Sans", fontsize=10, shape=box, style="rounded,filled", fillcolor="#e6edf5"];
  edge [fontname="Liberation Sans", fontsize=9];
  a [label="Kode sumber\nhalo.cpp", shape=note, fillcolor="#fff8e6"];
  b [label="Preprocessor\n(#include)"]; c [label="Compiler\n(cek sintaks,\nterjemahkan)"];
  d [label="Linker\n(gabung pustaka)"]; e [label="Program\nhalo.exe", shape=note, fillcolor="#f0f9f1"];
  f [label="Dijalankan\n(Run)", shape=ellipse];
  a -> b -> c -> d -> e -> f;
}
```

Di Dev-C++ atau cpp.sh, seluruh tahap itu dijalankan otomatis ketika Anda menekan **Compile & Run**. Akibat penting dari proses ini adalah adanya tiga jenis kesalahan:

| Jenis kesalahan | Kapan muncul | Contoh | Ciri |
|---|---|---|---|
| *Syntax/compile error* | Saat kompilasi | Lupa titik koma, salah ketik `cout` | Program tidak jadi; compiler menampilkan pesan error dan nomor baris |
| *Runtime error* | Saat program berjalan | Pembagian bilangan bulat dengan nol | Program berhenti mendadak (crash) |
| *Logic error* | Saat program berjalan | Rumus rata-rata salah | Program berjalan, tetapi hasilnya salah. Paling sulit dicari |

## P.2 Algoritma dan Notasinya

**Algoritma** adalah urutan langkah logis dan terbatas untuk menyelesaikan suatu masalah. **Program** adalah algoritma yang ditulis dalam bahasa pemrograman. Algoritma yang baik memenuhi ciri (menurut Donald Knuth): **berhingga** (pasti berhenti), **jelas/tidak ambigu**, memiliki **nol atau lebih input**, memiliki **minimal satu output**, dan **efektif** (setiap langkah dapat dikerjakan).

Algoritma dapat ditulis dengan tiga notasi:

1. **Kalimat deskriptif (narasi)** — bahasa sehari-hari, langkah bernomor.
2. **Pseudocode** — "kode semu" yang mirip bahasa pemrograman tetapi tidak terikat aturan bahasa tertentu.
3. **Flowchart (diagram alir)** — gambar dengan simbol baku.

| Simbol flowchart | Bentuk | Arti |
|---|---|---|
| Terminator | Oval / elips | Mulai atau selesai |
| Input/Output | Jajar genjang | Membaca input atau menampilkan output |
| Proses | Persegi panjang | Perhitungan, penugasan nilai |
| Keputusan | Belah ketupat | Kondisi dengan cabang Ya/Tidak |
| Garis alir | Panah | Arah urutan langkah |

::: contoh
**Masalah:** menghitung luas dan keliling persegi panjang.

*Narasi:* (1) Mulai. (2) Baca panjang dan lebar. (3) Hitung luas = panjang × lebar. (4) Hitung keliling = 2 × (panjang + lebar). (5) Tampilkan luas dan keliling. (6) Selesai.

*Pseudocode:*

```text
ALGORITMA LuasKelilingPersegiPanjang
DEKLARASI
    panjang, lebar, luas, keliling : real
DESKRIPSI
    read(panjang, lebar)
    luas     <- panjang * lebar
    keliling <- 2 * (panjang + lebar)
    write(luas, keliling)
```
:::

Flowchart algoritma di atas berbentuk lurus (sekuensial). Flowchart di sebelah kanan menambahkan **keputusan** untuk menentukan bilangan genap/ganjil.

```dot "Gambar 3. Flowchart sekuensial (kiri) dan flowchart dengan keputusan (kanan)"
digraph G {
  rankdir=TB; size="6.2,5"; nodesep=0.5; ranksep=0.28;
  node [fontname="Liberation Sans", fontsize=10]; edge [fontname="Liberation Sans", fontsize=9];
  subgraph cluster_a { label=""; color=white;
    a1 [shape=oval, label="Mulai"]; a2 [shape=parallelogram, label="Baca panjang, lebar"];
    a3 [shape=box, label="luas = panjang * lebar\nkeliling = 2*(panjang+lebar)"];
    a4 [shape=parallelogram, label="Tulis luas, keliling"]; a5 [shape=oval, label="Selesai"];
    a1 -> a2 -> a3 -> a4 -> a5; }
  subgraph cluster_b { label=""; color=white;
    b1 [shape=oval, label="Mulai"]; b2 [shape=parallelogram, label="Baca n"];
    b3 [shape=diamond, label="n % 2 == 0 ?"];
    b4 [shape=parallelogram, label="Tulis \"genap\""]; b5 [shape=parallelogram, label="Tulis \"ganjil\""];
    b6 [shape=oval, label="Selesai"];
    b1 -> b2 -> b3; b3 -> b4 [label="Ya"]; b3 -> b5 [label="Tidak"]; b4 -> b6; b5 -> b6; }
}
```

## P.3 Sistem Bilangan

Manusia memakai sistem **desimal** (basis 10, digit 0–9), sedangkan komputer menyimpan data dalam **biner** (basis 2, digit 0 dan 1). Satu digit biner disebut **bit**; 8 bit = 1 **byte**. Sistem **oktal** (basis 8) dan **heksadesimal** (basis 16, digit 0–9 dan A–F) dipakai sebagai cara ringkas menulis biner.

**Nilai posisi.** Digit pada posisi ke-$k$ (dihitung dari kanan mulai 0) bernilai digit $\times$ basis$^k$. Contoh:

$$101101_2 = 1\cdot2^5 + 0\cdot2^4 + 1\cdot2^3 + 1\cdot2^2 + 0\cdot2^1 + 1\cdot2^0 = 32+8+4+1 = 45_{10}$$

**Desimal ke biner:** bagi terus dengan 2, catat sisanya, lalu baca sisa dari bawah ke atas. Perhatikan bahwa cara ini memakai **pembagian bulat** dan **sisa bagi** (modulo) yang akan sering muncul di pemrograman.

| Langkah | Bilangan | Hasil bagi (÷2) | Sisa (%2) |
|---|---|---|---|
| 1 | 45 | 22 | 1 |
| 2 | 22 | 11 | 0 |
| 3 | 11 | 5 | 1 |
| 4 | 5 | 2 | 1 |
| 5 | 2 | 1 | 0 |
| 6 | 1 | 0 | 1 |

Dibaca dari bawah: $45_{10} = 101101_2$. Selain itu, $45_{10} = 55_8 = 2\text{D}_{16}$.

**Kaitannya dengan tipe data.** Dengan $n$ bit dapat dibentuk $2^n$ pola. Tipe `char` (8 bit) dapat menyimpan $2^8 = 256$ nilai; tipe `int` 32 bit dapat menyimpan $2^{32}$ nilai, yaitu dari $-2^{31} = -2.147.483.648$ sampai $2^{31}-1 = 2.147.483.647$. Inilah sebabnya setiap tipe data punya **jangkauan** (sesi 2).

## P.4 Operator Aritmetika, Pembagian Bulat, dan Modulo

| Operator | Arti | Contoh | Hasil |
|---|---|---|---|
| `+` `-` `*` | Tambah, kurang, kali | `7 * 3` | 21 |
| `/` (dua bilangan bulat) | **Pembagian bulat**: bagian desimal dibuang | `17 / 5` | 3 |
| `/` (salah satu real) | Pembagian real | `17.0 / 5` | 3.4 |
| `%` | **Modulo**: sisa pembagian (hanya untuk bilangan bulat) | `17 % 5` | 2 |

Hubungan keduanya untuk bilangan bulat positif $a$ dan $b$: $a = b \times (a / b) + (a \% b)$. Misalnya $17 = 5 \times 3 + 2$.

Kegunaan modulo dan pembagian bulat yang sering muncul:

| Kebutuhan | Ekspresi | Contoh |
|---|---|---|
| Genap/ganjil | `n % 2 == 0` berarti genap | `14 % 2` = 0 → genap |
| Kelipatan $k$ | `n % k == 0` | `21 % 7` = 0 → kelipatan 7 |
| Digit terakhir | `n % 10` | `2753 % 10` = 3 |
| Membuang digit terakhir | `n / 10` | `2753 / 10` = 275 |
| Konversi waktu | `detik / 3600`, `(detik % 3600) / 60`, `detik % 60` | 3725 detik = 1 jam 2 menit 5 detik |

**Prioritas operator** (dari tinggi ke rendah): tanda kurung `( )` → `*`, `/`, `%` → `+`, `-`. Operator dengan prioritas sama dikerjakan dari kiri ke kanan. Contoh: `10 - 4 / 2 * 3` = `10 - (2 * 3)` = 4, sedangkan `(10 - 4) / 2 * 3` = 9.

::: peringatan
- `7 / 2` menghasilkan **3**, bukan 3.5, karena kedua operand bilangan bulat. Tulis `7.0 / 2` atau lakukan konversi tipe bila butuh hasil desimal.
- Pembagian bilangan bulat dengan nol (`x / 0` atau `x % 0`) menyebabkan *runtime error*.
- Untuk bilangan negatif, `-7 / 2` menghasilkan -3 dan `-7 % 2` menghasilkan -1 di g++ (standar C++98 menyerahkan tanda hasilnya kepada kompilator). Karena itu, untuk mengecek ganjil lebih aman memakai `n % 2 != 0` daripada `n % 2 == 1`.
:::

## P.5 Logika Boolean

Nilai **boolean** hanya dua: **benar** (*true*, di C++ ditampilkan sebagai 1) dan **salah** (*false*, ditampilkan 0). Nilai boolean dihasilkan oleh **operator relasional**: `==` (sama dengan), `!=` (tidak sama), `<`, `>`, `<=`, `>=`. Beberapa kondisi digabung dengan **operator logika**:

| $p$ | $q$ | `p && q` (AND) | <code>p &#124;&#124; q</code> (OR) | `!p` (NOT) |
|---|---|---|---|---|
| true | true | true | true | false |
| true | false | false | true | false |
| false | true | false | true | true |
| false | false | false | false | true |

Cara mengingat: **AND** benar hanya jika *semua* benar; **OR** salah hanya jika *semua* salah; **NOT** membalik nilai.

**Hukum De Morgan** berguna untuk membalik kondisi: `!(p && q)` sama dengan `!p || !q`, dan `!(p || q)` sama dengan `!p && !q`. Contoh: "bukan (nilai ≥ 0 dan nilai ≤ 100)" sama dengan "nilai < 0 atau nilai > 100", yaitu kondisi nilai *tidak valid*.

::: contoh
Misalkan `a = 5`, `b = 12`. Evaluasi langkah demi langkah:

- `a > 3 && b < 10` → `true && false` → **false**
- `a > 3 || b < 10` → `true || false` → **true**
- `!(a == 5) || b % 2 == 0` → `!true || true` → `false || true` → **true**
- `a >= 1 && a <= 10` → `true && true` → **true** (cara benar menulis "1 ≤ a ≤ 10")
:::

## P.6 Menyiapkan Alat: Dev-C++ dan cpp.sh

RPS menyebut dua pilihan lembar kerja: **Dev-C++** (aplikasi desktop Windows) dan **cpp.sh** (berbasis web). Keduanya memakai kompilator GCC (g++).

**Dev-C++ (desktop, Windows).**

1. Unduh installer Dev-C++ (versi Orwell 5.11 atau versi Embarcadero yang lebih baru; keduanya sudah termasuk kompilator TDM-GCC). Jalankan installer dan pilih opsi instalasi lengkap (*Full*).
2. Buka Dev-C++, pilih **File → New → Source File** (Ctrl+N).
3. Ketik program, simpan dengan **File → Save** (Ctrl+S) dengan ekstensi **`.cpp`** (misalnya `halo.cpp`). Simpan di folder yang namanya tanpa spasi agar aman.
4. Tekan **F11** (*Compile & Run*). F9 hanya mengompilasi, F10 hanya menjalankan.
5. Jendela konsol hitam muncul menampilkan output dan menunggu input. Setelah program selesai, Dev-C++ menampilkan "Process exited ... Press any key to continue". Bila ada kesalahan, lihat tab **Compiler** di bagian bawah: pesan error menyebutkan nomor baris.
6. (Opsional) Untuk memastikan standar C++98: **Tools → Compiler Options → Settings → Code Generation → Language standard**, pilih ISO C++ 98 atau GNU C++ 98.

**cpp.sh (web).**

1. Buka situs `cpp.sh` di browser (perlu internet, tanpa instalasi).
2. Ketik atau tempel kode pada editor. Bila tersedia pilihan standar, Anda dapat memilih C++98.
3. Klik **Run**. Hasil kompilasi dan output tampil di panel konsol di bawah editor; bila program meminta input, ketikkan pada panel itu lalu tekan Enter.
4. cpp.sh tidak menyimpan file Anda secara permanen; salin kode ke file teks atau ke Dev-C++ bila ingin menyimpannya.

::: catatan
Tampilan menu dapat sedikit berbeda antarversi, tetapi alurnya sama: **tulis → simpan → compile → run → baca output/pesan error**. Saat mengerjakan tugas, biasakan mengambil tangkapan layar (screenshot) yang memuat kode dan output sekaligus.
:::

::: latihan
1. Sebutkan tiga jenis kesalahan program dan beri satu contoh masing-masing.
2. Tulis pseudocode dan gambarkan flowchart untuk menghitung rata-rata tiga nilai ujian.
3. Ubah $77_{10}$ ke biner dan heksadesimal; ubah $110110_2$ ke desimal.
4. Hitung: `29 / 4`, `29 % 4`, `29.0 / 4`, `4 % 9`, `3 + 10 % 4 * 2`.
5. Jika `x = 8` dan `y = 3`, tentukan nilai: `x % y == 2 && y > x`, `!(x < y) || y == 0`, `x / y * y + x % y`.
:::

# Sesi 1: Sejarah, Lembar Kerja, dan Struktur Dasar Bahasa C/C++

::: ringkasan
**Tujuan belajar.** Setelah sesi ini Anda mampu: (1) menjelaskan sejarah singkat bahasa C dan C++; (2) memilih dan memakai lembar kerja (Dev-C++ atau cpp.sh) untuk menulis, mengompilasi, dan menjalankan program; (3) menjelaskan bagian-bagian struktur dasar program C/C++; (4) mengenali dan memperbaiki kesalahan sintaks sederhana.
:::

## 1.1 Sejarah Singkat Bahasa C dan C++

Bahasa C lahir dari kebutuhan menulis sistem operasi yang efisien tetapi tetap mudah dipindahkan (*portable*) ke berbagai mesin.

| Tahun | Peristiwa |
|---|---|
| 1966–1967 | Martin Richards membuat bahasa **BCPL** |
| 1969–1970 | Ken Thompson (Bell Labs) membuat bahasa **B**, turunan BCPL, untuk sistem operasi Unix awal |
| 1972 | **Dennis Ritchie** (Bell Labs) mengembangkan **bahasa C** dari B; tahun 1973 kernel Unix ditulis ulang dengan C |
| 1978 | Buku *The C Programming Language* karya Kernighan & Ritchie ("K&R") menjadi acuan C |
| 1989/1990 | C distandarkan oleh ANSI (C89) lalu ISO (C90); disusul C99, C11, C17, C23 |
| 1979 | **Bjarne Stroustrup** (Bell Labs) mulai mengembangkan "C with Classes", yaitu C yang ditambah konsep kelas (OOP) |
| 1983 | Namanya diganti menjadi **C++**; tanda `++` adalah operator *increment* di C, artinya "C yang ditingkatkan" |
| 1985 | Rilis komersial C++ dan buku *The C++ Programming Language* |
| 1998 | Standar internasional pertama **ISO C++98**; kemudian C++03, C++11, C++14, C++17, C++20, C++23 |

Hubungan keduanya: C++ adalah **pengembangan dari C**. Hampir semua program C juga valid di C++, tetapi C++ menambahkan fitur seperti `cout`/`cin`, tipe `string`, `bool`, *class* dan *object*. Karena itu mata kuliah ini menyebut "C/C++": Anda akan melihat gaya C (`printf`, `scanf`) dan gaya C++ (`cout`, `cin`), dengan gaya C++ sebagai gaya utama.

**Mengapa masih dipelajari?** C/C++ cepat, dekat dengan perangkat keras, dan dipakai untuk sistem operasi, *embedded system* (mikrokontroler), *game engine*, *database*, dan *browser*. Sintaksnya juga menjadi dasar banyak bahasa lain (Java, C#, JavaScript, PHP), sehingga konsep yang dipelajari di sini mudah dibawa ke bahasa lain.

## 1.2 Lembar Kerja C/C++

"Lembar kerja" adalah lingkungan tempat Anda menulis dan menjalankan program. Sebuah **IDE** (*Integrated Development Environment*) menggabungkan editor, kompilator, dan tempat menjalankan program dalam satu aplikasi.

| Aspek | Dev-C++ | cpp.sh |
|---|---|---|
| Jenis | IDE desktop (Windows) | Kompilator daring di browser |
| Instalasi | Perlu diunduh dan dipasang | Tidak perlu |
| Internet | Tidak perlu setelah terpasang | Wajib |
| Menyimpan file | Ya (`.cpp` di komputer) | Tidak permanen |
| Compile & Run | F11 | Tombol **Run** |
| Pesan error | Tab *Compiler* di bawah editor | Panel output |
| Cocok untuk | Latihan rutin, proyek berisi banyak file | Uji cepat, saat di perangkat lain |

Bagian-bagian Dev-C++ yang perlu dikenal: **menu dan toolbar** (File, Edit, Execute), **editor kode** dengan nomor baris, **panel bawah** (tab *Compiler* dan *Compile Log*) untuk pesan kesalahan, serta **jendela konsol** tempat program berjalan.

## 1.3 Struktur Dasar Program C++

Program C++ paling sederhana:

```cpp
// Program pertama: menampilkan salam
#include <iostream>        // 1. direktif preprocessor
using namespace std;       // 2. memakai namespace std

int main()                 // 3. fungsi utama
{                          // 4. awal blok
    cout << "Halo, mahasiswa UNSIA!" << endl;   // 5. pernyataan
    cout << "Selamat belajar C++." << endl;
    return 0;              // 6. program selesai dengan sukses
}                          // 7. akhir blok
```

Output:

```text
Halo, mahasiswa UNSIA!
Selamat belajar C++.
```

Penjelasan tiap bagian:

| Bagian | Fungsi |
|---|---|
| `// ...` dan `/* ... */` | **Komentar**: catatan untuk manusia, diabaikan compiler. `//` untuk satu baris, `/* */` untuk beberapa baris |
| `#include <iostream>` | **Direktif preprocessor**: menyertakan pustaka (*header*) `iostream` yang berisi `cout`, `cin`, `endl` |
| `using namespace std;` | Agar `cout`, `cin`, `endl`, `string` dapat ditulis tanpa awalan `std::` |
| `int main()` | **Fungsi utama**. Eksekusi program selalu dimulai dari `main`. `int` berarti `main` mengembalikan bilangan bulat |
| `{` dan `}` | Membuka dan menutup **blok** (badan fungsi) |
| `cout << ... ;` | **Pernyataan** (*statement*) untuk menampilkan teks. Setiap pernyataan diakhiri titik koma `;` |
| `return 0;` | Mengakhiri `main` dan memberi tahu sistem operasi bahwa program selesai normal |

Tanpa `using namespace std;`, nama-nama dari pustaka standar ditulis lengkap: `std::cout << "Halo" << std::endl;`. Keduanya benar.

**Program yang sama dengan gaya C.** Bahasa C memakai pustaka `stdio.h` dan fungsi `printf`:

```cpp
#include <stdio.h>

int main()
{
    printf("Halo, mahasiswa UNSIA!\n");
    printf("Selamat belajar C.\n");
    return 0;
}
```

```text
Halo, mahasiswa UNSIA!
Selamat belajar C.
```

Kerangka umum program yang akan dipakai sepanjang modul:

```text
#include <...>                 <- pustaka yang dibutuhkan
using namespace std;

int main()
{
    deklarasi variabel          <- data (sesi 2)
    input                       <- cin (sesi 3)
    proses                      <- perhitungan, percabangan, perulangan (sesi 2, 4-7)
    output                      <- cout (sesi 3)
    return 0;
}
```

## 1.4 Aturan Penulisan

1. **Case-sensitive**: huruf besar dan kecil dibedakan. `main`, `Main`, dan `MAIN` adalah nama berbeda; `Cout` tidak dikenal.
2. **Setiap pernyataan diakhiri `;`**. Baris `#include` dan baris `int main()` *bukan* pernyataan sehingga tidak diberi titik koma.
3. **Teks (string) diapit tanda kutip ganda** `"..."`; satu karakter diapit kutip tunggal `'A'`.
4. **Spasi, tab, dan baris kosong bebas**, tetapi gunakan **indentasi** (menjorok 4 spasi) di dalam blok agar mudah dibaca.
5. **Kata kunci** (*keyword*) seperti `int`, `return`, `if`, `for`, `while` sudah dipakai bahasa dan tidak boleh menjadi nama variabel.

## 1.5 Membaca Pesan Kesalahan Kompilasi

Compiler memeriksa sintaks sebelum program jadi. Program berikut sengaja memuat dua kesalahan: titik koma hilang di akhir baris 6 dan `cout` ditulis `Cout` pada baris 7.

```cpp
#include <iostream>
using namespace std;

int main()
{
    cout << "Baris pertama" << endl
    Cout << "Baris kedua" << endl;
    return 0;
}
```

Pesan dari g++ (format `nama_file:baris:kolom: error: ...`):

```text
s1_salah.cpp: In function ‘int main()’:
s1_salah.cpp:6:36: error: expected ‘;’ before ‘Cout’
    6 |     cout << "Baris pertama" << endl
      |                                    ^
      |                                    ;
    7 |     Cout << "Baris kedua" << endl;
      |     ~~~~
```

Cara membacanya: kesalahan "expected ';' before 'Cout'" dilaporkan pada **akhir baris 6** (kolom 36), yaitu baris *sebelum* `Cout`. Jadi, bila compiler menunjuk suatu baris, periksa juga baris di atasnya. Perhatikan pula bahwa kesalahan kedua belum dilaporkan. Setelah titik koma ditambahkan dan program dikompilasi ulang, barulah muncul pesan untuk `Cout`:

```cpp
#include <iostream>
using namespace std;

int main()
{
    cout << "Baris pertama" << endl;
    Cout << "Baris kedua" << endl;
    return 0;
}
```

```text
s1_salah2.cpp: In function ‘int main()’:
s1_salah2.cpp:7:5: error: ‘Cout’ was not declared in this scope
    7 |     Cout << "Baris kedua" << endl;
      |     ^~~~
```

"'Cout' was not declared in this scope" berarti nama `Cout` tidak dikenal (yang benar `cout`). Setelah diganti, program berjalan normal. Strateginya: **perbaiki error pertama, kompilasi ulang, ulangi** sampai bersih, karena satu kesalahan dapat menutupi atau memicu pesan error lain.

::: peringatan
- Lupa `;` di akhir pernyataan, atau sebaliknya menambahkan `;` setelah `int main()`.
- Salah huruf besar/kecil: `Cout`, `Endl`, `Main`.
- Lupa `#include <iostream>` sehingga `cout` "was not declared in this scope".
- Tanda kutip tidak berpasangan: `cout << "Halo;`.
- Kurung kurawal `{ }` tidak berpasangan. Indentasi yang rapi membantu menemukannya.
- Menyimpan file dengan ekstensi `.c` padahal memakai `cout` (fitur C++). Simpan sebagai `.cpp`.
:::

::: ringkasan
- C dibuat Dennis Ritchie (1972) di Bell Labs; C++ dikembangkan Bjarne Stroustrup (1979, nama C++ sejak 1983) sebagai C yang ditambah kelas.
- Lembar kerja: Dev-C++ (desktop, F11 untuk compile & run) atau cpp.sh (web, tombol Run).
- Struktur dasar: `#include` → `using namespace std;` → `int main() { ... return 0; }`. Setiap pernyataan diakhiri `;`.
- C++ case-sensitive. Pesan error menyebut baris dan kolom; periksa juga baris sebelumnya.
:::

::: latihan
1. Jelaskan hubungan antara bahasa B, C, dan C++ beserta tokoh pembuatnya.
2. Apa fungsi `#include <iostream>` dan `using namespace std;`? Tulis ulang baris `cout << "Hai" << endl;` tanpa `using namespace std;`.
3. Sebutkan dua kelebihan Dev-C++ dibanding cpp.sh dan satu kelebihan cpp.sh dibanding Dev-C++.
4. Temukan dan perbaiki semua kesalahan berikut:
   ```text
   #include <iostream>
   using namespace std
   int main();
   {
       cout << "Belajar C++ << endl;
       return 0;
   ```
5. Buat program yang menampilkan nama mata kuliah, kode mata kuliah, dan jumlah SKS dalam tiga baris, dengan garis pembatas `-` di atas dan di bawahnya.
:::

# Sesi 2: Tipe Data, Variabel, dan Konstanta

::: ringkasan
**Tujuan belajar.** Setelah sesi ini Anda mampu: (1) menjelaskan tipe-tipe data dasar C/C++ beserta ukuran dan jangkauannya; (2) mendeklarasikan, menginisialisasi, dan mengubah nilai variabel; (3) membedakan variabel dan konstanta (`const`, `#define`, literal); (4) memakai operator aritmetika, penugasan, dan konversi tipe dengan benar.
:::

## 2.1 Variabel

**Variabel** adalah nama untuk sebuah lokasi di memori yang menyimpan nilai, dan nilainya **dapat berubah** selama program berjalan. Bayangkan variabel sebagai kotak berlabel: labelnya adalah *nama variabel*, ukuran dan jenis isinya ditentukan oleh *tipe data*, dan isinya adalah *nilai*.

```cpp
int umur;               // deklarasi: memesan kotak bernama umur bertipe int
umur = 19;              // penugasan (assignment): mengisi kotak dengan 19
int sks = 3;            // deklarasi sekaligus inisialisasi
double ipk = 3.45, target = 3.75;   // beberapa variabel sekaligus
umur = umur + 1;        // nilai lama dibaca (19), ditambah 1, disimpan lagi (20)
```

Tanda `=` di C/C++ berarti **"isi dengan"**, bukan "sama dengan". Pernyataan `umur = umur + 1;` dibaca: ambil nilai `umur`, tambah 1, simpan hasilnya ke `umur`.

**Aturan nama (identifier):**

| Aturan | Benar | Salah |
|---|---|---|
| Diawali huruf atau garis bawah `_` | `nilai`, `_total` | `1nilai` |
| Hanya huruf, angka, dan `_` (tanpa spasi atau simbol) | `nilai_akhir`, `nilaiAkhir` | `nilai akhir`, `nilai-akhir`, `harga$` |
| Bukan kata kunci | `jumlah` | `int`, `return`, `for` |
| Case-sensitive | `Total` dan `total` berbeda | |

Gunakan nama yang bermakna (`totalHarga`, bukan `x`) kecuali untuk penghitung perulangan (`i`, `j`).

## 2.2 Tipe Data Dasar

| Tipe | Isi | Contoh literal | Ukuran umum |
|---|---|---|---|
| `int` | Bilangan bulat | `25`, `-7` | 4 byte |
| `short` / `long` | Bilangan bulat lebih kecil / lebih besar | `100L` | 2 / 4 atau 8 byte |
| `float` | Bilangan real, presisi tunggal (±7 digit) | `3.14f` | 4 byte |
| `double` | Bilangan real, presisi ganda (±15 digit) | `3.14159`, `2.5e3` | 8 byte |
| `char` | Satu karakter (disimpan sebagai kode ASCII) | `'A'`, `'7'`, `'\n'` | 1 byte |
| `bool` | Nilai logika | `true`, `false` | 1 byte |
| `string` | Teks (deretan karakter), dari pustaka `<string>` | `"Jakarta"` | bervariasi |

Kata `unsigned` di depan tipe bulat (misalnya `unsigned int`) membuat variabel hanya menyimpan bilangan **tidak negatif** sehingga batas atasnya dua kali lebih besar.

Ukuran tipe dapat diperiksa dengan operator `sizeof`, dan batasnya dengan pustaka `<climits>`:

```cpp
#include <iostream>
#include <climits>
using namespace std;

int main()
{
    cout << "Ukuran char   : " << sizeof(char)   << " byte" << endl;
    cout << "Ukuran bool   : " << sizeof(bool)   << " byte" << endl;
    cout << "Ukuran short  : " << sizeof(short)  << " byte" << endl;
    cout << "Ukuran int    : " << sizeof(int)    << " byte" << endl;
    cout << "Ukuran float  : " << sizeof(float)  << " byte" << endl;
    cout << "Ukuran double : " << sizeof(double) << " byte" << endl;
    cout << "Jangkauan int : " << INT_MIN << " s.d. " << INT_MAX << endl;
    cout << "Jangkauan char: " << CHAR_MIN << " s.d. " << CHAR_MAX << endl;
    return 0;
}
```

```text
Ukuran char   : 1 byte
Ukuran bool   : 1 byte
Ukuran short  : 2 byte
Ukuran int    : 4 byte
Ukuran float  : 4 byte
Ukuran double : 8 byte
Jangkauan int : -2147483648 s.d. 2147483647
Jangkauan char: -128 s.d. 127
```

::: catatan
Ukuran `long` berbeda antarsistem: 4 byte di Windows (Dev-C++) dan 8 byte di Linux 64-bit. Karena itu modul ini cukup memakai `int` untuk bilangan bulat dan `double` untuk bilangan real. Bila nilai melebihi jangkauan tipe (misalnya `int` diisi lebih dari 2.147.483.647), terjadi **overflow** dan hasilnya tidak dapat dipercaya.
:::

**Tipe `char` adalah bilangan kecil.** Karakter disimpan sebagai kode ASCII: `'A'` = 65, `'a'` = 97, `'0'` = 48. Karena itu karakter dapat dijumlahkan:

```cpp
#include <iostream>
using namespace std;

int main()
{
    char huruf = 'A';
    int kode = huruf;                 // char -> int: kode ASCII
    char berikut = huruf + 2;         // 65 + 2 = 67 = 'C'
    char kecil = huruf + ('a' - 'A'); // selisih huruf kecil dan besar = 32
    bool lulus = true;

    cout << "huruf   = " << huruf << ", kodenya " << kode << endl;
    cout << "berikut = " << berikut << endl;
    cout << "kecil   = " << kecil << endl;
    cout << "lulus   = " << lulus << endl;   // bool tampil sebagai 1/0
    return 0;
}
```

```text
huruf   = A, kodenya 65
berikut = C
kecil   = a
lulus   = 1
```

## 2.3 Konstanta

**Konstanta** adalah nilai yang **tidak dapat diubah** selama program berjalan. Ada tiga bentuk:

1. **Literal**: nilai yang ditulis langsung, seperti `100`, `3.14`, `'Y'`, `"Halo"`.
2. **Konstanta bernama dengan `const`**: `const double PI = 3.14159;`. Bertipe jelas, dan compiler menolak bila nilainya diubah.
3. **Makro `#define`**: `#define MAKS_SKS 24` (tanpa `=` dan tanpa `;`). Sebelum kompilasi, preprocessor mengganti setiap teks `MAKS_SKS` dengan `24`.

Konvensi: nama konstanta ditulis huruf besar. Konstanta membuat program mudah diubah: bila tarif berubah, cukup ganti di satu tempat.

**Karakter escape** adalah literal karakter khusus yang diawali `\`:

| Escape | Arti | Escape | Arti |
|---|---|---|---|
| `\n` | Baris baru | `\"` | Tanda kutip ganda |
| `\t` | Tab | `\'` | Tanda kutip tunggal |
| `\\` | Garis miring terbalik | `\a` | Bunyi beep |

::: contoh
Program menghitung luas dan keliling lingkaran memakai konstanta `const` dan `#define`.

```cpp
#include <iostream>
using namespace std;

#define JUDUL "== Lingkaran =="
const double PI = 3.14159;

int main()
{
    double r = 7.0;
    double luas = PI * r * r;
    double keliling = 2 * PI * r;

    cout << JUDUL << endl;
    cout << "Jari-jari\t: " << r << endl;
    cout << "Luas\t\t: " << luas << endl;
    cout << "Keliling\t: " << keliling << endl;
    // PI = 3.14;  <- jika baris ini diaktifkan: error, PI konstanta
    return 0;
}
```

```text
== Lingkaran ==
Jari-jari	: 7
Luas		: 153.938
Keliling	: 43.9823
```

Perhitungan: $3{,}14159 \times 7 \times 7 = 153{,}93791$, ditampilkan `153.938` karena `cout` secara bawaan menampilkan 6 digit penting (sesi 3 membahas cara mengatur jumlah desimal).
:::

## 2.4 Operator

**Operator aritmetika:** `+`, `-`, `*`, `/`, `%` (lihat Prasyarat P.4). Ingat: `/` pada dua bilangan bulat adalah pembagian bulat, dan `%` hanya untuk bilangan bulat.

**Operator penugasan majemuk** menyingkat `x = x op nilai`:

| Bentuk singkat | Sama dengan | Jika `x = 10`, hasil `x` |
|---|---|---|
| `x += 3;` | `x = x + 3;` | 13 |
| `x -= 3;` | `x = x - 3;` | 7 |
| `x *= 3;` | `x = x * 3;` | 30 |
| `x /= 3;` | `x = x / 3;` | 3 |
| `x %= 3;` | `x = x % 3;` | 1 |

**Increment `++` dan decrement `--`** menambah/mengurangi 1. Bentuk *prefix* (`++x`) menaikkan dulu lalu nilainya dipakai; bentuk *postfix* (`x++`) memakai nilai lama dulu, baru menaikkan.

```cpp
#include <iostream>
using namespace std;

int main()
{
    int a = 5, b = 5, hasil1, hasil2;
    hasil1 = a++;     // hasil1 = 5, lalu a menjadi 6
    hasil2 = ++b;     // b menjadi 6, lalu hasil2 = 6
    cout << "a = " << a << ", hasil1 = " << hasil1 << endl;
    cout << "b = " << b << ", hasil2 = " << hasil2 << endl;

    int x = 10;
    x += 4;   x *= 2;   x %= 5;   // 14 -> 28 -> 3
    cout << "x = " << x << endl;
    return 0;
}
```

```text
a = 6, hasil1 = 5
b = 6, hasil2 = 6
x = 3
```

## 2.5 Konversi Tipe (Casting)

Saat tipe berbeda bertemu dalam satu ekspresi, C++ melakukan **konversi otomatis (implisit)** ke tipe yang "lebih lebar": `int` bertemu `double` menjadi `double`. Sebaliknya, menyimpan nilai `double` ke variabel `int` **membuang bagian desimal** (bukan membulatkan). Konversi juga dapat dipaksa secara **eksplisit**: `(double) x` (gaya C) atau `static_cast<double>(x)` (gaya C++).

```cpp
#include <iostream>
using namespace std;

int main()
{
    int total = 17, banyak = 4;

    double r1 = total / banyak;                       // pembagian bulat dulu: 4
    double r2 = (double) total / banyak;              // 17.0 / 4 = 4.25
    double r3 = static_cast<double>(total) / banyak;  // sama dengan r2
    double r4 = (double) (total / banyak);            // terlambat: 4

    int potong = 9.87;                                // desimal dibuang: 9
    int bulat = (int) (9.87 + 0.5);                   // trik pembulatan: 10

    cout << "r1 = " << r1 << endl;
    cout << "r2 = " << r2 << endl;
    cout << "r3 = " << r3 << endl;
    cout << "r4 = " << r4 << endl;
    cout << "potong = " << potong << ", bulat = " << bulat << endl;
    return 0;
}
```

Baris `int potong = 9.87;` dapat memicu peringatan di sebagian kompilator; di sini sengaja ditulis untuk menunjukkan efeknya. Output:

```text
r1 = 4
r2 = 4.25
r3 = 4.25
r4 = 4
potong = 9, bulat = 10
```

Perhatikan `r1` dan `r4`: meskipun variabelnya `double`, hasilnya tetap 4 karena pembagian bulat **sudah terjadi** sebelum hasilnya dikonversi. Konversi harus dilakukan **pada operand**, sebelum pembagian.

::: contoh
**Konversi detik ke jam, menit, detik** memakai pembagian bulat dan modulo.

```cpp
#include <iostream>
using namespace std;

int main()
{
    int total = 9876;               // lama video dalam detik
    int jam   = total / 3600;       // 9876 / 3600 = 2
    int sisa  = total % 3600;       // 9876 % 3600 = 2676
    int menit = sisa / 60;          // 2676 / 60 = 44
    int detik = sisa % 60;          // 2676 % 60 = 36

    cout << total << " detik = " << jam << " jam " << menit
         << " menit " << detik << " detik" << endl;
    return 0;
}
```

```text
9876 detik = 2 jam 44 menit 36 detik
```

Cek balik: $2 \times 3600 + 44 \times 60 + 36 = 7200 + 2640 + 36 = 9876$.
:::

::: peringatan
- Memakai variabel **sebelum diberi nilai**: `int jumlah; jumlah = jumlah + 5;` hasilnya acak (sampah memori). Biasakan inisialisasi, misalnya `int jumlah = 0;`.
- Menghitung rata-rata dengan `int`: `(80 + 85 + 90) / 3` benar kebetulan, tetapi `(80 + 85 + 92) / 3` menghasilkan 85, bukan 85.67. Pakai `double` atau `/ 3.0`.
- Menulis `const double PI = 3.14;` lalu mencoba `PI = 3.1416;` → error kompilasi.
- Memberi `;` atau `=` pada `#define`: `#define PI = 3.14;` membuat setiap `PI` diganti `= 3.14;`.
- Tertukar `'A'` (char) dan `"A"` (string), atau memakai koma sebagai pemisah desimal (`3,14`). Di C++ pemisah desimal adalah **titik**.
:::

::: ringkasan
- Variabel = lokasi memori bernama yang nilainya dapat berubah; harus dideklarasikan dengan tipe sebelum dipakai.
- Tipe dasar: `int`, `double`/`float`, `char`, `bool`, dan `string` (pustaka `<string>`).
- Konstanta: literal, `const tipe NAMA = nilai;`, `#define NAMA nilai`.
- `x++` vs `++x`: nilai lama vs nilai baru. `+=`, `-=`, `*=`, `/=`, `%=` menyingkat penugasan.
- Konversi dilakukan pada operand sebelum operasi: `(double) a / b`.
:::

::: latihan
1. Tentukan tipe data yang paling tepat untuk: jumlah mahasiswa, IPK, golongan darah (A/B/O), status aktif, nama kota, harga barang dalam rupiah.
2. Mana nama variabel yang tidak sah dan mengapa: `nilai2`, `2nilai`, `nilai_UTS`, `total harga`, `float`, `_jumlah`, `harga-satuan`.
3. Tentukan nilai akhir `a`, `b`, dan `c` setelah kode berikut dijalankan: `int a = 4, b, c; b = a++ * 2; c = --a + b; a += c % 4;`
4. Diketahui `int p = 22, q = 8;`. Tentukan nilai `p / q`, `p % q`, `(double) p / q`, `(double)(p / q)`, dan `p / (double) q`.
5. Buat program yang mengubah jumlah hari (misalnya 400 hari) menjadi tahun, minggu, dan hari (anggap 1 tahun = 365 hari, 1 minggu = 7 hari).
6. Jelaskan perbedaan `const` dan `#define` dalam dua kalimat.
:::

# Sesi 3: Operasi Input dan Output

::: ringkasan
**Tujuan belajar.** Setelah sesi ini Anda mampu: (1) menjelaskan konsep *stream* input/output di C++; (2) menampilkan data dengan `cout` dan mengatur formatnya (`endl`, `setw`, `setprecision`, `fixed`); (3) membaca data dengan `cin` dan `getline`, termasuk mengatasi masalah sisa Enter; (4) mengenali gaya I/O bahasa C (`printf`, `scanf`); (5) merancang program dengan pola Input–Proses–Output.
:::

## 3.1 Konsep Stream

C++ memandang input dan output sebagai **aliran (stream)** karakter. Dari pustaka `<iostream>`:

| Objek | Arah | Operator | Perangkat bawaan |
|---|---|---|---|
| `cout` (*console output*) | Program → layar | `<<` (*insertion*) | Monitor |
| `cin` (*console input*) | Keyboard → program | `>>` (*extraction*) | Keyboard |

Arah panah membantu mengingat: `cout << x` berarti "kirim `x` ke layar", `cin >> x` berarti "ambil data dari keyboard, masukkan ke `x`".

## 3.2 Output dengan `cout`

Beberapa data dapat dirangkai dalam satu pernyataan, termasuk hasil ekspresi:

```cpp
cout << "SKS: " << sks << ", IPK: " << ipk << endl;
cout << "Bobot SKS x IPK = " << sks * ipk << "\n";
```

**`endl` vs `"\n"`.** Keduanya membuat baris baru. Bedanya, `endl` juga **mengosongkan (flush) buffer output** sehingga teks dijamin langsung tampil di layar. `"\n"` (atau `'\n'`) hanya menambahkan karakter baris baru; teks dapat tertahan sebentar di buffer. Untuk program latihan hasilnya terlihat sama; `endl` berguna bila output harus segera tampil, sedangkan `"\n"` sedikit lebih cepat untuk output yang sangat banyak.

**Mengatur format dengan `<iomanip>`:**

| Manipulator | Fungsi | Contoh |
|---|---|---|
| `fixed` + `setprecision(n)` | Tampilkan tepat $n$ angka di belakang koma | `fixed << setprecision(2) << 3.14159` → `3.14` |
| `setprecision(n)` saja | Tampilkan $n$ digit penting | `setprecision(3) << 3.14159` → `3.14` |
| `setw(n)` | Lebar kolom $n$ karakter untuk data **berikutnya saja** | `setw(6) << 42` → `    42` |
| `left` / `right` | Rata kiri / kanan di dalam kolom | `left << setw(6) << 42` → `42    ` |
| `setfill(c)` | Karakter pengisi kolom (bawaan spasi) | `setfill('0') << setw(4) << 7` → `0007` |

`fixed`, `setprecision`, `left`/`right`, dan `setfill` berlaku **terus** sampai diubah; `setw` hanya berlaku untuk satu data setelahnya.

```cpp
#include <iostream>
#include <iomanip>
using namespace std;

int main()
{
    double x = 1234.56789;
    cout << "Bawaan        : " << x << endl;
    cout << "setprecision 3: " << setprecision(3) << x << endl;
    cout << fixed;
    cout << "fixed, 2 desimal: " << setprecision(2) << x << endl;
    cout << "fixed, 0 desimal: " << setprecision(0) << x << endl;

    cout << "[" << setw(8) << 42 << "]" << endl;
    cout << "[" << left << setw(8) << 42 << "]" << right << endl;
    cout << "[" << setfill('0') << setw(5) << 7 << "]" << setfill(' ') << endl;
    return 0;
}
```

```text
Bawaan        : 1234.57
setprecision 3: 1.23e+03
fixed, 2 desimal: 1234.57
fixed, 0 desimal: 1235
[      42]
[42      ]
[00007]
```

Amati tiga hal: (1) secara bawaan `cout` menampilkan 6 digit penting (1234.57); (2) `setprecision(3)` tanpa `fixed` hanya menyisakan 3 digit penting, sehingga 1234.56789 terpaksa ditulis dalam notasi ilmiah `1.23e+03` ($1{,}23 \times 10^3$); (3) dengan `fixed`, angka presisi berarti jumlah desimal, dan `setprecision(0)` membulatkan menjadi 1235. Karena itu, untuk menampilkan uang atau nilai, **selalu pasangkan `fixed` dengan `setprecision`**.

## 3.3 Input dengan `cin`

`cin >>` membaca data sesuai tipe variabel tujuan dan **berhenti pada spasi, tab, atau Enter** (*whitespace*). Spasi atau Enter di depan data dilewati. Beberapa nilai dapat dibaca sekaligus dan boleh dipisah spasi atau Enter.

```cpp
#include <iostream>
using namespace std;

int main()
{
    int panjang, lebar;
    cout << "Masukkan panjang dan lebar (pisahkan spasi): ";
    cin >> panjang >> lebar;
    cout << "Luas = " << panjang * lebar << endl;
    return 0;
}
```

```text
Masukkan panjang dan lebar (pisahkan spasi): 12 7
Luas = 84
```

**Masalah 1: `cin >>` tidak bisa membaca teks yang mengandung spasi.** Program berikut meminta judul buku lalu nama penulis:

```cpp
#include <iostream>
#include <string>
using namespace std;

int main()
{
    string judul, penulis;
    cout << "Judul buku : ";
    cin >> judul;
    cout << "Penulis    : ";
    cin >> penulis;
    cout << "Judul = [" << judul << "], penulis = [" << penulis << "]" << endl;
    return 0;
}
```

Pengguna mengetik `Laskar Pelangi` lalu Enter:

```text
Judul buku : Laskar Pelangi
Penulis    : Judul = [Laskar], penulis = [Pelangi]
```

`cin >> judul` hanya mengambil `Laskar`; kata `Pelangi` masih tertinggal di buffer dan langsung diambil oleh `cin >> penulis` **tanpa menunggu** pengguna mengetik.

**Solusi: `getline(cin, variabel)`** membaca **satu baris penuh** termasuk spasi, sampai tombol Enter. Karakter Enter (`'\n'`) dibuang dan tidak ikut disimpan. Variabel tujuannya harus bertipe `string` (perlu `#include <string>`).

**Masalah 2: `getline` setelah `cin >>` terlewati.** Ketika Anda mengetik `3` lalu Enter, `cin >> jumlah` mengambil `3`, tetapi karakter Enter **tetap tertinggal** di buffer. `getline` berikutnya langsung menemukan Enter itu dan mengembalikan baris kosong.

```cpp
#include <iostream>
#include <string>
using namespace std;

int main()
{
    int jumlah;
    string favorit;
    cout << "Jumlah buku dibaca bulan ini: ";
    cin >> jumlah;
    cout << "Judul favorit: ";
    getline(cin, favorit);          // langsung terbaca sisa Enter!
    cout << jumlah << " buku, favorit [" << favorit << "]" << endl;
    return 0;
}
```

```text
Jumlah buku dibaca bulan ini: 3
Judul favorit: 3 buku, favorit []
```

Pengguna belum sempat mengetik judul, tetapi program sudah selesai dan `favorit` kosong. **Perbaikannya:** buang sisa baris dengan `cin.ignore(...)` sebelum `getline`.

```cpp
#include <iostream>
#include <string>
using namespace std;

int main()
{
    int jumlah;
    string favorit;
    cout << "Jumlah buku dibaca bulan ini: ";
    cin >> jumlah;
    cin.ignore(1000, '\n');         // buang sisa baris (termasuk Enter)
    cout << "Judul favorit: ";
    getline(cin, favorit);
    cout << jumlah << " buku, favorit [" << favorit << "]" << endl;
    return 0;
}
```

```text
Jumlah buku dibaca bulan ini: 3
Judul favorit: Laskar Pelangi
3 buku, favorit [Laskar Pelangi]
```

`cin.ignore(1000, '\n')` artinya: buang paling banyak 1000 karakter, atau sampai bertemu `'\n'` (yang ikut dibuang). Alternatif lain: `getline(cin >> ws, favorit);` (`ws` melewati semua whitespace di depan). Aturan praktis: **pakai `cin.ignore` setiap kali beralih dari `cin >>` ke `getline`**. Sebaliknya, dari `getline` ke `cin >>` tidak perlu, karena `getline` sudah membuang Enter-nya sendiri.

| Aspek | `cin >> x` | `getline(cin, s)` |
|---|---|---|
| Tipe tujuan | Semua tipe dasar (`int`, `double`, `char`, `string`, ...) | `string` |
| Berhenti pada | Spasi, tab, atau Enter | Enter saja |
| Whitespace di depan | Dilewati | Ikut dibaca |
| Karakter Enter | **Tertinggal** di buffer | Dibuang |
| Cocok untuk | Angka, satu kata | Nama lengkap, alamat, kalimat |

## 3.4 Input-Output Gaya C: `printf` dan `scanf`

Pustaka `<stdio.h>` (di C++ ditulis `<cstdio>`) menyediakan `printf` untuk output dan `scanf` untuk input. Keduanya memakai **penentu format**:

| Penentu | Tipe | Penentu | Tipe |
|---|---|---|---|
| `%d` | `int` | `%c` | `char` |
| `%f` | `float`/`double` (printf); `float` (scanf) | `%s` | teks (array char), satu kata |
| `%lf` | `double` pada `scanf` | `%.2f` | real dengan 2 desimal |
| `%5d` | `int` lebar 5 kolom | `%%` | tanda persen |

```cpp
#include <stdio.h>

int main()
{
    int jumlah;
    double harga;
    printf("Jumlah barang : ");
    scanf("%d", &jumlah);          /* & = alamat variabel, wajib di scanf */
    printf("Harga satuan  : ");
    scanf("%lf", &harga);
    printf("Total bayar   : Rp %.2f\n", jumlah * harga);
    printf("Diskon member : %d%%\n", 5);
    return 0;
}
```

```text
Jumlah barang : 4
Harga satuan  : 12500
Total bayar   : Rp 50000.00
Diskon member : 5%
```

Dalam modul ini gaya C++ (`cout`/`cin`) dipakai sebagai gaya utama karena lebih aman: tidak perlu `&` dan tidak perlu mencocokkan penentu format dengan tipe. Hindari mencampur `printf` dan `cout` dalam satu program agar urutan output tidak membingungkan.

## 3.5 Merancang Program: Pola Input–Proses–Output

Sebelum menulis kode, tuliskan dahulu tabel IPO. Contoh untuk program kasir sederhana:

| Input | Proses | Output |
|---|---|---|
| Nama barang (boleh berspasi), harga satuan, jumlah beli | subtotal = harga × jumlah; biaya layanan = 5% × subtotal; total = subtotal + biaya layanan | Struk berisi nama barang, jumlah, subtotal, biaya layanan, total |

::: contoh
```cpp
#include <iostream>
#include <iomanip>
#include <string>
using namespace std;

int main()
{
    const double TARIF_LAYANAN = 0.05;   // 5%
    string nama;
    int harga, jumlah;

    // INPUT
    cout << "Nama barang  : ";
    getline(cin, nama);
    cout << "Harga satuan : ";
    cin >> harga;
    cout << "Jumlah beli  : ";
    cin >> jumlah;

    // PROSES
    int subtotal = harga * jumlah;
    double layanan = subtotal * TARIF_LAYANAN;
    double total = subtotal + layanan;

    // OUTPUT
    cout << fixed << setprecision(2);
    cout << "\n----------- STRUK -----------" << endl;
    cout << left << setw(14) << "Barang"   << ": " << nama << endl;
    cout << left << setw(14) << "Jumlah"   << ": " << jumlah << " x " << harga << endl;
    cout << left << setw(14) << "Subtotal" << ": " << right << setw(10) << (double) subtotal << endl;
    cout << left << setw(14) << "Layanan 5%" << ": " << right << setw(10) << layanan << endl;
    cout << left << setw(14) << "TOTAL"    << ": " << right << setw(10) << total << endl;
    cout << "-----------------------------" << endl;
    return 0;
}
```

Di sini `getline` dipakai **sebelum** `cin >>`, sehingga `cin.ignore` tidak diperlukan.

```text
Nama barang  : Buku Tulis A5
Harga satuan : 4500
Jumlah beli  : 12

----------- STRUK -----------
Barang        : Buku Tulis A5
Jumlah        : 12 x 4500
Subtotal      :   54000.00
Layanan 5%    :    2700.00
TOTAL         :   56700.00
-----------------------------
```

Cek: subtotal $= 4500 \times 12 = 54.000$; layanan $= 5\% \times 54.000 = 2.700$; total $= 56.700$.
:::

::: contoh
**Konversi suhu dan jebakan pembagian bulat.** Rumus $F = \frac{9}{5}C + 32$. Bila ditulis `9 / 5 * c + 32`, bagian `9 / 5` dihitung lebih dahulu sebagai pembagian bulat = 1, sehingga hasilnya salah.

```cpp
#include <iostream>
using namespace std;

int main()
{
    double c;
    cout << "Suhu (Celsius): ";
    cin >> c;
    cout << "Fahrenheit (salah) : " << 9 / 5 * c + 32 << endl;
    cout << "Fahrenheit (benar) : " << 9.0 / 5 * c + 32 << endl;
    cout << "Reamur             : " << 4.0 / 5 * c << endl;
    cout << "Kelvin             : " << c + 273.15 << endl;
    return 0;
}
```

```text
Suhu (Celsius): 37.5
Fahrenheit (salah) : 69.5
Fahrenheit (benar) : 99.5
Reamur             : 30
Kelvin             : 310.65
```

Cek: $\frac{9}{5}\times 37{,}5 + 32 = 67{,}5 + 32 = 99{,}5$; $\frac{4}{5}\times 37{,}5 = 30$.
:::

::: peringatan
- Arah operator terbalik: `cout >> x` atau `cin << x` → error kompilasi.
- Memakai `cin >>` untuk nama lengkap atau alamat: hanya kata pertama yang terbaca.
- Lupa `cin.ignore(...)` saat beralih dari `cin >>` ke `getline` → baris kosong terbaca.
- Lupa `#include <iomanip>` saat memakai `setw`/`setprecision`, atau lupa `#include <string>` saat memakai `string`/`getline`.
- Pada `scanf`, lupa `&` (`scanf("%d", n)`) atau memakai `%f` untuk `double` (harus `%lf`).
- Teks petunjuk (prompt) tidak jelas. Selalu tampilkan petunjuk sebelum `cin` agar pengguna tahu apa yang harus diketik.
:::

::: ringkasan
- `cout << data` untuk output, `cin >> variabel` untuk input; dapat dirangkai.
- `endl` = baris baru + flush; `"\n"` = baris baru saja.
- `<iomanip>`: `fixed`, `setprecision(n)`, `setw(n)` (hanya data berikutnya), `left`/`right`, `setfill`.
- `cin >>` berhenti di spasi dan meninggalkan Enter; `getline(cin, s)` membaca satu baris penuh. Gunakan `cin.ignore(1000, '\n')` sebelum `getline` bila sebelumnya ada `cin >>`.
- Gaya C: `printf("%d %.2f\n", a, b)` dan `scanf("%d %lf", &a, &b)`.
:::

::: latihan
1. Jelaskan perbedaan `cout << endl` dan `cout << "\n"`.
2. Tuliskan output persis dari: `cout << fixed << setprecision(1) << 2.75 << "|" << setw(5) << 12 << "|" << left << setw(4) << 3 << "|";`
3. Pada program yang memanggil `cin >> nim;` lalu `getline(cin, alamat);`, mengapa alamat selalu kosong? Bagaimana memperbaikinya?
4. Buat program yang membaca nama kota (boleh berspasi) dan jarak tempuh (km) serta kecepatan rata-rata (km/jam), lalu menampilkan waktu tempuh dalam jam dengan 2 angka desimal.
5. Ubah program gaya C pada subbab 3.4 menjadi gaya C++ dengan `cout`/`cin` dan `setprecision`.
:::

# Sesi 4: Struktur Kontrol, Kondisi `if`, dan `switch case`

::: ringkasan
**Tujuan belajar.** Setelah sesi ini Anda mampu: (1) menjelaskan tiga struktur kontrol dasar; (2) menulis kondisi dengan operator relasional dan logika; (3) memakai `if`, `if-else`, `if-else if`, dan `if` bersarang; (4) memakai `switch case` beserta `break` dan `default`; (5) menelusuri (tracing) jalur program untuk berbagai input.
:::

## 4.1 Tiga Struktur Kontrol Dasar

Setiap algoritma, sepanjang apa pun, tersusun dari tiga pola:

1. **Runtunan (sequence)**: pernyataan dikerjakan berurutan dari atas ke bawah (sesi 1–3).
2. **Pemilihan (selection/percabangan)**: memilih pernyataan yang dikerjakan berdasarkan kondisi (`if`, `switch`) — sesi ini.
3. **Pengulangan (repetition/perulangan)**: mengulang pernyataan selama kondisi terpenuhi (`while`, `do-while`, `for`) — sesi 5–6.

**Kondisi** adalah ekspresi yang bernilai benar atau salah (Prasyarat P.5), misalnya `nilai >= 60`, `pilihan == 'Y'`, `umur >= 17 && punyaKTP`. Dalam C/C++, nilai 0 dianggap salah dan **nilai selain 0 dianggap benar**.

**Evaluasi hubung-singkat (short-circuit).** Pada `A && B`, bila `A` salah maka `B` tidak dievaluasi lagi (hasil pasti salah). Pada `A || B`, bila `A` benar maka `B` dilewati. Ini berguna untuk mencegah error: `if (b != 0 && a / b > 2)` aman karena pembagian hanya dikerjakan bila `b` bukan nol.

## 4.2 Pernyataan `if` (Satu Cabang)

```text
if (kondisi) {
    pernyataan;       // dikerjakan hanya jika kondisi benar
}
```

Bila blok hanya berisi satu pernyataan, kurung kurawal boleh dihilangkan, tetapi **disarankan tetap ditulis** agar aman saat program dikembangkan.

```cpp
#include <iostream>
using namespace std;

int main()
{
    int belanja;
    double diskon = 0;
    cout << "Total belanja: ";
    cin >> belanja;
    if (belanja >= 200000) {
        diskon = 0.1 * belanja;
        cout << "Selamat, Anda mendapat diskon 10%!" << endl;
    }
    cout << "Bayar: " << belanja - diskon << endl;
    return 0;
}
```

```text
Total belanja: 250000
Selamat, Anda mendapat diskon 10%!
Bayar: 225000
```

```text
Total belanja: 150000
Bayar: 150000
```

## 4.3 Pernyataan `if-else` (Dua Cabang)

```text
if (kondisi) {
    pernyataan_A;     // jika benar
} else {
    pernyataan_B;     // jika salah
}
```

Tepat satu dari dua blok pasti dikerjakan.

```cpp
#include <iostream>
using namespace std;

int main()
{
    int n;
    cout << "Masukkan bilangan bulat: ";
    cin >> n;
    if (n % 2 == 0) {
        cout << n << " adalah bilangan GENAP" << endl;
    } else {
        cout << n << " adalah bilangan GANJIL" << endl;
    }
    return 0;
}
```

```text
Masukkan bilangan bulat: 47
47 adalah bilangan GANJIL
```

## 4.4 Pernyataan `if-else if` (Banyak Cabang)

Dipakai bila ada lebih dari dua kemungkinan. Kondisi diperiksa **dari atas ke bawah**; begitu satu kondisi benar, bloknya dikerjakan dan **sisa cabang dilewati**. Blok `else` terakhir menangkap semua kasus yang tidak cocok.

```dot "Gambar 4. Flowchart if-else if untuk menentukan kategori suhu"
digraph G {
  rankdir=TB; size="6,4.6"; nodesep=0.35; ranksep=0.3;
  node [fontname="Liberation Sans", fontsize=10]; edge [fontname="Liberation Sans", fontsize=9];
  m [shape=oval, label="Mulai"]; in [shape=parallelogram, label="Baca suhu"];
  k1 [shape=diamond, label="suhu < 20 ?"]; k2 [shape=diamond, label="suhu < 30 ?"];
  o1 [shape=parallelogram, label="Tulis \"Dingin\""]; o2 [shape=parallelogram, label="Tulis \"Nyaman\""];
  o3 [shape=parallelogram, label="Tulis \"Panas\""]; s [shape=oval, label="Selesai"];
  m -> in -> k1; k1 -> o1 [label="Ya"]; k1 -> k2 [label="Tidak"];
  k2 -> o2 [label="Ya"]; k2 -> o3 [label="Tidak"];
  o1 -> s; o2 -> s; o3 -> s;
  {rank=same; k2; o1}
}
```

Pada cabang kedua tidak perlu ditulis `suhu >= 20 && suhu < 30`, karena bila program sampai ke sana, sudah pasti `suhu >= 20`.

::: contoh
**Nilai akhir dan nilai huruf sesuai rubrik RPS.** Nilai akhir dihitung dari komponen penilaian RPS: 30% tugas + 30% UTS + 30% UAS + 10% sikap. Nilai huruf mengikuti rubrik RPS (A ≥ 80, A- ≥ 77, B+ ≥ 74, B ≥ 71, B- ≥ 68, C+ ≥ 64, C ≥ 56, D ≥ 46, selain itu E).

```cpp
#include <iostream>
#include <iomanip>
#include <string>
using namespace std;

int main()
{
    double tugas, uts, uas, sikap, akhir;
    string huruf;

    cout << "Nilai tugas, UTS, UAS, sikap: ";
    cin >> tugas >> uts >> uas >> sikap;

    akhir = 0.3 * tugas + 0.3 * uts + 0.3 * uas + 0.1 * sikap;

    if (akhir >= 80)      huruf = "A";
    else if (akhir >= 77) huruf = "A-";
    else if (akhir >= 74) huruf = "B+";
    else if (akhir >= 71) huruf = "B";
    else if (akhir >= 68) huruf = "B-";
    else if (akhir >= 64) huruf = "C+";
    else if (akhir >= 56) huruf = "C";
    else if (akhir >= 46) huruf = "D";
    else                  huruf = "E";

    cout << fixed << setprecision(2);
    cout << "Nilai akhir : " << akhir << endl;
    cout << "Nilai huruf : " << huruf << endl;
    return 0;
}
```

```text
Nilai tugas, UTS, UAS, sikap: 85 72 68 90
Nilai akhir : 76.50
Nilai huruf : B+
```

```text
Nilai tugas, UTS, UAS, sikap: 60 50 45 70
Nilai akhir : 53.50
Nilai huruf : D
```

Cek data pertama: $0{,}3(85) + 0{,}3(72) + 0{,}3(68) + 0{,}1(90) = 25{,}5 + 21{,}6 + 20{,}4 + 9 = 76{,}5$ → B+ (karena $74 \le 76{,}5 < 77$).
:::

Tracing jalur `if-else if` untuk beberapa nilai akhir (dihasilkan program uji):


| Nilai akhir | Kondisi yang diperiksa (hasil) | Nilai huruf |
|---|---|---|
| 92 | `>= 80` (**benar**) | A |
| 77 | `>= 80` (salah), `>= 77` (**benar**) | A- |
| 76.99 | `>= 80` (salah), `>= 77` (salah), `>= 74` (**benar**) | B+ |
| 64 | `>= 80` (salah), `>= 77` (salah), `>= 74` (salah), `>= 71` (salah), `>= 68` (salah), `>= 64` (**benar**) | C+ |
| 55.5 | `>= 80` (salah), `>= 77` (salah), `>= 74` (salah), `>= 71` (salah), `>= 68` (salah), `>= 64` (salah), `>= 56` (salah), `>= 46` (**benar**) | D |
| 30 | `>= 80` (salah), `>= 77` (salah), `>= 74` (salah), `>= 71` (salah), `>= 68` (salah), `>= 64` (salah), `>= 56` (salah), `>= 46` (salah), semua salah → `else` | E |

Perhatikan nilai 76.99: kondisi `>= 77` salah sehingga mendapat B+. **Urutan cabang penting**: bila kondisi `akhir >= 46` ditulis paling atas, semua nilai di atas 46 akan langsung mendapat D.

## 4.5 `if` Bersarang (Nested if)

`if` dapat diletakkan di dalam `if` lain untuk kondisi bertingkat.

::: contoh
**Tahun kabisat.** Aturan kalender Gregorian: tahun kabisat bila habis dibagi 4, *kecuali* habis dibagi 100, *kecuali lagi* habis dibagi 400.

```cpp
#include <iostream>
using namespace std;

int main()
{
    int tahun;
    cout << "Tahun: ";
    cin >> tahun;
    if (tahun % 4 == 0) {
        if (tahun % 100 == 0) {
            if (tahun % 400 == 0)
                cout << tahun << " tahun kabisat" << endl;
            else
                cout << tahun << " bukan tahun kabisat" << endl;
        } else {
            cout << tahun << " tahun kabisat" << endl;
        }
    } else {
        cout << tahun << " bukan tahun kabisat" << endl;
    }
    return 0;
}
```

```text
Tahun: 1900
1900 bukan tahun kabisat
```


Tabel tracing:

| Tahun | `% 4 == 0` | `% 100 == 0` | `% 400 == 0` | Hasil |
|---|---|---|---|---|
| 2026 | salah | (tidak diperiksa) | (tidak diperiksa) | bukan |
| 2024 | benar | salah | (tidak diperiksa) | kabisat |
| 1900 | benar | benar | salah | bukan |
| 2000 | benar | benar | benar | kabisat |
| 2100 | benar | benar | salah | bukan |

Seluruh logika bersarang itu dapat diringkas menjadi satu kondisi gabungan:
`if ((tahun % 4 == 0 && tahun % 100 != 0) || tahun % 400 == 0)`.
:::

::: contoh
**Bilangan terbesar dari tiga bilangan** dengan operator logika:

```cpp
#include <iostream>
using namespace std;

int main()
{
    int a, b, c, maks;
    cout << "Tiga bilangan: ";
    cin >> a >> b >> c;
    if (a >= b && a >= c)
        maks = a;
    else if (b >= c)       // di sini a pasti bukan yang terbesar
        maks = b;
    else
        maks = c;
    cout << "Terbesar = " << maks << endl;
    return 0;
}
```

```text
Tiga bilangan: 14 -3 27
Terbesar = 27
```
:::

**Operator kondisional (ternary)** `kondisi ? nilai_jika_benar : nilai_jika_salah` adalah bentuk ringkas `if-else` yang menghasilkan nilai, misalnya `string status = (akhir >= 56) ? "LULUS" : "TIDAK LULUS";` atau `int maks = (a > b) ? a : b;`.

## 4.6 Pernyataan `switch case`

`switch` memilih cabang berdasarkan **nilai persis** sebuah ekspresi bertipe bulat atau karakter (`int`, `char`).

```text
switch (ekspresi) {
    case nilai1:
        pernyataan;
        break;          // keluar dari switch
    case nilai2:
        pernyataan;
        break;
    default:            // bila tidak ada case yang cocok (opsional)
        pernyataan;
}
```

::: contoh
**Kalkulator sederhana** dengan `switch` pada tipe `char`:

```cpp
#include <iostream>
using namespace std;

int main()
{
    double a, b;
    char op;
    cout << "Masukkan ekspresi (contoh 8 * 3): ";
    cin >> a >> op >> b;
    switch (op) {
        case '+':
            cout << "Hasil = " << a + b << endl;
            break;
        case '-':
            cout << "Hasil = " << a - b << endl;
            break;
        case '*':
        case 'x':                    // dua case berbagi satu blok
            cout << "Hasil = " << a * b << endl;
            break;
        case '/':
            if (b != 0)
                cout << "Hasil = " << a / b << endl;
            else
                cout << "Tidak bisa dibagi nol" << endl;
            break;
        default:
            cout << "Operator '" << op << "' tidak dikenal" << endl;
    }
    return 0;
}
```

```text
Masukkan ekspresi (contoh 8 * 3): 7.5 x 4
Hasil = 30
```

```text
Masukkan ekspresi (contoh 8 * 3): 9 / 0
Tidak bisa dibagi nol
```

```text
Masukkan ekspresi (contoh 8 * 3): 2 ^ 8
Operator '^' tidak dikenal
```
:::

**Peran `break` dan efek "jatuh terus" (fall-through).** Tanpa `break`, setelah satu `case` cocok, eksekusi **berlanjut ke case-case berikutnya** tanpa memeriksa nilainya lagi. Program berikut lupa menulis `break`:

```cpp
#include <iostream>
using namespace std;

int main()
{
    int hari;
    cout << "Nomor hari (1-3): ";
    cin >> hari;
    switch (hari) {
        case 1: cout << "Senin" << endl;
        case 2: cout << "Selasa" << endl;
        case 3: cout << "Rabu" << endl;
        default: cout << "Nomor tidak valid" << endl;
    }
    return 0;
}
```

```text
Nomor hari (1-3): 2
Selasa
Rabu
Nomor tidak valid
```

Yang diharapkan hanya "Selasa". Fall-through kadang dimanfaatkan dengan sengaja untuk **mengelompokkan beberapa case**, seperti pada contoh jumlah hari dalam bulan berikut:

```cpp
#include <iostream>
using namespace std;

int main()
{
    int bulan, hari;
    cout << "Bulan ke- (1-12): ";
    cin >> bulan;
    switch (bulan) {
        case 1: case 3: case 5: case 7: case 8: case 10: case 12:
            hari = 31;
            break;
        case 4: case 6: case 9: case 11:
            hari = 30;
            break;
        case 2:
            hari = 28;          // tahun bukan kabisat
            break;
        default:
            hari = 0;
    }
    if (hari == 0)
        cout << "Bulan tidak valid" << endl;
    else
        cout << "Bulan " << bulan << " memiliki " << hari << " hari" << endl;
    return 0;
}
```

```text
Bulan ke- (1-12): 9
Bulan 9 memiliki 30 hari
```

## 4.7 Memilih `if` atau `switch`

| Aspek | `if-else if` | `switch case` |
|---|---|---|
| Jenis kondisi | Apa saja: rentang (`>=`), gabungan `&&`/<code>&#124;&#124;</code>, tipe real, string | Hanya kesamaan nilai (`==`) dengan konstanta |
| Tipe ekspresi | Semua tipe | Bulat atau karakter (`int`, `char`); **tidak** `double` atau `string` |
| Rentang nilai (misal 80–100) | Mudah | Tidak bisa langsung |
| Keterbacaan untuk menu/pilihan | Cukup | Sangat rapi |
| Risiko khas | Urutan kondisi salah | Lupa `break` |

## 4.8 Jebakan: Perbandingan Berantai dan `=` vs `==`

Dalam matematika, $60 \le n \le 70$ wajar ditulis. Dalam C++, `60 <= n <= 70` dievaluasi dari kiri: `(60 <= n)` menghasilkan 0 atau 1, lalu `0 <= 70` atau `1 <= 70` **selalu benar**. Program berikut tetap dapat dikompilasi, tetapi g++ dengan `-Wall` memberi peringatan:

```cpp
#include <iostream>
using namespace std;

int main()
{
    int n = 95;
    if (60 <= n <= 70)
        cout << n << " ada di rentang 60-70 (SALAH!)" << endl;
    if (60 <= n && n <= 70)
        cout << n << " ada di rentang 60-70" << endl;
    else
        cout << n << " di luar rentang 60-70 (benar)" << endl;
    return 0;
}
```

```text
s4_rantai.cpp: In function ‘int main()’:
s4_rantai.cpp:7:17: warning: comparison of constant ‘70’ with boolean expression is always true [-Wbool-compare]
    7 |     if (60 <= n <= 70)
      |         ~~~~~~~~^~~~~
s4_rantai.cpp:7:12: warning: comparisons like ‘X<=Y<=Z’ do not have their mathematical meaning [-Wparentheses]
    7 |     if (60 <= n <= 70)
      |         ~~~^~~~
```

Output:

```text
95 ada di rentang 60-70 (SALAH!)
95 di luar rentang 60-70 (benar)
```

Jebakan serupa: `if (x = 5)` (penugasan, bukan perbandingan) selalu benar karena nilai 5 bukan nol, dan nilai `x` ikut berubah menjadi 5. Biasakan membaca dan menanggapi *warning*, bukan hanya *error*.

::: peringatan
- Menulis `=` (penugasan) padahal maksudnya `==` (perbandingan).
- Menulis rentang dengan gaya matematika `a <= x <= b`; yang benar `a <= x && x <= b`.
- Titik koma setelah kondisi: `if (n > 0);` membuat `if` tidak mengendalikan apa pun, dan blok di bawahnya **selalu** dijalankan.
- Lupa kurung kurawal saat blok berisi lebih dari satu pernyataan; hanya pernyataan pertama yang dikendalikan `if`.
- `else` tanpa pasangan karena ada pernyataan lain di antara blok `if` dan `else`.
- Urutan `if-else if` keliru (kondisi longgar ditaruh di atas kondisi ketat).
- Lupa `break` di `switch`; atau memakai `switch` untuk `double`, `string`, atau rentang nilai.
- Membandingkan huruf tanpa memperhatikan besar-kecil: `'y'` tidak sama dengan `'Y'`. Gunakan `if (jawab == 'y' || jawab == 'Y')`.
:::

::: ringkasan
- Tiga struktur kontrol: runtunan, pemilihan, pengulangan.
- `if` (1 cabang), `if-else` (2 cabang), `if-else if` (banyak cabang, diperiksa berurutan, berhenti di kondisi benar pertama), `if` bersarang (kondisi bertingkat).
- Operator ternary `k ? a : b` untuk memilih nilai.
- `switch` untuk mencocokkan nilai persis `int`/`char`; setiap `case` diakhiri `break`; `default` untuk sisa kemungkinan.
- Tracing: buat tabel input → kondisi yang diperiksa → cabang yang dijalankan → output.
:::

::: latihan
1. Jelaskan perbedaan `if-else if` dan `if` yang ditulis berturut-turut tanpa `else`. Beri contoh input yang menghasilkan output berbeda.
2. Apa output potongan berikut bila `x = 7`? Dan bila `x = 0`?
   ```text
   if (x > 5)
       cout << "A";
   else if (x > 2)
       cout << "B";
   cout << "C";
   ```
3. Buat program yang membaca berat badan (kg) dan tinggi badan (m), menghitung IMT = berat / tinggi², lalu menampilkan kategori: kurus (< 18,5), normal (18,5–< 25), gemuk (25–< 30), obesitas (≥ 30).
4. Ubah program `switch` nama hari di subbab 4.6 menjadi benar untuk nomor 1–7 (Senin–Minggu), dengan `default` untuk nomor tidak valid.
5. Tarif parkir: motor (`'M'`) Rp2.000 per jam, mobil (`'C'`) Rp5.000 per jam; jika lama parkir lebih dari 5 jam, total diskon 20%. Buat programnya dengan `switch` untuk jenis kendaraan dan `if` untuk diskon. Hitung untuk mobil 6 jam.
6. Tuliskan kondisi tunggal (tanpa `if` bersarang) untuk: "nilai valid bila 0 sampai 100", dan "huruf adalah vokal" (huruf kecil a, i, u, e, o).
:::

# Sesi 5: Perulangan `while`, `do-while`, dan `for`

::: ringkasan
**Tujuan belajar.** Setelah sesi ini Anda mampu: (1) menjelaskan komponen sebuah perulangan; (2) memakai `while`, `do-while`, dan `for` serta menjelaskan perbedaannya; (3) menelusuri perulangan dengan tabel nilai variabel per iterasi; (4) menerapkan pola umum perulangan: pencacah, akumulasi jumlah, rata-rata, maksimum/minimum, perkalian berulang, dan pemrosesan digit.
:::

## 5.1 Konsep Perulangan

**Perulangan (loop)** mengulang sekelompok pernyataan selama suatu kondisi benar. Tanpa perulangan, menampilkan angka 1 sampai 1000 membutuhkan 1000 baris `cout`. Setiap perulangan yang benar memiliki empat komponen:

| Komponen | Fungsi | Contoh |
|---|---|---|
| Inisialisasi | Memberi nilai awal variabel pengendali (pencacah) | `i = 1` |
| Kondisi | Menentukan apakah perulangan dilanjutkan | `i <= 5` |
| Badan (body) | Pernyataan yang diulang | `cout << i;` |
| Pembaruan (update) | Mengubah variabel pengendali agar suatu saat kondisi menjadi salah | `i++` |

Satu kali pelaksanaan badan perulangan disebut satu **iterasi**. Bila komponen pembaruan lupa ditulis, kondisi tidak pernah salah dan terjadilah **perulangan tak berhingga (infinite loop)**.

```dot "Gambar 5. Flowchart perulangan while (kiri) dan do-while (kanan)"
digraph G {
  rankdir=TB; size="6.2,4.6"; nodesep=0.45; ranksep=0.28;
  node [fontname="Liberation Sans", fontsize=10]; edge [fontname="Liberation Sans", fontsize=9];
  subgraph cluster_w { label="while"; fontname="Liberation Sans"; color="#c9d3df";
    w0 [shape=box, label="inisialisasi"]; w1 [shape=diamond, label="kondisi?"];
    w2 [shape=box, label="badan perulangan\n+ pembaruan"]; w3 [shape=box, label="pernyataan\nsetelah loop"];
    w0 -> w1; w1 -> w2 [label="benar"]; w2 -> w1; w1 -> w3 [label="salah"]; }
  subgraph cluster_d { label="do-while"; fontname="Liberation Sans"; color="#c9d3df";
    d0 [shape=box, label="inisialisasi"]; d2 [shape=box, label="badan perulangan\n+ pembaruan"];
    d1 [shape=diamond, label="kondisi?"]; d3 [shape=box, label="pernyataan\nsetelah loop"];
    d0 -> d2 -> d1; d1 -> d2 [label="benar"]; d1 -> d3 [label="salah"]; }
}
```

## 5.2 Perulangan `while`

```text
inisialisasi;
while (kondisi) {
    badan;
    pembaruan;
}
```

Kondisi diperiksa **sebelum** setiap iterasi. Bila sejak awal kondisinya salah, badan tidak dikerjakan sama sekali (nol kali).

```cpp
#include <iostream>
using namespace std;

int main()
{
    int i = 1, jumlah = 0;
    while (i <= 5) {
        jumlah = jumlah + i;
        cout << "i = " << i << ", jumlah = " << jumlah << endl;
        i++;
    }
    cout << "Setelah loop: i = " << i << ", jumlah = " << jumlah << endl;
    return 0;
}
```

```text
i = 1, jumlah = 1
i = 2, jumlah = 3
i = 3, jumlah = 6
i = 4, jumlah = 10
i = 5, jumlah = 15
Setelah loop: i = 6, jumlah = 15
```

**Tabel tracing.** Setiap baris adalah satu pemeriksaan kondisi. Isi kolom dengan nilai **setelah** badan dikerjakan:

| Iterasi | `i` (awal) | `i <= 5` | `jumlah = jumlah + i` | `i++` → `i` |
|---|---|---|---|---|
| 1 | 1 | benar | 0 + 1 = 1 | 2 |
| 2 | 2 | benar | 1 + 2 = 3 | 3 |
| 3 | 3 | benar | 3 + 3 = 6 | 4 |
| 4 | 4 | benar | 6 + 4 = 10 | 5 |
| 5 | 5 | benar | 10 + 5 = 15 | 6 |
| – | 6 | **salah** → keluar | 15 | 6 |

Perhatikan bahwa setelah loop selesai `i` bernilai 6, bukan 5, dan kondisi diperiksa **6 kali** untuk 5 iterasi.

**Perulangan dengan sentinel.** `while` paling cocok bila jumlah iterasi **tidak diketahui** sebelumnya, misalnya membaca data sampai pengguna memasukkan nilai penanda (*sentinel*) seperti -1.

```cpp
#include <iostream>
using namespace std;

int main()
{
    int skor, banyak = 0, total = 0, tertinggi;
    cout << "Masukkan skor kuis (-1 untuk selesai):" << endl;
    cin >> skor;
    tertinggi = skor;                 // data pertama sebagai acuan awal
    while (skor != -1) {
        banyak++;
        total += skor;
        if (skor > tertinggi)
            tertinggi = skor;
        cin >> skor;                  // baca data berikutnya
    }
    if (banyak > 0) {
        cout << "Banyak data : " << banyak << endl;
        cout << "Total       : " << total << endl;
        cout << "Rata-rata   : " << (double) total / banyak << endl;
        cout << "Tertinggi   : " << tertinggi << endl;
    } else {
        cout << "Tidak ada data." << endl;
    }
    return 0;
}
```

```text
Masukkan skor kuis (-1 untuk selesai):
70
85
64
90
78
-1
Banyak data : 5
Total       : 387
Rata-rata   : 77.4
Tertinggi   : 90
```

Pola "baca satu data **sebelum** loop, lalu baca data berikutnya di **akhir** badan loop" memastikan nilai sentinel -1 tidak ikut dihitung.

## 5.3 Perulangan `do-while`

```text
do {
    badan;
    pembaruan;
} while (kondisi);     // perhatikan titik koma di sini
```

Badan dikerjakan **dulu**, baru kondisi diperiksa. Akibatnya badan **selalu dikerjakan minimal satu kali**. Ini cocok untuk menu yang ditampilkan berulang dan untuk **validasi input** (minta ulang sampai input benar).

```cpp
#include <iostream>
using namespace std;

int main()
{
    int nilai;
    do {
        cout << "Masukkan nilai (0-100): ";
        cin >> nilai;
        if (nilai < 0 || nilai > 100)
            cout << "  Nilai tidak valid, ulangi!" << endl;
    } while (nilai < 0 || nilai > 100);
    cout << "Nilai diterima: " << nilai << endl;
    return 0;
}
```

```text
Masukkan nilai (0-100): 120
  Nilai tidak valid, ulangi!
Masukkan nilai (0-100): -5
  Nilai tidak valid, ulangi!
Masukkan nilai (0-100): 88
Nilai diterima: 88
```

**Perbedaan `while` dan `do-while` saat kondisi awal sudah salah:**

```cpp
#include <iostream>
using namespace std;

int main()
{
    int a = 10;
    while (a < 5) {
        cout << "while: a = " << a << endl;
        a++;
    }
    int b = 10;
    do {
        cout << "do-while: b = " << b << endl;
        b++;
    } while (b < 5);
    return 0;
}
```

```text
do-while: b = 10
```

`while` tidak menampilkan apa pun (0 iterasi), sedangkan `do-while` tetap menjalankan badannya satu kali.

## 5.4 Perulangan `for`

```text
for (inisialisasi; kondisi; pembaruan) {
    badan;
}
```

Ketiga komponen pengendali ditulis dalam satu baris sehingga `for` paling cocok bila **jumlah iterasi sudah diketahui**. Urutan eksekusinya:

1. Inisialisasi (sekali saja di awal).
2. Periksa kondisi; bila salah, keluar dari loop.
3. Kerjakan badan.
4. Kerjakan pembaruan, lalu kembali ke langkah 2.

```cpp
#include <iostream>
using namespace std;

int main()
{
    int i;
    cout << "Naik      : ";
    for (i = 1; i <= 5; i++)
        cout << i << " ";
    cout << endl << "Turun     : ";
    for (i = 10; i >= 1; i -= 3)
        cout << i << " ";
    cout << endl << "Kelipatan : ";
    for (i = 7; i <= 50; i += 7)
        cout << i << " ";
    cout << endl;
    return 0;
}
```

```text
Naik      : 1 2 3 4 5 
Turun     : 10 7 4 1 
Kelipatan : 7 14 21 28 35 42 49 
```

Tracing loop "Turun": `i` = 10 (cetak) → 7 (cetak) → 4 (cetak) → 1 (cetak) → -2, kondisi `-2 >= 1` salah, berhenti. Jumlah iterasi 4.

**Variabel pencacah di dalam `for`.** Pencacah boleh dideklarasikan langsung: `for (int i = 1; i <= n; i++)`. Variabel `i` ini hanya berlaku di dalam loop tersebut.

**Menghitung banyak iterasi.** Untuk `for (i = a; i <= b; i++)` dengan $a \le b$, banyak iterasi adalah $b - a + 1$. Untuk `for (i = a; i < b; i++)` banyaknya $b - a$. Untuk langkah $k$: `for (i = a; i <= b; i += k)` berjalan $\lfloor (b-a)/k \rfloor + 1$ kali.

## 5.5 Perbandingan dan Konversi Antarbentuk

| Aspek | `while` | `do-while` | `for` |
|---|---|---|---|
| Pemeriksaan kondisi | Di awal | Di akhir | Di awal |
| Minimal iterasi | 0 | **1** | 0 |
| Cocok untuk | Jumlah iterasi tidak pasti (sentinel, sampai kondisi tercapai) | Menu, validasi input | Jumlah iterasi diketahui (pencacah) |
| Letak inisialisasi & pembaruan | Terpisah | Terpisah | Dalam satu baris |

Ketiganya dapat saling menggantikan. Loop yang menampilkan `1 3 5 7 9` dapat ditulis sebagai
`for (int i = 1; i <= 9; i += 2) cout << i << " ";`, atau
`int i = 1; while (i <= 9) { cout << i << " "; i += 2; }`, atau
`int i = 1; do { cout << i << " "; i += 2; } while (i <= 9);`.
Ketiganya menghasilkan output yang sama karena kondisi awalnya (`1 <= 9`) benar.

## 5.6 Pola-Pola Umum Perulangan

### a. Pencacah (counter)

Variabel diawali 0 dan ditambah 1 setiap kali suatu kondisi terpenuhi.

```cpp
#include <iostream>
using namespace std;

int main()
{
    int kelipatan3 = 0, genap = 0;
    for (int i = 1; i <= 20; i++) {
        if (i % 3 == 0) kelipatan3++;
        if (i % 2 == 0) genap++;
    }
    cout << "Di antara 1..20 ada " << kelipatan3 << " kelipatan 3 dan "
         << genap << " bilangan genap" << endl;
    return 0;
}
```

```text
Di antara 1..20 ada 6 kelipatan 3 dan 10 bilangan genap
```

### b. Akumulasi jumlah, rata-rata, dan minimum dari n data

Pola akumulasi: **variabel penampung diawali 0**, lalu setiap data ditambahkan ke penampung. Rata-rata = jumlah / banyak data (hati-hati pembagian bulat). Untuk mencari **minimum/maksimum**, jadikan **data pertama** sebagai nilai acuan awal, lalu bandingkan setiap data berikutnya.

::: contoh
Program membaca banyak hari $n$, lalu penjualan (unit) setiap hari; menampilkan total, rata-rata per hari, serta penjualan terendah dan hari terjadinya.

```cpp
#include <iostream>
#include <iomanip>
using namespace std;

int main()
{
    int n, jual, total = 0, terendah = 0, hariTerendah = 0;
    cout << "Banyak hari: ";
    cin >> n;
    for (int hari = 1; hari <= n; hari++) {
        cout << "Penjualan hari ke-" << hari << ": ";
        cin >> jual;
        total += jual;                           // akumulasi
        if (hari == 1 || jual < terendah) {      // data pertama = acuan
            terendah = jual;
            hariTerendah = hari;
        }
    }
    if (n > 0) {
        cout << fixed << setprecision(2);
        cout << "Total penjualan : " << total << " unit" << endl;
        cout << "Rata-rata       : " << (double) total / n << " unit/hari" << endl;
        cout << "Terendah        : " << terendah << " unit (hari ke-"
             << hariTerendah << ")" << endl;
    }
    return 0;
}
```

```text
Banyak hari: 5
Penjualan hari ke-1: 42
Penjualan hari ke-2: 35
Penjualan hari ke-3: 51
Penjualan hari ke-4: 29
Penjualan hari ke-5: 38
Total penjualan : 195 unit
Rata-rata       : 39.00 unit/hari
Terendah        : 29 unit (hari ke-4)
```


Tabel tracing untuk input di atas (nilai setelah iterasi):

| `hari` | `jual` | `total` | <code>hari == 1 &#124;&#124; jual &lt; terendah</code> | `terendah` | `hariTerendah` |
|---|---|---|---|---|---|
| 1 | 42 | 42 | benar (hari pertama) | 42 | 1 |
| 2 | 35 | 77 | 35 < 42 → **benar** | 35 | 2 |
| 3 | 51 | 128 | 51 < 35 → salah | 35 | 2 |
| 4 | 29 | 157 | 29 < 35 → **benar** | 29 | 4 |
| 5 | 38 | 195 | 38 < 29 → salah | 29 | 4 |

Setelah loop: total = 195, rata-rata = 195 / 5 = 39,00, terendah = 29 pada hari ke-4. Untuk mencari **maksimum**, cukup balik tanda pembanding menjadi `jual > tertinggi`.
:::

::: catatan
Mengapa tidak mengawali `terendah = 0`? Karena semua penjualan positif, kondisi `jual < 0` tidak akan pernah benar dan hasil terendah tetap 0 (salah). Sebaliknya, mengawali `tertinggi = 0` akan salah bila semua data negatif (misalnya suhu di bawah nol). Cara aman: gunakan **data pertama** sebagai acuan awal, seperti pada program di atas dan pada program sentinel di subbab 5.2.
:::

### c. Perkalian berulang: faktorial

Faktorial $n! = 1 \times 2 \times \dots \times n$. Penampung perkalian diawali **1**, bukan 0 (bila diawali 0, hasilnya selalu 0).

```cpp
#include <iostream>
using namespace std;

int main()
{
    int n;
    long hasil = 1;
    cout << "n = ";
    cin >> n;
    for (int i = 1; i <= n; i++) {
        hasil *= i;
        cout << i << "! = " << hasil << endl;
    }
    return 0;
}
```

```text
n = 6
1! = 1
2! = 2
3! = 6
4! = 24
5! = 120
6! = 720
```

Nilai faktorial tumbuh sangat cepat: $13! = 6.227.020.800$ sudah melampaui batas `int` (sekitar 2,1 miliar), dan di Dev-C++ `long` juga hanya 4 byte. Untuk $n$ besar gunakan `double`.

### d. Pemrosesan digit dengan `% 10` dan `/ 10`

Loop `while` yang terus membagi bilangan dengan 10 dapat "mengupas" digit dari kanan.

```cpp
#include <iostream>
using namespace std;

int main()
{
    int n, jumlahDigit = 0, balik = 0, banyakDigit = 0;
    cout << "Bilangan bulat positif: ";
    cin >> n;
    int asli = n;
    while (n > 0) {
        int d = n % 10;              // digit paling kanan
        jumlahDigit += d;
        balik = balik * 10 + d;      // susun angka terbalik
        banyakDigit++;
        n = n / 10;                  // buang digit paling kanan
    }
    cout << "Banyak digit  : " << banyakDigit << endl;
    cout << "Jumlah digit  : " << jumlahDigit << endl;
    cout << "Angka terbalik: " << balik << endl;
    if (balik == asli)
        cout << asli << " adalah palindrom" << endl;
    else
        cout << asli << " bukan palindrom" << endl;
    return 0;
}
```

```text
Bilangan bulat positif: 50372
Banyak digit  : 5
Jumlah digit  : 17
Angka terbalik: 27305
50372 bukan palindrom
```


| Iterasi | `n` (awal) | `d = n % 10` | `jumlahDigit` | `balik = balik*10 + d` | `n = n / 10` |
|---|---|---|---|---|---|
| 1 | 50372 | 2 | 2 | 0×10 + 2 = 2 | 5037 |
| 2 | 5037 | 7 | 9 | 2×10 + 7 = 27 | 503 |
| 3 | 503 | 3 | 12 | 27×10 + 3 = 273 | 50 |
| 4 | 50 | 0 | 12 | 273×10 + 0 = 2730 | 5 |
| 5 | 5 | 5 | 17 | 2730×10 + 5 = 27305 | 0 |
| – | 0 | kondisi `n > 0` salah → keluar | 17 | 27305 | |

### e. Loop dengan kondisi berhenti: FPB algoritma Euclid

FPB (faktor persekutuan terbesar) dua bilangan dapat dicari dengan algoritma Euclid: selama `b` tidak nol, ganti pasangan `(a, b)` menjadi `(b, a % b)`. Saat `b` = 0, FPB-nya adalah `a`.

```cpp
#include <iostream>
using namespace std;

int main()
{
    int a, b;
    cout << "Dua bilangan: ";
    cin >> a >> b;
    int x = a, y = b;
    while (y != 0) {
        int sisa = x % y;
        x = y;
        y = sisa;
    }
    cout << "FPB(" << a << ", " << b << ") = " << x << endl;
    cout << "KPK(" << a << ", " << b << ") = " << a / x * b << endl;
    return 0;
}
```

```text
Dua bilangan: 252 105
FPB(252, 105) = 21
KPK(252, 105) = 1260
```


| Iterasi | `x` | `y` | `sisa = x % y` | `x` baru | `y` baru |
|---|---|---|---|---|---|
| 1 | 252 | 105 | 42 | 105 | 42 |
| 2 | 105 | 42 | 21 | 42 | 21 |
| 3 | 42 | 21 | 0 | 21 | 0 |
| – | 21 | 0 | `y != 0` salah → keluar, FPB = 21 | | |

KPK dihitung dengan rumus $\text{KPK} = \frac{a}{\text{FPB}} \times b = \frac{252}{21}\times 105 = 12 \times 105 = 1260$.

## 5.7 Kesalahan Umum pada Perulangan

```cpp
#include <iostream>
using namespace std;

int main()
{
    int i;
    cout << "i < 5  : ";
    for (i = 1; i < 5; i++) cout << i << " ";     // hanya 4 kali
    cout << endl << "i <= 5 : ";
    for (i = 1; i <= 5; i++) cout << i << " ";    // 5 kali
    cout << endl << "for(...); : ";
    for (i = 1; i <= 5; i++);                     // titik koma! badan kosong
        cout << i << " ";                         // hanya sekali, i = 6
    cout << endl;
    return 0;
}
```

Peringatan dari g++ `-Wall`:

```text
s5_offbyone.cpp: In function ‘int main()’:
s5_offbyone.cpp:12:5: warning: this ‘for’ clause does not guard... [-Wmisleading-indentation]
   12 |     for (i = 1; i <= 5; i++);                     // titik koma! badan kosong
      |     ^~~
s5_offbyone.cpp:13:9: note: ...this statement, but the latter is misleadingly indented as if it were guarded by the ‘for’
   13 |         cout << i << " ";                         // hanya sekali, i = 6
      |         ^~~~
```

Output:

```text
i < 5  : 1 2 3 4 
i <= 5 : 1 2 3 4 5 
for(...); : 6 
```

Baris ketiga memperlihatkan efek titik koma setelah `for`: loop berjalan 5 kali tanpa melakukan apa pun, lalu `cout` di bawahnya dijalankan sekali saja dengan `i` = 6. g++ versi baru memberi peringatan *misleading indentation* karena indentasi baris `cout` mengesankan ia berada di dalam loop; kompilator lama (misalnya pada Dev-C++ versi lama) belum tentu memberi peringatan, jadi Anda harus jeli sendiri.

::: peringatan
- **Infinite loop**: lupa pembaruan (`i++`) pada `while`, atau pembaruan bergerak menjauhi kondisi (`for (i = 1; i <= 10; i--)`). Di Dev-C++ hentikan dengan menutup jendela konsol atau Ctrl+C.
- **Off-by-one**: memakai `<` padahal maksudnya `<=` (atau sebaliknya) sehingga iterasi kurang/lebih satu.
- **Titik koma** setelah `while (...)` atau `for (...)`. Sebaliknya, titik koma **wajib** setelah `} while (kondisi);`.
- Penampung jumlah tidak diinisialisasi (`int total;`) atau penampung perkalian diawali 0.
- Rata-rata dengan pembagian bulat: `total / n` bila keduanya `int`. Tulis `(double) total / n`.
- Nilai awal maksimum/minimum keliru (misalnya `maks = 0` untuk data yang bisa negatif). Gunakan data pertama.
- Mengubah variabel pencacah `for` di dalam badan loop sehingga jumlah iterasi tidak terduga.
:::

::: ringkasan
- Komponen loop: inisialisasi, kondisi, badan, pembaruan.
- `while`: cek dulu (0 atau lebih iterasi), cocok untuk sentinel. `do-while`: kerjakan dulu (minimal 1 iterasi), cocok untuk menu dan validasi. `for`: cocok untuk jumlah iterasi yang diketahui.
- Pola: pencacah (`c++` bila kondisi), akumulasi (`total += x`, awal 0), perkalian (`hasil *= x`, awal 1), maks/min (awal = data pertama), rata-rata (`(double) total / n`), digit (`% 10`, `/ 10`).
- Tracing: tabel berisi nilai setiap variabel pada setiap iterasi, termasuk pemeriksaan kondisi terakhir yang membuat loop berhenti.
:::

::: latihan
1. Berapa kali badan loop berikut dijalankan dan berapa nilai `k` setelah loop? (a) `for (k = 3; k <= 30; k += 4)`; (b) `k = 100; while (k > 1) k = k / 3;`; (c) `k = 5; do { k++; } while (k < 3);`
2. Buat tabel tracing untuk potongan berikut dan tentukan outputnya:
   ```text
   int s = 0, i = 1;
   while (i < 10) {
       s = s + i * i;
       i = i + 3;
   }
   cout << s << " " << i;
   ```
3. Tulis ulang loop berikut dengan `while` dan dengan `do-while`: `for (int x = 20; x > 0; x -= 5) cout << x << " ";`
4. Buat program yang membaca $n$, lalu menghitung jumlah deret $1 + 3 + 5 + \dots$ sebanyak $n$ suku dan menampilkan deretnya. Contoh $n = 4$: `1 + 3 + 5 + 7 = 16`.
5. Buat program yang membaca suhu harian selama $n$ hari (bisa negatif) dengan `for`, lalu menampilkan suhu tertinggi, terendah, dan selisihnya.
6. Buat program menu (dengan `do-while` dan `switch`) yang berisi: 1. Hitung luas persegi, 2. Hitung luas lingkaran, 0. Keluar. Menu terus ditampilkan sampai pengguna memilih 0.
:::

# Sesi 6: Perulangan Bersarang (Nested Loop)

::: ringkasan
**Tujuan belajar.** Setelah sesi ini Anda mampu: (1) menjelaskan cara kerja perulangan di dalam perulangan; (2) menghitung banyak iterasi nested loop; (3) menelusuri nested loop dengan tabel; (4) menyusun pola bintang dan pola angka dengan menganalisis hubungan baris dan kolom; (5) memakai nested loop untuk perhitungan (tabel perkalian, bilangan prima).
:::

## 6.1 Konsep Nested Loop

**Perulangan bersarang** adalah perulangan yang badannya berisi perulangan lain. Loop yang di luar disebut **loop luar (outer loop)**, yang di dalam disebut **loop dalam (inner loop)**. Aturan kerjanya: **untuk setiap satu iterasi loop luar, loop dalam dijalankan sampai selesai**.

Analogi: jam digital. Jarum menit (loop dalam) harus berputar penuh dari 0 sampai 59 sebelum jarum jam (loop luar) maju satu langkah. Bila loop luar berjalan $m$ kali dan loop dalam $n$ kali, badan loop dalam dikerjakan $m \times n$ kali.

```cpp
#include <iostream>
using namespace std;

int main()
{
    for (int i = 1; i <= 3; i++) {          // loop luar: baris
        cout << "i=" << i << " :";
        for (int j = 1; j <= 4; j++) {      // loop dalam: kolom
            cout << " (" << i << "," << j << ")";
        }
        cout << endl;                       // pindah baris setelah loop dalam selesai
    }
    return 0;
}
```

```text
i=1 : (1,1) (1,2) (1,3) (1,4)
i=2 : (2,1) (2,2) (2,3) (2,4)
i=3 : (3,1) (3,2) (3,3) (3,4)
```


Tracing (dua baris pertama). Perhatikan bahwa `j` **diulang dari 1** setiap kali loop luar masuk iterasi baru:

| Langkah | `i` | `j` | `j <= 4`? | Aksi |
|---|---|---|---|---|
| 1 | 1 | 1 | benar | cetak (1,1) |
| 2 | 1 | 2 | benar | cetak (1,2) |
| 3 | 1 | 3 | benar | cetak (1,3) |
| 4 | 1 | 4 | benar | cetak (1,4) |
| 5 | 1 | 5 | **salah** | loop dalam selesai → `endl`, `i++` |
| 6 | 2 | 1 | benar | cetak (2,1) |
| 7 | 2 | 2 | benar | cetak (2,2) |
| 8 | 2 | 3 | benar | cetak (2,3) |
| 9 | 2 | 4 | benar | cetak (2,4) |
| 10 | 2 | 5 | **salah** | loop dalam selesai → `endl`, `i++` |
| ... | 3 | 1..5 | | baris ketiga dengan pola yang sama |
| | 4 | – | | `i <= 3` salah → loop luar selesai |

Total badan loop dalam dikerjakan $3 \times 4 = 12$ kali. Bila batas loop dalam bergantung pada `i` (misalnya `j <= i`), banyak iterasinya menjadi $1 + 2 + \dots + n = \frac{n(n+1)}{2}$.

## 6.2 Tabel Perkalian

```cpp
#include <iostream>
#include <iomanip>
using namespace std;

int main()
{
    int n = 6;
    cout << "  x |";
    for (int j = 1; j <= n; j++) cout << setw(4) << j;
    cout << endl << "----+";
    for (int j = 1; j <= n; j++) cout << "----";
    cout << endl;
    for (int i = 1; i <= n; i++) {
        cout << setw(3) << i << " |";
        for (int j = 1; j <= n; j++)
            cout << setw(4) << i * j;
        cout << endl;
    }
    return 0;
}
```

```text
  x |   1   2   3   4   5   6
----+------------------------
  1 |   1   2   3   4   5   6
  2 |   2   4   6   8  10  12
  3 |   3   6   9  12  15  18
  4 |   4   8  12  16  20  24
  5 |   5  10  15  20  25  30
  6 |   6  12  18  24  30  36
```

## 6.3 Pola Bintang

Kunci membuat pola: **loop luar mengatur baris, loop dalam mengatur isi setiap baris**. Sebelum menulis kode, buat tabel analisis: untuk baris ke-$i$, berapa spasi dan berapa bintang yang dicetak? Lalu cari rumusnya dalam $i$ dan $n$.

| Pola ($n = 4$) | Baris $i$ | Banyak spasi | Banyak bintang | Loop dalam |
|---|---|---|---|---|
| Segitiga siku kiri | 1, 2, 3, 4 | 0 | $i$ → 1, 2, 3, 4 | `j <= i` |
| Segitiga terbalik | 1, 2, 3, 4 | 0 | $n - i + 1$ → 4, 3, 2, 1 | `j <= n - i + 1` |
| Segitiga rata kanan | 1, 2, 3, 4 | $n - i$ → 3, 2, 1, 0 | $i$ | dua loop dalam: spasi lalu bintang |
| Piramida | 1, 2, 3, 4 | $n - i$ → 3, 2, 1, 0 | $2i - 1$ → 1, 3, 5, 7 | dua loop dalam |

```cpp
#include <iostream>
using namespace std;

int main()
{
    int n;
    cout << "n = ";
    cin >> n;

    cout << "Segitiga siku kiri:" << endl;
    for (int i = 1; i <= n; i++) {
        for (int j = 1; j <= i; j++)
            cout << "* ";
        cout << endl;
    }

    cout << "Segitiga terbalik:" << endl;
    for (int i = 1; i <= n; i++) {
        for (int j = 1; j <= n - i + 1; j++)
            cout << "* ";
        cout << endl;
    }
    return 0;
}
```

```text
n = 4
Segitiga siku kiri:
* 
* * 
* * * 
* * * * 
Segitiga terbalik:
* * * * 
* * * 
* * 
* 
```

Segitiga terbalik juga dapat dibuat dengan loop luar yang menurun: `for (int i = n; i >= 1; i--)` lalu loop dalam `j <= i`. Hasilnya sama.

```cpp
#include <iostream>
using namespace std;

int main()
{
    int n;
    cout << "n = ";
    cin >> n;

    cout << "Segitiga rata kanan:" << endl;
    for (int i = 1; i <= n; i++) {
        for (int s = 1; s <= n - i; s++)   // spasi
            cout << " ";
        for (int j = 1; j <= i; j++)       // bintang
            cout << "*";
        cout << endl;
    }

    cout << "Piramida:" << endl;
    for (int i = 1; i <= n; i++) {
        for (int s = 1; s <= n - i; s++)
            cout << " ";
        for (int j = 1; j <= 2 * i - 1; j++)
            cout << "*";
        cout << endl;
    }
    return 0;
}
```

```text
n = 4
Segitiga rata kanan:
   *
  **
 ***
****
Piramida:
   *
  ***
 *****
*******
```

**Pola dengan kondisi di dalam loop dalam.** Persegi berongga: bintang hanya dicetak di tepi (baris pertama/terakhir atau kolom pertama/terakhir), selain itu spasi.

```cpp
#include <iostream>
using namespace std;

int main()
{
    int n = 5;
    for (int i = 1; i <= n; i++) {
        for (int j = 1; j <= n; j++) {
            if (i == 1 || i == n || j == 1 || j == n)
                cout << "* ";
            else
                cout << "  ";
        }
        cout << endl;
    }
    return 0;
}
```

```text
* * * * * 
*       * 
*       * 
*       * 
* * * * * 
```

## 6.4 Pola Angka

Pola angka dibuat dengan cara yang sama; bedanya, yang dicetak adalah **nilai variabel** (`j`, `i`, atau penghitung lain), bukan bintang.

```cpp
#include <iostream>
using namespace std;

int main()
{
    int n = 4;
    cout << "Pola A (cetak j):" << endl;
    for (int i = 1; i <= n; i++) {
        for (int j = 1; j <= i; j++) cout << j << " ";
        cout << endl;
    }
    cout << "Pola B (cetak i):" << endl;
    for (int i = 1; i <= n; i++) {
        for (int j = 1; j <= i; j++) cout << i << " ";
        cout << endl;
    }
    cout << "Pola C (penghitung berlanjut, segitiga Floyd):" << endl;
    int angka = 1;
    for (int i = 1; i <= n; i++) {
        for (int j = 1; j <= i; j++) {
            cout << angka << " ";
            angka++;
        }
        cout << endl;
    }
    cout << "Pola D (menurun dari i):" << endl;
    for (int i = 1; i <= n; i++) {
        for (int j = i; j >= 1; j--) cout << j << " ";
        cout << endl;
    }
    return 0;
}
```

```text
Pola A (cetak j):
1 
1 2 
1 2 3 
1 2 3 4 
Pola B (cetak i):
1 
2 2 
3 3 3 
4 4 4 4 
Pola C (penghitung berlanjut, segitiga Floyd):
1 
2 3 
4 5 6 
7 8 9 10 
Pola D (menurun dari i):
1 
2 1 
3 2 1 
4 3 2 1 
```

::: contoh
**Pola angka dengan penggantian bersyarat.** Segitiga angka $1..i$, tetapi setiap angka **kelipatan 3** diganti `#`. Ini memadukan nested loop, `if`, dan operator modulo.

```cpp
#include <iostream>
using namespace std;

int main()
{
    int n;
    cout << "n = ";
    cin >> n;
    for (int i = 1; i <= n; i++) {
        for (int j = 1; j <= i; j++) {
            if (j % 3 == 0)
                cout << "# ";
            else
                cout << j << " ";
        }
        cout << endl;
    }
    return 0;
}
```

```text
n = 6
1 
1 2 
1 2 # 
1 2 # 4 
1 2 # 4 5 
1 2 # 4 5 # 
```


Tabel tracing per baris:

| `i` | Nilai `j` yang dijalani | Cek `j % 3 == 0` | Output baris |
|---|---|---|---|
| 1 | 1..1 | tidak ada yang benar | `1 ` |
| 2 | 1..2 | tidak ada yang benar | `1 2 ` |
| 3 | 1..3 | j=3 benar | `1 2 # ` |
| 4 | 1..4 | j=3 benar | `1 2 # 4 ` |
| 5 | 1..5 | j=3 benar | `1 2 # 4 5 ` |
| 6 | 1..6 | j=3 benar, j=6 benar | `1 2 # 4 5 # ` |
:::

**Pola papan catur (0/1).** Nilai yang dicetak dapat bergantung pada `i` **dan** `j` sekaligus. Misalnya `(i + j) % 2` menghasilkan 0 dan 1 berselang-seling:

```cpp
#include <iostream>
using namespace std;

int main()
{
    for (int i = 1; i <= 4; i++) {
        for (int j = 1; j <= 6; j++)
            cout << (i + j) % 2 << " ";
        cout << endl;
    }
    return 0;
}
```

```text
0 1 0 1 0 1 
1 0 1 0 1 0 
0 1 0 1 0 1 
1 0 1 0 1 0 
```

## 6.5 Nested Loop untuk Perhitungan

::: contoh
**Bilangan prima dari 2 sampai N.** Bilangan $k$ prima bila tidak habis dibagi bilangan mana pun dari 2 sampai $k-1$ (cukup sampai $\sqrt{k}$, yaitu selama `p * p <= k`). Loop luar memilih kandidat $k$; loop dalam (`while`) mencari pembagi. Variabel `prima` berperan sebagai **penanda (flag)**.

```cpp
#include <iostream>
using namespace std;

int main()
{
    int N, banyak = 0;
    cout << "Bilangan prima sampai N = ";
    cin >> N;
    for (int k = 2; k <= N; k++) {
        bool prima = true;
        int p = 2;
        while (p * p <= k && prima) {
            if (k % p == 0)
                prima = false;       // ditemukan pembagi
            p++;
        }
        if (prima) {
            cout << k << " ";
            banyak++;
        }
    }
    cout << endl << "Ada " << banyak << " bilangan prima" << endl;
    return 0;
}
```

```text
Bilangan prima sampai N = 50
2 3 5 7 11 13 17 19 23 29 31 37 41 43 47 
Ada 15 bilangan prima
```


Tracing loop dalam untuk beberapa nilai `k`:

| `k` | Nilai `p` yang dicoba (`k % p`) | `prima` | Prima? |
|---|---|---|---|
| 7 | p=2 (1) | true | ya |
| 9 | p=2 (1), p=3 (0) | false | tidak |
| 11 | p=2 (1), p=3 (2) | true | ya |
| 12 | p=2 (0) | false | tidak |
| 25 | p=2 (1), p=3 (1), p=4 (1), p=5 (0) | false | tidak |
| 29 | p=2 (1), p=3 (2), p=4 (1), p=5 (4) | true | ya |
:::

Loop luar dan loop dalam tidak harus `for`; kombinasi `while`, `do-while`, dan `for` juga dapat disarangkan. Yang penting, penampung yang harus dimulai ulang untuk setiap baris (misalnya jumlah per baris atau penanda `prima` di atas) **dideklarasikan atau di-*reset* di dalam loop luar**, sebelum loop dalam dimulai.

::: peringatan
- Memakai **variabel pencacah yang sama** untuk loop luar dan dalam (misalnya keduanya `i`): loop dalam mengubah pencacah loop luar sehingga hasil kacau atau tidak berhenti.
- Meletakkan `cout << endl;` di **dalam** loop dalam (setiap angka pindah baris) atau **di luar** loop luar (semua tercetak dalam satu baris). Tempat yang benar: setelah loop dalam selesai, masih di dalam loop luar.
- Lupa me-*reset* penampung (jumlah/pangkat/flag) di awal setiap iterasi loop luar.
- Batas loop dalam keliru (misalnya `j < i` padahal maksudnya `j <= i`). Cek dengan tabel analisis baris untuk $i = 1$ dan $i = n$.
- Untuk pola rata kanan/piramida, lupa bahwa jumlah spasi juga harus berubah per baris.
:::

::: ringkasan
- Untuk setiap iterasi loop luar, loop dalam berjalan penuh. Total iterasi = $m \times n$ (batas tetap) atau $\frac{n(n+1)}{2}$ (bila loop dalam sampai $i$).
- Pola: loop luar = baris, loop dalam = kolom/isi baris, `endl` setelah loop dalam.
- Langkah membuat pola: gambar pola untuk $n$ kecil → tabel baris $i$ vs banyak spasi/bintang/angka → rumus dalam $i$ dan $n$ → kode → uji dengan dua nilai $n$.
- Kondisi di dalam loop dalam (`if` + `%`) dapat mengganti karakter tertentu pada pola.
- Penanda (flag) `bool` berguna untuk menandai hasil pencarian di loop dalam.
:::

::: latihan
1. Berapa kali `cout << "*"` dijalankan pada: (a) `for (i = 1; i <= 5; i++) for (j = 1; j <= 3; j++) cout << "*";` (b) `for (i = 1; i <= 6; i++) for (j = i; j <= 6; j++) cout << "*";`
2. Tuliskan output potongan berikut dan buat tabel tracing `i` dan `j`:
   ```text
   for (int i = 1; i <= 3; i++) {
       for (int j = i; j <= 3; j++)
           cout << i * j << " ";
       cout << endl;
   }
   ```
3. Buat program yang menampilkan pola segitiga rata kanan terbalik untuk $n$ masukan pengguna (contoh $n = 4$: baris pertama `****`, terakhir `   *`).
4. Buat program yang menampilkan pola huruf berikut untuk $n = 4$: baris 1 `A`, baris 2 `A B`, baris 3 `A B C`, baris 4 `A B C D`. (Petunjuk: `char c = 'A' + j - 1;`.)
5. Buat program pola angka $1..i$ untuk $n$ baris, tetapi angka yang **habis dibagi 4** diganti tanda `@`. Uji untuk $n = 9$ (cukup tuliskan tiga baris terakhir outputnya).
6. Ubah program bilangan prima agar hanya menampilkan banyaknya bilangan prima antara 100 dan 200.
:::

# Sesi 7: Perintah `break`, `continue`, dan `goto`

::: ringkasan
**Tujuan belajar.** Setelah sesi ini Anda mampu: (1) menjelaskan logika `break`, `continue`, dan `goto`; (2) memakai `break` untuk menghentikan perulangan lebih awal dan keluar dari `switch`; (3) memakai `continue` untuk melewati sisa satu iterasi; (4) menjelaskan cara kerja `goto` dan label, serta alasan pemakaiannya dibatasi; (5) menelusuri program yang memuat ketiga perintah tersebut.
:::

## 7.1 Perintah Lompat (Jump Statement)

Secara normal, perulangan berhenti hanya ketika kondisinya salah. C/C++ menyediakan **perintah lompat** untuk mengubah alur itu:

| Perintah | Efek | Dipakai di |
|---|---|---|
| `break` | Keluar **seketika** dari loop (atau `switch`) terdekat; lanjut ke pernyataan setelah loop | `for`, `while`, `do-while`, `switch` |
| `continue` | Melewati **sisa badan** pada iterasi sekarang, lalu lanjut ke iterasi berikutnya | `for`, `while`, `do-while` |
| `goto label` | Melompat ke baris yang diberi `label:` di dalam fungsi yang sama | Di mana saja dalam satu fungsi |
| `return` | Keluar dari fungsi (di `main`: program selesai) | Fungsi |

```dot "Gambar 6. Alur break dan continue di dalam loop for"
digraph G {
  rankdir=TB; size="5.6,4.4"; nodesep=0.45; ranksep=0.3;
  node [fontname="Liberation Sans", fontsize=10]; edge [fontname="Liberation Sans", fontsize=9];
  a [shape=box, label="inisialisasi"]; k [shape=diamond, label="kondisi?"];
  b1 [shape=box, label="badan bagian atas"]; c1 [shape=diamond, label="syarat\nbreak?"];
  c2 [shape=diamond, label="syarat\ncontinue?"]; b2 [shape=box, label="badan bagian bawah"];
  u [shape=box, label="pembaruan (i++)"]; x [shape=box, label="setelah loop", style=filled, fillcolor="#e6edf5"];
  a -> k; k -> b1 [label="benar"]; k -> x [label="salah"];
  b1 -> c1; c1 -> x [label="ya: break", color="#a32626", fontcolor="#a32626"];
  c1 -> c2 [label="tidak"]; c2 -> u [label="ya: continue", color="#23753a", fontcolor="#23753a"];
  c2 -> b2 [label="tidak"]; b2 -> u; u -> k;
}
```

Perhatikan: pada `for`, `continue` melompat ke **pembaruan** (`i++`), lalu kondisi diperiksa lagi.

## 7.2 Perintah `break`

**Di dalam `switch`** (sesi 4): `break` mengakhiri `case` agar tidak jatuh ke `case` berikutnya.

**Di dalam loop**: `break` menghentikan loop begitu tujuan tercapai, tanpa menunggu kondisi loop menjadi salah. Pola khasnya adalah **pencarian**: berhenti saat yang dicari ditemukan.

```cpp
#include <iostream>
using namespace std;

int main()
{
    int n;
    cout << "Cari pembagi terkecil (>1) dari: ";
    cin >> n;
    int i;
    for (i = 2; i <= n; i++) {
        cout << "  coba " << i << endl;
        if (n % i == 0)
            break;                  // ketemu, hentikan loop
    }
    cout << "Pembagi terkecil " << n << " adalah " << i << endl;
    if (i == n)
        cout << n << " adalah bilangan prima" << endl;
    return 0;
}
```

```text
Cari pembagi terkecil (>1) dari: 91
  coba 2
  coba 3
  coba 4
  coba 5
  coba 6
  coba 7
Pembagi terkecil 91 adalah 7
```

Tanpa `break`, loop akan terus mencoba sampai 91. Dengan `break`, loop berhenti di `i` = 7 dan nilai `i` itulah yang dipakai setelah loop.

**`break` pada loop tak berhingga yang disengaja.** Kadang kondisi berhenti baru diketahui di tengah badan loop. Pola `while (true)` + `break` cocok untuk itu:

```cpp
#include <iostream>
using namespace std;

int main()
{
    int saldo = 0, setor, minggu = 0;
    const int TARGET = 500000;
    while (true) {
        cout << "Setoran minggu ke-" << minggu + 1 << " (0 = berhenti): ";
        cin >> setor;
        if (setor == 0)
            break;                      // pengguna berhenti
        minggu++;
        saldo += setor;
        if (saldo >= TARGET) {
            cout << "Target tercapai!" << endl;
            break;                      // target tercapai
        }
    }
    cout << "Saldo " << saldo << " setelah " << minggu << " minggu" << endl;
    return 0;
}
```

```text
Setoran minggu ke-1 (0 = berhenti): 150000
Setoran minggu ke-2 (0 = berhenti): 200000
Setoran minggu ke-3 (0 = berhenti): 175000
Target tercapai!
Saldo 525000 setelah 3 minggu
```

**`break` hanya keluar dari loop terdalam.** Pada nested loop, `break` di loop dalam tidak menghentikan loop luar:

```cpp
#include <iostream>
using namespace std;

int main()
{
    for (int i = 1; i <= 3; i++) {
        for (int j = 1; j <= 5; j++) {
            if (j > i)
                break;              // hanya menghentikan loop j
            cout << j << " ";
        }
        cout << "| i = " << i << " selesai" << endl;
    }
    return 0;
}
```

```text
1 | i = 1 selesai
1 2 | i = 2 selesai
1 2 3 | i = 3 selesai
```

## 7.3 Perintah `continue`

`continue` **tidak** menghentikan loop; ia hanya melewati pernyataan sisa pada iterasi sekarang. Gunanya untuk "menyaring" data yang tidak perlu diproses.

```cpp
#include <iostream>
using namespace std;

int main()
{
    int jumlah = 0;
    cout << "Bilangan 1..20 yang bukan kelipatan 3 atau 4:" << endl;
    for (int i = 1; i <= 20; i++) {
        if (i % 3 == 0 || i % 4 == 0)
            continue;                // lewati sisa badan, lanjut ke i++
        cout << i << " ";
        jumlah += i;
    }
    cout << endl << "Jumlahnya = " << jumlah << endl;
    return 0;
}
```

```text
Bilangan 1..20 yang bukan kelipatan 3 atau 4:
1 2 5 7 10 11 13 14 17 19 
Jumlahnya = 99
```


Tracing delapan iterasi pertama:

| `i` | <code>i % 3 == 0 &#124;&#124; i % 4 == 0</code> | Aksi | `jumlah` |
|---|---|---|---|
| 1 | salah | cetak, tambahkan | 1 |
| 2 | salah | cetak, tambahkan | 3 |
| 3 | **benar** | `continue` → langsung `i++` | 3 |
| 4 | **benar** | `continue` → langsung `i++` | 3 |
| 5 | salah | cetak, tambahkan | 8 |
| 6 | **benar** | `continue` → langsung `i++` | 8 |
| 7 | salah | cetak, tambahkan | 15 |
| 8 | **benar** | `continue` → langsung `i++` | 15 |
| ... | | | |

::: peringatan
**`continue` di dalam `while` dapat menyebabkan infinite loop.** Pada `for`, `continue` tetap menjalankan pembaruan `i++`. Pada `while`, pembaruan biasanya ditulis di **akhir badan**, sehingga ikut terlewati oleh `continue`:

```cpp
int i = 1;
while (i <= 10) {
    if (i % 2 == 0)
        continue;      // SALAH: i++ di bawah terlewati, i tetap 2 selamanya
    cout << i << " ";
    i++;
}
```

Perbaikan: lakukan pembaruan **sebelum** `continue`, misalnya pindahkan `i++` ke awal badan loop (dengan menyesuaikan nilai awal), atau tulis `i++;` tepat sebelum `continue;`.
:::

## 7.4 Perintah `goto` dan Label

`goto` melompat tanpa syarat ke **label**, yaitu nama yang diikuti titik dua, di dalam fungsi yang sama.

```text
goto nama_label;
...
nama_label:
    pernyataan;
```

Contoh: mengulang input dengan `goto` (meniru perilaku `do-while`).

```cpp
#include <iostream>
using namespace std;

int main()
{
    int pin, percobaan = 0;
    const int PIN_BENAR = 2468;

ulang:
    percobaan++;
    cout << "Masukkan PIN: ";
    cin >> pin;
    if (pin != PIN_BENAR) {
        if (percobaan < 3) {
            cout << "PIN salah, sisa " << 3 - percobaan << " kali." << endl;
            goto ulang;
        }
        cout << "Kartu diblokir." << endl;
        goto selesai;
    }
    cout << "Login berhasil pada percobaan ke-" << percobaan << endl;

selesai:
    cout << "Terima kasih." << endl;
    return 0;
}
```

```text
Masukkan PIN: 1111
PIN salah, sisa 2 kali.
Masukkan PIN: 2468
Login berhasil pada percobaan ke-2
Terima kasih.
```

```text
Masukkan PIN: 1111
PIN salah, sisa 2 kali.
Masukkan PIN: 1234
PIN salah, sisa 1 kali.
Masukkan PIN: 9999
Kartu diblokir.
Terima kasih.
```

Program yang sama lebih mudah dibaca bila ditulis dengan perulangan dan `break`:

```cpp
#include <iostream>
using namespace std;

int main()
{
    int pin, percobaan;
    const int PIN_BENAR = 2468;
    bool berhasil = false;

    for (percobaan = 1; percobaan <= 3; percobaan++) {
        cout << "Masukkan PIN: ";
        cin >> pin;
        if (pin == PIN_BENAR) {
            berhasil = true;
            break;
        }
        if (percobaan < 3)
            cout << "PIN salah, sisa " << 3 - percobaan << " kali." << endl;
    }
    if (berhasil)
        cout << "Login berhasil pada percobaan ke-" << percobaan << endl;
    else
        cout << "Kartu diblokir." << endl;
    cout << "Terima kasih." << endl;
    return 0;
}
```

```text
Masukkan PIN: 1111
PIN salah, sisa 2 kali.
Masukkan PIN: 2468
Login berhasil pada percobaan ke-2
Terima kasih.
```

**Satu-satunya pemakaian `goto` yang masih sering dianggap wajar** adalah keluar dari beberapa lapis loop sekaligus, karena `break` hanya keluar satu lapis:

```cpp
#include <iostream>
using namespace std;

int main()
{
    // cari pasangan (x, y) pertama dengan x*x + y*y == 100, x dan y 1..10
    for (int x = 1; x <= 10; x++) {
        for (int y = 1; y <= 10; y++) {
            if (x * x + y * y == 100) {
                cout << "Ketemu: x = " << x << ", y = " << y << endl;
                goto keluar;        // keluar dari kedua loop
            }
        }
    }
    cout << "Tidak ditemukan" << endl;
keluar:
    cout << "Pencarian selesai" << endl;
    return 0;
}
```

```text
Ketemu: x = 6, y = 8
Pencarian selesai
```

**Mengapa `goto` dihindari?** Lompatan bebas membuat alur program sulit diikuti ("kode spageti"), sulit diuji, dan mudah menimbulkan kesalahan. Edsger W. Dijkstra menulis surat terkenal *Go To Statement Considered Harmful* (1968) yang mendorong **pemrograman terstruktur**: semua alur cukup dibangun dari runtunan, pemilihan, dan pengulangan. Alternatif `goto`: perulangan (`while`, `do-while`), `break`/`continue`, variabel penanda (flag), atau `return` dari fungsi (sesi 9).

## 7.5 Perbandingan `break`, `continue`, dan `goto`

| Aspek | `break` | `continue` | `goto` |
|---|---|---|---|
| Loop tetap berjalan? | Tidak, loop terdekat berhenti | Ya, lanjut iterasi berikut | Tergantung letak label |
| Ke mana lompatnya | Pernyataan setelah loop/`switch` | Pembaruan (`for`) atau kondisi (`while`) | Label mana pun di fungsi yang sama |
| Berlaku di `switch` | Ya | Tidak (tidak untuk `switch` sendiri) | Ya |
| Jangkauan pada nested loop | Satu lapis | Satu lapis | Bisa keluar banyak lapis |
| Anjuran | Wajar dipakai | Wajar dipakai | Hindari, kecuali alasan kuat |

::: contoh
**Menu dengan `do-while`, `switch`, `break`, dan `continue`.** Program menu konversi berikut menolak pilihan tidak valid dengan `continue` dan berhenti saat pengguna memilih 0.

```cpp
#include <iostream>
using namespace std;

int main()
{
    int pilih;
    double x;
    do {
        cout << "\n1. km -> m   2. kg -> g   0. Keluar" << endl;
        cout << "Pilih: ";
        cin >> pilih;
        if (pilih < 0 || pilih > 2) {
            cout << "Pilihan tidak ada." << endl;
            continue;                    // ke pemeriksaan kondisi do-while
        }
        if (pilih == 0)
            break;                       // keluar dari do-while
        cout << "Nilai: ";
        cin >> x;
        switch (pilih) {
            case 1: cout << x << " km = " << x * 1000 << " m" << endl; break;
            case 2: cout << x << " kg = " << x * 1000 << " g" << endl; break;
        }
    } while (true);
    cout << "Program selesai." << endl;
    return 0;
}
```

```text

1. km -> m   2. kg -> g   0. Keluar
Pilih: 1
Nilai: 2.5
2.5 km = 2500 m

1. km -> m   2. kg -> g   0. Keluar
Pilih: 5
Pilihan tidak ada.

1. km -> m   2. kg -> g   0. Keluar
Pilih: 2
Nilai: 0.75
0.75 kg = 750 g

1. km -> m   2. kg -> g   0. Keluar
Pilih: 0
Program selesai.
```

Pada `do-while`, `continue` melompat ke pemeriksaan kondisi `while (true)` sehingga menu tampil lagi. `break` di dalam `switch` hanya mengakhiri `case`, sedangkan `break` di luar `switch` (pada `if (pilih == 0)`) mengakhiri `do-while`.
:::

::: peringatan
- Mengira `break` di dalam `switch` yang berada di dalam loop akan menghentikan loop. Ia hanya keluar dari `switch`.
- Mengira `break` pada loop dalam menghentikan loop luar.
- Memakai `continue` di `while`/`do-while` sebelum pembaruan pencacah → infinite loop.
- Memakai `goto` untuk melompat masuk ke tengah blok atau melewati deklarasi variabel yang diinisialisasi; compiler C++ menolak lompatan seperti itu.
- Terlalu banyak `break`/`continue`/`goto` dalam satu loop membuat logika sulit ditelusuri. Bila bisa, tulis kondisi loop yang jelas.
:::

::: ringkasan
- `break`: hentikan loop/`switch` terdekat seketika.
- `continue`: lewati sisa iterasi sekarang; pada `for` lanjut ke pembaruan, pada `while`/`do-while` ke pemeriksaan kondisi.
- `goto label;` melompat ke `label:` dalam fungsi yang sama; dihindari dalam pemrograman terstruktur kecuali untuk keluar dari loop berlapis.
- Pola `while (true)` + `break` untuk loop yang kondisi berhentinya baru diketahui di tengah badan.
:::

::: latihan
1. Jelaskan perbedaan `break` dan `continue` dengan contoh loop `for` dari 1 sampai 10.
2. Tentukan output potongan berikut:
   ```text
   for (int i = 1; i <= 10; i++) {
       if (i == 8) break;
       if (i % 2 == 1) continue;
       cout << i << " ";
   }
   ```
3. Tentukan output potongan berikut dan berapa kali `cout << "#"` dijalankan:
   ```text
   for (int i = 1; i <= 4; i++) {
       for (int j = 1; j <= 4; j++) {
           if (j == i) continue;
           if (j > 3) break;
           cout << "#";
       }
       cout << endl;
   }
   ```
4. Buat program yang membaca bilangan bulat terus-menerus; bilangan ganjil dilewati (`continue`), bilangan genap dijumlahkan, dan program berhenti (`break`) bila jumlah bilangan genap sudah melebihi 100 atau input bernilai 0.
5. Tulis ulang program berikut tanpa `goto`:
   ```text
   int n = 1;
   awal:
   cout << n << " ";
   n = n * 2;
   if (n < 100) goto awal;
   ```
6. Mengapa `goto` dianggap berbahaya? Sebutkan satu situasi di mana `goto` masih dapat diterima.
:::

# Gambaran Besar Setelah UTS (Sesi 9–15)

Setelah UTS, fokus bergeser dari "mengendalikan alur" ke "mengorganisasi program dan data". Semua materi ini tetap memakai fondasi sesi 1–7: tipe data, I/O, percabangan, dan perulangan. Bagian ini hanya gambaran agar Anda paham alurnya; pembahasan lengkap ada di sesi masing-masing.

## Sesi 9: Fungsi Tanpa Parameter dan Dengan Parameter

**Fungsi** adalah blok kode bernama yang dapat dipanggil berkali-kali. Program besar dipecah menjadi fungsi-fungsi kecil yang masing-masing mengerjakan satu tugas. Fungsi **tanpa parameter** selalu melakukan hal yang sama (misalnya menampilkan garis), sedangkan fungsi **dengan parameter** menerima nilai masukan. Fungsi dapat mengembalikan nilai dengan `return` (tipe `int`, `double`, dst.) atau tidak mengembalikan apa pun (`void`). Sebenarnya Anda sudah memakai fungsi sejak sesi 1: `main` adalah fungsi, dan `getline`, `sizeof`, `printf` adalah fungsi pustaka.

Kaitan dengan sesi 1–7: badan fungsi berisi percabangan dan perulangan yang sudah Anda kuasai. Misalnya, pengecekan bilangan prima (sesi 6) atau konversi nilai huruf (sesi 4) dapat dibungkus menjadi fungsi `bool prima(int k)` atau `string huruf(double nilai)`.

```cpp
#include <iostream>
using namespace std;

void garis()                         // tanpa parameter, tanpa nilai balik
{
    cout << "--------------------" << endl;
}

double luasPersegiPanjang(double p, double l)   // dengan parameter
{
    return p * l;
}

int main()
{
    garis();
    cout << "Luas = " << luasPersegiPanjang(4.5, 2) << endl;
    garis();
    return 0;
}
```

```text
--------------------
Luas = 9
--------------------
```

## Sesi 10: Fungsi Rekursif

**Rekursi** adalah fungsi yang memanggil dirinya sendiri untuk menyelesaikan versi masalah yang lebih kecil. Setiap fungsi rekursif harus memiliki **kasus dasar** (kondisi berhenti) dan **langkah rekursif** yang mendekati kasus dasar. Bila kasus dasar terlupa, pemanggilan tidak pernah berhenti (mirip infinite loop) dan program kehabisan memori tumpukan (*stack overflow*).

Kaitan dengan sesi 5: banyak perulangan dapat ditulis ulang sebagai rekursi, misalnya faktorial ($n! = n \times (n-1)!$ dengan $0! = 1$), deret Fibonacci, dan FPB Euclid ($\text{FPB}(a,b) = \text{FPB}(b, a \% b)$, berhenti saat $b = 0$).

```cpp
#include <iostream>
using namespace std;

int faktorial(int n)
{
    if (n <= 1) return 1;              // kasus dasar
    return n * faktorial(n - 1);       // langkah rekursif
}

int main()
{
    cout << "5! = " << faktorial(5) << endl;   // 5*4*3*2*1
    return 0;
}
```

```text
5! = 120
```

## Sesi 11: Array, Array Multidimensi, dan Array sebagai Parameter

**Array** adalah kumpulan elemen bertipe sama yang disimpan berurutan dan diakses dengan **indeks** yang dimulai dari **0**: `int nilai[5];` memiliki elemen `nilai[0]` sampai `nilai[4]`. Array membuat data yang dibaca dengan perulangan (sesi 5) dapat **disimpan semua**, sehingga bisa diolah berkali-kali (misalnya menghitung rata-rata, lalu menghitung berapa data di atas rata-rata). **Array dua dimensi** (`int m[3][4];`) cocok untuk tabel atau matriks dan diproses dengan nested loop (sesi 6). Array juga dapat dikirim ke fungsi sebagai parameter (sesi 9).

```cpp
#include <iostream>
using namespace std;

int main()
{
    int nilai[5] = {70, 85, 64, 90, 78};
    int total = 0;
    for (int i = 0; i < 5; i++)
        total += nilai[i];
    double rata = total / 5.0;
    cout << "Rata-rata = " << rata << ", di atas rata-rata:";
    for (int i = 0; i < 5; i++)
        if (nilai[i] > rata) cout << " " << nilai[i];
    cout << endl;
    return 0;
}
```

```text
Rata-rata = 77.4, di atas rata-rata: 85 90 78
```

## Sesi 12: String dan Fungsi-Fungsi String

**String** adalah deretan karakter. Di C, string disimpan sebagai array `char` yang diakhiri karakter nol `'\0'` dan diolah dengan fungsi `<cstring>` seperti `strlen`, `strcpy`, `strcat`, `strcmp`. Di C++, kelas `string` (sudah Anda pakai bersama `getline` pada sesi 3) menyediakan operasi yang lebih mudah: `length()`, penggabungan dengan `+`, perbandingan dengan `==`, `substr()`, `find()`, dan akses karakter `s[i]`. Karena string pada dasarnya array karakter, pengolahannya memakai perulangan (sesi 5) dan pengetahuan kode ASCII (sesi 2).

```cpp
#include <iostream>
#include <string>
using namespace std;

int main()
{
    string nama = "algoritma";
    int vokal = 0;
    for (int i = 0; i < (int) nama.length(); i++)
        if (nama[i] == 'a' || nama[i] == 'i' || nama[i] == 'u' ||
            nama[i] == 'e' || nama[i] == 'o')
            vokal++;
    cout << nama << " (" << nama.length() << " huruf, " << vokal << " vokal)" << endl;
    cout << "3 huruf pertama: " << nama.substr(0, 3) << endl;
    return 0;
}
```

```text
algoritma (9 huruf, 4 vokal)
3 huruf pertama: alg
```

## Sesi 13: Pointer

**Pointer** adalah variabel yang menyimpan **alamat memori** variabel lain. Operator `&` mengambil alamat sebuah variabel, dan operator `*` (dereferensi) mengakses nilai di alamat yang ditunjuk. Anda sebenarnya sudah bertemu `&` pada `scanf("%d", &n)` di sesi 3: `scanf` butuh alamat agar bisa mengisi variabel. Pointer penting untuk memahami hubungan array dan memori (nama array adalah alamat elemen pertamanya), untuk mengubah variabel milik pemanggil dari dalam fungsi, dan untuk alokasi memori dinamis (`new`/`delete`).

```cpp
#include <iostream>
using namespace std;

int main()
{
    int skor = 75;
    int *p = &skor;          // p menyimpan alamat skor
    *p = *p + 10;            // ubah skor melalui pointer
    cout << "skor = " << skor << ", *p = " << *p << endl;
    return 0;
}
```

```text
skor = 85, *p = 85
```

## Sesi 14: Struktur (`struct`)

**`struct`** mengelompokkan beberapa data **berbeda tipe** yang saling berkaitan menjadi satu tipe baru, misalnya data mahasiswa yang terdiri atas NIM (`string`), nama (`string`), dan IPK (`double`). Anggota diakses dengan operator titik: `mhs.ipk`. Struct sering dipadukan dengan array (`Mahasiswa kelas[30];`) sehingga terbentuk "tabel data" yang diolah dengan perulangan dan percabangan dari sesi 4–6, misalnya mencari mahasiswa dengan IPK tertinggi.

```cpp
#include <iostream>
#include <string>
using namespace std;

struct Mahasiswa {
    string nama;
    int sks;
    double ipk;
};

int main()
{
    Mahasiswa m;
    m.nama = "Rina";
    m.sks = 20;
    m.ipk = 3.62;
    cout << m.nama << ": " << m.sks << " SKS, IPK " << m.ipk << endl;
    return 0;
}
```

```text
Rina: 20 SKS, IPK 3.62
```

## Sesi 15: Pengenalan OOP, Class, dan Object

**Pemrograman berorientasi objek (OOP)** memandang program sebagai kumpulan **objek** yang memiliki **data (atribut)** dan **perilaku (method/fungsi anggota)**. **Class** adalah cetak biru, **object** adalah wujud nyatanya. Class mirip `struct` yang ditambah fungsi dan pengaturan akses (`private` untuk data yang disembunyikan, `public` untuk antarmuka). Konsep pokok OOP: enkapsulasi, pewarisan (*inheritance*), dan polimorfisme. Inilah fitur utama yang membedakan C++ dari C (sesi 1: "C with Classes").

```cpp
#include <iostream>
using namespace std;

class Persegi {
private:
    double sisi;
public:
    Persegi(double s) { sisi = s; }          // konstruktor
    double luas() { return sisi * sisi; }
    double keliling() { return 4 * sisi; }
};

int main()
{
    Persegi ubin(2.5);                       // object dari class Persegi
    cout << "Luas = " << ubin.luas() << ", keliling = " << ubin.keliling() << endl;
    return 0;
}
```

```text
Luas = 6.25, keliling = 10
```

```dot "Gambar 7. Bagaimana materi sesi 1–7 dipakai lagi setelah UTS"
digraph G {
  rankdir=LR; size="6.4,3"; nodesep=0.2; ranksep=0.5;
  node [fontname="Liberation Sans", fontsize=9.5, shape=box, style="rounded,filled", fillcolor="#e6edf5"];
  edge [color="#666666", arrowsize=0.6];
  a [label="Tipe data & variabel (S2)"]; b [label="Input/output (S3)"]; c [label="Percabangan (S4)"];
  d [label="Perulangan (S5)"]; e [label="Nested loop (S6)"]; f [label="break/continue (S7)"];
  g [label="Fungsi & rekursi (S9-10)", fillcolor="#f2f4f7"]; h [label="Array & string (S11-12)", fillcolor="#f2f4f7"];
  i [label="Pointer (S13)", fillcolor="#f2f4f7"]; j [label="Struct & class (S14-15)", fillcolor="#f2f4f7"];
  a -> i; a -> j; b -> h; c -> g; d -> g; d -> h; e -> h; f -> h; g -> j; h -> j; i -> h;
}
```

# Persiapan UTS

## Ringkasan Padat Sesi 1–7

| Sesi | Inti yang wajib dikuasai |
|---|---|
| 1 | C: Dennis Ritchie, Bell Labs, 1972 (dari B dan BCPL). C++: Bjarne Stroustrup, 1979 "C with Classes", nama C++ 1983, standar ISO C++98. Lembar kerja: Dev-C++ (F11) / cpp.sh (Run). Struktur: `#include`, `using namespace std;`, `int main() { ... return 0; }`, komentar, `;` di akhir pernyataan, case-sensitive. Jenis error: sintaks, runtime, logika |
| 2 | Variabel (nama + tipe + nilai, dapat berubah) vs konstanta (`const`, `#define`, literal). Tipe: `int`, `float`/`double`, `char`, `bool`, `string`. Aturan identifier. Operator `+ - * / %`, `+=` dst., `x++` vs `++x`. Pembagian bulat dan casting `(double) a / b` |
| 3 | `cout <<`, `cin >>`, `endl` (baris baru + flush) vs `"\n"`. `cin >>` berhenti di spasi dan meninggalkan Enter; `getline(cin, s)` membaca satu baris; `cin.ignore(1000, '\n')` sebelum `getline`. `<iomanip>`: `fixed`, `setprecision`, `setw`, `left`/`right`. Gaya C: `printf`/`scanf` dengan `%d`, `%lf`, `&` |
| 4 | Runtunan, pemilihan, pengulangan. `if`, `if-else`, `if-else if` (urutan penting), `if` bersarang, ternary `?:`. Operator relasional dan logika `&&`, <code>&#124;&#124;</code>, `!`. `switch`–`case`–`break`–`default` untuk `int`/`char`; fall-through bila tanpa `break` |
| 5 | Komponen loop: inisialisasi, kondisi, badan, pembaruan. `while` (cek dulu, 0+ kali), `do-while` (minimal 1 kali, akhiri `;`), `for` (iterasi diketahui). Pola: pencacah, akumulasi (awal 0), perkalian (awal 1), maks/min (awal = data pertama), rata-rata, digit (`%10`, `/10`), sentinel |
| 6 | Loop dalam berjalan penuh untuk setiap iterasi loop luar; total $m \times n$ atau $n(n+1)/2$. Pola: loop luar = baris, loop dalam = isi, `endl` setelah loop dalam. Analisis baris: spasi dan bintang sebagai rumus $i$, $n$. `if` + `%` di loop dalam untuk penggantian karakter |
| 7 | `break` keluar dari loop/`switch` terdekat; `continue` lewati sisa iterasi (hati-hati di `while`); `goto label;` melompat dalam satu fungsi, dihindari (Dijkstra 1968), kecuali keluar dari loop berlapis |

## Tabel Sintaks Kunci

| Kebutuhan | Sintaks C++98 |
|---|---|
| Deklarasi dan inisialisasi | `int n = 0; double r = 2.5; char c = 'Y'; string s = "abc";` |
| Konstanta | `const double PI = 3.14159;` atau `#define MAKS 100` |
| Output berformat | `cout << fixed << setprecision(2) << setw(8) << x << endl;` |
| Input angka / satu kata | `cin >> a >> b;` |
| Input satu baris | `cin.ignore(1000, '\n'); getline(cin, s);` |
| Percabangan | `if (k1) {...} else if (k2) {...} else {...}` |
| Pilihan nilai | `switch (x) { case 1: ...; break; default: ...; }` |
| Rentang nilai | `if (a <= x && x <= b)` |
| Genap / kelipatan | `x % 2 == 0`, `x % k == 0` |
| Perulangan berhitung | `for (int i = 1; i <= n; i++) {...}` |
| Perulangan bersyarat | `while (kondisi) {...}` / `do {...} while (kondisi);` |
| Nested loop pola | `for (i...) { for (j...) cout << ...; cout << endl; }` |
| Rata-rata real | `double rata = (double) total / n;` |
| Lompat | `break;` `continue;` `goto label;` ... `label:` |

## Strategi Menjawab Tipe Soal

**1. Soal konsep/esai ("jelaskan", "apa perbedaan").** Jawab dengan pola: *definisi singkat → cara kerja → contoh kode kecil → perbedaan dalam tabel atau poin*. Misalnya untuk "perbedaan `while` dan `do-while`": sebutkan letak pemeriksaan kondisi, jumlah iterasi minimal, dan beri contoh kondisi awal salah. Gunakan bahasa sendiri.

**2. Soal menelusuri (tracing) atau menebak output.** Buat tabel dengan kolom setiap variabel dan kondisi. Tulis satu baris per iterasi, termasuk pemeriksaan kondisi terakhir yang membuat loop berhenti. Perhatikan: pembagian bulat, `x++` vs `++x`, posisi `endl`, spasi di output, `break`/`continue`.

**3. Soal membuat program.** Langkah:

1. Tulis tabel IPO (input apa, proses apa, output apa).
2. Tentukan struktur kontrol: perlu percabangan? perulangan? berapa lapis?
3. Tulis kerangka program (include, `main`, deklarasi variabel dengan nilai awal yang tepat).
4. Isi bagian input (beri prompt), proses, output (format rapi).
5. **Uji dengan data** yang diminta soal, ditambah kasus batas (nilai tepat di batas grade, $n = 1$, data negatif). Hitung manual satu kasus untuk mencocokkan.
6. Lampirkan kode dan screenshot output (kode + output terlihat) bila diminta.

**4. Soal mencari kesalahan program.** Periksa berurutan dengan daftar cek berikut, lalu tulis tabel *baris – kesalahan – perbaikan* dan versi program yang benar:

| Cek | Contoh kesalahan |
|---|---|
| Header dan namespace | `#include <iostream>` hilang, `using namespace std` tanpa `;` |
| Titik koma dan kurung | `;` hilang, `{ }` atau `( )` tidak berpasangan |
| Ejaan dan huruf besar | `Cout`, `Endl`, `Int`, `mian` |
| Arah operator | `cin << x`, `cout >> x` |
| Tipe dan deklarasi | Variabel belum dideklarasikan, `string` tanpa `<string>` |
| Nilai awal | Penampung jumlah tidak diberi 0 |
| Logika | `=` vs `==`, `;` setelah `if`/`for`, pembagian bulat, urutan `if-else if`, rentang `a <= x <= b` |

::: catatan
Saat ujian bersifat mandiri, tulis program dengan gaya sendiri dan pastikan Anda dapat menjelaskan setiap barisnya. Program yang sederhana, rapi, dan teruji lebih bernilai daripada program panjang yang belum dijalankan.
:::

## Soal Latihan Campuran

::: latihan
**Soal 1 (konsep).** Jelaskan perbedaan variabel dan konstanta. Berikan contoh deklarasi konstanta dengan `const` dan dengan `#define`, serta jelaskan apa yang terjadi bila nilai konstanta `const` diubah di dalam program.
:::

::: latihan
**Soal 2 (tracing).** Tentukan output potongan program berikut dengan tabel tracing:

```text
int a = 3, b = 0;
for (int i = 1; i <= 4; i++) {
    if (i % 2 == 0)
        b += a * i;
    else
        b -= i;
}
cout << a << " " << b;
```
:::

::: latihan
**Soal 3 (cari kesalahan).** Program berikut dimaksudkan membaca $n$ bilangan lalu menampilkan rata-ratanya dengan 2 desimal. Temukan minimal enam kesalahan (sintaks maupun logika), jelaskan, lalu tulis versi yang benar.

```text
#include <iostream>
using namespace std

int main()
{
    int n, total;
    cout << "Banyak data: ";
    cin << n;
    for (int i = 1; i <= n; i++);
    {
        int x;
        cin >> x;
        total = total + x
    }
    if (n > 0)
        cout << "Rata-rata: " << total / n << endl;
    return 0;
```
:::

::: latihan
**Soal 4 (I/O).** Sebuah program membaca jumlah tiket dengan `cin >> jumlah;` lalu nama pemesan lengkap dengan `getline(cin, nama);`. Saat dijalankan, program tidak memberi kesempatan mengetik nama. Jelaskan penyebabnya dan tuliskan dua cara memperbaikinya.
:::

::: latihan
**Soal 5 (percabangan).** Tarif air bulanan: 10 m³ pertama Rp3.000/m³, pemakaian di atas 10 sampai 20 m³ Rp4.500/m³, pemakaian di atas 20 m³ Rp6.000/m³, ditambah biaya beban tetap Rp10.000. Buat program yang membaca pemakaian (m³, bilangan bulat) dan menampilkan total tagihan. Uji dengan 8 m³ dan 25 m³.
:::

::: latihan
**Soal 6 (perulangan dan pencacah).** Buat program yang membaca $n$, lalu $n$ nilai ujian dengan `for`. Tampilkan banyak mahasiswa yang lulus (nilai ≥ 56), persentase kelulusan (2 desimal), dan nilai terendah. Uji dengan $n = 6$: 78, 45, 90, 56, 32, 66.
:::

::: latihan
**Soal 7 (nested loop).** Buat program yang menampilkan pola belah ketupat bintang dengan $n$ masukan pengguna (baris tengah berisi $2n - 1$ bintang). Uji untuk $n = 3$.
:::

::: latihan
**Soal 8 (break dan continue).** Tentukan output program berikut dan jelaskan peran `break` dan `continue` di dalamnya.

```text
int k = 0, s = 0;
while (k < 20) {
    k += 3;
    if (k % 2 == 0) continue;
    if (k > 15) break;
    s += k;
    cout << k << " ";
}
cout << "| s = " << s;
```
:::


# Kunci Jawaban Latihan

Jawaban program di bawah ini adalah salah satu kemungkinan solusi; program lain yang menghasilkan output benar juga dapat diterima. Semua program telah dikompilasi dengan `g++ -std=c++98 -Wall` dan dijalankan dengan data uji yang ditampilkan.

## Materi Prasyarat

1. *Syntax error*: lupa `;` (program tidak terkompilasi). *Runtime error*: membagi bilangan bulat dengan nol (program berhenti mendadak). *Logic error*: rata-rata ditulis `a + b + c / 3` (program jalan, hasil salah; yang benar `(a + b + c) / 3.0`).
2. Pseudocode: `read(n1, n2, n3)`; `rata <- (n1 + n2 + n3) / 3`; `write(rata)`. Flowchart: Mulai → (jajar genjang) Baca n1, n2, n3 → (persegi panjang) rata = (n1+n2+n3)/3 → (jajar genjang) Tulis rata → Selesai.
3. $77_{10} = 1001101_2 = 4\text{D}_{16}$ (sisa bagi 2 berturut-turut: 1, 0, 1, 1, 0, 0, 1 dibaca dari bawah). $110110_2 = 32 + 16 + 4 + 2 = 54_{10}$.
4. `29 / 4` = 7; `29 % 4` = 1; `29.0 / 4` = 7.25; `4 % 9` = 4; `3 + 10 % 4 * 2` = 3 + 2 × 2 = 7.
5. `x % y == 2 && y > x` → `true && false` = **false**; `!(x < y) || y == 0` → `true || false` = **true**; `x / y * y + x % y` = 2 × 3 + 2 = **8** (selalu sama dengan `x` untuk bilangan positif).

## Sesi 1

1. BCPL (Martin Richards) → B (Ken Thompson, 1969–1970) → C (Dennis Ritchie, 1972, Bell Labs) → C++ (Bjarne Stroustrup, mulai 1979 sebagai "C with Classes", bernama C++ sejak 1983). Setiap bahasa dikembangkan dari pendahulunya; C++ menambahkan kelas/OOP pada C.
2. `#include <iostream>` menyertakan pustaka input-output (`cout`, `cin`, `endl`). `using namespace std;` membuat nama dari pustaka standar dapat ditulis tanpa awalan. Tanpa itu: `std::cout << "Hai" << std::endl;`.
3. Dev-C++: dapat dipakai tanpa internet, file tersimpan di komputer, pesan error lebih lengkap dan proyek dapat terdiri atas banyak file. cpp.sh: tanpa instalasi, dapat dipakai di perangkat apa pun yang memiliki browser.
4. Kesalahan: (a) `using namespace std` tanpa `;`; (b) `int main();` tidak boleh diberi `;`; (c) tanda kutip penutup `"Belajar C++"` hilang; (d) kurung kurawal penutup `}` hilang. Versi benar:

```cpp
#include <iostream>
using namespace std;
int main()
{
    cout << "Belajar C++" << endl;
    return 0;
}
```

5. Program identitas mata kuliah:

```cpp
#include <iostream>
using namespace std;

int main()
{
    cout << "----------------------------------" << endl;
    cout << "Mata kuliah : Algoritma & Pemrograman" << endl;
    cout << "Kode        : 200301201" << endl;
    cout << "SKS         : 3" << endl;
    cout << "----------------------------------" << endl;
    return 0;
}
```

```text
----------------------------------
Mata kuliah : Algoritma & Pemrograman
Kode        : 200301201
SKS         : 3
----------------------------------
```

## Sesi 2

1. Jumlah mahasiswa: `int`; IPK: `double` (atau `float`); golongan darah: `string` (karena ada "AB"; bila hanya A/B/O cukup `char`); status aktif: `bool`; nama kota: `string`; harga rupiah: `int` (atau `double` bila ada sen).
2. Tidak sah: `2nilai` (diawali angka), `total harga` (mengandung spasi), `float` (kata kunci), `harga-satuan` (mengandung `-`). Sah: `nilai2`, `nilai_UTS`, `_jumlah`.
3. `b = a++ * 2` → `b` = 4 × 2 = 8, lalu `a` = 5. `c = --a + b` → `a` = 4, `c` = 4 + 8 = 12. `a += c % 4` → `a` = 4 + 0 = 4. Jadi **a = 4, b = 8, c = 12**.
4. `p / q` = 2; `p % q` = 6; `(double) p / q` = 2.75; `(double)(p / q)` = 2; `p / (double) q` = 2.75.
5. Konversi hari:

```cpp
#include <iostream>
using namespace std;

int main()
{
    int total, tahun, minggu, hari;
    cout << "Jumlah hari: ";
    cin >> total;
    tahun  = total / 365;
    minggu = (total % 365) / 7;
    hari   = (total % 365) % 7;
    cout << total << " hari = " << tahun << " tahun " << minggu
         << " minggu " << hari << " hari" << endl;
    return 0;
}
```

```text
Jumlah hari: 400
400 hari = 1 tahun 5 minggu 0 hari
```

6. `const` membuat variabel bertipe jelas yang nilainya tidak dapat diubah dan diperiksa oleh compiler. `#define` adalah makro: preprocessor mengganti teks nama dengan nilainya sebelum kompilasi, tanpa tipe data.

## Sesi 3

1. Keduanya membuat baris baru; `endl` juga mem-*flush* buffer output sehingga teks langsung tampil, sedangkan `"\n"` tidak.
2. Output: `2.8|   12|3   |` (`2.75` dibulatkan ke 1 desimal, `12` rata kanan selebar 5, `3` rata kiri selebar 4).
3. `cin >> nim` meninggalkan karakter Enter di buffer; `getline` langsung membacanya sebagai baris kosong. Perbaikan: tambahkan `cin.ignore(1000, '\n');` sebelum `getline`, atau pakai `getline(cin >> ws, alamat);`.
4. Program waktu tempuh:

```cpp
#include <iostream>
#include <iomanip>
#include <string>
using namespace std;

int main()
{
    string kota;
    double jarak, kecepatan;
    cout << "Kota tujuan    : ";
    getline(cin, kota);
    cout << "Jarak (km)     : ";
    cin >> jarak;
    cout << "Kecepatan (km/jam): ";
    cin >> kecepatan;
    cout << fixed << setprecision(2);
    cout << "Waktu tempuh ke " << kota << " = " << jarak / kecepatan << " jam" << endl;
    return 0;
}
```

```text
Kota tujuan    : Bandar Lampung
Jarak (km)     : 235
Kecepatan (km/jam): 60
Waktu tempuh ke Bandar Lampung = 3.92 jam
```

5. Versi C++ dari program gaya C:

```cpp
#include <iostream>
#include <iomanip>
using namespace std;

int main()
{
    int jumlah;
    double harga;
    cout << "Jumlah barang : ";
    cin >> jumlah;
    cout << "Harga satuan  : ";
    cin >> harga;
    cout << fixed << setprecision(2);
    cout << "Total bayar   : Rp " << jumlah * harga << endl;
    cout << "Diskon member : " << 5 << "%" << endl;
    return 0;
}
```

```text
Jumlah barang : 4
Harga satuan  : 12500
Total bayar   : Rp 50000.00
Diskon member : 5%
```

## Sesi 4

1. Pada `if-else if`, begitu satu kondisi benar, cabang lain dilewati. Pada beberapa `if` terpisah, **setiap** kondisi diperiksa sehingga lebih dari satu blok dapat dijalankan. Contoh: `if (n > 50) cout << "A"; if (n > 10) cout << "B";` dengan `n = 70` mencetak `AB`, sedangkan versi `else if` hanya mencetak `A`.
2. `x = 7`: `AC` (cabang `x > 5` benar, lalu `cout << "C"` di luar `if` selalu dijalankan). `x = 0`: `C`.
3. Program IMT:

```cpp
#include <iostream>
#include <iomanip>
using namespace std;

int main()
{
    double berat, tinggi, imt;
    cout << "Berat (kg) dan tinggi (m): ";
    cin >> berat >> tinggi;
    imt = berat / (tinggi * tinggi);
    cout << fixed << setprecision(1) << "IMT = " << imt << " -> ";
    if (imt < 18.5)      cout << "kurus" << endl;
    else if (imt < 25)   cout << "normal" << endl;
    else if (imt < 30)   cout << "gemuk" << endl;
    else                 cout << "obesitas" << endl;
    return 0;
}
```

```text
Berat (kg) dan tinggi (m): 68 1.70
IMT = 23.5 -> normal
```

4. Tambahkan `break;` di akhir setiap `case`, lengkapi `case 4` sampai `case 7` (Kamis, Jumat, Sabtu, Minggu), dan `default` mencetak "Nomor tidak valid".
5. Tarif parkir:

```cpp
#include <iostream>
using namespace std;

int main()
{
    char jenis;
    int jam, tarif;
    cout << "Jenis (M/C) dan lama parkir (jam): ";
    cin >> jenis >> jam;
    switch (jenis) {
        case 'M': case 'm': tarif = 2000; break;
        case 'C': case 'c': tarif = 5000; break;
        default:            tarif = 0;
    }
    if (tarif == 0) {
        cout << "Jenis kendaraan tidak dikenal" << endl;
    } else {
        double total = tarif * jam;
        if (jam > 5)
            total = total - 0.2 * total;     // diskon 20%
        cout << "Total bayar: Rp " << total << endl;
    }
    return 0;
}
```

```text
Jenis (M/C) dan lama parkir (jam): C 6
Total bayar: Rp 24000
```

Cek: $6 \times 5000 = 30.000$, diskon 20% → $24.000$.

6. `if (nilai >= 0 && nilai <= 100)` dan `if (h == 'a' || h == 'i' || h == 'u' || h == 'e' || h == 'o')`.

## Sesi 5

1. Bagian (a): `k` = 3, 7, 11, 15, 19, 23, 27 → **7 kali**, setelah loop `k` = 31. (b) `k`: 100 → 33 → 11 → 3 → 1 → **4 kali**, `k` = 1. (c) badan dijalankan **1 kali** (do-while), `k` = 6.
2. Tracing: (i=1, s=1) → (i=4, s=1+16=17) → (i=7, s=17+49=66) → i=10, kondisi `10 < 10` salah. Output: `66 10`.
3. `int x = 20; while (x > 0) { cout << x << " "; x -= 5; }` dan `int x = 20; do { cout << x << " "; x -= 5; } while (x > 0);` (keduanya mencetak `20 15 10 5`).
4. Deret bilangan ganjil:

```cpp
#include <iostream>
using namespace std;

int main()
{
    int n, jumlah = 0;
    cout << "n = ";
    cin >> n;
    for (int i = 1; i <= n; i++) {
        int suku = 2 * i - 1;
        jumlah += suku;
        cout << suku;
        if (i < n) cout << " + ";
    }
    cout << " = " << jumlah << endl;
    return 0;
}
```

```text
n = 4
1 + 3 + 5 + 7 = 16
```

5. Suhu tertinggi dan terendah (data bisa negatif, acuan awal = data pertama):

```cpp
#include <iostream>
using namespace std;

int main()
{
    int n;
    double t, maks = 0, min = 0;
    cout << "Banyak hari: ";
    cin >> n;
    for (int i = 1; i <= n; i++) {
        cout << "Suhu hari ke-" << i << ": ";
        cin >> t;
        if (i == 1) { maks = t; min = t; }
        if (t > maks) maks = t;
        if (t < min)  min = t;
    }
    cout << "Tertinggi " << maks << ", terendah " << min
         << ", selisih " << maks - min << endl;
    return 0;
}
```

```text
Banyak hari: 4
Suhu hari ke-1: -3.5
Suhu hari ke-2: 2
Suhu hari ke-3: -7
Suhu hari ke-4: 0.5
Tertinggi 2, terendah -7, selisih 9
```

6. Menu dengan `do-while` dan `switch`:

```cpp
#include <iostream>
using namespace std;

int main()
{
    int pilih;
    double a;
    do {
        cout << "1. Luas persegi  2. Luas lingkaran  0. Keluar\nPilih: ";
        cin >> pilih;
        switch (pilih) {
            case 1:
                cout << "Sisi: "; cin >> a;
                cout << "Luas = " << a * a << endl;
                break;
            case 2:
                cout << "Jari-jari: "; cin >> a;
                cout << "Luas = " << 3.14159 * a * a << endl;
                break;
            case 0:
                cout << "Selesai." << endl;
                break;
            default:
                cout << "Pilihan salah." << endl;
        }
    } while (pilih != 0);
    return 0;
}
```

```text
1. Luas persegi  2. Luas lingkaran  0. Keluar
Pilih: 1
Sisi: 6
Luas = 36
1. Luas persegi  2. Luas lingkaran  0. Keluar
Pilih: 2
Jari-jari: 10
Luas = 314.159
1. Luas persegi  2. Luas lingkaran  0. Keluar
Pilih: 0
Selesai.
```

## Sesi 6

1. Bagian (a): $5 \times 3 = 15$ kali. (b) $6 + 5 + 4 + 3 + 2 + 1 = 21$ kali.
2. Output dan tracing:

| `i` | Nilai `j` | Yang dicetak |
|---|---|---|
| 1 | 1, 2, 3 | `1 2 3` |
| 2 | 2, 3 | `4 6` |
| 3 | 3 | `9` |

3. Segitiga rata kanan terbalik (spasi $i - 1$, bintang $n - i + 1$):

```cpp
#include <iostream>
using namespace std;

int main()
{
    int n;
    cout << "n = ";
    cin >> n;
    for (int i = 1; i <= n; i++) {
        for (int s = 1; s <= i - 1; s++) cout << " ";
        for (int j = 1; j <= n - i + 1; j++) cout << "*";
        cout << endl;
    }
    return 0;
}
```

```text
n = 4
****
 ***
  **
   *
```

4. Pola huruf:

```cpp
#include <iostream>
using namespace std;

int main()
{
    int n = 4;
    for (int i = 1; i <= n; i++) {
        for (int j = 1; j <= i; j++) {
            char c = 'A' + j - 1;
            cout << c << " ";
        }
        cout << endl;
    }
    return 0;
}
```

```text
A 
A B 
A B C 
A B C D 
```

5. Ganti `if (j % 3 == 0)` pada program subbab 6.4 menjadi `if (j % 4 == 0)` dan cetak `"@ "`. Tiga baris terakhir untuk $n = 9$:


```text
1 2 3 @ 5 6 7 
1 2 3 @ 5 6 7 @ 
1 2 3 @ 5 6 7 @ 9 
```

6. Ubah loop luar menjadi `for (int k = 100; k <= 200; k++)`, hapus `cout << k`, dan tampilkan `banyak` di akhir. Hasilnya **21** bilangan prima (101, 103, 107, ..., 197, 199).

## Sesi 7

1. `break` menghentikan loop: `for (i = 1; i <= 10; i++) { if (i == 4) break; cout << i; }` mencetak `123`. `continue` melewati satu iterasi: `for (i = 1; i <= 10; i++) { if (i == 4) continue; cout << i; }` mencetak `1235678910`.
2. Output `2 4 6`: bilangan ganjil dilewati `continue`, dan loop berhenti saat `i == 8` sebelum 8 dicetak.
3. Output tiga baris `##` lalu satu baris `###`; `cout << "#"` dijalankan **9 kali**. Pada `i = 4`, saat `j = 4` kondisi `j == i` diperiksa lebih dulu sehingga `continue` (bukan `break`) yang dijalankan.
4. Program jumlah bilangan genap:

```cpp
#include <iostream>
using namespace std;

int main()
{
    int x, jumlah = 0;
    cout << "Masukkan bilangan (0 = selesai):" << endl;
    while (true) {
        cin >> x;
        if (x == 0) break;
        if (x % 2 != 0) continue;     // ganjil dilewati
        jumlah += x;
        if (jumlah > 100) break;
    }
    cout << "Jumlah bilangan genap = " << jumlah << endl;
    return 0;
}
```

```text
Masukkan bilangan (0 = selesai):
24
7
40
15
52
Jumlah bilangan genap = 116
```

5. Tanpa `goto`: `int n = 1; do { cout << n << " "; n = n * 2; } while (n < 100);` Output: `1 2 4 8 16 32 64`.
6. `goto` membuat alur melompat bebas sehingga program sulit dibaca, diuji, dan dirawat (kode spageti); pemrograman terstruktur cukup memakai runtunan, pemilihan, dan pengulangan. Masih dapat diterima untuk keluar sekaligus dari beberapa lapis loop bersarang.

## Persiapan UTS: Soal Latihan Campuran

**Soal 1.** Variabel adalah lokasi memori bernama yang nilainya dapat berubah; konstanta nilainya tetap selama program berjalan. Contoh: `const int MAKS_SKS = 24;` dan `#define PPN 0.11`. Mengubah konstanta `const` (misalnya `MAKS_SKS = 20;`) menyebabkan **error kompilasi** (*assignment of read-only variable*).

**Soal 2.**

| `i` | `i % 2 == 0` | Perubahan `b` | `b` |
|---|---|---|---|
| 1 | salah | `b -= 1` | -1 |
| 2 | benar | `b += 3*2` | 5 |
| 3 | salah | `b -= 3` | 2 |
| 4 | benar | `b += 3*4` | 14 |

Output: `3 14`.

**Soal 3.** Kesalahan: (1) `using namespace std` tanpa `;`; (2) `total` tidak diberi nilai awal 0; (3) `cin << n` harus `cin >> n`; (4) `;` setelah `for (...)` membuat badan loop kosong; (5) `total = total + x` tanpa `;`; (6) `total / n` pembagian bulat, perlu `(double)` dan format 2 desimal (`<iomanip>`); (7) kurung kurawal penutup `main` hilang. Versi benar:

```cpp
#include <iostream>
#include <iomanip>
using namespace std;

int main()
{
    int n, total = 0;
    cout << "Banyak data: ";
    cin >> n;
    for (int i = 1; i <= n; i++) {
        int x;
        cin >> x;
        total = total + x;
    }
    if (n > 0)
        cout << "Rata-rata: " << fixed << setprecision(2)
             << (double) total / n << endl;
    return 0;
}
```

```text
Banyak data: 3
7 8 10
Rata-rata: 8.33
```

**Soal 4.** `cin >> jumlah` meninggalkan Enter di buffer sehingga `getline` langsung membaca baris kosong. Perbaikan: (1) `cin.ignore(1000, '\n');` sebelum `getline(cin, nama);`, atau (2) `getline(cin >> ws, nama);`. Alternatif lain: baca nama lebih dulu dengan `getline`, baru jumlah tiket dengan `cin >>`.

**Soal 5.**

```cpp
#include <iostream>
using namespace std;

int main()
{
    int pakai, tagihan = 10000;          // biaya beban
    cout << "Pemakaian (m3): ";
    cin >> pakai;
    if (pakai <= 10)
        tagihan += pakai * 3000;
    else if (pakai <= 20)
        tagihan += 10 * 3000 + (pakai - 10) * 4500;
    else
        tagihan += 10 * 3000 + 10 * 4500 + (pakai - 20) * 6000;
    cout << "Total tagihan: Rp " << tagihan << endl;
    return 0;
}
```

```text
Pemakaian (m3): 8
Total tagihan: Rp 34000
```

```text
Pemakaian (m3): 25
Total tagihan: Rp 115000
```

Cek 25 m³: $10.000 + 30.000 + 45.000 + 5 \times 6.000 = 115.000$.

**Soal 6.**

```cpp
#include <iostream>
#include <iomanip>
using namespace std;

int main()
{
    int n, nilai, lulus = 0, terendah = 0;
    cout << "Banyak mahasiswa: ";
    cin >> n;
    for (int i = 1; i <= n; i++) {
        cout << "Nilai ke-" << i << ": ";
        cin >> nilai;
        if (nilai >= 56) lulus++;
        if (i == 1 || nilai < terendah) terendah = nilai;
    }
    if (n > 0) {
        cout << "Lulus      : " << lulus << " orang" << endl;
        cout << "Persentase : " << fixed << setprecision(2)
             << 100.0 * lulus / n << "%" << endl;
        cout << "Terendah   : " << terendah << endl;
    }
    return 0;
}
```

```text
Banyak mahasiswa: 6
Nilai ke-1: 78
Nilai ke-2: 45
Nilai ke-3: 90
Nilai ke-4: 56
Nilai ke-5: 32
Nilai ke-6: 66
Lulus      : 4 orang
Persentase : 66.67%
Terendah   : 32
```

**Soal 7.** Bagian atas sama dengan piramida ($i = 1..n$), bagian bawah piramida terbalik ($i = n-1$ turun sampai 1):

```cpp
#include <iostream>
using namespace std;

int main()
{
    int n;
    cout << "n = ";
    cin >> n;
    for (int i = 1; i <= n; i++) {
        for (int s = 1; s <= n - i; s++) cout << " ";
        for (int j = 1; j <= 2 * i - 1; j++) cout << "*";
        cout << endl;
    }
    for (int i = n - 1; i >= 1; i--) {
        for (int s = 1; s <= n - i; s++) cout << " ";
        for (int j = 1; j <= 2 * i - 1; j++) cout << "*";
        cout << endl;
    }
    return 0;
}
```

```text
n = 3
  *
 ***
*****
 ***
  *
```

**Soal 8.**


Output (dijalankan):

```text
3 9 15 | s = 27
```

`k` bernilai 3, 6, 9, 12, 15, 18, 21. Nilai genap (6, 12, 18) dilewati `continue` sehingga tidak dijumlahkan dan tidak dicetak. Saat `k` = 21 (ganjil dan > 15), `break` menghentikan loop. Jumlah: 3 + 9 + 15 = 27.

# Glosarium

| Istilah | Arti |
|---|---|
| Algoritma | Urutan langkah logis dan terbatas untuk menyelesaikan masalah |
| Akumulasi | Pola menjumlahkan (atau mengalikan) nilai secara bertahap ke sebuah variabel penampung |
| Array | Kumpulan elemen bertipe sama yang diakses dengan indeks (sesi 11) |
| Assignment (penugasan) | Pemberian nilai ke variabel dengan operator `=` |
| `bool` | Tipe data logika: `true` atau `false` |
| `break` | Perintah keluar seketika dari loop atau `switch` terdekat |
| Buffer | Tempat penyimpanan sementara data input/output sebelum diproses |
| Casting | Konversi tipe data secara eksplisit, misalnya `(double) x` |
| Compiler | Program penerjemah kode sumber menjadi program yang dapat dijalankan |
| Konstanta | Nilai yang tidak dapat diubah selama program berjalan (`const`, `#define`, literal) |
| `continue` | Perintah melewati sisa badan loop pada iterasi sekarang |
| Deklarasi | Pernyataan yang memperkenalkan nama variabel beserta tipenya |
| `do-while` | Perulangan yang memeriksa kondisi di akhir; badan minimal dijalankan sekali |
| `endl` | Manipulator output: baris baru dan *flush* buffer |
| Escape sequence | Karakter khusus diawali `\`, misalnya `\n`, `\t` |
| Flag (penanda) | Variabel (biasanya `bool`) yang menandai suatu kejadian, misalnya "pembagi ditemukan" |
| Flowchart | Diagram alir yang menggambarkan algoritma dengan simbol baku |
| `for` | Perulangan dengan inisialisasi, kondisi, dan pembaruan dalam satu baris |
| `getline` | Fungsi membaca satu baris penuh (termasuk spasi) ke variabel `string` |
| `goto` | Perintah lompat tanpa syarat ke sebuah label di fungsi yang sama |
| Header | File pustaka yang disertakan dengan `#include`, misalnya `<iostream>`, `<iomanip>` |
| IDE | *Integrated Development Environment*: editor + compiler + debugger dalam satu aplikasi (Dev-C++) |
| Identifier | Nama yang dibuat pemrogram untuk variabel, konstanta, fungsi |
| Infinite loop | Perulangan yang tidak pernah berhenti karena kondisinya selalu benar |
| Inisialisasi | Pemberian nilai awal pada variabel saat atau setelah dideklarasikan |
| Iterasi | Satu kali pelaksanaan badan perulangan |
| Kata kunci (keyword) | Kata yang sudah dipakai bahasa, misalnya `int`, `if`, `while`, `return` |
| Modulo (`%`) | Operator sisa hasil bagi bilangan bulat |
| Nested loop | Perulangan di dalam perulangan |
| Off-by-one | Kesalahan jumlah iterasi kurang/lebih satu karena batas loop keliru |
| Operator logika | `&&` (dan), <code>&#124;&#124;</code> (atau), `!` (tidak) |
| Operator relasional | `==`, `!=`, `<`, `>`, `<=`, `>=` |
| Overflow | Nilai melebihi jangkauan tipe data sehingga hasilnya tidak benar |
| Pointer | Variabel yang menyimpan alamat memori (sesi 13) |
| Preprocessor | Tahap sebelum kompilasi yang memproses baris berawalan `#` |
| Pseudocode | Notasi algoritma yang mirip kode tetapi tidak terikat bahasa tertentu |
| Rekursi | Fungsi yang memanggil dirinya sendiri (sesi 10) |
| Sentinel | Nilai penanda akhir data, misalnya -1 atau 0 |
| Short-circuit | Evaluasi `&&`/<code>&#124;&#124;</code> yang berhenti begitu hasil sudah pasti |
| Stream | Aliran data masukan/keluaran (`cin`, `cout`) |
| `switch case` | Percabangan berdasarkan kecocokan nilai `int`/`char` |
| Tracing | Menelusuri program langkah demi langkah sambil mencatat nilai variabel |
| Variabel | Lokasi memori bernama yang nilainya dapat berubah |
| `while` | Perulangan yang memeriksa kondisi sebelum setiap iterasi |

# Daftar Pustaka

**Referensi RPS:**

1. Bachtiar, A. M. (2015). *Pemrograman C dan C++*. Bandung: Informatika.
2. Munir, R., & Lidya, L. (2016). *Algoritma dan Pemrograman dalam Bahasa Pascal, C, dan C++* (Edisi Keenam). Bandung: Informatika.
3. Kadir, A. (2013). *Logika Pemrograman Menggunakan C*. Jakarta: Elex Media Komputindo.
4. Ngoen, T. S. (2009). *Algoritma dan Struktur Data Bahasa C* (Edisi 1). Jakarta: Mitra Wacana Media.
5. Harris, S., & Ross, J. (2017). *Langkah Mudah Belajar Struktur Data Menggunakan C/C++*. Jakarta: Elex Media Komputindo.

**Referensi umum:**

6. Kernighan, B. W., & Ritchie, D. M. (1988). *The C Programming Language* (2nd ed.). Prentice Hall.
7. Stroustrup, B. (2013). *The C++ Programming Language* (4th ed.). Addison-Wesley.
8. Dijkstra, E. W. (1968). Go To Statement Considered Harmful. *Communications of the ACM*, 11(3), 147–148.
9. Knuth, D. E. (1997). *The Art of Computer Programming, Vol. 1: Fundamental Algorithms* (3rd ed.). Addison-Wesley.
10. ISO/IEC 14882:1998. *Programming Languages — C++*. International Organization for Standardization.
11. cppreference.com. *C++ reference* (dokumentasi daring pustaka standar C/C++).
