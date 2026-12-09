---
title: "Dasar Pemrograman"
subtitle: "Logika, Algoritma, Flowchart, Pseudocode, Variabel, Tipe Data, dan Operator"
matkul: "Mata Kuliah Dasar Pemrograman (di soal ujian: Pemrograman Dasar) · 2 SKS · Semester 1"
kode: "Kode MK 200301204"
dosen: "Riad Sahara, S.SI., M.T · Syahid Abdullah, S.Si, M.Kom"
semester: "Informatika PJJ UNSIA · Semester Ganjil 2026/2027"
sumber: "Disusun berdasarkan RPS mata kuliah"
toc: true
---

<style>
html { font-size: 10.4pt; line-height: 1.42; }
p { margin: 0.38em 0; }
pre { font-size: 8.4pt; line-height: 1.3; padding: 6px 9px; margin: 0.5em 0; }
table { font-size: 9.2pt; margin: 0.5em 0; }
th, td { padding: 3px 6px; }
h2 { margin-top: 1.1em; } h3 { margin-top: 0.9em; }
.catatan, .prasyarat, .contoh, .latihan, .ringkasan, .peringatan, .tujuan { margin: 0.6em 0; padding: 6px 11px; }
figure { margin: 0.6em 0; }
.tujuan { background:#eef7f7; border:1px solid #9fd0cf; padding:7px 12px; margin:0.8em 0; border-radius:4px; break-inside:avoid; }
.tujuan::before { content:"TUJUAN BELAJAR"; display:block; font-family:"Liberation Sans",sans-serif; font-weight:bold; font-size:9.5pt; letter-spacing:.04em; color:#1f6f6d; margin-bottom:2px; }
</style>

# Pendahuluan: Peta Mata Kuliah

## Identitas Mata Kuliah

Semua data administratif pada tabel di bawah diambil dari Rencana Pembelajaran Semester (RPS).

| Butir | Keterangan (dari RPS) |
|---|---|
| Program studi | Informatika PJJ S1, Universitas Siber Asia |
| Mata kuliah | Dasar Pemrograman (pada naskah ujian disebut *Pemrograman Dasar*) |
| Kode mata kuliah | 200301204 |
| Ranah topik | Algoritma dan Pemrograman |
| Semester / beban | 1 (satu) / 2 (dua) SKS |
| Dosen pengampu (koordinator & tutor) | Riad Sahara, S.SI., M.T; Syahid Abdullah, S.Si, M.Kom |
| Media | LMS: video e-learning, PPT, modul, paper/jurnal, tautan pendukung |
| Perangkat lunak | Browser dan **Bloodshed Dev-C++** |
| Modus | *Full online learning* (asinkron dan sinkron di LMS) |

**Deskripsi mata kuliah (RPS).** Mahasiswa mampu menganalisa, mendesain, dan membuat program-program dasar sebagai fondasi untuk mempelajari bahasa pemrograman lainnya, serta dapat mengerti cara membuat konsep program dengan menggunakan logika dan algoritma.

## Capaian Pembelajaran

**CPL yang dibebankan (ringkas).** Sikap bertanggung jawab atas pekerjaan secara mandiri; menguasai prinsip dan teknik perancangan sistem, proses, atau komponen; mampu berpikir logis, kritis, sistematis, dan inovatif; mampu bekerja mandiri, bermutu, terukur; mampu mendokumentasikan dan menjaga kesahihan data; mampu menerapkan matematika dan prinsip rekayasa serta merumuskan alternatif solusi.

**CPMK (Capaian Pembelajaran Mata Kuliah).** Mahasiswa mampu memahami:

1. konsep logika dan pemrograman;
2. konsep algoritma dan pemrograman;
3. konsep flowchart dan simbol-simbolnya;
4. konsep pseudocode dan simbol-simbolnya;
5. konsep variabel, konstanta, dan tipe data;
6. konsep, jenis operasi, dan operator yang harus digunakan;
7. struktur dan strukturisasi program;
8. struktur kendali proses percabangan (CPMK 9 di RPS tertulis sama; dari isi sesi 11 yang dimaksud kemungkinan besar *perulangan*);
9. teknik modularisasi dan konsep fungsi.

::: catatan
RPS juga mencantumkan CPMK 12–14 tentang membangun *website* dan CSS, serta tugas "membangun sebuah website pribadi" di sesi 13, tetapi topik itu tidak muncul di tabel materi sesi mana pun. Modul ini mengikuti tabel materi per sesi. Bila dosen memberi tugas website, ikuti petunjuk di LMS.
:::

## Rencana 16 Sesi

| Sesi | Topik (materi pembelajaran) | Kemampuan akhir yang diharapkan |
|--|--------------|--------------|
| 1 | Rancangan perkuliahan, terminologi pemrograman, logika pemecahan masalah | Mengerti rancangan perkuliahan; memahami terminologi pemrograman; memahami logika pemecahan masalah |
| 2 | Terminologi algoritma, struktur dasar algoritma, bentuk penulisan algoritma | Memahami terminologi dan struktur dasar algoritma; memahami bentuk penulisan algoritma dan menerapkannya pada suatu masalah |
| 3 | Pengertian flowchart, simbol-simbol flowchart, pengertian simbol-simbol | Memahami flowchart dan simbolnya; menerapkannya untuk menyelesaikan suatu masalah |
| 4 | Bentuk penulisan pseudocode, contoh dan penyelesaian masalah, studi kasus | Memahami bentuk penulisan pseudocode; memakai pseudocode untuk menyelesaikan masalah |
| 5 | Variabel, konstanta, tipe data | Memahami dan menggunakan variabel, konstanta, dan tipe data dalam pemrograman |
| 6 | Definisi operasi, operator, dan operan; jenis-jenis operator | Memahami definisi operasi, operator, operan; memahami jenis operator dan menggunakannya |
| 7 | Review materi 1–6 | Menyelesaikan berbagai kasus terkait pertemuan 1–6 |
| 8 | **UTS** | Asesmen kemampuan akhir sesi 1–7 |
| 9 | *Spaghetti code*, tiga struktur dasar, strukturisasi program dengan input dasar, mengenali struktur, strukturisasi dan modularisasi | Memahami *spaghetti code* dan tiga struktur dasar; melakukan strukturisasi program |
| 10 | Ekspresi boolean, operator perbandingan, logika AND dan OR, *selection* dengan interval, menggabungkan AND dan OR | Memahami ekspresi boolean, operator, serta logika AND dan OR |
| 11 | Manfaat struktur kendali perulangan, variabel kendali, *nested loop*, kesalahan dalam perulangan, perulangan FOR, contoh | Memahami struktur perulangan; menggunakan FOR; memahami perulangan bersarang |
| 12 | Sub program (*method*), hal penting mengenai *method* | Memahami dan menggunakan *method* |
| 13 | Definisi fungsi, struktur fungsi, parameter fungsi | Memahami definisi, struktur, dan parameter fungsi |
| 14 | Jenis variabel, fungsi *inline*, fungsi *overloading* | Memahami variabel dalam fungsi, fungsi *inline*, dan *overloading* |
| 15 | Review materi 9–14 | Menyelesaikan berbagai kasus terkait pertemuan 9–14 |
| 16 | **UAS** | Asesmen kemampuan akhir sesi 9–15 |

Setiap sesi berbobot 100 menit, metode *Discovery Learning* (DL), dengan bentuk pembelajaran video e-learning, forum diskusi, membaca modul, dan simulasi perangkat lunak. Kuis tiap sesi berupa soal pilihan ganda.

```dot "Gambar 1. Peta keterkaitan materi Dasar Pemrograman"
digraph G {
  graph [fontname="Liberation Sans", size="5.4,3.9", rankdir=TB, nodesep=0.3, ranksep=0.3, newrank=true];
  node  [fontname="Liberation Sans", fontsize=10, shape=box, style="rounded,filled", fillcolor="#eef3f9", color="#12355b", width=1.9];
  edge  [color="#12355b", arrowsize=0.7];
  subgraph cluster_a { label="Bahan UTS (dibahas mendalam)"; fontname="Liberation Sans"; fontsize=10; color="#9fb3c8"; style=rounded;
    pra [label="Materi Prasyarat\nIPO, berpikir komputasional,\naritmetika, logika", fillcolor="#fff8e6"];
    s1 [label="Sesi 1  Terminologi &\nlogika pemecahan masalah"];
    s2 [label="Sesi 2  Algoritma: struktur\ndasar & bentuk penulisan"];
    s3 [label="Sesi 3  Flowchart", width=1.3];
    s4 [label="Sesi 4  Pseudocode", width=1.3];
    s5 [label="Sesi 5  Variabel,\nkonstanta, tipe data"];
    s6 [label="Sesi 6  Operasi,\noperator, operan"];
    s7 [label="Sesi 7  Review 1-6", fillcolor="#e8f5e9"];
  }
  subgraph cluster_b { label="Setelah UTS (gambaran besar)"; fontname="Liberation Sans"; fontsize=10; color="#c8c8c8"; style=rounded;
    node [fillcolor="#f2f2f2"];
    s9 [label="Sesi 9  Strukturisasi\nprogram"];
    s10 [label="Sesi 10  Percabangan\n(boolean, AND/OR)"];
    s11 [label="Sesi 11  Perulangan\n(FOR, nested loop)"];
    s12 [label="Sesi 12-14  Method,\nfungsi, parameter"];
    s15 [label="Sesi 15  Review 9-14"];
  }
  uts [label="Sesi 8  UTS", shape=oval, fillcolor="#12355b", fontcolor="white", width=1.2];
  uas [label="Sesi 16  UAS", shape=oval, fillcolor="#555555", fontcolor="white", width=1.2];
  pra -> s1 -> s2; s2 -> s3; s2 -> s4; s3 -> s5; s4 -> s5; s5 -> s6 -> s7 -> uts;
  s9 -> s10 -> s11 -> s12 -> s15 -> uas;
  uts -> s9 [constraint=false];
  { rank=same; pra; s9; }
  { rank=same; s7; uas; }
  s2 -> s10 [style=dashed, color="#888888", constraint=false];
}
```

Garis putus-putus pada Gambar 1 menunjukkan bahwa konsep *pemilihan* dan *pengulangan* sudah dikenalkan sebagai struktur dasar algoritma di Sesi 2 (dalam bentuk algoritma, flowchart, dan pseudocode), lalu dibahas mendalam sebagai struktur kendali program di Sesi 10–11.

## Komponen Penilaian

| Komponen | Bobot | Keterangan (RPS) |
|---|---|---|
| UTS | 25% | Minggu ke-8, materi sesi 1–7 |
| UAS | 25% | Minggu ke-16, materi sesi 9–15 |
| Tugas 1 dan 2 | 20% | Minimal 1 tugas mandiri dan 1 tugas kelompok (sebelum dan sesudah UTS) |
| Kehadiran, sikap, dan perilaku | 10% | Keaktifan dan etika di kelas daring |
| Tugas besar | 10% | Diberikan sebelum UAS |
| Kuis | 10% | Setiap pertemuan |

Rubrik nilai huruf pada RPS: A (80,00–100), A− (77,00–79,99), B+ (74,00–76,99), B (71,00–73,99), B− (68,00–70,99), C+ (64,00–67,99), C (56,00–63,99), D (46,00–55,99), E (≤ 45,99).

## Cara Memakai Modul Ini

1. **Mulai dari Materi Prasyarat** bila Anda belum yakin dengan operator aritmetika, persentase, atau logika AND/OR/NOT. Bagian ini singkat, tetapi dipakai terus sepanjang modul.
2. **Baca bab Sesi 1–7 berurutan.** Setiap bab memuat tujuan belajar, penjelasan bertahap, contoh, kotak *Kesalahan Umum*, *Ringkasan*, dan *Latihan*.
3. **Kerjakan penelusuran (trace) dengan pensil.** Kemampuan menelusuri algoritma baris demi baris adalah keterampilan terpenting di mata kuliah ini.
4. **Ketik ulang program C++** di Dev-C++, jangan disalin-tempel. Bandingkan output Anda dengan output di modul (semua output di modul adalah hasil menjalankan program yang sebenarnya).
5. **Cocokkan latihan** dengan bab *Kunci Jawaban Latihan* setelah mencoba sendiri.
6. Menjelang ujian, gunakan bab **Persiapan UTS** sebagai ringkasan padat.

# Materi Prasyarat

Bab ini merangkum bekal yang dipakai terus di Sesi 1–7: cara kerja komputer secara umum, berpikir komputasional, operasi aritmetika beserta prioritasnya, persentase dan pembulatan, logika proposisi, serta satuan data. Jika Anda sudah lancar, cukup kerjakan latihan di akhir bab untuk mengecek diri.

## P.1 Cara Kerja Komputer: Input – Proses – Output

Komputer adalah mesin yang **menjalankan instruksi**. Ia tidak "berpikir" sendiri; ia hanya mengerjakan urutan perintah yang diberikan manusia, dengan sangat cepat dan tepat. Hampir semua kegiatan komputer dapat dilihat sebagai pola **Input – Proses – Output (IPO)**:

- **Input**: data yang masuk, misalnya angka yang diketik di *keyboard*, klik *mouse*, hasil sensor.
- **Proses**: pengolahan data oleh **CPU** (*Central Processing Unit*), misalnya menghitung, membandingkan, mengurutkan.
- **Output**: hasil yang dikeluarkan, misalnya tulisan di layar, cetakan printer, suara.
- **Penyimpanan**: **memori utama (RAM)** menyimpan program dan data yang *sedang* dipakai (hilang saat listrik mati); **penyimpanan sekunder** (SSD/HDD) menyimpan berkas secara permanen.

```dot "Gambar 2. Model Input – Proses – Output dan komponen komputer"
digraph G {
  graph [fontname="Liberation Sans", size="6,2.6", rankdir=LR, nodesep=0.35, ranksep=0.55];
  node  [fontname="Liberation Sans", fontsize=11, shape=box, style="rounded,filled", color="#12355b"];
  edge  [color="#12355b", arrowsize=0.7, fontname="Liberation Sans", fontsize=9];
  in  [label="INPUT\nkeyboard, mouse,\nsensor", fillcolor="#fff2cc"];
  cpu [label="PROSES (CPU)\nmenghitung,\nmembandingkan", fillcolor="#e8f5e9"];
  out [label="OUTPUT\nlayar, printer,\nspeaker", fillcolor="#fff2cc"];
  mem [label="MEMORI (RAM)\nprogram + data\nyang sedang dipakai", fillcolor="#dbe8f5"];
  sto [label="PENYIMPANAN\nSSD / HDD\n(berkas permanen)", fillcolor="#eeeeee"];
  in -> cpu -> out;
  cpu -> mem [dir=both, label=" baca/tulis"];
  mem -> sto [dir=both, label=" muat/simpan"];
  {rank=same; cpu; mem;}
}
```

Program yang kita tulis disimpan di memori, lalu CPU mengambil instruksinya **satu per satu**, menerjemahkannya, dan mengerjakannya (siklus *fetch–decode–execute*). Karena itu **urutan** instruksi sangat penting: komputer mengerjakan persis apa yang tertulis, dalam urutan yang tertulis.

::: contoh
**Kalkulator di ponsel.** Input: angka 125, tombol "×", angka 4. Proses: CPU mengalikan 125 × 4. Output: layar menampilkan 500. Selama proses, angka 125 dan 4 disimpan sementara di memori.

**Mesin ATM.** Input: kartu, PIN, nominal penarikan. Proses: mencocokkan PIN, memeriksa saldo cukup atau tidak, mengurangi saldo. Output: uang, struk, pesan di layar.
:::

## P.2 Berpikir Komputasional

**Berpikir komputasional** (*computational thinking*) adalah cara berpikir untuk merumuskan masalah dan solusinya sehingga solusinya bisa dijalankan oleh manusia maupun komputer. Ada empat pilar:

| Pilar | Arti | Pertanyaan kunci |
|---|---|---|
| **Dekomposisi** | Memecah masalah besar menjadi bagian-bagian kecil yang lebih mudah | "Masalah ini terdiri atas bagian apa saja?" |
| **Pengenalan pola** | Menemukan kesamaan atau pengulangan antarbagian | "Langkah mana yang sama atau berulang?" |
| **Abstraksi** | Mengambil informasi penting saja, membuang detail yang tidak relevan | "Data apa yang benar-benar dibutuhkan?" |
| **Algoritma** | Menyusun langkah-langkah penyelesaian yang runtut dan jelas | "Apa urutan langkahnya, dari awal sampai selesai?" |

::: contoh
**Masalah: menghitung total belanja di minimarket.**

- *Dekomposisi*: (1) catat tiap barang, (2) hitung subtotal tiap barang, (3) jumlahkan semua subtotal, (4) hitung kembalian dari uang yang dibayarkan.
- *Pengenalan pola*: untuk **setiap** barang, langkahnya sama: subtotal = harga × banyak. Pola yang berulang ini kelak ditulis sebagai *pengulangan*.
- *Abstraksi*: warna kemasan, merek, atau letak rak tidak penting. Yang penting hanya **harga** dan **banyak** tiap barang, serta **uang bayar**.
- *Algoritma*: (1) total ← 0; (2) untuk setiap barang: baca harga dan banyak, total ← total + harga × banyak; (3) baca uang bayar; (4) kembalian ← bayar − total; (5) tampilkan total dan kembalian.
:::

Empat pilar ini akan muncul lagi sebagai langkah *logika pemecahan masalah* di Sesi 1 dan sebagai cara menyusun algoritma di Sesi 2.

## P.3 Operasi Aritmetika dan Prioritasnya

Operasi dasar: penjumlahan (+), pengurangan (−), perkalian (×, di program ditulis `*`), pembagian (÷, di program ditulis `/`). Di pemrograman ada dua operasi tambahan untuk bilangan bulat:

- **div** (hasil bagi bulat): bagian bulat dari hasil pembagian. $17 \text{ div } 5 = 3$.
- **mod** (sisa bagi / modulo): sisa pembagian. $17 \text{ mod } 5 = 2$, karena $17 = 3 \times 5 + 2$.

Hubungan keduanya: $a = (a \text{ div } b) \times b + (a \text{ mod } b)$. Kegunaan `mod` sangat banyak: mengecek genap/ganjil ($x \text{ mod } 2 = 0$ berarti genap), mengecek kelipatan ($x \text{ mod } 3 = 0$ berarti kelipatan 3), mengambil digit terakhir ($472 \text{ mod } 10 = 2$), atau mengubah satuan waktu.

**Urutan prioritas (presedensi)** dari yang paling dulu dikerjakan:

1. tanda kurung `( )`;
2. perkalian, pembagian, div, mod (setara; dikerjakan dari **kiri ke kanan**);
3. penjumlahan dan pengurangan (setara; dari **kiri ke kanan**).

::: contoh
Evaluasi langkah demi langkah:

- $2 + 3 \times 4 = 2 + 12 = 14$ (bukan 20).
- $(2 + 3) \times 4 = 5 \times 4 = 20$.
- $10 - 4 / 2 = 10 - 2 = 8$.
- $20 - 8 / 2 \times 3 = 20 - 4 \times 3 = 20 - 12 = 8$ (pembagian dulu karena di kiri, lalu perkalian).
- $(9 \text{ mod } 4) + 15 \text{ div } 2 = 1 + 7 = 8$.
:::

## P.4 Persentase dan Pembulatan

**Persentase** berarti "per seratus": $p\% = \dfrac{p}{100}$. Tiga bentuk soal yang paling sering:

| Bentuk | Rumus | Contoh |
|---|---|---|
| $p\%$ dari nilai $N$ | $\dfrac{p}{100} \times N$ | $12\%$ dari 250.000 = 0,12 × 250.000 = 30.000 |
| Nilai setelah potongan $p\%$ | $N - \dfrac{p}{100} N = N\left(1 - \dfrac{p}{100}\right)$ | 250.000 × 0,88 = 220.000 |
| Nilai setelah kenaikan $p\%$ | $N\left(1 + \dfrac{p}{100}\right)$ | gaji 4.500.000 naik 8% → 4.500.000 × 1,08 = 4.860.000 |
| $a$ adalah berapa persen dari $b$ | $\dfrac{a}{b} \times 100\%$ | 18 dari 24 soal benar → 18/24 × 100% = 75% |

**Rata-rata berbobot.** Bila komponen punya bobot berbeda, hasil = jumlah (nilai × bobot). Contoh: kuis 80 berbobot 20%, proyek 70 berbobot 50%, presentasi 90 berbobot 30%: 0,2 × 80 + 0,5 × 70 + 0,3 × 90 = 16 + 35 + 27 = 78. Jumlah bobot harus 100%.

**Pembulatan.**

- *Pembulatan biasa* (ke terdekat): angka berikutnya ≥ 5 dibulatkan ke atas. 2,456 ≈ 2,46 (dua desimal); 7,5 ≈ 8; 7,49 ≈ 7.
- *Pembulatan ke bawah* (*floor*, $\lfloor x \rfloor$): ambil bagian bulat ke bawah. ⌊3,25⌋ = 3.
- *Pembulatan ke atas* (*ceiling*, $\lceil x \rceil$): ke bilangan bulat berikutnya bila ada pecahan. ⌈3,25⌉ = 4.

::: contoh
**Kapan memakai *ceiling*?** 130 peserta akan diangkut bus berkapasitas 40 orang. 130 / 40 = 3,25. Dengan *floor* hasilnya 3 bus (10 orang tertinggal). Jawaban yang benar memakai *ceiling*: ⌈3,25⌉ = 4 bus. Pola yang sama dipakai jasa kiriman: paket 2,3 kg ditagih sebagai 3 kg.
:::

## P.5 Logika Proposisi

**Proposisi** adalah pernyataan yang bernilai **benar** (*true*, T, 1) atau **salah** (*false*, F, 0), tidak keduanya. "7 > 3" adalah proposisi bernilai benar; "10 habis dibagi 4" bernilai salah. Kalimat tanya atau perintah bukan proposisi.

Proposisi digabung dengan **operator logika**:

- **AND** (dan, konjungsi, $p \wedge q$): benar **hanya jika keduanya benar**.
- **OR** (atau, disjungsi, $p \vee q$): benar **jika minimal salah satu benar**.
- **NOT** (tidak, negasi, $\neg p$): membalik nilai kebenaran.

| $p$ | $q$ | $p$ AND $q$ | $p$ OR $q$ | NOT $p$ |
|---|---|---|---|---|
| T | T | T | T | F |
| T | F | F | T | F |
| F | T | F | T | T |
| F | F | F | F | T |

Prioritas: **NOT** dulu, lalu **AND**, lalu **OR** (gunakan kurung agar jelas). **Hukum De Morgan** berguna saat membalik syarat:

$$\neg(p \wedge q) = \neg p \vee \neg q \qquad \neg(p \vee q) = \neg p \wedge \neg q$$

::: contoh
**Syarat membuat SIM:** usia ≥ 17 **AND** lulus ujian. Andi berusia 18 tetapi belum lulus ujian: T AND F = F, belum boleh.

**Syarat masuk gratis museum:** usia < 6 **OR** usia ≥ 60. Nenek berusia 65: F OR T = T, gratis.

**Interval.** "Nilai antara 18,5 sampai kurang dari 25" ditulis 18,5 ≤ x < 25, yang dalam algoritma harus dipecah menjadi `(x ≥ 18,5) and (x < 25)`. Tulisan `18,5 ≤ x < 25` dalam satu ekspresi program adalah keliru (lihat Sesi 6).

**Negasi dengan De Morgan.** Kebalikan dari "x ≥ 0 and x ≤ 100" (nilai sah) adalah "x < 0 or x > 100" (nilai tidak sah).
:::

Program C++ berikut mencetak tabel kebenaran di atas. Di C++, `&&` = AND, `||` = OR, `!` = NOT, dan nilai benar/salah dicetak sebagai 1/0. Anda belum perlu memahami seluruh isi program; cukup perhatikan bahwa hasilnya sama dengan tabel.

```cpp
// Mencetak tabel kebenaran AND, OR, NOT (1 = benar, 0 = salah)
#include <iostream>
using namespace std;

int main()
{
    bool p, q;
    cout << "p q | p AND q | p OR q | NOT p" << endl;
    for (int i = 1; i >= 0; i--) {
        for (int j = 1; j >= 0; j--) {
            p = i; q = j;
            cout << p << " " << q << " |    "
                 << (p && q) << "    |   "
                 << (p || q) << "    |   " << (!p) << endl;
        }
    }
    return 0;
}
```

Output:

```text
p q | p AND q | p OR q | NOT p
1 1 |    1    |   1    |   0
1 0 |    0    |   1    |   0
0 1 |    0    |   1    |   1
0 0 |    0    |   0    |   1
```

## P.6 Satuan Data: Bit dan Byte

Komputer menyimpan semua data sebagai deretan **bit** (*binary digit*, bernilai 0 atau 1). Delapan bit = satu **byte**. Dengan $n$ bit dapat dibentuk $2^n$ pola berbeda:

- 1 byte (8 bit): $2^8 = 256$ pola, misalnya bilangan 0–255 atau satu karakter (kode ASCII: `'A'` = 65).
- 4 byte (32 bit): 2³² ≈ 4,29 miliar pola. Bila separuhnya untuk bilangan negatif, rentangnya −2.147.483.648 sampai 2.147.483.647. Inilah rentang tipe `int` di C++ (Sesi 5).

Pemahaman ini menjelaskan mengapa setiap **tipe data** punya batas nilai dan ukuran memori tertentu.

::: latihan
**Latihan Prasyarat**

1. Sebutkan input, proses, dan output pada mesin penjual minuman otomatis.
2. Terapkan empat pilar berpikir komputasional pada masalah "menghitung rata-rata nilai 30 mahasiswa".
3. Hitung: (a) $23 \text{ div } 4$ dan $23 \text{ mod } 4$; (b) $5 + 12 / 4 \times 2 - 1$; (c) $(5 + 12) \text{ mod } 4 \times 3$.
4. Harga sepatu Rp480.000 mendapat potongan 15%. Berapa yang dibayar? Jika harga baju Rp150.000 naik 6%, berapa harga barunya?
5. 250 lembar brosur dikemas per 60 lembar per amplop. Berapa amplop yang dibutuhkan? Operasi pembulatan apa yang dipakai?
6. Tentukan nilai kebenaran untuk $p$ = "8 > 5", $q$ = "4 = 6": (a) $p \wedge q$; (b) $p \vee q$; (c) $\neg p \vee q$; (d) $\neg(p \wedge \neg q)$.
:::

# Sesi 1: Rancangan Perkuliahan, Terminologi Pemrograman, dan Logika Pemecahan Masalah

::: tujuan
Setelah mempelajari bab ini Anda diharapkan mampu:

1. menjelaskan rancangan perkuliahan Dasar Pemrograman (alur materi, perangkat, penilaian);
2. menjelaskan istilah-istilah dasar pemrograman (program, bahasa pemrograman, kode sumber, *compiler*, sintaks, *bug*, dan lain-lain);
3. menerapkan langkah logika pemecahan masalah: memahami masalah, mengenali input–proses–output, menyusun langkah, dan mengujinya.
:::

## 1.1 Rancangan Perkuliahan

Mata kuliah ini adalah pintu masuk dunia pemrograman. Separuh pertama semester (Sesi 1–7) membangun **cara berpikir**: bagaimana sebuah masalah diurai menjadi langkah-langkah (algoritma), bagaimana langkah itu digambar (flowchart) atau ditulis (pseudocode), dan bahan dasar yang dipakai program (variabel, tipe data, operator). Separuh kedua (Sesi 9–15) membahas struktur program: percabangan, perulangan, dan fungsi. Ringkasan sesi dan bobot penilaian ada di bab Pendahuluan.

Perangkat lunak yang dipakai adalah **Dev-C++**, sebuah IDE (*Integrated Development Environment*) gratis untuk bahasa C dan C++ di Windows. Di modul ini setiap algoritma penting diberi padanan program C++ agar Anda melihat bahwa algoritma yang baik hampir bisa "diterjemahkan baris demi baris" menjadi program.

::: catatan
**Kiat belajar mandiri (PJJ).** Sediakan waktu rutin sekitar 3 jam per minggu (sesuai beban 2 SKS: tatap muka daring, penugasan, dan belajar mandiri). Kerjakan kuis tiap sesi, aktif di forum, dan biasakan menulis algoritma di kertas sebelum mengetik program.
:::

## 1.2 Terminologi Pemrograman

| Istilah | Arti |
|---|---|
| **Program** | Kumpulan instruksi yang disusun untuk dijalankan komputer guna menyelesaikan suatu tugas. |
| **Pemrograman** | Kegiatan merancang, menulis, menguji, dan memelihara program. |
| **Pemrogram** (*programmer*) | Orang yang membuat program. |
| **Bahasa pemrograman** | Bahasa buatan dengan aturan ketat untuk menuliskan instruksi bagi komputer, misalnya C, C++, Pascal, Java, Python. |
| **Sintaks** (*syntax*) | Aturan tata tulis bahasa pemrograman (ejaan, tanda baca, urutan kata). Contoh: di C++ setiap pernyataan diakhiri `;`. |
| **Semantik** | Makna dari suatu pernyataan, yaitu apa yang dikerjakan komputer saat pernyataan dijalankan. |
| **Kode sumber** (*source code*) | Teks program yang ditulis pemrogram, misalnya berkas `halo.cpp`. |
| ***Compiler*** | Penerjemah yang mengubah **seluruh** kode sumber menjadi kode mesin sekaligus sebelum dijalankan (C, C++, Pascal). |
| ***Interpreter*** | Penerjemah yang membaca dan menjalankan program **baris demi baris** (misalnya Python, JavaScript). |
| ***Linker*** | Penggabung kode hasil kompilasi dengan pustaka (*library*) menjadi berkas yang bisa dijalankan. |
| ***Executable*** | Berkas program siap jalan, di Windows berekstensi `.exe`. |
| **IDE** | Aplikasi terpadu berisi editor, *compiler*, dan *debugger*, misalnya Dev-C++. |
| ***Bug*** / ***debugging*** | *Bug* = kesalahan di program; *debugging* = mencari dan memperbaikinya. |

**Tingkatan bahasa pemrograman.**

- **Bahasa mesin**: deretan 0 dan 1 yang langsung dipahami CPU. Sangat sulit dibaca manusia.
- **Bahasa rakitan** (*assembly*): kode singkatan seperti `MOV`, `ADD`. Masih sangat dekat dengan mesin.
- **Bahasa tingkat tinggi**: mendekati bahasa manusia dan notasi matematika, misalnya `luas = panjang * lebar;`. C++ termasuk di sini. Harus diterjemahkan oleh *compiler* atau *interpreter*.

```dot "Gambar 3. Dari kode sumber sampai program berjalan (C++ di Dev-C++)"
digraph G {
  graph [fontname="Liberation Sans", size="6.5,1.6", rankdir=LR, nodesep=0.3, ranksep=0.35];
  node  [fontname="Liberation Sans", fontsize=11, shape=box, style="rounded,filled", fillcolor="#eef3f9", color="#12355b"];
  edge  [color="#12355b", arrowsize=0.7, fontname="Liberation Sans", fontsize=9];
  a [label="Kode sumber\nhalo.cpp", shape=note, fillcolor="#fff2cc"];
  b [label="Compiler\n(g++)"];
  c [label="Kode objek\nhalo.o", shape=note, fillcolor="#f2f2f2"];
  d [label="Linker\n+ library"];
  e [label="Executable\nhalo.exe", shape=note, fillcolor="#e8f5e9"];
  f [label="Dijalankan\n(output di layar)", shape=oval, fillcolor="#dbe8f5"];
  a -> b -> c -> d -> e -> f;
}
```

**Tiga jenis kesalahan program.**

1. **Kesalahan sintaks** (*syntax error*): melanggar tata tulis, misalnya lupa `;`. Ditangkap *compiler*; program tidak bisa dijalankan sampai diperbaiki.
2. **Kesalahan saat berjalan** (*runtime error*): program lolos kompilasi tetapi gagal saat dijalankan, misalnya pembagian dengan nol.
3. **Kesalahan logika** (*logic error*): program berjalan lancar tetapi **hasilnya salah**, misalnya rumus luas segitiga lupa dikali ½. Ini yang paling sulit dicari, dan justru dicegah dengan **merancang algoritma dan menelusurinya** sebelum menulis program.

## 1.3 Tahapan Membuat Program

Membuat program bukan langsung mengetik kode. Tahapan yang lazim:

```dot "Gambar 4. Tahapan pembuatan program; panah putus-putus = kembali memperbaiki"
digraph G {
  graph [fontname="Liberation Sans", size="6.2,2.4", rankdir=LR, nodesep=0.3, ranksep=0.3];
  node  [fontname="Liberation Sans", fontsize=10.5, shape=box, style="rounded,filled", fillcolor="#eef3f9", color="#12355b", width=1.2];
  edge  [color="#12355b", arrowsize=0.7];
  a [label="1. Analisis\nmasalah"];
  b [label="2. Rancang\nalgoritma", fillcolor="#fff8e6"];
  c [label="3. Tulis\nprogram"];
  d [label="4. Kompilasi\n& uji"];
  e [label="5. Dokumentasi\n& pemeliharaan"];
  a -> b -> c -> d -> e;
  d -> c [style=dashed, constraint=false, label=" error\n sintaks", fontname="Liberation Sans", fontsize=9];
  d -> b [style=dashed, constraint=false, label=" error\n logika", fontname="Liberation Sans", fontsize=9];
}
```

1. **Analisis masalah**: apa yang diminta? Data apa yang tersedia (input)? Hasil apa yang diharapkan (output)? Batasan apa yang berlaku?
2. **Perancangan algoritma**: menyusun langkah penyelesaian dalam bentuk kalimat, flowchart, atau pseudocode, lalu **menelusurinya** dengan data contoh.
3. **Penulisan program** (*coding*): menerjemahkan algoritma ke bahasa pemrograman tertentu.
4. **Kompilasi dan pengujian**: memperbaiki kesalahan sintaks, lalu menguji dengan berbagai data (data normal, data batas, data tidak wajar).
5. **Dokumentasi dan pemeliharaan**: menulis komentar dan petunjuk, memperbaiki atau mengembangkan program di kemudian hari.

**Mengapa algoritma dirancang lebih dulu?** Algoritma ibarat gambar rancangan rumah sebelum membangun. Kesalahan logika jauh lebih murah diperbaiki di atas kertas daripada di program yang sudah jadi. Algoritma tidak terikat bahasa pemrograman, sehingga satu rancangan bisa diterjemahkan ke C++, Pascal, atau Python. Algoritma juga lebih mudah dibaca dan didiskusikan orang lain, dan dengan penelusuran kita bisa membuktikan langkah-langkahnya benar sebelum menyentuh komputer.

## 1.4 Logika Pemecahan Masalah

Logika pemecahan masalah adalah kemampuan menalar secara runtut dari keadaan awal menuju tujuan. Langkah praktisnya (diadaptasi dari metode Polya):

1. **Pahami masalah.** Tulis ulang dengan kata-kata sendiri. Tentukan **input**, **output**, dan **batasan**.
2. **Susun rencana.** Pecah masalah (dekomposisi), cari pola, buang detail tidak penting (abstraksi).
3. **Laksanakan rencana.** Tulis langkah-langkahnya secara berurutan dan jelas (algoritma).
4. **Periksa kembali.** Uji langkah dengan data contoh. Apakah hasilnya benar? Apakah ada kasus yang terlewat?

Alat bantu yang sangat berguna di langkah 1 adalah **tabel IPO**:

| Input | Proses | Output |
|---|---|---|
| panjang, lebar | luas ← panjang × lebar; keliling ← 2 × (panjang + lebar) | luas, keliling |

::: contoh
**Masalah klasik: mempertukarkan isi dua gelas.** Gelas A berisi teh dan gelas B berisi kopi. Bagaimana agar gelas A berisi kopi dan gelas B berisi teh?

*Langkah yang salah*: "Tuang isi gelas A ke gelas B, lalu tuang isi gelas B ke gelas A." Gelas B sudah berisi kopi; teh dan kopi akan tercampur.

*Analisis*: dibutuhkan wadah sementara (gelas C yang kosong).

*Algoritma*:

1. Tuang isi gelas A ke gelas C. (A kosong, C berisi teh)
2. Tuang isi gelas B ke gelas A. (A berisi kopi, B kosong)
3. Tuang isi gelas C ke gelas B. (B berisi teh, C kosong)

Ide "wadah sementara" ini persis sama dengan cara menukar nilai dua variabel di program (Sesi 5).
:::

::: contoh
**Teka-teki ember.** Tersedia ember 3 liter dan ember 5 liter tanpa garis ukur, serta keran air. Bagaimana mendapatkan tepat 4 liter air?

Kita catat **keadaan** isi kedua ember setelah setiap langkah. Cara mencatat seperti ini adalah cikal bakal *tabel penelusuran* yang akan sering kita pakai.

| Langkah | Aksi | Ember 3 L | Ember 5 L |
|---|---|---|---|
| 0 | keadaan awal | 0 | 0 |
| 1 | isi penuh ember 5 L | 0 | 5 |
| 2 | tuang ember 5 L ke ember 3 L sampai penuh | 3 | 2 |
| 3 | kosongkan ember 3 L | 0 | 2 |
| 4 | tuang ember 5 L ke ember 3 L | 2 | 0 |
| 5 | isi penuh ember 5 L | 2 | 5 |
| 6 | tuang ember 5 L ke ember 3 L sampai penuh (masuk 1 L) | 3 | 4 |

Setelah langkah 6, ember 5 L berisi tepat 4 liter. Perhatikan: setiap aksi jelas, berurutan, dan berhenti setelah tujuan tercapai.
:::

## 1.5 Mengenal Dev-C++ dan Program Pertama

Langkah menulis program di Dev-C++:

1. Buka Dev-C++, pilih **File → New → Source File** (Ctrl+N).
2. Ketik program, lalu simpan (**File → Save**, Ctrl+S) dengan ekstensi `.cpp`, misalnya `halo.cpp`.
3. Pilih **Execute → Compile & Run** (F11). Jika ada kesalahan, pesannya muncul di tab *Compiler* bagian bawah.
4. Jendela konsol menampilkan output. Pada Dev-C++ versi 5.x ke atas, jendela tetap terbuka dengan pesan *Press any key to continue*. Pada versi lama yang jendelanya langsung tertutup, tambahkan `#include <cstdlib>` dan `system("pause");` sebelum `return 0;`.

```cpp
// Program pertama: menampilkan teks ke layar
#include <iostream>
using namespace std;

int main()
{
    cout << "Halo, mahasiswa Informatika UNSIA!" << endl;
    cout << "Selamat belajar Dasar Pemrograman." << endl;
    return 0;
}
```

Output:

```text
Halo, mahasiswa Informatika UNSIA!
Selamat belajar Dasar Pemrograman.
```

Penjelasan baris demi baris:

- `// ...` adalah **komentar**, diabaikan *compiler*; gunanya menjelaskan program kepada pembaca.
- `#include <iostream>` memasukkan pustaka masukan/keluaran (*input/output stream*) agar `cout` dan `cin` bisa dipakai.
- `using namespace std;` agar kita cukup menulis `cout`, bukan `std::cout`.
- `int main()` adalah fungsi utama; eksekusi program **selalu dimulai dari sini**. Isi fungsi berada di antara `{` dan `}`.
- `cout << ... ;` menampilkan teks ke layar; `endl` berarti pindah baris.
- `return 0;` mengakhiri program dan memberi tahu sistem operasi bahwa program selesai normal.

**Contoh kesalahan sintaks.** Program berikut lupa titik koma di akhir baris ke-7:

```cpp
// Program dengan kesalahan sintaks: titik koma hilang
#include <iostream>
using namespace std;

int main()
{
    cout << "Baris pertama" << endl
    cout << "Baris kedua" << endl;
    return 0;
}
```

Pesan *compiler* (Dev-C++ memakai *compiler* GCC yang sama, sehingga pesannya serupa):

```text
$ g++ -std=c++98 -Wall p01_salah.cpp
p01_salah.cpp: In function ‘int main()’:
p01_salah.cpp:7:36: error: expected ‘;’ before ‘cout’
    7 |     cout << "Baris pertama" << endl
      |                                    ^
      |                                    ;
    8 |     cout << "Baris kedua" << endl;
      |     ~~~~                            
```

Pesan `expected ';' before 'cout'` menunjuk baris 7 kolom 36: tanda `;` diharapkan sebelum `cout` di baris berikutnya. Biasakan membaca **pesan kesalahan pertama** lebih dulu, karena kesalahan berikutnya sering hanya akibatnya.

::: peringatan
- Menganggap komputer "mengerti maksud" kita. Komputer hanya mengerjakan apa yang tertulis, persis dan berurutan.
- Langsung mengetik program tanpa analisis dan algoritma, sehingga kesalahan logika baru ketahuan belakangan.
- Menyamakan IDE dengan *compiler*. Dev-C++ adalah IDE; *compiler*-nya adalah GCC (g++).
- Lupa bahwa C++ membedakan huruf besar dan kecil (*case sensitive*): `Cout` atau `Main` tidak sama dengan `cout` atau `main`.
- Menyimpan berkas dengan ekstensi `.c` padahal kodenya C++ (memakai `iostream`, `cout`). Gunakan `.cpp`.
:::

::: ringkasan
- Program = kumpulan instruksi; bahasa pemrograman punya **sintaks** (tata tulis) dan **semantik** (makna).
- C++ adalah bahasa tingkat tinggi yang dikompilasi: kode sumber `.cpp` → *compiler* → *linker* → `.exe`.
- Ada tiga jenis kesalahan: sintaks, *runtime*, dan logika. Kesalahan logika dicegah dengan merancang dan menelusuri algoritma.
- Tahapan: analisis → algoritma → program → uji → dokumentasi.
- Logika pemecahan masalah: pahami (input, output, batasan) → rencanakan → laksanakan → periksa.
:::

::: latihan
1. Jelaskan perbedaan *compiler* dan *interpreter*, dan sebutkan masing-masing satu contoh bahasa.
2. Klasifikasikan jenis kesalahannya: (a) menulis `retrun 0;`; (b) rumus rata-rata dua bilangan ditulis `a + b / 2`; (c) program berhenti mendadak karena membagi dengan variabel bernilai 0.
3. Buat tabel IPO untuk masalah "menghitung uang saku mingguan bila uang saku harian Rp35.000 dan seminggu kuliah 5 hari".
4. Dengan ember 4 liter dan ember 9 liter, tunjukkan langkah mendapatkan tepat 6 liter air. Catat keadaan kedua ember tiap langkah dalam tabel.
5. Tuliskan program C++ yang menampilkan nama, program studi, dan kota Anda di tiga baris berbeda.
:::

# Sesi 2: Terminologi Algoritma, Struktur Dasar Algoritma, dan Bentuk Penulisan Algoritma

::: tujuan
Setelah mempelajari bab ini Anda diharapkan mampu:

1. menjelaskan pengertian algoritma, asal-usul istilahnya, dan ciri algoritma yang baik;
2. membedakan tiga struktur dasar algoritma: runtunan, pemilihan, dan pengulangan;
3. menuliskan algoritma dalam tiga bentuk (deskriptif, flowchart, pseudocode) dan menerapkannya pada suatu masalah, termasuk menelusurinya dengan tabel penelusuran.
:::

## 2.1 Terminologi Algoritma

**Algoritma** adalah *urutan langkah-langkah logis untuk menyelesaikan suatu masalah, yang disusun secara sistematis* (Rinaldi Munir). Kata ini berasal dari nama ilmuwan Persia abad ke-9, **Abu Ja'far Muhammad ibn Musa al-Khwarizmi**, penulis buku *al-Kitab al-mukhtasar fi hisab al-jabr wal-muqabala* (asal kata "aljabar"). Namanya dilatinkan menjadi *Algorismus*, lalu menjadi *algorithm*.

Istilah yang sering menyertai algoritma:

- **Masalah**: pertanyaan atau tugas yang ingin diselesaikan, misalnya "berapa luas lingkaran berjari-jari 7?".
- **Langkah/aksi** (*instruction/action*): satu kegiatan dalam algoritma, misalnya "hitung luas".
- **Pemroses** (*processor*): pihak yang mengerjakan algoritma, bisa manusia atau komputer.
- **Eksekusi**: pelaksanaan langkah-langkah algoritma oleh pemroses.
- **Keadaan awal dan akhir** (*initial state, final state*): kondisi sebelum dan sesudah algoritma dijalankan.

**Algoritma dan program.** Program adalah algoritma yang ditulis dalam bahasa pemrograman. Niklaus Wirth merumuskannya: *program = algoritma + struktur data*. Algoritma adalah "resep"-nya, struktur data adalah cara menyimpan "bahan"-nya. Satu algoritma dapat diterjemahkan ke banyak bahasa pemrograman.

Algoritma ada di mana-mana dalam kehidupan sehari-hari: resep masakan, petunjuk merakit lemari, langkah menarik uang di ATM, rute peta navigasi.

## 2.2 Ciri Algoritma yang Baik

Donald E. Knuth menyebut lima ciri penting algoritma:

| Ciri | Penjelasan | Contoh pelanggaran |
|---|---|---|
| **Berhingga** (*finiteness*) | Harus berhenti setelah sejumlah langkah | "Tulis semua bilangan bulat positif satu per satu" (tidak pernah selesai) |
| **Pasti/jelas** (*definiteness*) | Setiap langkah tidak bermakna ganda | "Tambahkan garam secukupnya", "Masak sampai matang" |
| **Masukan** (*input*) | Memiliki nol atau lebih masukan | — |
| **Keluaran** (*output*) | Memiliki minimal satu keluaran | Algoritma menghitung tetapi tidak pernah menampilkan hasil |
| **Efektif** (*effectiveness*) | Setiap langkah cukup sederhana untuk dikerjakan | "Hitung digit terakhir dari bilangan π" (tidak mungkin) |

Selain lima ciri tersebut, algoritma yang baik juga **benar** (memberi hasil yang tepat untuk semua masukan yang sah), **efisien** (tidak membuang langkah), dan **mudah dipahami**.

## 2.3 Tiga Struktur Dasar Algoritma

Teorema Böhm–Jacopini (1966) menyatakan bahwa setiap algoritma dapat disusun hanya dari tiga struktur dasar: **runtunan**, **pemilihan**, dan **pengulangan**.

```dot "Gambar 5. Tiga struktur dasar algoritma: runtunan, pemilihan, pengulangan"
digraph G {
  graph [fontname="Liberation Sans", size="6.3,3.4", nodesep=0.35, ranksep=0.28, splines=ortho];
  node  [fontname="Liberation Sans", fontsize=11, style=filled, penwidth=1.1, fillcolor="#e8f5e9", shape=box];
  edge  [fontname="Liberation Sans", fontsize=10, arrowsize=0.7];
  subgraph cluster_a { label="Runtunan"; fontname="Liberation Sans"; fontsize=11; color="#9fb3c8"; style=rounded;
    a1 [label="Aksi 1"]; a2 [label="Aksi 2"]; a3 [label="Aksi 3"];
    a1 -> a2 -> a3; }
  subgraph cluster_b { label="Pemilihan"; fontname="Liberation Sans"; fontsize=11; color="#9fb3c8"; style=rounded;
    b0 [label="kondisi?", shape=diamond, fillcolor="#fde2e2", group=b];
    b1 [label="Aksi 1"]; b2 [label="Aksi 2"];
    bj [shape=point, width=0.04, group=b];
    bx [label="lanjut", shape=plaintext, style="", fontsize=10, group=b];
    b0 -> b1 [xlabel="Ya"]; b0 -> b2 [xlabel="Tidak"];
    b1 -> bj [arrowhead=none]; b2 -> bj [arrowhead=none]; bj -> bx; }
  subgraph cluster_c { label="Pengulangan"; fontname="Liberation Sans"; fontsize=11; color="#9fb3c8"; style=rounded;
    cj [shape=point, width=0.04, group=c];
    c0 [label="kondisi?", shape=diamond, fillcolor="#fde2e2", group=c];
    c1 [label="Aksi\n(badan)", group=c];
    cx [label="lanjut", shape=plaintext, style="", fontsize=10];
    cl1 [shape=point, style=invis, width=0.01]; cl2 [shape=point, style=invis, width=0.01];
    cj -> c0; c0 -> c1 [xlabel="Ya "];
    {rank=same; cl1 -> c1 [dir=back, arrowtail=none];}
    {rank=same; cl2 -> cj;}
    cl1 -> cl2 [dir=none, constraint=false];
    {rank=same; c0; cx;}
    c0 -> cx [xlabel="Tidak"]; }
}
```

### Runtunan (*sequence*)

Langkah-langkah dikerjakan **satu per satu, berurutan dari atas ke bawah**, masing-masing tepat satu kali. Urutan sangat berpengaruh terhadap hasil.

::: contoh
Perhatikan dua runtunan yang berisi aksi sama tetapi urutannya berbeda (← dibaca "diisi dengan"):

| Urutan A | Urutan B |
|---|---|
| x ← 5 | x ← 5 |
| y ← x + 2 | x ← y × 3 |
| x ← y × 3 | y ← x + 2 |

Urutan A menghasilkan y = 7 dan x = 21. Urutan B bahkan tidak bisa dikerjakan dengan benar, karena pada langkah kedua y belum memiliki nilai. Urutan itu penting.
:::

### Pemilihan (*selection*)

Suatu aksi hanya dikerjakan **bila kondisi tertentu terpenuhi**. Kondisi adalah ekspresi yang bernilai benar atau salah (lihat logika proposisi di Materi Prasyarat). Bentuknya:

- **satu kasus**: *jika kondisi benar maka kerjakan aksi* (bila salah, tidak ada yang dikerjakan);
- **dua kasus**: *jika kondisi benar maka aksi 1, selain itu aksi 2*;
- **tiga kasus atau lebih** (bertingkat): *jika kondisi 1 maka aksi 1, selain itu jika kondisi 2 maka aksi 2, ..., selain itu aksi n*.

Contoh sehari-hari: "Jika hujan, bawa payung." "Jika saldo cukup, transaksi diproses; selain itu tampilkan pesan saldo tidak cukup."

### Pengulangan (*repetition/loop*)

Sekelompok aksi dikerjakan **berulang kali** selama (atau sampai) suatu kondisi terpenuhi. Struktur pengulangan memiliki empat bagian:

1. **inisialisasi**: nilai awal sebelum pengulangan, misalnya pencacah i ← 1;
2. **kondisi**: penentu apakah pengulangan berlanjut, misalnya i ≤ N;
3. **badan pengulangan**: aksi yang diulang;
4. **pengubah** (*update*): mengubah keadaan agar pengulangan suatu saat berhenti, misalnya i ← i + 1.

Tiga bentuk yang lazim: **for** (jumlah ulangan sudah diketahui), **while** (kondisi diperiksa di awal, bisa nol kali), dan **repeat–until** (kondisi diperiksa di akhir, minimal sekali). Rinciannya di Sesi 4.

## 2.4 Bentuk Penulisan Algoritma

Algoritma dapat ditulis dalam tiga bentuk:

| Bentuk | Ciri | Kelebihan | Kekurangan |
|---|---|---|---|
| **Deskriptif** (kalimat/bahasa natural) | Langkah bernomor dalam bahasa sehari-hari | Mudah ditulis, tidak perlu notasi khusus | Bisa bermakna ganda, panjang untuk masalah rumit |
| **Flowchart** (diagram alir) | Simbol grafis dihubungkan panah | Alur dan percabangan terlihat jelas | Memakan tempat, repot untuk algoritma besar |
| **Pseudocode** (kode semu) | Mirip bahasa pemrograman, tetapi tidak baku | Ringkas, mudah diterjemahkan ke program | Perlu memahami notasi |

Berikut **satu masalah yang sama** ditulis dalam ketiga bentuk.

**Masalah.** Buat algoritma untuk mengubah suhu dalam derajat Celsius menjadi derajat Fahrenheit dengan rumus $F = \dfrac{9}{5}C + 32$.

**Analisis IPO.** Input: celsius. Proses: fahrenheit ← 9/5 × celsius + 32. Output: fahrenheit.

### (a) Bentuk deskriptif

1. Mulai.
2. Baca nilai suhu dalam Celsius, simpan di *celsius*.
3. Hitung *fahrenheit* = 9/5 × *celsius* + 32.
4. Tampilkan nilai *fahrenheit*.
5. Selesai.

### (b) Bentuk flowchart

```dot "Gambar 6. Flowchart konversi suhu Celsius ke Fahrenheit (struktur runtunan)"
digraph G {
  graph [fontname="Liberation Sans", size="1.97,2.54", nodesep=0.4, ranksep=0.3, splines=ortho, bgcolor="transparent"];
  node  [fontname="Liberation Sans", fontsize=11, style=filled, penwidth=1.1, fillcolor="#e8f5e9", shape=box];
  edge  [fontname="Liberation Sans", fontsize=10, arrowsize=0.7];
  a [label="Mulai", shape=oval, fillcolor="#dbe8f5"];
  b [label="Input celsius", shape=parallelogram, fillcolor="#fff2cc"];
  c [label="fahrenheit ← 9/5 × celsius + 32", shape=box, fillcolor="#e8f5e9"];
  d [label="Output fahrenheit", shape=parallelogram, fillcolor="#fff2cc"];
  e [label="Selesai", shape=oval, fillcolor="#dbe8f5"];
  a -> b -> c -> d -> e;
}
```

### (c) Bentuk pseudocode

Pseudocode di modul ini mengikuti gaya Rinaldi Munir yang terdiri atas tiga bagian: **Judul**, **Deklarasi**, dan **Deskripsi** (dibahas tuntas di Sesi 4).

```text
Algoritma KonversiSuhu
{ Membaca suhu dalam derajat Celsius, lalu menghitung dan
  menampilkan suhu dalam derajat Fahrenheit. }

Deklarasi:
   celsius, fahrenheit : real

Deskripsi:
   read(celsius)
   fahrenheit ← 9/5 * celsius + 32
   write(fahrenheit)
```

### (d) Padanan program C++

```cpp
// Konversi suhu dari Celsius ke Fahrenheit
#include <iostream>
using namespace std;

int main()
{
    float celsius, fahrenheit;              // Deklarasi

    cout << "Masukkan suhu (Celsius): ";    // Deskripsi
    cin >> celsius;
    fahrenheit = 9.0 / 5.0 * celsius + 32;
    cout << "Suhu dalam Fahrenheit = " << fahrenheit << endl;
    return 0;
}
```

Dua kali dijalankan, dengan input 37 dan 100:

```text
Masukkan suhu (Celsius): 37
Suhu dalam Fahrenheit = 98.6

Masukkan suhu (Celsius): 100
Suhu dalam Fahrenheit = 212
```

Perhatikan di program tertulis `9.0 / 5.0`, bukan `9 / 5`. Di C++, `9 / 5` adalah pembagian bilangan bulat yang hasilnya 1, sehingga rumus menjadi salah (dibahas di Sesi 5 dan 6).

## 2.5 Menerapkan Algoritma pada Masalah: Tabel Penelusuran

Setelah algoritma ditulis, kita harus **memeriksa kebenarannya** dengan menjalankannya "di atas kertas" menggunakan data contoh. Alat untuk itu adalah **tabel penelusuran** (*trace table*): setiap kolom mewakili satu variabel (ditambah kolom kondisi dan output), setiap baris mencatat keadaan setelah satu langkah dikerjakan.

**Cara membuat tabel penelusuran:**

1. Buat kolom: langkah/pernyataan, semua variabel, kondisi yang diuji, dan output.
2. Jalankan algoritma baris demi baris. Setiap kali sebuah variabel berubah, tulis nilai barunya.
3. Untuk pengulangan, catat setiap putaran dan setiap pemeriksaan kondisi.
4. Bandingkan output akhir dengan hasil yang diharapkan (dihitung manual).

**Contoh: konversi suhu.** Penelusuran untuk input 37 dan 100:

| Langkah | Pernyataan | celsius | fahrenheit | Output |
|---|---|---|---|---|
| 1 | read(celsius) | 37 | – | |
| 2 | fahrenheit ← 9/5 × 37 + 32 = 66,6 + 32 | 37 | 98,6 | |
| 3 | write(fahrenheit) | 37 | 98,6 | 98,6 |
| 1 | read(celsius) | 100 | – | |
| 2 | fahrenheit ← 9/5 × 100 + 32 = 180 + 32 | 100 | 212 | |
| 3 | write(fahrenheit) | 100 | 212 | 212 |

**Contoh penerapan: ketiga struktur sekaligus.** Masalah: hitung jumlah semua bilangan **ganjil** dari 1 sampai N. Misalnya N = 7, maka jumlah = 1 + 3 + 5 + 7 = 16.

*Analisis.* Input: N. Output: jumlah. Pola: periksa setiap bilangan i dari 1 sampai N (pengulangan); bila i ganjil, yaitu i mod 2 = 1 (pemilihan), tambahkan ke jumlah.

```text
Algoritma JumlahGanjil
{ Menghitung jumlah bilangan ganjil dari 1 sampai N }

Deklarasi:
   N, i, jumlah : integer

Deskripsi:
   read(N)
   jumlah ← 0
   i ← 1
   while i ≤ N do
      if i mod 2 = 1 then
         jumlah ← jumlah + i
      endif
      i ← i + 1
   endwhile
   write(jumlah)
```

```dot "Gambar 7. Flowchart jumlah bilangan ganjil 1 sampai N (runtunan + pemilihan + pengulangan)"
digraph G {
  graph [fontname="Liberation Sans", size="3.9,6", nodesep=0.4, ranksep=0.3, splines=ortho];
  node  [fontname="Liberation Sans", fontsize=11, style=filled, penwidth=1.1, fillcolor="#e8f5e9", shape=box];
  edge  [fontname="Liberation Sans", fontsize=10, arrowsize=0.7];
  a [label="Mulai", shape=oval, fillcolor="#dbe8f5", group=m];
  b [label="Input N", shape=parallelogram, fillcolor="#fff2cc", group=m];
  c [label="jumlah ← 0\ni ← 1", group=m];
  j0 [shape=point, width=0.03, label="", group=m];
  d [label="i ≤ N ?", shape=diamond, fillcolor="#fde2e2", group=m];
  e [label="i mod 2 = 1 ?", shape=diamond, fillcolor="#fde2e2", group=m];
  f [label="jumlah ← jumlah + i", group=m];
  j1 [shape=point, width=0.03, label="", group=m];
  g [label="i ← i + 1", group=m];
  h [label="Output jumlah", shape=parallelogram, fillcolor="#fff2cc"];
  z [label="Selesai", shape=oval, fillcolor="#dbe8f5"];
  r1 [shape=point, width=0.01, style=invis, label=""]; r2 [shape=point, width=0.01, style=invis, label=""];
  l1 [shape=point, width=0.01, style=invis, label=""]; l2 [shape=point, width=0.01, style=invis, label=""];
  a -> b -> c; c -> j0 [arrowhead=none]; j0 -> d;
  d -> e [xlabel="Ya  "];
  e -> f [xlabel="Ya  "];
  {rank=same; e -> r1 [xlabel="Tidak", dir=none];}
  {rank=same; j1 -> r2 [dir=back, arrowtail=normal, arrowhead=none];}
  r1 -> r2 [dir=none];
  f -> j1 [arrowhead=none];
  j1 -> g;
  {rank=same; l1 -> g [dir=back, arrowtail=none];}
  {rank=same; l2 -> j0;}
  l1 -> l2 [dir=none, constraint=false];
  {rank=same; d -> h [xlabel="Tidak"];}
  h -> z;
}
```

Penelusuran untuk N = 7:

| Putaran | i | i ≤ N? | i mod 2 = 1? | jumlah (setelah) |
|---|---|---|---|---|
| awal | 1 | | | 0 |
| 1 | 1 | Ya | Ya | 0 + 1 = 1 |
| 2 | 2 | Ya | Tidak | 1 |
| 3 | 3 | Ya | Ya | 1 + 3 = 4 |
| 4 | 4 | Ya | Tidak | 4 |
| 5 | 5 | Ya | Ya | 4 + 5 = 9 |
| 6 | 6 | Ya | Tidak | 9 |
| 7 | 7 | Ya | Ya | 9 + 7 = 16 |
| – | 8 | **Tidak** (berhenti) | | 16 |

Output: **16**, sesuai perhitungan manual. Perhatikan bahwa kondisi `i ≤ N` diperiksa sebanyak 8 kali (7 kali benar, 1 kali salah), dan badan pengulangan dikerjakan 7 kali.

::: peringatan
- Langkah yang bermakna ganda ("secukupnya", "beberapa kali", "sampai cukup") tidak boleh ada dalam algoritma.
- Lupa memberi nilai awal (inisialisasi), misalnya `jumlah ← 0`, sehingga hasil penjumlahan tidak dapat ditentukan.
- Lupa bagian pengubah (`i ← i + 1`), sehingga pengulangan tidak pernah berhenti (melanggar ciri *berhingga*).
- Menulis tabel penelusuran hanya dengan hasil akhir. Yang dinilai justru perubahan nilai di **setiap** langkah.
- Menganggap flowchart dan pseudocode adalah dua algoritma berbeda. Keduanya hanya bentuk penulisan dari algoritma yang sama.
:::

::: ringkasan
- Algoritma = urutan langkah logis dan sistematis untuk menyelesaikan masalah; istilahnya berasal dari al-Khwarizmi.
- Ciri algoritma (Knuth): berhingga, pasti, ada input (≥ 0), ada output (≥ 1), efektif.
- Tiga struktur dasar: runtunan, pemilihan, pengulangan; semua algoritma dapat disusun darinya.
- Tiga bentuk penulisan: deskriptif, flowchart, pseudocode.
- Tabel penelusuran mencatat nilai setiap variabel setelah setiap langkah, untuk membuktikan algoritma benar.
:::

::: latihan
1. Jelaskan dengan kata-kata Anda sendiri mengapa "Aduk adonan sampai rata" kurang baik sebagai langkah algoritma untuk komputer. Ciri Knuth mana yang dilanggar?
2. Tuliskan algoritma deskriptif untuk menghitung luas dan keliling lingkaran dari jari-jari r (gunakan π = 3,14). Telusuri untuk r = 7.
3. Tentukan struktur dasar yang paling dominan pada: (a) menghitung luas persegi panjang; (b) menentukan sebuah bilangan positif atau negatif; (c) menampilkan tulisan "Selamat" sebanyak 10 kali.
4. Diberikan runtunan: a ← 4; b ← a × 3; a ← b − a; b ← a + b. Buat tabel penelusurannya dan tentukan nilai akhir a dan b.
5. Ubah algoritma JumlahGanjil agar menghitung **banyaknya** bilangan kelipatan 3 dari 1 sampai N. Telusuri untuk N = 10.
:::

# Sesi 3: Flowchart dan Simbol-simbolnya

::: tujuan
Setelah mempelajari bab ini Anda diharapkan mampu:

1. menjelaskan pengertian flowchart dan jenis-jenisnya;
2. mengenali simbol-simbol flowchart standar beserta fungsinya;
3. menerapkan simbol-simbol flowchart untuk menyelesaikan suatu masalah (runtunan, pemilihan, pengulangan) dan menelusuri flowchart dengan data contoh.
:::

## 3.1 Pengertian Flowchart

**Flowchart** (bagan alir atau diagram alir) adalah bagan yang menggambarkan **urutan langkah dan aliran logika** suatu algoritma menggunakan **simbol-simbol standar** yang dihubungkan dengan garis alir (panah). Simbol-simbol itu dibakukan antara lain oleh ANSI (X3.5-1970) dan ISO 5807:1985, sehingga flowchart dapat dibaca siapa pun tanpa bergantung pada bahasa pemrograman tertentu.

Dua jenis flowchart yang umum:

- **Flowchart sistem**: menggambarkan aliran data dan dokumen dalam suatu sistem secara keseluruhan (siapa membuat dokumen apa, disimpan di mana).
- **Flowchart program**: menggambarkan langkah-langkah logika di dalam sebuah program secara rinci. Flowchart jenis inilah yang dipakai di mata kuliah ini.

Kelebihan flowchart: alur dan percabangan terlihat jelas, mudah dikomunikasikan, cocok untuk menelusuri logika. Kekurangannya: memakan tempat dan sulit diubah untuk algoritma yang besar.

## 3.2 Simbol-simbol Flowchart

<figure>
<table style="font-size:9.6pt">
<tr><th style="width:17%">Simbol</th><th style="width:24%">Nama</th><th>Fungsi</th></tr>
<tr><td><svg width="74" height="34"><rect x="3" y="4" width="68" height="26" rx="13" fill="#dbe8f5" stroke="#12355b" stroke-width="1.3"/></svg></td><td><b>Terminator</b> (terminal)</td><td>Awal (<i>Mulai</i>) dan akhir (<i>Selesai</i>) flowchart. Satu flowchart punya tepat satu Mulai.</td></tr>
<tr><td><svg width="74" height="20"><line x1="4" y1="10" x2="62" y2="10" stroke="#12355b" stroke-width="1.5"/><polygon points="62,5 71,10 62,15" fill="#12355b"/></svg></td><td><b>Garis alir</b> (<i>flow line</i>)</td><td>Menunjukkan arah aliran dari satu simbol ke simbol berikutnya.</td></tr>
<tr><td><svg width="74" height="34"><polygon points="14,4 72,4 60,30 2,30" fill="#fff2cc" stroke="#12355b" stroke-width="1.3"/></svg></td><td><b>Input/Output</b> (data)</td><td>Membaca masukan (<i>Input</i>, read) atau menampilkan keluaran (<i>Output</i>, write).</td></tr>
<tr><td><svg width="74" height="34"><rect x="3" y="4" width="68" height="26" fill="#e8f5e9" stroke="#12355b" stroke-width="1.3"/></svg></td><td><b>Proses</b></td><td>Pengolahan atau perhitungan, misalnya penugasan <code>luas ← p × l</code>.</td></tr>
<tr><td><svg width="74" height="40"><polygon points="37,3 71,20 37,37 3,20" fill="#fde2e2" stroke="#12355b" stroke-width="1.3"/></svg></td><td><b>Keputusan</b> (<i>decision</i>)</td><td>Memeriksa kondisi; punya <b>dua jalur keluar</b> berlabel Ya/Tidak (benar/salah).</td></tr>
<tr><td><svg width="74" height="34"><polygon points="14,4 60,4 72,17 60,30 14,30 2,17" fill="#eef3f9" stroke="#12355b" stroke-width="1.3"/></svg></td><td><b>Persiapan</b> (<i>preparation</i>)</td><td>Pemberian nilai awal, misalnya inisialisasi pencacah pengulangan <code>i ← 1 to N</code>.</td></tr>
<tr><td><svg width="74" height="34"><rect x="3" y="4" width="68" height="26" fill="#eef3f9" stroke="#12355b" stroke-width="1.3"/><line x1="11" y1="4" x2="11" y2="30" stroke="#12355b" stroke-width="1.2"/><line x1="63" y1="4" x2="63" y2="30" stroke="#12355b" stroke-width="1.2"/></svg></td><td><b>Proses terdefinisi</b> (<i>predefined process</i>)</td><td>Memanggil subprogram/fungsi yang dirinci di tempat lain.</td></tr>
<tr><td><svg width="74" height="34"><circle cx="37" cy="17" r="13" fill="#ffffff" stroke="#12355b" stroke-width="1.3"/><text x="37" y="22" font-size="13" text-anchor="middle" font-family="Liberation Sans">A</text></svg></td><td><b>Penghubung</b> (<i>on-page connector</i>)</td><td>Menyambung garis alir yang terputus pada <b>halaman yang sama</b> (diberi huruf/angka yang sama).</td></tr>
<tr><td><svg width="74" height="36"><polygon points="22,3 52,3 52,22 37,33 22,22" fill="#ffffff" stroke="#12355b" stroke-width="1.3"/><text x="37" y="18" font-size="11" text-anchor="middle" font-family="Liberation Sans">1</text></svg></td><td><b>Penghubung antarhalaman</b> (<i>off-page connector</i>)</td><td>Menyambung garis alir ke <b>halaman lain</b>.</td></tr>
<tr><td><svg width="74" height="36"><path d="M3,4 H71 V27 Q54,20 37,27 T3,27 Z" fill="#f7f7f7" stroke="#12355b" stroke-width="1.3"/></svg></td><td><b>Dokumen</b></td><td>Keluaran berupa dokumen cetak (laporan, struk).</td></tr>
<tr><td><svg width="74" height="34"><polygon points="3,14 71,4 71,30 3,30" fill="#f7f7f7" stroke="#12355b" stroke-width="1.3"/></svg></td><td><b>Input manual</b></td><td>Data dimasukkan langsung lewat <i>keyboard</i>.</td></tr>
<tr><td><svg width="74" height="34"><path d="M3,17 L15,4 H58 Q71,17 58,30 H15 Z" fill="#f7f7f7" stroke="#12355b" stroke-width="1.3"/></svg></td><td><b>Display</b></td><td>Keluaran ditampilkan ke layar monitor.</td></tr>
</table>
<figcaption>Gambar 8. Simbol-simbol flowchart program yang paling sering dipakai</figcaption>
</figure>

Dalam flowchart program sederhana, lima simbol pertama (terminator, garis alir, input/output, proses, keputusan) sudah mencukupi. Banyak buku memakai simbol input/output (jajaran genjang) baik untuk membaca maupun menampilkan data; simbol dokumen, input manual, dan display dipakai bila ingin menegaskan perangkatnya.

## 3.3 Aturan Membuat Flowchart

1. Diawali **satu** terminator *Mulai* dan diakhiri terminator *Selesai*.
2. Arah aliran dari **atas ke bawah** dan dari **kiri ke kanan**; setiap garis alir diberi **mata panah**.
3. Setiap simbol berisi **satu aksi** yang jelas dan singkat, ditulis dengan notasi yang konsisten (misalnya ← untuk penugasan).
4. Simbol keputusan selalu memiliki **dua jalur keluar** yang diberi label **Ya** dan **Tidak**. Kondisinya ditulis sebagai pertanyaan yang jawabannya benar/salah, misalnya `nilai ≥ 60 ?`.
5. Hindari garis yang bersilangan; gunakan **penghubung** bila flowchart terlalu panjang atau berpindah halaman.
6. Setiap jalur harus berujung ke *Selesai*. Tidak boleh ada simbol yang "menggantung" tanpa garis keluar (kecuali *Selesai*).
7. Variabel yang dipakai di proses atau keputusan harus sudah memiliki nilai (dari input atau penugasan sebelumnya).

## 3.4 Flowchart Runtunan

**Masalah.** Hitung luas segitiga dari alas dan tinggi: $L = \frac{1}{2} \times a \times t$.

```dot "Gambar 9. Flowchart luas segitiga (runtunan)"
digraph G {
  graph [fontname="Liberation Sans", size="1.89,2.38", nodesep=0.4, ranksep=0.3, splines=ortho, bgcolor="transparent"];
  node  [fontname="Liberation Sans", fontsize=11, style=filled, penwidth=1.1, fillcolor="#e8f5e9", shape=box];
  edge  [fontname="Liberation Sans", fontsize=10, arrowsize=0.7];
  a [label="Mulai", shape=oval, fillcolor="#dbe8f5"];
  b [label="Input alas, tinggi", shape=parallelogram, fillcolor="#fff2cc"];
  c [label="luas ← 0,5 × alas × tinggi", shape=box, fillcolor="#e8f5e9"];
  d [label="Output luas", shape=parallelogram, fillcolor="#fff2cc"];
  e [label="Selesai", shape=oval, fillcolor="#dbe8f5"];
  a -> b -> c -> d -> e;
}
```

**Penelusuran** untuk alas = 10 dan tinggi = 6: Input → alas = 10, tinggi = 6; Proses → luas = 0,5 × 10 × 6 = 30; Output → **30**.

## 3.5 Flowchart Pemilihan

**Satu kasus dan dua kasus.** Gambar 10 kiri: bila suhu badan ≥ 37,5 °C tampilkan "Demam"; bila tidak, tidak ada aksi khusus. Gambar 10 kanan: menentukan bilangan genap atau ganjil memakai `mod`.

```dot "Gambar 10. Kiri: pemilihan satu kasus (suhu badan). Kanan: pemilihan dua kasus (genap/ganjil)"
digraph G {
  graph [fontname="Liberation Sans", size="5.08,3.20", nodesep=0.4, ranksep=0.3, splines=ortho, bgcolor="transparent"];
  node  [fontname="Liberation Sans", fontsize=11, style=filled, penwidth=1.1, fillcolor="#e8f5e9", shape=box];
  edge  [fontname="Liberation Sans", fontsize=10, arrowsize=0.7];
  subgraph cluster_1 { label=""; color=white;
    a1 [label="Mulai", shape=oval, fillcolor="#dbe8f5", group=m1];
    b1 [label="Input suhu", shape=parallelogram, fillcolor="#fff2cc", group=m1];
    c1 [label="suhu ≥ 37,5 ?", shape=diamond, fillcolor="#fde2e2", group=m1];
    d1 [label="Output \"Demam\"", shape=parallelogram, fillcolor="#fff2cc", group=m1];
    j1 [shape=point, width=0.03, label="", group=m1];
    e1 [label="Selesai", shape=oval, fillcolor="#dbe8f5", group=m1];
    r1 [shape=point, width=0.01, style=invis, label=""]; r2 [shape=point, width=0.01, style=invis, label=""];
    a1 -> b1 -> c1;
    c1 -> d1 [xlabel="Ya  "];
    {rank=same; c1 -> r1 [xlabel="Tidak", dir=none];}
    {rank=same; j1 -> r2 [dir=back, arrowtail=normal, arrowhead=none];}
    r1 -> r2 [dir=none];
    d1 -> j1 [arrowhead=none];
    j1 -> e1;
  }
  subgraph cluster_2 { label=""; color=white;
    a2 [label="Mulai", shape=oval, fillcolor="#dbe8f5", group=m2];
    b2 [label="Input bil", shape=parallelogram, fillcolor="#fff2cc", group=m2];
    c2 [label="bil mod 2 = 0 ?", shape=diamond, fillcolor="#fde2e2", group=m2];
    d2 [label="Output \"Genap\"", shape=parallelogram, fillcolor="#fff2cc"];
    f2 [label="Output \"Ganjil\"", shape=parallelogram, fillcolor="#fff2cc"];
    j2 [shape=point, width=0.03, label="", group=m2];
    e2 [label="Selesai", shape=oval, fillcolor="#dbe8f5", group=m2];
    a2 -> b2 -> c2;
    c2 -> d2 [xlabel="Ya"];
    c2 -> f2 [xlabel="Tidak"];
    d2 -> j2 [arrowhead=none]; f2 -> j2 [arrowhead=none];
    j2 -> e2;
  }
}
```

**Tiga kasus (bertingkat).** Menentukan bilangan positif, negatif, atau nol. Bentuk bertingkat: bila kondisi pertama tidak terpenuhi, barulah kondisi berikutnya diperiksa. Jalur "Ya" dari setiap keputusan bergabung kembali sebelum *Selesai*.

```dot "Gambar 11. Flowchart pemilihan bertingkat: positif, negatif, atau nol"
digraph G {
  graph [fontname="Liberation Sans", size="3.03,3.61", nodesep=0.4, ranksep=0.3, splines=ortho, bgcolor="transparent"];
  node  [fontname="Liberation Sans", fontsize=11, style=filled, penwidth=1.1, fillcolor="#e8f5e9", shape=box];
  edge  [fontname="Liberation Sans", fontsize=10, arrowsize=0.7];
  a [label="Mulai", shape=oval, fillcolor="#dbe8f5", group=m];
  b [label="Input bil", shape=parallelogram, fillcolor="#fff2cc", group=m];
  c1 [label="bil > 0 ?", shape=diamond, fillcolor="#fde2e2", group=m];
  c2 [label="bil < 0 ?", shape=diamond, fillcolor="#fde2e2", group=m];
  a1 [label="Output \"Positif\"", shape=parallelogram, fillcolor="#fff2cc"];
  a2 [label="Output \"Negatif\"", shape=parallelogram, fillcolor="#fff2cc"];
  a3 [label="Output \"Nol\"", shape=parallelogram, fillcolor="#fff2cc", group=m];
  m [shape=point, width=0.03, label="", group=m];
  z [label="Selesai", shape=oval, fillcolor="#dbe8f5", group=m];
  r1 [shape=point, width=0.01, style=invis, label="", group=r]; r2 [shape=point, width=0.01, style=invis, label="", group=r]; r3 [shape=point, width=0.01, style=invis, label="", group=r]; ra [shape=point, width=0.01, style=invis, label="", group=r];
  a -> b -> c1;
  {rank=same; c1 -> a1 [xlabel="Ya"]; a1 -> r1 [dir=none];}
  c1 -> c2 [xlabel="Tidak "];
  {rank=same; c2 -> a2 [xlabel="Ya"]; a2 -> r2 [dir=none];}
  c2 -> a3 [xlabel="Tidak "];
  {rank=same; a3; r3;}
  a3 -> m [dir=none];
  {rank=same; m -> ra [dir=back, arrowtail=normal, arrowhead=none];}
  r1 -> r2 -> r3 -> ra [dir=none];
  m -> z;
}
```

### Contoh: bilangan terbesar dari tiga bilangan

Strategi: anggap bilangan pertama terbesar (`maks ← a`), lalu bandingkan `maks` dengan b dan dengan c satu per satu. Ini adalah dua pemilihan satu kasus yang disusun berurutan.

```dot "Gambar 12. Flowchart bilangan terbesar dari tiga bilangan"
digraph G {
  graph [fontname="Liberation Sans", size="2.46,4.59", nodesep=0.4, ranksep=0.3, splines=ortho, bgcolor="transparent"];
  node  [fontname="Liberation Sans", fontsize=11, style=filled, penwidth=1.1, fillcolor="#e8f5e9", shape=box];
  edge  [fontname="Liberation Sans", fontsize=10, arrowsize=0.7];
  a [label="Mulai", shape=oval, fillcolor="#dbe8f5", group=m];
  b [label="Input a, b, c", shape=parallelogram, fillcolor="#fff2cc", group=m];
  c [label="maks ← a", shape=box, fillcolor="#e8f5e9", group=m];
  d1 [label="b > maks ?", shape=diamond, fillcolor="#fde2e2", group=m];
  p1 [label="maks ← b", shape=box, fillcolor="#e8f5e9", group=m];
  j1 [shape=point, width=0.03, label="", group=m];
  d2 [label="c > maks ?", shape=diamond, fillcolor="#fde2e2", group=m];
  p2 [label="maks ← c", shape=box, fillcolor="#e8f5e9", group=m];
  j2 [shape=point, width=0.03, label="", group=m];
  o [label="Output maks", shape=parallelogram, fillcolor="#fff2cc", group=m];
  z [label="Selesai", shape=oval, fillcolor="#dbe8f5", group=m];
  r1 [shape=point, width=0.01, style=invis, label=""]; r2 [shape=point, width=0.01, style=invis, label=""]; r3 [shape=point, width=0.01, style=invis, label=""]; r4 [shape=point, width=0.01, style=invis, label=""];
  a -> b -> c -> d1;
  d1 -> p1 [xlabel="Ya  "];
  {rank=same; d1 -> r1 [xlabel="Tidak", dir=none];}
  {rank=same; j1 -> r2 [dir=back, arrowtail=normal, arrowhead=none];}
  r1 -> r2 [dir=none];
  p1 -> j1 [arrowhead=none];
  j1 -> d2;
  d2 -> p2 [xlabel="Ya  "];
  {rank=same; d2 -> r3 [xlabel="Tidak", dir=none];}
  {rank=same; j2 -> r4 [dir=back, arrowtail=normal, arrowhead=none];}
  r3 -> r4 [dir=none];
  p2 -> j2 [arrowhead=none];
  j2 -> o -> z;
}
```

Penelusuran untuk a = 12, b = 45, c = 27:

| Langkah | maks | Kondisi | Hasil |
|---|---|---|---|
| maks ← a | 12 | | |
| b > maks ? | 12 | 45 > 12 | Ya → maks ← 45 |
| c > maks ? | 45 | 27 > 45 | Tidak |
| Output | 45 | | **45** |

Padanan C++ dan hasil menjalankannya:

```cpp
// Menentukan bilangan terbesar dari tiga bilangan
#include <iostream>
using namespace std;

int main()
{
    int a, b, c, maks;

    cout << "Masukkan tiga bilangan: ";
    cin >> a >> b >> c;
    maks = a;                 // anggap a yang terbesar
    if (b > maks)
        maks = b;
    if (c > maks)
        maks = c;
    cout << "Bilangan terbesar = " << maks << endl;
    return 0;
}
```

```text
Masukkan tiga bilangan: 12 45 27
Bilangan terbesar = 45
```

### Contoh: tarif parkir bertingkat

Dua jam pertama Rp5.000; setiap jam berikutnya Rp3.000; biaya maksimum sehari Rp25.000. Perhatikan bahwa flowchart memuat pemilihan dua kasus, lalu disusul pemilihan satu kasus untuk membatasi biaya.

```dot "Gambar 13. Flowchart tarif parkir bertingkat"
digraph G {
  graph [fontname="Liberation Sans", size="3.44,4.43", nodesep=0.4, ranksep=0.3, splines=ortho, bgcolor="transparent"];
  node  [fontname="Liberation Sans", fontsize=11, style=filled, penwidth=1.1, fillcolor="#e8f5e9", shape=box];
  edge  [fontname="Liberation Sans", fontsize=10, arrowsize=0.7];
  a [label="Mulai", shape=oval, fillcolor="#dbe8f5", group=m];
  b [label="Input lama", shape=parallelogram, fillcolor="#fff2cc", group=m];
  c [label="lama ≤ 2 ?", shape=diamond, fillcolor="#fde2e2", group=m];
  p1 [label="biaya ← 5000", shape=box, fillcolor="#e8f5e9"];
  p2 [label="biaya ← 5000 + (lama − 2) × 3000", shape=box, fillcolor="#e8f5e9"];
  j1 [shape=point, width=0.03, label="", group=m];
  d [label="biaya > 25000 ?", shape=diamond, fillcolor="#fde2e2", group=m];
  p3 [label="biaya ← 25000", shape=box, fillcolor="#e8f5e9", group=m];
  j2 [shape=point, width=0.03, label="", group=m];
  o [label="Output biaya", shape=parallelogram, fillcolor="#fff2cc", group=m];
  z [label="Selesai", shape=oval, fillcolor="#dbe8f5", group=m];
  r1 [shape=point, width=0.01, style=invis, label=""]; r2 [shape=point, width=0.01, style=invis, label=""];
  a -> b -> c;
  c -> p1 [xlabel="Ya"]; c -> p2 [xlabel="Tidak"];
  p1 -> j1 [arrowhead=none]; p2 -> j1 [arrowhead=none];
  j1 -> d;
  d -> p3 [xlabel="Ya  "];
  {rank=same; d -> r1 [xlabel="Tidak", dir=none];}
  {rank=same; j2 -> r2 [dir=back, arrowtail=normal, arrowhead=none];}
  r1 -> r2 [dir=none];
  p3 -> j2 [arrowhead=none];
  j2 -> o -> z;
}
```

| lama | lama ≤ 2 ? | biaya awal | biaya > 25000 ? | Output |
|---|---|---|---|---|
| 1 | Ya | 5000 | Tidak | 5000 |
| 5 | Tidak | 5000 + 3 × 3000 = 14000 | Tidak | 14000 |
| 12 | Tidak | 5000 + 10 × 3000 = 35000 | Ya → 25000 | 25000 |

```cpp
// Menghitung tarif parkir bertingkat
#include <iostream>
using namespace std;

int main()
{
    const int TARIF_AWAL = 5000;   // untuk 2 jam pertama
    const int TARIF_JAM  = 3000;   // tiap jam berikutnya
    const int TARIF_MAKS = 25000;  // batas maksimum sehari
    int lama, biaya;

    cout << "Lama parkir (jam): ";
    cin >> lama;
    if (lama <= 2)
        biaya = TARIF_AWAL;
    else
        biaya = TARIF_AWAL + (lama - 2) * TARIF_JAM;
    if (biaya > TARIF_MAKS)
        biaya = TARIF_MAKS;
    cout << "Biaya parkir = Rp" << biaya << endl;
    return 0;
}
```

```text
Lama parkir (jam): 1
Biaya parkir = Rp5000

Lama parkir (jam): 5
Biaya parkir = Rp14000

Lama parkir (jam): 12
Biaya parkir = Rp25000
```

## 3.6 Flowchart Pengulangan

Pengulangan digambar dengan **simbol keputusan** dan **garis alir yang kembali ke atas** (ke titik sebelum keputusan). Selama kondisi bernilai Ya, badan pengulangan dikerjakan; bila Tidak, aliran keluar dari pengulangan.

**Masalah.** Hitung $x^n$ (x pangkat n, dengan n bilangan bulat ≥ 0) tanpa operator pangkat, yaitu dengan perkalian berulang: $x^n = x \times x \times \dots \times x$ (n kali).

```dot "Gambar 14. Flowchart menghitung x pangkat n dengan pengulangan"
digraph G {
  graph [fontname="Liberation Sans", size="2.87,4.26", nodesep=0.4, ranksep=0.3, splines=ortho, bgcolor="transparent"];
  node  [fontname="Liberation Sans", fontsize=11, style=filled, penwidth=1.1, fillcolor="#e8f5e9", shape=box];
  edge  [fontname="Liberation Sans", fontsize=10, arrowsize=0.7];
  a [label="Mulai", shape=oval, fillcolor="#dbe8f5", group=m];
  b [label="Input x, n", shape=parallelogram, fillcolor="#fff2cc", group=m];
  c [label="hasil ← 1\ni ← 1", shape=box, fillcolor="#e8f5e9", group=m];
  j0 [shape=point, width=0.03, label="", group=m];
  d [label="i ≤ n ?", shape=diamond, fillcolor="#fde2e2", group=m];
  p1 [label="hasil ← hasil × x", shape=box, fillcolor="#e8f5e9", group=m];
  p2 [label="i ← i + 1", shape=box, fillcolor="#e8f5e9", group=m];
  o [label="Output hasil", shape=parallelogram, fillcolor="#fff2cc"];
  z [label="Selesai", shape=oval, fillcolor="#dbe8f5"];
  l1 [shape=point, width=0.01, style=invis, label=""]; l2 [shape=point, width=0.01, style=invis, label=""];
  a -> b -> c; c -> j0 [arrowhead=none]; j0 -> d;
  d -> p1 [xlabel="Ya  "];
  p1 -> p2;
  {rank=same; l1 -> p2 [dir=back, arrowtail=none];}
  {rank=same; l2 -> j0;}
  l1 -> l2 [dir=none, constraint=false];
  {rank=same; d; o;}
  d -> o [xlabel="Tidak"];
  o -> z;
  graph [nodesep=0.45];
}
```

Penelusuran untuk x = 2, n = 5:

| Putaran | i | i ≤ n ? | hasil (setelah) |
|---|---|---|---|
| awal | 1 | | 1 |
| 1 | 1 → 2 | Ya | 1 × 2 = 2 |
| 2 | 2 → 3 | Ya | 2 × 2 = 4 |
| 3 | 3 → 4 | Ya | 4 × 2 = 8 |
| 4 | 4 → 5 | Ya | 8 × 2 = 16 |
| 5 | 5 → 6 | Ya | 16 × 2 = 32 |
| – | 6 | **Tidak** | Output **32** |

Untuk n = 0 kondisi `1 ≤ 0` langsung bernilai Tidak, sehingga output = 1 (benar, karena $x^0 = 1$). Menguji **kasus batas** seperti ini adalah kebiasaan yang baik.

**Penghubung.** Bila flowchart terlalu panjang, potong alurnya dengan penghubung berlabel sama, misalnya lingkaran **A** di bagian bawah kolom kiri disambung dengan lingkaran **A** di bagian atas kolom kanan. Untuk pindah halaman, gunakan penghubung antarhalaman.

::: peringatan
- Simbol keputusan hanya punya **satu** jalur keluar, atau jalur keluarnya tidak diberi label Ya/Tidak.
- Memakai simbol proses (persegi panjang) untuk input/output, atau sebaliknya. *Input* dan *Output* memakai jajaran genjang.
- Menulis kondisi yang tidak bernilai benar/salah di belah ketupat, misalnya "nilai" saja (seharusnya `nilai ≥ 60 ?`).
- Garis alir tanpa mata panah, atau aliran yang naik ke atas tanpa alasan (selain garis kembali pada pengulangan).
- Ada cabang yang tidak berujung di *Selesai*, atau lebih dari satu terminator *Mulai*.
- Pada pemilihan bertingkat, memeriksa ulang kondisi yang sudah pasti. Misalnya setelah jalur Tidak dari `bil > 0 ?`, tidak perlu lagi memeriksa `bil ≤ 0`.
:::

::: ringkasan
- Flowchart = gambar alur algoritma dengan simbol standar (ANSI/ISO); yang dipakai di sini adalah flowchart program.
- Simbol utama: terminator (oval), input/output (jajaran genjang), proses (persegi panjang), keputusan (belah ketupat), garis alir (panah); ditambah persiapan, proses terdefinisi, penghubung.
- Pemilihan: belah ketupat dengan cabang Ya/Tidak yang bergabung kembali. Pengulangan: belah ketupat dengan garis yang kembali ke atas.
- Flowchart ditelusuri seperti algoritma lainnya: ikuti panah, catat nilai setiap variabel.
:::

::: latihan
1. Sebutkan nama dan fungsi simbol: (a) belah ketupat; (b) jajaran genjang; (c) lingkaran kecil berhuruf; (d) persegi panjang dengan dua garis tegak di sisi dalam.
2. Gambarlah flowchart untuk menghitung luas dan keliling persegi panjang. Telusuri untuk panjang 12 dan lebar 5.
3. Gambarlah flowchart yang membaca sebuah bilangan bulat lalu menampilkan "Kelipatan 5" bila bilangan itu habis dibagi 5, dan "Bukan kelipatan 5" bila tidak.
4. Telusuri flowchart tarif parkir (Gambar 13) untuk lama parkir 2 jam dan 8 jam.
5. Gambarlah flowchart yang menampilkan bilangan 10, 8, 6, 4, 2 (menurun) menggunakan pengulangan. Buat tabel penelusurannya.
6. Telusuri flowchart pangkat (Gambar 14) untuk x = 3, n = 4. Berapa kali kondisi `i ≤ n` diperiksa?
:::

# Sesi 4: Pseudocode

::: tujuan
Setelah mempelajari bab ini Anda diharapkan mampu:

1. menjelaskan bentuk penulisan pseudocode (Judul – Deklarasi – Deskripsi) dan notasi-notasinya;
2. memahami contoh penyelesaian masalah dengan pseudocode;
3. menggunakan pseudocode untuk menyelesaikan suatu masalah dan membuktikan kebenarannya dengan tabel penelusuran.
:::

## 4.1 Pengertian Pseudocode

**Pseudocode** (*pseudo* = semu) adalah cara menuliskan algoritma dengan notasi **mirip bahasa pemrograman**, tetapi tidak terikat aturan sintaks bahasa tertentu. Pseudocode tidak dapat dijalankan komputer; ia ditujukan untuk **dibaca manusia** dan kemudian **diterjemahkan** menjadi program. Karena tidak ada standar tunggal, setiap buku memiliki gaya sendiri. Modul ini memakai gaya **Rinaldi Munir** yang banyak dipakai di perguruan tinggi Indonesia.

Pseudocode menggabungkan kelebihan kalimat deskriptif (mudah dibaca) dan program (ringkas, tepat). Terjemahan ke program hampir baris demi baris, sehingga pseudocode yang baik memudahkan tahap *coding*.

## 4.2 Struktur Teks Algoritma: Judul – Deklarasi – Deskripsi

```text
Algoritma NamaAlgoritma                       { 1. JUDUL }
{ Spesifikasi: penjelasan singkat apa yang dilakukan algoritma,
  apa masukannya dan apa keluarannya. }

Deklarasi:                                    { 2. DEKLARASI }
   const NAMA_KONSTANTA = nilai
   nama_variabel : tipe_data

Deskripsi:                                    { 3. DESKRIPSI }
   langkah-langkah penyelesaian,
   ditulis berurutan, satu aksi per baris
```

1. **Judul** (*header*): nama algoritma, diikuti **komentar spesifikasi** di antara kurung kurawal `{ }`. Nama algoritma ditulis tanpa spasi dan mencerminkan isinya, misalnya `HitungLuasSegitiga`.
2. **Deklarasi**: daftar semua nama yang dipakai: **konstanta**, **variabel** beserta **tipe datanya**, dan (kelak) tipe bentukan serta subprogram. Semua variabel yang dipakai di Deskripsi harus dideklarasikan di sini.
3. **Deskripsi**: inti algoritma, berisi langkah-langkah penyelesaian. Di sinilah runtunan, pemilihan, dan pengulangan ditulis.

Sebagian edisi buku Munir menuliskannya dengan huruf kapital (`PROGRAM`, `DEKLARASI`, `ALGORITMA`); maknanya sama.

## 4.3 Notasi Pseudocode dan Padanannya di C++

| Pseudocode | Arti | Padanan C++ |
|---|---|---|
| `{ komentar }` | keterangan, tidak dikerjakan | `// komentar` atau `/* ... */` |
| `x : integer` | deklarasi variabel (tipe: `integer`, `real`, `char`, `string`, `boolean`) | `int x;` (`double`, `char`, `string`, `bool`) |
| `const PI = 3.14` | deklarasi konstanta | `const double PI = 3.14;` |
| `read(x)` | membaca input | `cin >> x;` |
| `write(x)` / `write('teks', x)` | menampilkan output | `cout << x;` / `cout << "teks" << x;` |
| `x ← a + b` | penugasan (x diisi a + b) | `x = a + b;` |
| `div`, `mod` | hasil bagi bulat, sisa bagi | `/` (pada `int`), `%` |
| `=`, `≠`, `<`, `≤`, `>`, `≥` | perbandingan | `==`, `!=`, `<`, `<=`, `>`, `>=` |
| `and`, `or`, `not` | logika | `&&`, <code>&#124;&#124;</code>, `!` |
| `if k then ... endif` | pemilihan satu kasus | `if (k) { ... }` |
| `if k then ... else ... endif` | pemilihan dua kasus | `if (k) { ... } else { ... }` |
| `depend on (x) 1: ... 2: ... otherwise: ...` | pemilihan berdasarkan nilai | `switch (x) { case 1: ... break; default: ... }` |
| `for i ← 1 to N do ... endfor` | pengulangan dengan pencacah (naik) | `for (i = 1; i <= N; i++) { ... }` |
| `for i ← N downto 1 do ... endfor` | pencacah turun | `for (i = N; i >= 1; i--) { ... }` |
| `while k do ... endwhile` | ulang selama k benar (cek di awal) | `while (k) { ... }` |
| `repeat ... until k` | ulang sampai k benar (cek di akhir) | `do { ... } while (!k);` |

**Aturan penulisan yang baik.** (1) Satu aksi per baris. (2) Gunakan **indentasi** (menjorok) untuk isi `if`, `for`, `while`. (3) Nama variabel bermakna (`totalBayar`, bukan `tb`). (4) Setiap struktur ditutup (`endif`, `endfor`, `endwhile`). (5) Jangan memakai sintaks khusus bahasa tertentu (misalnya `cout`, `;`, `++`) di dalam pseudocode.

## 4.4 Contoh dan Penyelesaian Masalah

### Contoh 1 (runtunan, div dan mod): konversi detik

**Masalah.** Ubah sejumlah detik menjadi jam, menit, dan detik. Misalnya 4000 detik = 1 jam 6 menit 40 detik.

**Analisis.** 1 jam = 3600 detik, 1 menit = 60 detik. Jam = total div 3600; sisa = total mod 3600; menit = sisa div 60; detik = sisa mod 60.

```text
Algoritma KonversiDetik
{ Membaca total detik, lalu menampilkan dalam jam, menit, detik }

Deklarasi:
   total, jam, menit, detik, sisa : integer

Deskripsi:
   read(total)
   jam   ← total div 3600
   sisa  ← total mod 3600
   menit ← sisa div 60
   detik ← sisa mod 60
   write(jam, ' jam ', menit, ' menit ', detik, ' detik')
```

| Pernyataan | total | jam | sisa | menit | detik |
|---|---|---|---|---|---|
| read(total) | 4000 | | | | |
| jam ← 4000 div 3600 | 4000 | 1 | | | |
| sisa ← 4000 mod 3600 | 4000 | 1 | 400 | | |
| menit ← 400 div 60 | 4000 | 1 | 400 | 6 | |
| detik ← 400 mod 60 | 4000 | 1 | 400 | 6 | 40 |

Output: **1 jam 6 menit 40 detik**. Padanan C++ (di C++, `/` pada dua bilangan bulat = div, `%` = mod):

```cpp
// Mengubah total detik menjadi jam, menit, detik
#include <iostream>
using namespace std;

int main()
{
    int total, jam, menit, detik, sisa;

    cout << "Total detik: ";
    cin >> total;
    jam   = total / 3600;      // div
    sisa  = total % 3600;      // mod
    menit = sisa / 60;
    detik = sisa % 60;
    cout << total << " detik = " << jam << " jam "
         << menit << " menit " << detik << " detik" << endl;
    return 0;
}
```

```text
Total detik: 4000
4000 detik = 1 jam 6 menit 40 detik

Total detik: 10000
10000 detik = 2 jam 46 menit 40 detik
```

### Contoh 2 (pemilihan dengan and/or): tahun kabisat

**Masalah.** Tahun kabisat (Februari 29 hari) adalah tahun yang habis dibagi 4 tetapi tidak habis dibagi 100, **atau** habis dibagi 400.

```text
Algoritma TahunKabisat
{ Menentukan apakah tahun yang dibaca adalah tahun kabisat }

Deklarasi:
   tahun : integer

Deskripsi:
   read(tahun)
   if ((tahun mod 4 = 0) and (tahun mod 100 ≠ 0)) or (tahun mod 400 = 0) then
      write(tahun, ' adalah tahun kabisat')
   else
      write(tahun, ' bukan tahun kabisat')
   endif
```

| tahun | mod 4 = 0 | mod 100 ≠ 0 | mod 400 = 0 | (A and B) or C | Output |
|---|---|---|---|---|---|
| 2024 | T | T | F | (T and T) or F = **T** | kabisat |
| 1900 | T | F | F | (T and F) or F = **F** | bukan |
| 2000 | T | F | T | (T and F) or T = **T** | kabisat |
| 2026 | F | T | F | (F and T) or F = **F** | bukan |

```cpp
// Menentukan apakah suatu tahun adalah tahun kabisat
#include <iostream>
using namespace std;

int main()
{
    int tahun;

    cout << "Tahun: ";
    cin >> tahun;
    if ((tahun % 4 == 0 && tahun % 100 != 0) || tahun % 400 == 0)
        cout << tahun << " adalah tahun kabisat" << endl;
    else
        cout << tahun << " bukan tahun kabisat" << endl;
    return 0;
}
```

```text
Tahun: 2024
2024 adalah tahun kabisat

Tahun: 1900
1900 bukan tahun kabisat

Tahun: 2000
2000 adalah tahun kabisat

Tahun: 2026
2026 bukan tahun kabisat
```

### Contoh 3 (pemilihan bertingkat): tagihan air bertarif blok

**Masalah.** Tarif air dihitung per blok pemakaian: 10 m³ pertama Rp3.000/m³, 10 m³ berikutnya (11–20) Rp4.500/m³, selebihnya (di atas 20) Rp6.000/m³. Setiap tagihan ditambah biaya beban Rp10.000.

**Analisis.** Tarif blok berarti **setiap bagian** pemakaian dihargai sesuai bloknya, bukan seluruh pemakaian memakai satu tarif. Pemakaian 25 m³ = 10 × 3.000 + 10 × 4.500 + 5 × 6.000.

```text
Algoritma TagihanAir
{ Menghitung tagihan air dengan tarif blok ditambah biaya beban }

Deklarasi:
   const BEBAN = 10000
   pakai : integer        { pemakaian dalam m3 }
   biaya : integer

Deskripsi:
   read(pakai)
   if pakai ≤ 10 then
      biaya ← pakai * 3000
   else
      if pakai ≤ 20 then
         biaya ← 10 * 3000 + (pakai - 10) * 4500
      else
         biaya ← 10 * 3000 + 10 * 4500 + (pakai - 20) * 6000
      endif
   endif
   biaya ← biaya + BEBAN
   write(biaya)
```

| pakai | Cabang | Perhitungan | Tagihan |
|---|---|---|---|
| 8 | pakai ≤ 10 | 8 × 3.000 = 24.000; + 10.000 | 34.000 |
| 15 | 10 < pakai ≤ 20 | 30.000 + 5 × 4.500 = 52.500; + 10.000 | 62.500 |
| 25 | pakai > 20 | 30.000 + 45.000 + 5 × 6.000 = 105.000; + 10.000 | 115.000 |

Perhatikan: di cabang `else` yang kedua tidak perlu lagi menulis `pakai > 10`, karena sudah pasti benar (cabang pertama gagal).

```cpp
// Menghitung tagihan air dengan tarif blok (progresif)
#include <iostream>
using namespace std;

int main()
{
    const long BEBAN = 10000;   // biaya beban tetap per bulan
    int pakai;                  // pemakaian dalam m3
    long biaya;

    cout << "Pemakaian air (m3): ";
    cin >> pakai;
    if (pakai <= 10)
        biaya = pakai * 3000;
    else if (pakai <= 20)
        biaya = 10 * 3000 + (pakai - 10) * 4500;
    else
        biaya = 10 * 3000 + 10 * 4500 + (pakai - 20) * 6000;
    biaya = biaya + BEBAN;
    cout << "Total tagihan = Rp" << biaya << endl;
    return 0;
}
```

```text
Pemakaian air (m3): 8
Total tagihan = Rp34000

Pemakaian air (m3): 15
Total tagihan = Rp62500

Pemakaian air (m3): 25
Total tagihan = Rp115000
```

### Contoh 4 (pengulangan for): faktorial

**Masalah.** Hitung $N! = 1 \times 2 \times 3 \times \dots \times N$, dengan $0! = 1$.

```text
Algoritma Faktorial
{ Menghitung N! untuk N ≥ 0 }

Deklarasi:
   N, i, hasil : integer

Deskripsi:
   read(N)
   hasil ← 1
   for i ← 1 to N do
      hasil ← hasil * i
   endfor
   write(hasil)
```

| i | hasil ← hasil × i |
|---|---|
| (awal) | 1 |
| 1 | 1 × 1 = 1 |
| 2 | 1 × 2 = 2 |
| 3 | 2 × 3 = 6 |
| 4 | 6 × 4 = 24 |
| 5 | 24 × 5 = 120 |

Untuk N = 5 output **120**. Pada `for`, inisialisasi (`i ← 1`), pemeriksaan (`i ≤ N`), dan pengubah (`i ← i + 1`) sudah tercakup otomatis. Nilai awal `hasil ← 1` (bukan 0), karena 1 adalah unsur identitas perkalian.

```cpp
// Menghitung N! = 1 x 2 x ... x N dengan perulangan for
#include <iostream>
using namespace std;

int main()
{
    int n, i;
    long hasil;

    cout << "N = ";
    cin >> n;
    hasil = 1;
    for (i = 1; i <= n; i++) {
        hasil = hasil * i;
    }
    cout << n << "! = " << hasil << endl;
    return 0;
}
```

```text
N = 5
5! = 120

N = 10
10! = 3628800
```

### Contoh 5 (pengulangan while dengan penanda akhir)

**Masalah.** Baca bilangan-bilangan bulat satu per satu dan jumlahkan, sampai pengguna memasukkan 0 sebagai **penanda akhir** (*sentinel*). Tampilkan banyak data dan jumlahnya. Di sini banyak ulangan **tidak diketahui** sebelumnya, sehingga dipakai `while`.

```text
Algoritma JumlahSampaiNol
{ Menjumlahkan bilangan sampai dibaca 0; 0 tidak ikut dihitung }

Deklarasi:
   x, jumlah, banyak : integer

Deskripsi:
   jumlah ← 0
   banyak ← 0
   read(x)
   while x ≠ 0 do
      jumlah ← jumlah + x
      banyak ← banyak + 1
      read(x)
   endwhile
   write(banyak, jumlah)
```

| Langkah | x | x ≠ 0 ? | jumlah | banyak |
|---|---|---|---|---|
| inisialisasi, read | 7 | | 0 | 0 |
| putaran 1 | 7 | Ya | 7 | 1 |
| read | −2 | | 7 | 1 |
| putaran 2 | −2 | Ya | 5 | 2 |
| read | 15 | | 5 | 2 |
| putaran 3 | 15 | Ya | 20 | 3 |
| read | 0 | **Tidak** (berhenti) | 20 | 3 |

```cpp
// Menjumlahkan bilangan sampai pengguna memasukkan 0 (while)
#include <iostream>
using namespace std;

int main()
{
    int x, jumlah, banyak;

    jumlah = 0;
    banyak = 0;
    cout << "Bilangan (0 = selesai): ";
    cin >> x;
    while (x != 0) {
        jumlah = jumlah + x;
        banyak = banyak + 1;
        cout << "Bilangan (0 = selesai): ";
        cin >> x;
    }
    cout << "Banyak data = " << banyak << ", jumlah = " << jumlah << endl;
    return 0;
}
```

```text
Bilangan (0 = selesai): 7
Bilangan (0 = selesai): -2
Bilangan (0 = selesai): 15
Bilangan (0 = selesai): 0
Banyak data = 3, jumlah = 20
```

### Contoh 6: repeat–until dan depend on

`repeat–until` cocok untuk **validasi input**, karena input harus dibaca minimal sekali:

```text
   repeat
      read(nilai)
      if (nilai < 0) or (nilai > 100) then
         write('Nilai harus 0 sampai 100, ulangi!')
      endif
   until (nilai ≥ 0) and (nilai ≤ 100)
```

`depend on` cocok bila pilihan ditentukan oleh **nilai tertentu** (bukan rentang):

```text
   read(nomorHari)
   depend on (nomorHari)
      1 : write('Senin')
      2 : write('Selasa')
      3 : write('Rabu')
      4 : write('Kamis')
      5 : write('Jumat')
      6, 7 : write('Akhir pekan')
      otherwise : write('Nomor hari tidak sah')
   enddepend
```

## 4.5 Studi Kasus: Gaji dengan Lembur dan Pajak

**Masalah.** Sebuah perusahaan membayar upah lembur Rp25.000 per jam. Gaji kotor = gaji pokok + upah lembur. Bila gaji kotor **lebih dari** Rp5.000.000 dikenakan pajak 5% dari gaji kotor; bila tidak, tanpa pajak. Tampilkan gaji kotor, pajak, dan gaji bersih.

**Langkah 1, analisis IPO.**

| Input | Proses | Output |
|---|---|---|
| gajiPokok, jamLembur | upah ← jamLembur × 25.000; kotor ← gajiPokok + upah; pajak ← 5% × kotor bila kotor > 5.000.000, selain itu 0; bersih ← kotor − pajak | kotor, pajak, bersih |

**Langkah 2, pseudocode.**

```text
Algoritma GajiLembur
{ Menghitung gaji kotor, pajak, dan gaji bersih karyawan }

Deklarasi:
   const TARIF_LEMBUR = 25000
   const BATAS_PAJAK  = 5000000
   gajiPokok, upah, kotor, pajak, bersih : real
   jamLembur : integer

Deskripsi:
   read(gajiPokok, jamLembur)
   upah  ← jamLembur * TARIF_LEMBUR
   kotor ← gajiPokok + upah
   if kotor > BATAS_PAJAK then
      pajak ← 5/100 * kotor
   else
      pajak ← 0
   endif
   bersih ← kotor - pajak
   write(kotor, pajak, bersih)
```

**Langkah 3, penelusuran dengan dua data.**

| Data | gajiPokok | jamLembur | upah | kotor | kotor > 5 jt ? | pajak | bersih |
|---|---|---|---|---|---|---|---|
| 1 | 4.800.000 | 10 | 250.000 | 5.050.000 | Ya | 252.500 | 4.797.500 |
| 2 | 4.000.000 | 6 | 150.000 | 4.150.000 | Tidak | 0 | 4.150.000 |

Penelusuran juga memperlihatkan efek **batas**: karyawan data 1 bergaji kotor 5.050.000 tetapi menerima 4.797.500, lebih kecil daripada karyawan yang gaji kotornya tepat 5.000.000 (tidak kena pajak, menerima 5.000.000 utuh). Temuan seperti ini perlu didiskusikan dengan pemilik masalah **sebelum** program dibuat, misalnya apakah pajak seharusnya hanya dikenakan pada kelebihan di atas batas.

::: peringatan
- Memakai tanda `=` untuk penugasan di pseudocode. Gunakan `←`; tanda `=` adalah **perbandingan**.
- Variabel dipakai di Deskripsi tetapi tidak dideklarasikan, atau dideklarasikan dengan tipe yang tidak cocok (misalnya IPK bertipe `integer`).
- Lupa menutup struktur (`endif`, `endfor`, `endwhile`) atau indentasi berantakan sehingga tidak jelas aksi mana yang berada di dalam `if`.
- Mencampur sintaks C++ ke pseudocode (`cout`, `i++`, `;`, `{ }` untuk blok).
- Pada pengulangan `while`, lupa membaca/mengubah variabel kondisi di dalam badan, sehingga pengulangan tidak berhenti.
- Menulis kondisi rentang seperti `10 < pakai ≤ 20` dalam satu ekspresi; tulis `(pakai > 10) and (pakai ≤ 20)`, atau manfaatkan struktur bertingkat.
:::

::: ringkasan
- Pseudocode = algoritma dalam notasi mirip program; tidak baku, tidak dapat dijalankan, mudah diterjemahkan.
- Struktur teks algoritma gaya Munir: **Judul** (nama + spesifikasi), **Deklarasi** (konstanta, variabel, tipe), **Deskripsi** (langkah).
- Notasi kunci: `←`, `read`, `write`, `div`, `mod`, `if–then–else–endif`, `depend on`, `for–to–do–endfor`, `while–do–endwhile`, `repeat–until`.
- Setiap pseudocode sebaiknya disertai tabel penelusuran dengan minimal dua data uji, termasuk kasus batas.
:::

::: latihan
1. Sebutkan tiga bagian teks algoritma gaya Rinaldi Munir dan isi masing-masing.
2. Tulis pseudocode untuk menghitung rata-rata tiga nilai ujian (bertipe real). Telusuri untuk 70, 82, dan 91.
3. Tulis pseudocode yang membaca sebuah bilangan bulat tiga digit (misalnya 472) lalu menampilkan jumlah digitnya (4 + 7 + 2 = 13). Petunjuk: gunakan `div` dan `mod`.
4. Telusuri algoritma TagihanAir untuk pemakaian 20 m³ dan 21 m³. Mengapa kedua kasus ini penting diuji?
5. Ubah algoritma Faktorial agar memakai `while`. Telusuri untuk N = 4.
6. Terjemahkan pseudocode berikut ke C++, lalu tentukan outputnya: `a ← 17; b ← 5; c ← a div b; d ← a mod b; write(c, d, c * b + d)`.
:::

# Sesi 5: Variabel, Konstanta, dan Tipe Data

::: tujuan
Setelah mempelajari bab ini Anda diharapkan mampu:

1. memahami dan menggunakan variabel dalam algoritma dan program;
2. memahami dan menggunakan konstanta;
3. memahami dan menggunakan tipe data yang tepat untuk suatu data.
:::

## 5.1 Variabel

**Variabel** adalah **tempat penyimpanan data di memori yang diberi nama**, dan isinya **dapat berubah** selama program berjalan. Bayangkan loker berlabel: labelnya adalah *nama* variabel, ukuran lokernya ditentukan *tipe data*, dan barang di dalamnya adalah *nilai*. Setiap variabel memiliki empat atribut:

| Atribut | Contoh untuk `int umur = 20;` |
|---|---|
| Nama (*identifier*) | `umur` |
| Tipe data | `int` (bilangan bulat, 4 byte) |
| Nilai | `20` |
| Alamat memori | lokasi di RAM, misalnya `0x7ffd...` (diatur otomatis) |

```dot "Gambar 15. Variabel sebagai kotak bernama di memori, masing-masing dengan tipe dan nilai"
digraph G {
  graph [fontname="Liberation Sans", size="6.4,1.4", rankdir=TB, nodesep=0.25, bgcolor="transparent"];
  node [fontname="DejaVu Sans Mono", fontsize=11, shape=record, height=0.55, style=filled, fillcolor="#eef3f9", color="#12355b"];
  a [label="{umur : integer|20}"];
  b [label="{ipk : real|3.47}"];
  c [label="{kelas : char|'B'}"];
  d [label="{nama : string|\"Dewi\"}"];
  e [label="{lulus : boolean|true}"];
  {rank=same; a; b; c; d; e;}
}
```

### Aturan penamaan (*identifier*) di C++

1. Terdiri atas huruf, angka, dan garis bawah (`_`); **tidak boleh diawali angka**.
2. Tidak boleh mengandung spasi atau simbol lain (`-`, `.`, `%`, `#`, dan sebagainya).
3. **Huruf besar dan kecil dibedakan**: `Nilai`, `nilai`, dan `NILAI` adalah tiga variabel berbeda.
4. Tidak boleh memakai **kata kunci** (*keyword*) C++, misalnya `int`, `if`, `for`, `while`, `return`, `const`.
5. Sebaiknya **bermakna** dan konsisten: gaya *camelCase* (`totalBayar`) atau *snake_case* (`total_bayar`).

| Nama | Sah? | Alasan |
|---|---|---|
| `jumlahMhs` | sah | huruf saja, bermakna |
| `nilai_uts2` | sah | huruf, garis bawah, angka di belakang |
| `2nilai` | tidak | diawali angka |
| `nilai akhir` | tidak | mengandung spasi |
| `harga-total` | tidak | `-` dibaca sebagai operator kurang |
| `float` | tidak | kata kunci |
| `x1` | sah | tetapi kurang bermakna |

### Deklarasi, inisialisasi, dan penugasan

- **Deklarasi**: memperkenalkan nama dan tipe. Pseudocode `jumlah : integer`; C++ `int jumlah;`.
- **Inisialisasi**: memberi nilai awal, sebaiknya bersamaan dengan deklarasi: `int jumlah = 0;`. Variabel lokal C++ yang belum diberi nilai berisi "sampah" (nilai acak).
- **Penugasan** (*assignment*): mengisi nilai baru, pseudocode `x ← ekspresi`, C++ `x = ekspresi;`. Ruas kanan dihitung dulu, hasilnya disimpan ke variabel di ruas kiri, dan **nilai lama hilang** (ditimpa).

Karena itu `x ← x + 1` bukan persamaan matematika yang mustahil, melainkan perintah "ambil nilai x, tambah 1, simpan kembali ke x".

::: contoh
**Menukar nilai dua variabel** (penerapan masalah dua gelas dari Sesi 1). Cara yang salah: `a ← b; b ← a`. Telusuri dengan a = 8, b = 3: setelah `a ← b`, a = 3 (nilai 8 hilang); setelah `b ← a`, b = 3. Hasilnya a = b = 3. Cara yang benar memakai variabel bantu `temp`:

| Pernyataan | a | b | temp |
|---|---|---|---|
| a ← 8; b ← 3 | 8 | 3 | – |
| temp ← a | 8 | 3 | 8 |
| a ← b | 3 | 3 | 8 |
| b ← temp | 3 | 8 | 8 |

```cpp
// Mempertukarkan nilai dua variabel memakai variabel bantu
#include <iostream>
using namespace std;

int main()
{
    int a, b, temp;

    a = 8;
    b = 3;
    cout << "Sebelum: a = " << a << ", b = " << b << endl;
    temp = a;     // simpan isi a
    a = b;        // a diisi nilai b
    b = temp;     // b diisi nilai a yang lama
    cout << "Sesudah: a = " << a << ", b = " << b << endl;
    return 0;
}
```

```text
Sebelum: a = 8, b = 3
Sesudah: a = 3, b = 8
```
:::

## 5.2 Konstanta

**Konstanta** adalah nama untuk nilai yang **tetap** selama program berjalan; nilainya tidak boleh diubah. Manfaatnya: program lebih mudah dibaca (`TARIF_JAM` lebih jelas daripada angka 3000), dan bila nilainya berubah cukup diganti di satu tempat.

| Cara | Contoh | Keterangan |
|---|---|---|
| Pseudocode | `const PI = 3.14159` | di bagian Deklarasi |
| C++ `const` | `const double PI = 3.14159;` | bertipe; dianjurkan di C++ |
| C/C++ `#define` | `#define MAKS_SKS 24` | makro praprosesor, tanpa tipe dan tanpa `;` |
| Literal | `3000`, `'A'`, `"Halo"`, `2.5` | nilai yang ditulis langsung |

Konvensi umum: nama konstanta ditulis **huruf kapital** dengan garis bawah. Mengubah konstanta, misalnya `PI = 3;`, membuat *compiler* menolak program.

## 5.3 Tipe Data

**Tipe data** menentukan **himpunan nilai** yang dapat disimpan dan **operasi** yang boleh dilakukan terhadapnya, sekaligus **ukuran memori** yang dipakai. Rinaldi Munir membagi tipe dasar menjadi lima:

| Tipe (pseudocode) | Nilai | Operasi yang berlaku | Tipe C++ |
|---|---|---|---|
| `integer` (bilangan bulat) | ..., −2, −1, 0, 1, 2, ... | `+ − * div mod`, perbandingan | `short`, `int`, `long`, `long long` |
| `real` (bilangan riil) | 3.14, −0.5, 2.5E3 | `+ − * /`, perbandingan | `float`, `double` |
| `char` (karakter) | satu huruf/angka/simbol: `'A'`, `'7'`, `'?'` | perbandingan | `char` |
| `string` (untai karakter) | `"Dewi"`, `"Jl. Mawar 5"` | penyambungan (+), perbandingan | `string` (perlu `#include <string>`) |
| `boolean` | `true`, `false` | `and or not`, `= ≠` | `bool` |

Ukuran dan rentang tipe C++ di Dev-C++ (Windows, *compiler* MinGW):

| Tipe C++ | Ukuran | Rentang / ketelitian |
|---|---|---|
| `char` | 1 byte | −128 s.d. 127 (satu karakter ASCII) |
| `bool` | 1 byte | `true` (1) / `false` (0) |
| `short` | 2 byte | −32.768 s.d. 32.767 |
| `int` | 4 byte | −2.147.483.648 s.d. 2.147.483.647 |
| `long` | 4 byte di Windows (8 byte di Linux 64-bit) | minimal setara `int` |
| `float` | 4 byte | sekitar 6–7 digit signifikan |
| `double` | 8 byte | sekitar 15–16 digit signifikan |

Ukuran dapat diperiksa dengan operator `sizeof` (hasil di bawah dari g++; nilainya sama di Dev-C++ untuk tipe-tipe ini):

```cpp
// Ukuran (byte) beberapa tipe data dasar C++
#include <iostream>
using namespace std;

int main()
{
    cout << "char   : " << sizeof(char)   << " byte" << endl;
    cout << "bool   : " << sizeof(bool)   << " byte" << endl;
    cout << "short  : " << sizeof(short)  << " byte" << endl;
    cout << "int    : " << sizeof(int)    << " byte" << endl;
    cout << "float  : " << sizeof(float)  << " byte" << endl;
    cout << "double : " << sizeof(double) << " byte" << endl;
    return 0;
}
```

```text
char   : 1 byte
bool   : 1 byte
short  : 2 byte
int    : 4 byte
float  : 4 byte
double : 8 byte
```

Selain tipe dasar, ada **tipe bentukan** yang disusun dari tipe dasar, misalnya **record** (C++: `struct`) untuk mengelompokkan data satu mahasiswa: `Mahasiswa = record < nim : string, nama : string, ipk : real >`. Tipe bentukan dibahas lebih lanjut di mata kuliah berikutnya.

### Memilih tipe data yang tepat

| Data | Tipe yang tepat | Alasan |
|---|---|---|
| Banyak mahasiswa di kelas | `integer` | selalu bulat |
| IPK, suhu, berat badan | `real` | ada pecahan |
| Kode kelas `'A'`/`'B'`, jenis kelamin `'L'`/`'P'` | `char` | satu karakter |
| Nama, alamat, NIM | `string` | NIM tidak dihitung, bisa diawali 0 |
| Status lulus, sudah bayar | `boolean` | hanya ya/tidak |
| Harga dalam rupiah | `integer` (atau `long long` bila sangat besar) | rupiah umumnya bulat |

## 5.4 Perilaku Tipe Data yang Perlu Diwaspadai

Program berikut memperlihatkan perilaku penting: pembagian bulat, konversi tipe (*casting*), karakter sebagai kode ASCII, nilai boolean, penyambungan string, serta dua cara menulis konstanta.

```cpp
// Variabel, konstanta, dan perilaku tipe data
#include <iostream>
#include <string>
#include <iomanip>
using namespace std;

#define MAKS_SKS 24             // konstanta gaya C (makro)

int main()
{
    const double PI = 3.14159;  // konstanta gaya C++
    int    a = 7, b = 2;
    double r = 10.0;
    char   huruf = 'A';
    bool   lulus = true;
    string nama = "Dewi";

    cout << "a / b           = " << a / b << endl;
    cout << "a % b           = " << a % b << endl;
    cout << "(double) a / b  = " << (double) a / b << endl;
    cout << "7.0 / 2         = " << 7.0 / 2 << endl;
    cout << "Luas lingkaran  = " << fixed << setprecision(2)
         << PI * r * r << endl;
    cout << "huruf           = " << huruf << endl;
    cout << "kode ASCII      = " << (int) huruf << endl;
    cout << "huruf + 1       = " << (char) (huruf + 1) << endl;
    cout << "lulus           = " << lulus << endl;
    cout << "Salam           = " << "Halo, " + nama << endl;
    cout << "Batas SKS       = " << MAKS_SKS << endl;
    return 0;
}
```

```text
a / b           = 3
a % b           = 1
(double) a / b  = 3.5
7.0 / 2         = 3.5
Luas lingkaran  = 314.16
huruf           = A
kode ASCII      = 65
huruf + 1       = B
lulus           = 1
Salam           = Halo, Dewi
Batas SKS       = 24
```

Penjelasan:

- `a / b` dengan `a`, `b` bertipe `int` menghasilkan **3**, bukan 3.5: pecahan dibuang (sama dengan `div`). Agar hasilnya 3.5, salah satu operan harus `double`, misalnya dengan *casting* `(double) a / b` atau literal `7.0 / 2`.
- `char` disimpan sebagai angka (kode ASCII); `'A'` = 65 sehingga `'A' + 1` = 66 = `'B'`.
- `bool` dicetak sebagai 1 (true) atau 0 (false).
- `fixed << setprecision(2)` (pustaka `<iomanip>`) menampilkan bilangan riil dengan tepat dua angka di belakang titik.
- **Luapan** (*overflow*): menyimpan nilai melebihi rentang, misalnya 3 miliar ke `int`, menghasilkan nilai yang salah. Pilih tipe yang rentangnya cukup.

## 5.5 Input dan Output di C++

- `cin >> x;` membaca satu nilai dari *keyboard* ke variabel `x` (berhenti pada spasi/Enter).
- `getline(cin, s);` membaca **satu baris penuh** termasuk spasi ke string `s`; cocok untuk nama lengkap.
- `cout << ... << endl;` menampilkan data; beberapa nilai disambung dengan `<<`.

```cpp
// Membaca data mahasiswa dengan berbagai tipe data
#include <iostream>
#include <iomanip>
#include <string>
using namespace std;

int main()
{
    const int TAHUN_INI = 2026;
    string nama;
    int tahunLahir, usia;
    double ipk;
    char kelas;

    cout << "Nama lengkap : ";
    getline(cin, nama);              // membaca satu baris (boleh ada spasi)
    cout << "Tahun lahir  : ";
    cin >> tahunLahir;
    cout << "IPK          : ";
    cin >> ipk;
    cout << "Kelas (A/B)  : ";
    cin >> kelas;

    usia = TAHUN_INI - tahunLahir;
    cout << endl << "Halo, " << nama << " (kelas " << kelas << ")" << endl;
    cout << "Usia pada " << TAHUN_INI << " : " << usia << " tahun" << endl;
    cout << "IPK          : " << fixed << setprecision(2) << ipk << endl;
    return 0;
}
```

Contoh menjalankan (teks setelah tanda titik dua adalah ketikan pengguna):

```text
Nama lengkap : Rina Kartika Sari
Tahun lahir  : 2006
IPK          : 3.456
Kelas (A/B)  : B

Halo, Rina Kartika Sari (kelas B)
Usia pada 2026 : 20 tahun
IPK          : 3.46
```

::: peringatan
- Memakai variabel sebelum diberi nilai (misalnya `jumlah` tanpa `jumlah = 0`): hasilnya acak.
- Mengira `=` di C++ berarti "sama dengan". `=` adalah penugasan; perbandingan memakai `==`.
- Membagi dua bilangan bulat dan berharap hasil pecahan: `7 / 2` = 3. Gunakan `7.0 / 2` atau *casting*.
- Menyimpan nomor telepon atau NIM di `int`: angka 0 di depan hilang dan bisa meluap. Gunakan `string`.
- Membaca nama berspasi dengan `cin >>`: hanya kata pertama yang terbaca. Gunakan `getline`.
- Tanda kutip tertukar: `'A'` (petik tunggal) untuk `char`, `"A"` (petik ganda) untuk `string`.
:::

::: ringkasan
- Variabel = tempat bernama di memori; punya nama, tipe, nilai, alamat. Penugasan menimpa nilai lama.
- Penamaan: huruf/angka/garis bawah, tidak diawali angka, tanpa spasi, bukan kata kunci, *case sensitive*.
- Konstanta = nilai tetap (`const`, `#define`); tulis dengan huruf kapital.
- Tipe dasar: integer, real, char, string, boolean (C++: `int`, `double`/`float`, `char`, `string`, `bool`).
- Pembagian `int / int` membuang pecahan; gunakan `double` atau *casting* bila perlu hasil pecahan.
:::

::: latihan
1. Tentukan sah atau tidak, beserta alasannya: (a) `_total`; (b) `nilai%`; (c) `Return`; (d) `jam kerja`; (e) `data2026`.
2. Tentukan tipe data yang paling tepat untuk: (a) jumlah SKS; (b) nomor telepon; (c) nilai rata-rata; (d) golongan darah A/B/O; (e) status aktif mahasiswa.
3. Telusuri: `x ← 10; y ← 4; x ← x + y; y ← x − y; x ← x − y`. Apa nilai akhir x dan y? Apa yang sebenarnya dilakukan tiga baris terakhir?
4. Apa output potongan C++ berikut? `int p = 9, q = 4; cout << p / q << " " << p % q << " " << (double) p / q;`
5. Tuliskan bagian **Deklarasi** pseudocode untuk algoritma kasir yang memakai: harga satuan, jumlah barang, total bayar, nama pelanggan, status member, dan konstanta PPN 11%.
:::

# Sesi 6: Operasi, Operator, dan Operan

::: tujuan
Setelah mempelajari bab ini Anda diharapkan mampu:

1. menjelaskan definisi operasi, operator, operan, dan ekspresi;
2. memahami jenis-jenis operator (aritmetika, penugasan, *increment/decrement*, relasional, logika, bitwise, kondisional) dan menggunakannya dalam pemrograman;
3. mengevaluasi ekspresi sesuai prioritas operator, dan menerjemahkan rumus matematika menjadi ekspresi program.
:::

## 6.1 Definisi

- **Operasi**: kegiatan pengolahan data, misalnya penjumlahan, perbandingan, penugasan.
- **Operator**: **simbol** atau kata yang menyatakan operasi, misalnya `+`, `*`, `>=`, `and`, `mod`.
- **Operan**: **data** yang dikenai operasi; bisa berupa variabel, konstanta, literal, atau ekspresi lain.
- **Ekspresi**: gabungan operan dan operator yang menghasilkan **satu nilai**.

Pada pernyataan `total ← harga * jumlah - potongan`:

| Bagian | Isi |
|---|---|
| Operan | `harga`, `jumlah`, `potongan`, `total` |
| Operator | `*` (perkalian), `-` (pengurangan), `←` (penugasan) |
| Urutan operasi | `harga * jumlah` dahulu, lalu dikurangi `potongan`, hasilnya disimpan ke `total` |

Berdasarkan banyak operannya, operator dibedakan menjadi **unary** (satu operan: `-x`, `not p`, `i++`), **binary** (dua operan: `a + b`, `x > y`), dan **ternary** (tiga operan: `kondisi ? a : b`).

Berdasarkan tipe hasilnya, ekspresi dibedakan menjadi **ekspresi aritmetika** (hasil bilangan, misalnya `a * b + 1`), **ekspresi relasional/boolean** (hasil benar/salah, misalnya `x > 10 and y ≠ 0`), dan **ekspresi string** (hasil string, misalnya `"Halo, " + nama`).

## 6.2 Jenis-jenis Operator

### Operator aritmetika

| Pseudocode | C++ | Arti | Contoh (x = 17, y = 5) |
|---|---|---|---|
| `+` | `+` | penjumlahan | 22 |
| `-` | `-` | pengurangan | 12 |
| `*` | `*` | perkalian | 85 |
| `/` | `/` | pembagian (hasil real) | 3.4 (di C++ `17 / 5` = 3 karena keduanya `int`) |
| `div` | `/` pada `int` | hasil bagi bulat | 3 |
| `mod` | `%` | sisa bagi (hanya bilangan bulat) | 2 |

### Operator penugasan dan increment/decrement

Selain `=`, C++ punya **penugasan majemuk**: `s += 5` sama dengan `s = s + 5`; demikian pula `-=`, `*=`, `/=`, `%=`. Operator `++` dan `--` menambah atau mengurangi 1:

- **prefiks** `++k`: k dinaikkan **dulu**, lalu nilainya dipakai;
- **postfiks** `k++`: nilai k **dipakai dulu**, baru k dinaikkan.

```cpp
// Operator aritmetika, penugasan majemuk, increment/decrement
#include <iostream>
using namespace std;

int main()
{
    int x = 17, y = 5;
    cout << "x + y = " << x + y << endl;
    cout << "x - y = " << x - y << endl;
    cout << "x * y = " << x * y << endl;
    cout << "x / y = " << x / y << endl;
    cout << "x % y = " << x % y << endl;

    int s = 10;
    s += 5;  cout << "s += 5  -> " << s << endl;
    s -= 3;  cout << "s -= 3  -> " << s << endl;
    s *= 2;  cout << "s *= 2  -> " << s << endl;
    s /= 4;  cout << "s /= 4  -> " << s << endl;
    s %= 4;  cout << "s %= 4  -> " << s << endl;

    int k = 5, hasil;
    hasil = k++;  cout << "hasil = k++ : hasil = " << hasil << ", k = " << k << endl;
    hasil = ++k;  cout << "hasil = ++k : hasil = " << hasil << ", k = " << k << endl;
    hasil = k--;  cout << "hasil = k-- : hasil = " << hasil << ", k = " << k << endl;
    return 0;
}
```

```text
x + y = 22
x - y = 12
x * y = 85
x / y = 3
x % y = 2
s += 5  -> 15
s -= 3  -> 12
s *= 2  -> 24
s /= 4  -> 6
s %= 4  -> 2
hasil = k++ : hasil = 5, k = 6
hasil = ++k : hasil = 7, k = 7
hasil = k-- : hasil = 7, k = 6
```

Telusuri bagian akhir: mula-mula k = 5. `hasil = k++` memberi hasil = 5 lalu k = 6. `hasil = ++k` menaikkan k menjadi 7 lalu hasil = 7. `hasil = k--` memberi hasil = 7 lalu k = 6.

### Operator relasional (perbandingan)

| Pseudocode | C++ | Arti | Contoh | Hasil |
|---|---|---|---|---|
| `=` | `==` | sama dengan | `6 == 3` | false |
| `≠` | `!=` | tidak sama dengan | `6 != 3` | true |
| `<`, `≤` | `<`, `<=` | kurang dari (atau sama) | `3 <= 3` | true |
| `>`, `≥` | `>`, `>=` | lebih dari (atau sama) | `6 > 3` | true |

Hasil operator relasional selalu **boolean**. Ekspresi relasional dipakai sebagai kondisi di `if` dan `while`.

### Operator logika

| Pseudocode | C++ | Hasil benar jika |
|---|---|---|
| `and` | `&&` | kedua operan benar |
| `or` | <code>&#124;&#124;</code> | minimal satu operan benar |
| `not` | `!` | operan bernilai salah |

C++ memakai **evaluasi hubung-singkat** (*short-circuit*): pada `A && B`, bila A salah maka B tidak dihitung lagi (hasil pasti salah); pada <code>A &#124;&#124; B</code>, bila A benar maka B tidak dihitung.

### Operator bitwise dan operator kondisional

**Operator bitwise** bekerja pada tiap bit bilangan bulat: `&` (AND bit), `|` (OR bit), `^` (XOR bit), `~` (NOT bit), `<<` dan `>>` (geser kiri/kanan). Contoh: 6 = `110`₂ dan 3 = `011`₂, maka `6 & 3` = `010`₂ = 2, `6 | 3` = `111`₂ = 7, `6 ^ 3` = `101`₂ = 5, dan `1 << 3` = `1000`₂ = 8. Jangan tertukar: `&` dan `|` adalah operator bit, sedangkan `&&` dan <code>&#124;&#124;</code> adalah operator logika.

**Operator kondisional** (ternary) `kondisi ? nilai1 : nilai2` menghasilkan nilai1 bila kondisi benar, nilai2 bila salah. Ini bentuk ringkas `if–else` untuk memilih **nilai**.

```cpp
// Operator relasional, logika, bitwise, dan kondisional
#include <iostream>
using namespace std;

int main()
{
    int a = 6, b = 3;
    int usia = 20;
    bool punyaSIM = false;

    cout << "a > b   : " << (a > b)  << endl;
    cout << "a == b  : " << (a == b) << endl;
    cout << "a != b  : " << (a != b) << endl;
    cout << "usia >= 17 && punyaSIM : " << (usia >= 17 && punyaSIM) << endl;
    cout << "usia >= 17 || punyaSIM : " << (usia >= 17 || punyaSIM) << endl;
    cout << "!punyaSIM              : " << (!punyaSIM) << endl;
    cout << "a & b = " << (a & b) << ", a | b = " << (a | b)
         << ", a ^ b = " << (a ^ b) << ", 1 << 3 = " << (1 << 3) << endl;
    cout << "Bilangan a adalah " << (a % 2 == 0 ? "genap" : "ganjil") << endl;
    return 0;
}
```

```text
a > b   : 1
a == b  : 0
a != b  : 1
usia >= 17 && punyaSIM : 0
usia >= 17 || punyaSIM : 1
!punyaSIM              : 1
a & b = 2, a | b = 7, a ^ b = 5, 1 << 3 = 8
Bilangan a adalah genap
```

## 6.3 Prioritas dan Asosiativitas Operator

Bila sebuah ekspresi memuat beberapa operator, urutan pengerjaannya ditentukan **prioritas** (presedensi). Bila prioritasnya sama, ditentukan **asosiativitas** (umumnya kiri ke kanan, kecuali operator unary dan penugasan yang kanan ke kiri).

| Prioritas | Operator C++ | Keterangan | Asosiativitas |
|---|---|---|---|
| 1 (tertinggi) | `( )` | tanda kurung | – |
| 2 | `!`, `-` (unary), `++`, `--`, `(tipe)` | unary, *casting* | kanan ke kiri |
| 3 | `*`, `/`, `%` | perkalian, pembagian, modulo | kiri ke kanan |
| 4 | `+`, `-` | penjumlahan, pengurangan | kiri ke kanan |
| 5 | `<`, `<=`, `>`, `>=` | relasional | kiri ke kanan |
| 6 | `==`, `!=` | kesamaan | kiri ke kanan |
| 7 | `&&` | AND logika | kiri ke kanan |
| 8 | <code>&#124;&#124;</code> | OR logika | kiri ke kanan |
| 9 | `?:` | kondisional | kanan ke kiri |
| 10 (terendah) | `=`, `+=`, `-=`, `*=`, `/=`, `%=` | penugasan | kanan ke kiri |

(Operator bitwise `&`, `^`, `|` berada di antara kesamaan dan `&&`; geser `<<`, `>>` berada di antara penjumlahan dan relasional.)

::: contoh
**Evaluasi langkah demi langkah** (semua operan bertipe `int`):

1. `10 + 6 / 4 * 2 - 3 % 2`
   → `6 / 4` = 1 → `1 * 2` = 2 → `3 % 2` = 1 → `10 + 2` = 12 → `12 - 1` = **11**.
2. `20 - 8 / 2 * 3`
   → `8 / 2` = 4 → `4 * 3` = 12 → `20 - 12` = **8**.
3. `!(5 > 3) || (4 == 4 && 2 > 7)`
   → `5 > 3` = true → `!true` = false; `4 == 4` = true, `2 > 7` = false → `true && false` = false → `false || false` = **false** (0).
4. `5 > 2 && 3 + 4 == 7`
   → aritmetika dulu: `3 + 4` = 7 → `5 > 2` = true, `7 == 7` = true → `true && true` = **true** (1).
:::

```cpp
// Prioritas (presedensi) operator
#include <iostream>
using namespace std;

int main()
{
    cout << 2 + 3 * 4 << endl;                    // 14
    cout << (2 + 3) * 4 << endl;                  // 20
    cout << 10 + 6 / 4 * 2 - 3 % 2 << endl;       // 11
    cout << 20 - 8 / 2 * 3 << endl;               // 8
    cout << (!(5 > 3) || (4 == 4 && 2 > 7)) << endl; // 0
    cout << (5 > 2 && 3 + 4 == 7) << endl;         // 1
    return 0;
}
```

```text
14
20
11
8
0
1
```

## 6.4 Menerjemahkan Rumus Matematika ke Ekspresi Program

| Rumus matematika | Ekspresi program | Catatan |
|---|---|---|
| $\dfrac{a + b}{2}$ | `(a + b) / 2` | tanpa kurung, `a + b / 2` hanya membagi b |
| $\dfrac{a + b}{2c}$ | `(a + b) / (2 * c)` | penyebut juga dikurung |
| $b^2 - 4ac$ | `b * b - 4 * a * c` | C++ tidak punya operator pangkat `^` |
| $\dfrac{9}{5}C + 32$ | `9.0 / 5 * C + 32` | `9 / 5` pada `int` bernilai 1 |
| $\pi r^2$ | `PI * r * r` | gunakan konstanta |
| 18,5 ≤ x < 25 | `x >= 18.5 && x < 25` | tidak boleh ditulis berantai |
| $x$ genap | `x % 2 == 0` | |

Dua jebakan terakhir dibuktikan dengan program berikut. Program pertama memperlihatkan pembagian bulat:

```cpp
// Jebakan pembagian bilangan bulat
#include <iostream>
using namespace std;

int main()
{
    int c = 37;
    int total = 7, banyak = 2;

    cout << "9 / 5 * c + 32     = " << 9 / 5 * c + 32 << endl;
    cout << "9.0 / 5 * c + 32   = " << 9.0 / 5 * c + 32 << endl;
    cout << "total / banyak     = " << total / banyak << endl;
    cout << "(double) total / banyak = " << (double) total / banyak << endl;
    return 0;
}
```

```text
9 / 5 * c + 32     = 69
9.0 / 5 * c + 32   = 98.6
total / banyak     = 3
(double) total / banyak = 3.5
```

Program kedua memperlihatkan perbandingan berantai. *Compiler* sudah memberi peringatan, dan hasilnya memang keliru: untuk x = 30, `18.5 <= x < 25` bernilai 1 (benar), karena C++ menghitung `18.5 <= x` dulu (hasil 1), lalu `1 < 25` (benar).

```cpp
// Perbandingan berantai yang KELIRU vs yang benar
#include <iostream>
using namespace std;

int main()
{
    double x = 30;

    cout << "18.5 <= x < 25            : " << (18.5 <= x < 25) << endl;
    cout << "x >= 18.5 && x < 25       : " << (x >= 18.5 && x < 25) << endl;
    return 0;
}
```

```text
$ g++ -std=c++98 -Wall p22_rantai.cpp
p22_rantai.cpp: In function ‘int main()’:
p22_rantai.cpp:9:58: warning: comparison of constant ‘25’ with boolean expression is always true [-Wbool-compare]
    9 |     cout << "18.5 <= x < 25            : " << (18.5 <= x < 25) << endl;
      |                                                ~~~~~~~~~~^~~~
p22_rantai.cpp:9:53: warning: comparisons like ‘X<=Y<=Z’ do not have their mathematical meaning [-Wparentheses]
    9 |     cout << "18.5 <= x < 25            : " << (18.5 <= x < 25) << endl;
      |                                                ~~~~~^~~~
```

```text
18.5 <= x < 25            : 1
x >= 18.5 && x < 25       : 0
```

::: peringatan
- Menulis `if (x = 5)` padahal maksudnya `if (x == 5)`. Yang pertama adalah penugasan, dan kondisinya selalu benar (5 ≠ 0).
- Memakai `^` untuk pangkat. Di C++ `^` adalah XOR bit; `2 ^ 3` = 1, bukan 8. Gunakan perkalian berulang atau fungsi `pow` dari `<cmath>`.
- Memakai `%` pada bilangan riil (`7.5 % 2` ditolak *compiler*).
- Lupa tanda kurung sehingga prioritas berbeda dari maksud rumus: `a + b / 2`.
- Menulis rentang berantai `18.5 <= x < 25` atau `a < b < c`.
- Tertukar `&` dengan `&&` dan `|` dengan <code>&#124;&#124;</code>.
:::

::: ringkasan
- Ekspresi = operan + operator, menghasilkan satu nilai. Operator: unary, binary, ternary.
- Jenis operator: aritmetika (`+ - * / %`), penugasan (`= += -= ...`), increment/decrement (`++ --`), relasional (`== != < <= > >=`), logika (`&& || !`), bitwise (`& | ^ ~ << >>`), kondisional (`?:`).
- Prioritas: kurung → unary → `* / %` → `+ -` → relasional → kesamaan → `&&` → `||` → `?:` → penugasan.
- Hati-hati: pembagian bulat, `=` vs `==`, `^` bukan pangkat, rentang harus dipecah dengan `&&`.
:::

::: latihan
1. Pada pernyataan `luas ← 0.5 * alas * tinggi`, sebutkan operan dan operatornya.
2. Hitung (operan `int`): (a) `15 + 9 / 2 * 3`; (b) `(15 + 9) / (2 * 3)`; (c) `27 % 4 + 27 / 4`; (d) `7 - 3 * 2 % 4`.
3. Tentukan nilai boolean untuk a = 4, b = 9, c = 0: (a) `a < b && c != 0`; (b) `a < b || c != 0`; (c) `!(a == 4) || b > 10`; (d) `a * 2 > b - 2 && !(c > 0)`.
4. Jika `k = 3`, tentukan nilai `m` dan `k` setelah masing-masing pernyataan (tiap butir dimulai dari k = 3): (a) `m = k++ + 2;` (b) `m = ++k + 2;` (c) `k *= 4;`.
5. Terjemahkan ke ekspresi C++: (a) $\dfrac{x + y}{x - y}$; (b) $\dfrac{1}{2} m v^2$; (c) "nilai berada di antara 60 dan 100 (inklusif)"; (d) "huruf bukan vokal a, i, u, e, o" (variabel `h` bertipe `char`).
:::

# Sesi 7: Review Materi Sesi 1–6

::: tujuan
Setelah mempelajari bab ini Anda diharapkan mampu menyelesaikan berbagai kasus yang berkaitan dengan pertemuan 1–6: menganalisis masalah, menuliskan algoritma dalam bentuk deskriptif, flowchart, dan pseudocode, memilih variabel dan tipe data, memakai operator dengan benar, menelusuri algoritma, dan menerjemahkannya ke program C++.
:::

## 7.1 Peta Konsep Sesi 1–6

| Sesi | Inti | Keterampilan yang harus dikuasai |
|--|----------|--------------|
| 1 | Terminologi pemrograman, logika pemecahan masalah | Menjelaskan istilah; membuat tabel IPO; menyusun langkah penyelesaian |
| 2 | Algoritma: definisi, ciri, struktur dasar, bentuk penulisan | Menulis algoritma deskriptif; mengenali runtunan/pemilihan/pengulangan; tabel penelusuran |
| 3 | Flowchart | Memakai simbol yang benar; menggambar alur pemilihan dan pengulangan |
| 4 | Pseudocode | Menulis Judul–Deklarasi–Deskripsi dengan notasi yang benar |
| 5 | Variabel, konstanta, tipe data | Menamai dan mendeklarasikan variabel; memilih tipe; memakai konstanta |
| 6 | Operasi, operator, operan | Mengevaluasi ekspresi sesuai prioritas; menulis kondisi dengan relasional dan logika |

## 7.2 Langkah Baku Menyelesaikan Soal Algoritma

1. **Baca soal dua kali.** Garis bawahi data yang diketahui (input), yang ditanya (output), dan aturan/rumus.
2. **Buat tabel IPO** dan tentukan nama serta tipe setiap variabel.
3. **Periksa aturan yang ambigu**, misalnya batas rentang yang tumpang tindih atau tidak disebut (apakah "di atas 20" termasuk 20?). Tulis **asumsi** Anda secara eksplisit.
4. **Pilih struktur**: perlu pemilihan? bertingkat? perlu pengulangan? berapa kali?
5. **Tulis algoritma** dalam bentuk yang diminta (deskriptif, flowchart, dan/atau pseudocode).
6. **Telusuri** dengan minimal dua data, termasuk data di **batas** rentang.
7. Bila diminta, **terjemahkan ke C++** dan bandingkan output program dengan hasil penelusuran.

## 7.3 Studi Kasus 1: Indeks Massa Tubuh (pemilihan bertingkat)

**Masalah.** Hitung Indeks Massa Tubuh (IMT), $\text{IMT} = \dfrac{\text{berat (kg)}}{\text{tinggi (m)}^2}$, dari berat (kg) dan tinggi badan (cm), lalu tentukan kategorinya: IMT < 18,5 → *Kurus*; 18,5 ≤ IMT < 25 → *Normal*; 25 ≤ IMT < 30 → *Berlebih*; IMT ≥ 30 → *Obesitas*.

**Analisis.** Input: berat, tinggiCm (real). Proses: tinggiM ← tinggiCm / 100; imt ← berat / (tinggiM × tinggiM); pemilihan 4 kasus. Output: imt, kategori. Karena kategori diperiksa **berurutan dari yang terkecil**, cukup memeriksa batas atas tiap kategori: setelah `imt < 18,5` gagal, pasti imt ≥ 18,5.

**Deskriptif.** (1) Baca berat dan tinggi (cm). (2) Ubah tinggi ke meter. (3) Hitung IMT. (4) Jika IMT < 18,5 kategori Kurus; selain itu jika IMT < 25 kategori Normal; selain itu jika IMT < 30 kategori Berlebih; selain itu Obesitas. (5) Tampilkan IMT dan kategori.

```dot "Gambar 16. Flowchart Indeks Massa Tubuh (pemilihan bertingkat)"
digraph G {
  graph [fontname="Liberation Sans", size="3.61,5.08", nodesep=0.4, ranksep=0.3, splines=ortho, bgcolor="transparent"];
  node  [fontname="Liberation Sans", fontsize=11, style=filled, penwidth=1.1, fillcolor="#e8f5e9", shape=box];
  edge  [fontname="Liberation Sans", fontsize=10, arrowsize=0.7];
  mulai [shape=oval, label="Mulai", fillcolor="#dbe8f5", group=m];
  in1 [shape=parallelogram, label="Input berat, tinggiCm", fillcolor="#fff2cc", group=m];
  p1 [label="tinggiM ← tinggiCm / 100\nimt ← berat / (tinggiM × tinggiM)", group=m];
  c1 [shape=diamond, label="imt < 18,5 ?", fillcolor="#fde2e2", group=m];
  c2 [shape=diamond, label="imt < 25 ?", fillcolor="#fde2e2", group=m];
  c3 [shape=diamond, label="imt < 30 ?", fillcolor="#fde2e2", group=m];
  a1 [label="kategori ← \"Kurus\"", group=a];
  a2 [label="kategori ← \"Normal\"", group=a];
  a3 [label="kategori ← \"Berlebih\"", group=a];
  a4 [label="kategori ← \"Obesitas\"", group=m];
  node [shape=point, width=0.02, label=""];
  r1 [group=r]; r2 [group=r]; r3 [group=r]; r4 [group=r]; ra [group=r]; m [group=m];
  node [fontname="Liberation Sans", fontsize=11, style=filled, penwidth=1.1, fillcolor="#e8f5e9", shape=box, width=0.75, label="\N"];
  out [shape=parallelogram, label="Output imt, kategori", fillcolor="#fff2cc", group=m];
  selesai [shape=oval, label="Selesai", fillcolor="#dbe8f5", group=m];
  mulai -> in1 -> p1 -> c1;
  {rank=same; c1 -> a1 [xlabel="Ya"]; a1 -> r1 [dir=none];}
  c1 -> c2 [xlabel="Tidak "];
  {rank=same; c2 -> a2 [xlabel="Ya"]; a2 -> r2 [dir=none];}
  c2 -> c3 [xlabel="Tidak "];
  {rank=same; c3 -> a3 [xlabel="Ya"]; a3 -> r3 [dir=none];}
  c3 -> a4 [xlabel="Tidak "];
  {rank=same; a4; r4;}
  a4 -> m [dir=none];
  {rank=same; m -> ra [dir=back, arrowtail=normal, arrowhead=none];}
  r1 -> r2 -> r3 [dir=none];
  r3 -> r4 [dir=none];
  r4 -> ra [dir=none];
  m -> out;
  out -> selesai;
}
```

```text
Algoritma IndeksMassaTubuh
{ Menghitung IMT dari berat (kg) dan tinggi (cm), lalu menentukan kategorinya }

Deklarasi:
   berat, tinggiCm, tinggiM, imt : real
   kategori : string

Deskripsi:
   read(berat, tinggiCm)
   tinggiM ← tinggiCm / 100
   imt ← berat / (tinggiM * tinggiM)
   if imt < 18.5 then
      kategori ← 'Kurus'
   else if imt < 25 then
      kategori ← 'Normal'
   else if imt < 30 then
      kategori ← 'Berlebih'
   else
      kategori ← 'Obesitas'
   endif
   write(imt, kategori)
```

Bentuk `else if ... endif` di atas adalah penulisan ringkas dari `if` bersarang: setiap `if` berada di dalam `else` sebelumnya (seperti algoritma TagihanAir di Sesi 4, yang menutup setiap `if` dengan `endif`-nya sendiri). Keduanya bermakna sama; gunakan bentuk yang dipakai dosen Anda.

| berat | tinggiCm | tinggiM | imt | Kondisi pertama yang benar | kategori |
|---|---|---|---|---|---|
| 68 | 170 | 1,70 | 68 / 2,89 = 23,53 | imt < 25 | Normal |
| 50 | 172 | 1,72 | 50 / 2,9584 = 16,90 | imt < 18,5 | Kurus |
| 75 | 165 | 1,65 | 75 / 2,7225 = 27,55 | imt < 30 | Berlebih |
| 85 | 165 | 1,65 | 85 / 2,7225 = 31,22 | (tidak ada) → else | Obesitas |

```cpp
// Menghitung Indeks Massa Tubuh (IMT/BMI) dan kategorinya
#include <iostream>
#include <iomanip>
#include <string>
using namespace std;

int main()
{
    double berat, tinggiCm, tinggiM, imt;
    string kategori;

    cout << "Berat badan (kg) : ";
    cin >> berat;
    cout << "Tinggi badan (cm): ";
    cin >> tinggiCm;

    tinggiM = tinggiCm / 100;
    imt = berat / (tinggiM * tinggiM);

    if (imt < 18.5)
        kategori = "Kurus";
    else if (imt < 25.0)
        kategori = "Normal";
    else if (imt < 30.0)
        kategori = "Berlebih";
    else
        kategori = "Obesitas";

    cout << fixed << setprecision(2);
    cout << "IMT = " << imt << " (" << kategori << ")" << endl;
    return 0;
}
```

```text
Berat badan (kg) : 68
Tinggi badan (cm): 170
IMT = 23.53 (Normal)

Berat badan (kg) : 75
Tinggi badan (cm): 165
IMT = 27.55 (Berlebih)

Berat badan (kg) : 85
Tinggi badan (cm): 165
IMT = 31.22 (Obesitas)
```

## 7.4 Studi Kasus 2: Statistik Sederhana (pengulangan + pemilihan)

**Masalah.** Baca N buah bilangan (N ≥ 1), lalu tampilkan jumlah, rata-rata, nilai terbesar, dan nilai terkecil.

**Analisis.** Banyak data diketahui (N), maka dipakai `for`. Data pertama dibaca **sebelum** pengulangan dan dijadikan patokan awal untuk jumlah, terbesar, dan terkecil; pengulangan mulai dari data ke-2. Cara ini menghindari pemakaian variabel yang belum bernilai.

```text
Algoritma StatistikSederhana
{ Membaca N bilangan (N ≥ 1), menghitung jumlah, rata-rata,
  nilai terbesar, dan nilai terkecil }

Deklarasi:
   N, i : integer
   x, jumlah, rata, terbesar, terkecil : real

Deskripsi:
   read(N)
   read(x)
   jumlah ← x
   terbesar ← x
   terkecil ← x
   for i ← 2 to N do
      read(x)
      jumlah ← jumlah + x
      if x > terbesar then
         terbesar ← x
      endif
      if x < terkecil then
         terkecil ← x
      endif
   endfor
   rata ← jumlah / N
   write(jumlah, rata, terbesar, terkecil)
```

Penelusuran dengan N = 4 dan data 70; 85,5; 62; 90:

| i | x | jumlah | x > terbesar ? | terbesar | x < terkecil ? | terkecil |
|---|---|---|---|---|---|---|
| (sebelum for) | 70 | 70 | | 70 | | 70 |
| 2 | 85,5 | 155,5 | Ya | 85,5 | Tidak | 70 |
| 3 | 62 | 217,5 | Tidak | 85,5 | Ya | 62 |
| 4 | 90 | 307,5 | Ya | 90 | Tidak | 62 |

rata = 307,5 / 4 = **76,875**; terbesar **90**; terkecil **62**.

```cpp
// Membaca N bilangan (N >= 1) lalu menghitung jumlah, rata-rata,
// nilai terbesar, dan nilai terkecil
#include <iostream>
using namespace std;

int main()
{
    int n, i;
    double x, jumlah, terbesar, terkecil, rata;

    cout << "Banyak data (N): ";
    cin >> n;
    cout << "Data ke-1: ";
    cin >> x;
    jumlah = x;              // data pertama jadi patokan awal
    terbesar = x;
    terkecil = x;
    for (i = 2; i <= n; i++) {
        cout << "Data ke-" << i << ": ";
        cin >> x;
        jumlah = jumlah + x;
        if (x > terbesar) terbesar = x;
        if (x < terkecil) terkecil = x;
    }
    rata = jumlah / n;
    cout << "Jumlah    = " << jumlah << endl;
    cout << "Rata-rata = " << rata << endl;
    cout << "Terbesar  = " << terbesar << endl;
    cout << "Terkecil  = " << terkecil << endl;
    return 0;
}
```

```text
Banyak data (N): 4
Data ke-1: 70
Data ke-2: 85.5
Data ke-3: 62
Data ke-4: 90
Jumlah    = 307.5
Rata-rata = 76.875
Terbesar  = 90
Terkecil  = 62
```

## 7.5 Studi Kasus 3: Ongkos Kirim (pembulatan ke atas dan persentase)

**Masalah.** Tarif kirim Rp9.000 per kg; berat **dibulatkan ke atas** ke kilogram terdekat (2,3 kg dihitung 3 kg). Ditambah asuransi 0,2% dari nilai barang. Hitung total ongkos kirim.

```text
Algoritma OngkosKirim
{ Menghitung ongkos kirim dengan berat dibulatkan ke atas dan asuransi }

Deklarasi:
   const TARIF_KG = 9000
   const PERSEN_ASURANSI = 0.2
   berat, nilaiBarang, asuransi, total : real
   beratBulat : integer

Deskripsi:
   read(berat, nilaiBarang)
   beratBulat ← ceil(berat)                   { pembulatan ke atas }
   asuransi ← nilaiBarang * PERSEN_ASURANSI / 100
   total ← beratBulat * TARIF_KG + asuransi
   write(beratBulat, asuransi, total)
```

Penelusuran: berat 2,3 kg, nilai barang Rp1.500.000 → beratBulat = ⌈2,3⌉ = 3; asuransi = 1.500.000 × 0,2 / 100 = 3.000; total = 3 × 9.000 + 3.000 = **30.000**.

```cpp
// Menghitung ongkos kirim: berat dibulatkan ke atas + asuransi 0,2%
#include <iostream>
#include <cmath>
using namespace std;

int main()
{
    const int TARIF_KG = 9000;        // per kg
    const double PERSEN_ASURANSI = 0.2;
    double berat, nilaiBarang, asuransi, total;
    int beratBulat;

    cout << "Berat paket (kg)   : ";
    cin >> berat;
    cout << "Nilai barang (Rp)  : ";
    cin >> nilaiBarang;

    beratBulat = (int) ceil(berat);              // 2.3 kg -> 3 kg
    asuransi = nilaiBarang * PERSEN_ASURANSI / 100;
    total = beratBulat * TARIF_KG + asuransi;

    cout << "Berat dihitung     : " << beratBulat << " kg" << endl;
    cout << "Asuransi           : Rp" << asuransi << endl;
    cout << "Total ongkos kirim : Rp" << total << endl;
    return 0;
}
```

```text
Berat paket (kg)   : 2.3
Nilai barang (Rp)  : 1500000
Berat dihitung     : 3 kg
Asuransi           : Rp3000
Total ongkos kirim : Rp30000
```

## 7.6 Latihan Mencari Kesalahan (*Debugging* Algoritma)

Algoritma berikut dimaksudkan untuk menghitung rata-rata N nilai, tetapi mengandung **tiga** kesalahan. Temukan sebelum membaca pembahasannya.

```text
Algoritma RataRata
Deklarasi:
   N, i : integer
   nilai, total : integer
Deskripsi:
   read(N)
   for i ← 1 to N do
      read(nilai)
      total ← total + nilai
   endfor
   rata ← total div N
   write(rata)
```

**Pembahasan.** (1) `total` tidak diinisialisasi; tambahkan `total ← 0` sebelum `for`. (2) Variabel `rata` belum dideklarasikan; tambahkan `rata : real`. (3) `div` membuang pecahan (rata-rata 7 dan 8 menjadi 7, bukan 7,5); gunakan `/` dan tipe `real` untuk `nilai`, `total`, dan `rata`. Pertimbangkan juga kasus N = 0 (pembagian dengan nol); misalnya validasi N ≥ 1 dengan `repeat–until`.

::: peringatan
- Melewatkan analisis IPO sehingga ada variabel yang terlupa dideklarasikan.
- Memeriksa rentang dengan urutan yang salah pada pemilihan bertingkat, misalnya memeriksa `imt < 30` lebih dulu, sehingga IMT 20 masuk kategori Berlebih.
- Menganggap satu data uji sudah cukup. Uji juga data di **batas** (IMT tepat 25,0; berat tepat 3,0 kg).
- Output program tidak dicocokkan dengan hasil penelusuran manual.
:::

::: ringkasan
- Alur kerja: soal → IPO → asumsi → struktur → algoritma (deskriptif/flowchart/pseudocode) → penelusuran → program.
- Pemilihan bertingkat: urutkan kondisi agar setiap cabang `else` memanfaatkan kondisi yang sudah gagal.
- Pengulangan dengan akumulator: inisialisasi sebelum pengulangan, perbarui di dalam, pakai setelahnya.
- Pembulatan ke atas (`ceil`) dan persentase (`p / 100`) sering muncul di soal kasus nyata.
:::

::: latihan
1. Tuliskan pseudocode lengkap (Judul–Deklarasi–Deskripsi) untuk menentukan predikat kecepatan mengetik: < 30 kata/menit "Pemula", 30–49 "Menengah", ≥ 50 "Mahir". Telusuri untuk 29, 30, dan 50.
2. Gambarlah flowchart untuk Studi Kasus 3 (ongkos kirim).
3. Modifikasi algoritma StatistikSederhana agar juga menghitung **banyak data yang di atas rata-rata**. Mengapa hal ini tidak bisa dilakukan dalam satu kali pengulangan tanpa menyimpan data?
4. Sebuah toko buku memberi *cashback* Rp2.000 untuk setiap kelipatan Rp50.000 belanja (misalnya belanja Rp137.000 mendapat Rp4.000). Tulis pseudocode-nya dan telusuri untuk belanja Rp49.000, Rp50.000, dan Rp137.000.
5. Telusuri program IMT (C++) untuk berat 58 kg dan tinggi 160 cm. Berapa IMT dan kategorinya?
:::

# Gambaran Besar Setelah UTS (Sesi 9–15)

Bab ini memberi gambaran ringkas materi setelah UTS agar Anda melihat ke mana arah mata kuliah ini. Hampir semuanya adalah pendalaman dari konsep yang sudah dikenal di Sesi 1–7, kini dengan sudut pandang **program** (C++) dan bukan hanya algoritma.

## Sesi 9: Spaghetti Code, Tiga Struktur Dasar, Strukturisasi Program

**Spaghetti code** adalah program yang alurnya kusut seperti mi spageti: banyak lompatan (misalnya perintah `goto`) ke sana kemari sehingga sulit dibaca, diuji, dan diperbaiki. Pemrograman terstruktur menghindarinya dengan hanya memakai **tiga struktur dasar** (runtunan, pemilihan, pengulangan; teorema Böhm–Jacopini dari Sesi 2) yang masing-masing memiliki **satu pintu masuk dan satu pintu keluar**.

Sesi ini juga melatih **mengenali struktur** dalam suatu program dan **strukturisasi program dengan input dasar**: memisahkan bagian input, proses, dan output (pola IPO dari Materi Prasyarat), lalu mulai memecah program besar menjadi bagian kecil (**modularisasi**). Kaitannya dengan Sesi 2–4: flowchart yang rapi tanpa garis bersilangan biasanya menghasilkan program yang terstruktur.

## Sesi 10: Struktur Kendali Percabangan

Pendalaman **pemilihan** dalam C++: **ekspresi boolean**, **operator perbandingan**, **logika AND dan OR**, **selection dengan interval** (misalnya `if (x >= 18.5 && x < 25)`), serta **menggabungkan AND dan OR** dalam satu kondisi dengan tanda kurung yang tepat. Bentuk yang dipakai: `if`, `if–else`, `if–else if–else`, `if` bersarang, dan `switch–case`.

Semua dasar materi ini sudah Anda kenal: logika proposisi dan De Morgan (Prasyarat), struktur pemilihan dan flowchart keputusan (Sesi 2–3), notasi `if–then–else` dan `depend on` (Sesi 4), serta operator relasional dan logika (Sesi 6). Contoh kabisat (Sesi 4) dan IMT (Sesi 7) adalah latihan yang baik untuk sesi ini.

## Sesi 11: Struktur Kendali Perulangan

Membahas **manfaat perulangan**, **variabel kendali** (pencacah), **perulangan `for`**, `while`, dan `do–while`, **perulangan bersarang** (*nested loop*, misalnya mencetak tabel perkalian: perulangan baris di luar, perulangan kolom di dalam), serta **kesalahan dalam perulangan**: pengulangan tak berhenti (*infinite loop*), kurang/lebih satu putaran (*off-by-one*), dan lupa inisialisasi akumulator.

Kaitannya: struktur pengulangan beserta empat bagiannya (Sesi 2), flowchart pengulangan (Sesi 3), `for`/`while`/`repeat` (Sesi 4), dan operator `++`, `+=` (Sesi 6). Kemampuan **menelusuri** perulangan dengan tabel menjadi kunci di sesi ini.

## Sesi 12: Sub Program (Method)

Program besar dipecah menjadi **subprogram** (di buku berorientasi objek disebut *method*): bagian program bernama yang mengerjakan satu tugas tertentu dan dapat **dipanggil** berkali-kali. Manfaatnya: program lebih pendek (tidak ada kode berulang), lebih mudah dibaca, diuji per bagian, dan dipakai ulang. Hal penting yang dibahas: nama, parameter (data masukan), nilai kembalian, dan cara pemanggilan. Di flowchart, pemanggilan subprogram digambar dengan simbol **proses terdefinisi** (Sesi 3).

## Sesi 13: Fungsi

**Fungsi** adalah subprogram yang **mengembalikan sebuah nilai**. Struktur fungsi C++: tipe hasil, nama, daftar **parameter**, dan badan fungsi dengan `return`. Contoh:

```cpp
double luasLingkaran(double r)      // tipe hasil, nama, parameter
{
    const double PI = 3.14159;
    return PI * r * r;              // nilai yang dikembalikan
}
// pemanggilan: cout << luasLingkaran(7.0);
```

Dibahas pula perbedaan **parameter formal** (di definisi fungsi) dan **parameter aktual/argumen** (nilai saat dipanggil). Konsep tipe data (Sesi 5) dipakai untuk tipe parameter dan tipe hasil. RPS juga menyebut tugas "membangun sebuah website pribadi" di sesi ini; ikuti petunjuk dosen di LMS.

## Sesi 14: Variabel dalam Fungsi, Fungsi Inline, Fungsi Overloading

- **Jenis variabel**: variabel **lokal** (hanya dikenal di dalam fungsi tempat ia dideklarasikan), variabel **global** (dikenal di seluruh program), dan variabel **statis** (`static`, nilainya bertahan antar pemanggilan).
- **Fungsi inline** (`inline`): permintaan kepada *compiler* agar isi fungsi pendek disalin langsung ke tempat pemanggilan sehingga lebih cepat.
- **Fungsi overloading**: beberapa fungsi bernama **sama** tetapi **parameternya berbeda** (jumlah atau tipenya), misalnya `luas(double r)` untuk lingkaran dan `luas(double p, double l)` untuk persegi panjang.

Kaitannya dengan Sesi 5: aturan nama, deklarasi, dan tipe variabel tetap berlaku; yang baru adalah **ruang lingkup** (*scope*) variabel.

## Sesi 15: Review Materi 9–14

Menyelesaikan kasus yang menggabungkan percabangan, perulangan, dan fungsi, misalnya program menu kasir yang memanggil fungsi hitung total di dalam perulangan. Alur kerjanya tetap sama seperti Sesi 7: analisis → algoritma → penelusuran → program.

# Persiapan UTS

## Ringkasan Padat Sesi 1–7

| Sesi | Hal yang wajib diingat |
|--|--------------------------|
| 1 | Program, bahasa pemrograman, sintaks vs semantik, *compiler* vs *interpreter*, tiga jenis kesalahan (sintaks, *runtime*, logika). Tahapan: analisis → algoritma → program → uji → dokumentasi. Algoritma dirancang dulu karena kesalahan logika lebih murah diperbaiki di kertas, tidak terikat bahasa, mudah dikomunikasikan dan ditelusuri. Logika pemecahan masalah: pahami → rencanakan → laksanakan → periksa. |
| 2 | Algoritma = langkah logis, sistematis, berhingga. Ciri Knuth: *finiteness, definiteness, input, output, effectiveness*. Struktur dasar: runtunan, pemilihan, pengulangan. Bentuk: deskriptif, flowchart, pseudocode. Tabel penelusuran. |
| 3 | Simbol: terminator (oval), I/O (jajaran genjang), proses (persegi panjang), keputusan (belah ketupat, 2 cabang Ya/Tidak), garis alir, persiapan (segi enam), proses terdefinisi, penghubung (lingkaran), penghubung antarhalaman. |
| 4 | Judul – Deklarasi – Deskripsi. Notasi `←`, `read`, `write`, `div`, `mod`, `if–then–else–endif`, `depend on`, `for–to–do–endfor`, `while–do–endwhile`, `repeat–until`. |
| 5 | Variabel (nama, tipe, nilai, alamat), aturan nama, deklarasi/inisialisasi/penugasan, konstanta (`const`, `#define`). Tipe: integer, real, char, string, boolean. `int / int` membuang pecahan. |
| 6 | Operasi, operator, operan, ekspresi; unary/binary/ternary. Operator aritmetika, penugasan, `++ --`, relasional, logika, bitwise, `?:`. Prioritas: `()` → unary → `* / %` → `+ -` → relasional → `== !=` → `&&` → <code>&#124;&#124;</code> → `?:` → `=`. |
| 7 | Alur penyelesaian kasus: IPO → asumsi → struktur → algoritma → penelusuran → program. |

### Tabel notasi cepat

| Konsep | Deskriptif | Flowchart | Pseudocode | C++ |
|---|---|---|---|---|
| Mulai/selesai | "Mulai", "Selesai" | oval | `Algoritma Nama` ... | `int main() { ... return 0; }` |
| Input | "Baca x" | jajaran genjang | `read(x)` | `cin >> x;` |
| Output | "Tampilkan x" | jajaran genjang | `write(x)` | `cout << x;` |
| Penugasan | "Hitung x = a + b" | persegi panjang | `x ← a + b` | `x = a + b;` |
| Pemilihan | "Jika ... maka ... selain itu ..." | belah ketupat | `if ... then ... else ... endif` | `if (...) {...} else {...}` |
| Pengulangan | "Ulangi untuk i = 1 sampai N" | belah ketupat + garis kembali | `for i ← 1 to N do ... endfor` | `for (i = 1; i <= N; i++) {...}` |

## Strategi Menjawab Tipe Soal

**Soal esai/konsep** ("jelaskan", "mengapa"). Jawab dengan definisi singkat, lalu 2–4 alasan/poin, lalu satu contoh. Contoh pola: "Algoritma adalah ... . Alasannya: (1) ..., (2) ..., (3) ... . Misalnya ... ."

**Soal membuat algoritma/pseudocode.**

1. Tulis lengkap tiga bagian: **Judul** (+ komentar spesifikasi), **Deklarasi** (semua variabel dan konstanta dengan tipe), **Deskripsi**.
2. Pakai notasi konsisten: `←` untuk penugasan, `=` untuk perbandingan, `read`/`write`, tutup setiap struktur.
3. Bila ada aturan yang ambigu (misalnya batas rentang yang tumpang tindih), **tulis asumsi** Anda di komentar.
4. Sertakan **tabel penelusuran** bila diminta atau bila ada contoh data; tunjukkan setiap perubahan nilai, bukan hanya hasil akhir.

**Soal flowchart.** Mulai–Selesai berbentuk oval; setiap input/output jajaran genjang; setiap keputusan dua cabang berlabel; semua cabang bergabung kembali; arah atas ke bawah. Periksa ulang dengan menelusuri flowchart untuk satu data.

**Soal menghitung/menelusuri.** Kerjakan per baris, tulis nilai variabel setelah setiap langkah; perhatikan prioritas operator, `div`/`mod`, dan pembagian bulat.

**Soal program.** Mulai dari pseudocode, terjemahkan baris demi baris (tabel padanan di atas). Uji di Dev-C++ dengan data contoh dan cocokkan dengan penelusuran Anda.

## Soal Latihan Campuran ala Ujian

::: latihan
**U1 (konsep).** Jelaskan perbedaan algoritma dan program. Sebutkan lima ciri algoritma menurut Knuth beserta contoh pelanggaran salah satunya.

**U2 (algoritma + penelusuran).** Buat pseudocode yang membaca 6 bilangan bulat, lalu menghitung **rata-rata dari bilangan yang positif saja** (bilangan > 0). Bila tidak ada bilangan positif, tampilkan pesan "Tidak ada bilangan positif". Telusuri untuk data 4, −3, 10, 0, 7, −1.

**U3 (pemilihan + pembulatan + persentase).** Tarif taksi daring: Rp12.000 untuk 3 km pertama (berlaku juga bila jarak kurang dari 3 km), Rp4.000 untuk setiap km berikutnya. Jarak pecahan dibulatkan ke atas. Bila perjalanan dimulai malam hari (jam ≥ 22 atau jam < 5), tarif ditambah 10%. Tulis pseudocode-nya dan telusuri untuk (a) 2,4 km pukul 14; (b) 7,2 km pukul 23.

**U4 (flowchart).** Gambarlah flowchart untuk algoritma U3.

**U5 (operator).** Untuk `int a = 7, b = 3;` tentukan nilai: (a) `a / b * b + a % b`; (b) `a > b && b > 5 || a == 7`; (c) `!(a % 2 == 0)`; (d) `(double) a / 2`; (e) `a++ * 2` (dan nilai a sesudahnya).

**U6 (variabel dan tipe data).** Sebuah aplikasi parkir menyimpan: nomor polisi, jenis kendaraan (`'M'` motor atau `'O'` mobil), jam masuk, jam keluar, total bayar, dan status member. Tuliskan bagian Deklarasi pseudocode-nya, termasuk konstanta tarif motor Rp2.000/jam.

**U7 (program).** Terjemahkan ke C++: baca `menit` (integer), hitung `jam ← menit div 60` dan `sisa ← menit mod 60`, tampilkan keduanya. Apa output untuk input 135?
:::

# Kunci Jawaban Latihan

Jawaban berikut ringkas. Untuk soal membuat algoritma, jawaban Anda boleh berbeda selama logikanya benar dan lolos penelusuran.

## Materi Prasyarat

1. Input: uang/kartu dan pilihan tombol minuman. Proses: memeriksa uang cukup dan stok tersedia, menghitung kembalian. Output: minuman, uang kembalian, pesan di layar.
2. Dekomposisi: baca nilai, jumlahkan, bagi 30. Pola: langkah "baca nilai lalu tambahkan ke jumlah" berulang 30 kali. Abstraksi: yang diperlukan hanya angka nilai (bukan nama, NIM). Algoritma: jumlah ← 0; ulangi 30 kali: baca nilai, jumlah ← jumlah + nilai; rata ← jumlah / 30; tampilkan rata.
3. \(a) 23 div 4 = 5, 23 mod 4 = 3. (b) 5 + 12/4 × 2 − 1 = 5 + 3 × 2 − 1 = 5 + 6 − 1 = 10. (c) (5 + 12) mod 4 × 3 = 17 mod 4 × 3 = 1 × 3 = 3.
4. Sepatu: 480.000 × 0,85 = Rp408.000. Baju: 150.000 × 1,06 = Rp159.000.
5. 250 / 60 = 4,17 → pembulatan ke atas (*ceiling*) = **5** amplop.
6. p = T, q = F. (a) F; (b) T; (c) ¬p ∨ q = F ∨ F = F; (d) ¬(T ∧ ¬F) = ¬(T ∧ T) = F.

## Sesi 1

1. *Compiler* menerjemahkan seluruh program sekaligus menjadi kode mesin sebelum dijalankan (C, C++, Pascal); *interpreter* menerjemahkan dan menjalankan baris demi baris (Python, JavaScript).
2. \(a) sintaks; (b) logika (seharusnya `(a + b) / 2`); (c) *runtime*.
3. Input: uangHarian (35.000), hariKuliah (5). Proses: uangMingguan ← uangHarian × hariKuliah. Output: uangMingguan = Rp175.000.
4. (ember 4 L, ember 9 L): (0,0) → isi 9 L (0,9) → tuang ke 4 L (4,5) → kosongkan 4 L (0,5) → tuang (4,1) → kosongkan 4 L (0,1) → tuang (1,0) → isi 9 L (1,9) → tuang ke 4 L sampai penuh, masuk 3 L (4,6). Ember 9 L berisi 6 liter.
5. Tiga baris `cout << "..." << endl;` di dalam `main()`, misalnya `cout << "Nama: Rina" << endl;` dan seterusnya.

## Sesi 2

1. "Sampai rata" tidak terukur dan bergantung penilaian orang, sehingga komputer tidak tahu kapan berhenti. Melanggar *definiteness* (kepastian), dan bisa juga *finiteness*.
2. \(1) Mulai. (2) Baca r. (3) luas = 3,14 × r × r. (4) keliling = 2 × 3,14 × r. (5) Tampilkan luas dan keliling. (6) Selesai. Untuk r = 7: luas = 153,86; keliling = 43,96.
3. \(a) runtunan; (b) pemilihan; (c) pengulangan.
4. a = 4 → b = 12 → a = 12 − 4 = 8 → b = 8 + 12 = 20. Akhir: **a = 8, b = 20**.
5. Ganti kondisi menjadi `if i mod 3 = 0 then banyak ← banyak + 1` (dengan `banyak ← 0` di awal, output `banyak`). Untuk N = 10, i yang memenuhi: 3, 6, 9 → **banyak = 3**.

## Sesi 3

1. \(a) keputusan; (b) input/output; (c) penghubung (*on-page connector*); (d) proses terdefinisi (memanggil subprogram).
2. Mulai → Input panjang, lebar → luas ← panjang × lebar; keliling ← 2 × (panjang + lebar) → Output luas, keliling → Selesai. Untuk 12 dan 5: luas = 60, keliling = 34.
3. Mulai → Input bil → keputusan `bil mod 5 = 0 ?` → Ya: Output "Kelipatan 5"; Tidak: Output "Bukan kelipatan 5" → gabung → Selesai.
4. Lama 2: `2 ≤ 2` Ya → biaya 5.000 → `5000 > 25000` Tidak → **5.000**. Lama 8: Tidak → 5.000 + 6 × 3.000 = 23.000 → `23000 > 25000` Tidak → **23.000**.
5. Mulai → i ← 10 → keputusan `i ≥ 2 ?` → Ya: Output i; i ← i − 2; kembali ke keputusan → Tidak: Selesai. Penelusuran i: 10 (tampil), 8, 6, 4, 2 (tampil), 0 → `0 ≥ 2` Tidak, berhenti.
6. hasil: 1 → 3 → 9 → 27 → **81**. Kondisi `i ≤ n` diperiksa **5 kali** (i = 1, 2, 3, 4 benar; i = 5 salah).

## Sesi 4

1. Judul (nama algoritma + komentar spesifikasi), Deklarasi (konstanta, variabel, tipe), Deskripsi (langkah-langkah).
2. Deklarasi: `n1, n2, n3, rata : real`. Deskripsi: `read(n1, n2, n3)`; `rata ← (n1 + n2 + n3) / 3`; `write(rata)`. Untuk 70, 82, 91: jumlah 243, rata = **81**.
3. Deklarasi: `bil, ratusan, puluhan, satuan, jumlah : integer`. Deskripsi: `read(bil)`; `ratusan ← bil div 100`; `puluhan ← (bil div 10) mod 10`; `satuan ← bil mod 10`; `jumlah ← ratusan + puluhan + satuan`; `write(jumlah)`. Untuk 472: 4 + 7 + 2 = **13**.
4. 20 m³: cabang `pakai ≤ 20` → 30.000 + 10 × 4.500 = 75.000 + 10.000 = **85.000**. 21 m³: cabang terakhir → 30.000 + 45.000 + 1 × 6.000 = 81.000 + 10.000 = **91.000**. Keduanya adalah nilai di **batas** blok; kesalahan memilih `<` atau `≤` paling sering terlihat di sini.
5. `hasil ← 1; i ← 1; while i ≤ N do hasil ← hasil * i; i ← i + 1 endwhile; write(hasil)`. N = 4: hasil 1, 2, 6, **24**; berhenti saat i = 5.
6. `int a = 17, b = 5, c, d; c = a / b; d = a % b; cout << c << " " << d << " " << c * b + d;` Output: **3 2 17** (memperlihatkan bahwa a = (a div b) × b + a mod b).

## Sesi 5

1. \(a) sah; (b) tidak, ada simbol `%`; (c) sah (`Return` berbeda dengan kata kunci `return` karena *case sensitive*), tetapi sebaiknya dihindari; (d) tidak, ada spasi; (e) sah.
2. \(a) integer; (b) string; (c) real; (d) string (golongan AB terdiri atas dua huruf; bila hanya A/B/O cukup char); (e) boolean.
3. x = 14, y = 14 − 4 = 10, x = 14 − 10 = 4. Akhir **x = 4, y = 10**: tiga baris itu **menukar** nilai x dan y tanpa variabel bantu.
4. Output: `2 1 2.25`.
5. Contoh:
   ```text
   Deklarasi:
      const PPN = 11              { persen }
      hargaSatuan, totalBayar : real
      jumlahBarang : integer
      namaPelanggan : string
      isMember : boolean
   ```

## Sesi 6

1. Operan: `luas`, `0.5`, `alas`, `tinggi`. Operator: `←` (penugasan), `*` (dua kali).
2. \(a) 9 / 2 = 4, 4 × 3 = 12, 15 + 12 = **27**; (b) 24 / 6 = **4**; (c) 3 + 6 = **9**; (d) 3 × 2 = 6, 6 % 4 = 2, 7 − 2 = **5**.
3. \(a) true && false = **false**; (b) true || false = **true**; (c) false || false = **false**; (d) 8 > 7 = true, !(false) = true → **true**.
4. \(a) m = 3 + 2 = **5**, k = **4**; (b) k = **4**, m = 4 + 2 = **6**; (c) k = **12** (m tidak berubah).
5. \(a) `(x + y) / (x - y)`; (b) `0.5 * m * v * v`; (c) `nilai >= 60 && nilai <= 100`; (d) `h != 'a' && h != 'i' && h != 'u' && h != 'e' && h != 'o'` (perhatikan: memakai `&&`, bukan <code>&#124;&#124;</code>, sesuai De Morgan).

## Sesi 7

1. Deklarasi: `kpm : integer; predikat : string`. Deskripsi: `read(kpm)`; `if kpm < 30 then predikat ← 'Pemula' else if kpm < 50 then predikat ← 'Menengah' else predikat ← 'Mahir' endif`; `write(predikat)`. 29 → Pemula; 30 → Menengah; 50 → Mahir.
2. Mulai → Input berat, nilaiBarang → beratBulat ← ceil(berat) → asuransi ← nilaiBarang × 0,2 / 100 → total ← beratBulat × 9000 + asuransi → Output beratBulat, asuransi, total → Selesai (runtunan murni).
3. Rata-rata baru diketahui **setelah** semua data dibaca, sedangkan perbandingan "di atas rata-rata" memerlukan setiap data. Maka data harus disimpan (misalnya dalam larik/*array*, dipelajari kemudian) atau dibaca ulang dalam pengulangan kedua.
4. `cashback ← (belanja div 50000) * 2000`. Rp49.000 → 0; Rp50.000 → 2.000; Rp137.000 → 2 × 2.000 = **4.000**.
5. tinggiM = 1,6; IMT = 58 / 2,56 = **22,66** → kategori **Normal**.

## Soal Latihan Campuran (Persiapan UTS)

**U1.** Algoritma adalah urutan langkah logis untuk menyelesaikan masalah dan tidak terikat bahasa; program adalah algoritma yang ditulis dalam bahasa pemrograman sehingga dapat dijalankan komputer. Ciri Knuth: berhingga, pasti, ada input, ada output, efektif. Contoh pelanggaran *finiteness*: pengulangan tanpa pengubah sehingga tidak pernah berhenti.

**U2.**

```text
Algoritma RataRataPositif
{ Membaca 6 bilangan bulat, menghitung rata-rata bilangan yang > 0 }

Deklarasi:
   i, x, jumlah, banyak : integer
   rata : real

Deskripsi:
   jumlah ← 0
   banyak ← 0
   for i ← 1 to 6 do
      read(x)
      if x > 0 then
         jumlah ← jumlah + x
         banyak ← banyak + 1
      endif
   endfor
   if banyak > 0 then
      rata ← jumlah / banyak
      write(rata)
   else
      write('Tidak ada bilangan positif')
   endif
```

| i | x | x > 0 ? | jumlah | banyak |
|---|---|---|---|---|
| 1 | 4 | Ya | 4 | 1 |
| 2 | −3 | Tidak | 4 | 1 |
| 3 | 10 | Ya | 14 | 2 |
| 4 | 0 | Tidak | 14 | 2 |
| 5 | 7 | Ya | 21 | 3 |
| 6 | −1 | Tidak | 21 | 3 |

rata = 21 / 3 = **7**.

**U3.**

```text
Algoritma TarifTaksi
{ Menghitung tarif taksi daring; jarak dibulatkan ke atas;
  tambahan 10% untuk perjalanan malam (jam ≥ 22 atau jam < 5) }

Deklarasi:
   const TARIF_AWAL = 12000      { 3 km pertama }
   const TARIF_KM = 4000
   jarak, tarif : real
   jam, jarakBulat : integer

Deskripsi:
   read(jarak, jam)
   jarakBulat ← ceil(jarak)
   if jarakBulat ≤ 3 then
      tarif ← TARIF_AWAL
   else
      tarif ← TARIF_AWAL + (jarakBulat - 3) * TARIF_KM
   endif
   if (jam ≥ 22) or (jam < 5) then
      tarif ← tarif + 10/100 * tarif
   endif
   write(tarif)
```

\(a) 2,4 km, pukul 14: jarakBulat = 3 → tarif 12.000; malam? Tidak → **Rp12.000**. (b) 7,2 km, pukul 23: jarakBulat = 8 → 12.000 + 5 × 4.000 = 32.000; malam? Ya → 32.000 + 3.200 = **Rp35.200**.

**U4.** Mulai → Input jarak, jam → jarakBulat ← ceil(jarak) → keputusan `jarakBulat ≤ 3 ?` (Ya: tarif ← 12000; Tidak: tarif ← 12000 + (jarakBulat − 3) × 4000) → gabung → keputusan `jam ≥ 22 or jam < 5 ?` (Ya: tarif ← tarif × 1,1; Tidak: langsung) → gabung → Output tarif → Selesai. Polanya sama dengan flowchart tarif parkir (Gambar 13).

**U5.** (a) 7 / 3 = 2, 2 × 3 = 6, 7 % 3 = 1 → **7**; (b) (true && false) || true = **true**; (c) 7 % 2 = 1, `1 == 0` false, `!false` = **true**; (d) **3.5**; (e) **14**, lalu a = **8**.

**U6.**

```text
Deklarasi:
   const TARIF_MOTOR = 2000      { rupiah per jam }
   nomorPolisi : string
   jenis : char                  { 'M' = motor, 'O' = mobil }
   jamMasuk, jamKeluar : integer
   totalBayar : integer
   isMember : boolean
```

**U7.**

```cpp
// Mengubah menit menjadi jam dan sisa menit
#include <iostream>
using namespace std;

int main()
{
    int menit, jam, sisa;

    cout << "Menit: ";
    cin >> menit;
    jam  = menit / 60;     // div
    sisa = menit % 60;     // mod
    cout << jam << " jam " << sisa << " menit" << endl;
    return 0;
}
```

```text
Menit: 135
2 jam 15 menit
```

# Glosarium

| Istilah | Arti singkat |
|-------|-----------------|
| Abstraksi | Mengambil informasi penting dan membuang detail yang tidak relevan. |
| Algoritma | Urutan langkah logis dan sistematis untuk menyelesaikan masalah. |
| Asosiativitas | Arah pengerjaan operator berprioritas sama (kiri ke kanan atau kanan ke kiri). |
| Bug / *debugging* | Kesalahan dalam program / proses mencari dan memperbaikinya. |
| *Casting* | Mengubah tipe data suatu nilai, misalnya `(double) a`. |
| *Compiler* | Penerjemah seluruh kode sumber menjadi kode mesin sebelum dijalankan. |
| Deklarasi | Memperkenalkan nama dan tipe variabel/konstanta; juga bagian kedua teks algoritma. |
| Dekomposisi | Memecah masalah besar menjadi bagian-bagian kecil. |
| Deskripsi | Bagian teks algoritma yang berisi langkah-langkah penyelesaian. |
| `div` / `mod` | Hasil bagi bulat / sisa bagi. |
| Ekspresi | Gabungan operan dan operator yang menghasilkan satu nilai. |
| Flowchart | Bagan alir yang menggambarkan langkah algoritma dengan simbol standar. |
| IDE | Aplikasi terpadu untuk menulis, mengompilasi, dan menguji program (misalnya Dev-C++). |
| Identifier | Nama yang diberikan pemrogram untuk variabel, konstanta, fungsi. |
| Inisialisasi | Pemberian nilai awal kepada variabel. |
| Input/Output (IPO) | Pola kerja komputer: data masuk, diolah, hasil dikeluarkan. |
| *Interpreter* | Penerjemah yang menjalankan program baris demi baris. |
| Kata kunci (*keyword*) | Kata yang sudah dipakai bahasa, misalnya `int`, `if`, `for`; tidak boleh jadi nama. |
| Konstanta | Nama untuk nilai yang tetap selama program berjalan. |
| Operan | Data yang dikenai operasi. |
| Operator | Simbol yang menyatakan operasi, misalnya `+`, `>=`, `&&`. |
| *Overflow* (luapan) | Nilai melebihi rentang tipe data sehingga hasilnya salah. |
| Pemilihan (*selection*) | Struktur yang mengerjakan aksi bila kondisi terpenuhi. |
| Pengulangan (*repetition*) | Struktur yang mengerjakan aksi berulang kali selama/sampai kondisi tertentu. |
| Penugasan (*assignment*) | Mengisi variabel dengan nilai (`←` di pseudocode, `=` di C++). |
| Prioritas (presedensi) | Urutan pengerjaan operator dalam ekspresi. |
| Proposisi | Pernyataan yang bernilai benar atau salah. |
| Pseudocode | Penulisan algoritma dengan notasi mirip bahasa pemrograman, tidak baku. |
| Runtunan (*sequence*) | Struktur yang mengerjakan langkah berurutan, masing-masing sekali. |
| *Sentinel* | Nilai penanda akhir data dalam pengulangan, misalnya 0. |
| Sintaks / semantik | Tata tulis bahasa / makna pernyataan. |
| *Spaghetti code* | Program dengan alur kusut akibat banyak lompatan. |
| Tabel penelusuran (*trace table*) | Tabel nilai variabel setelah setiap langkah, untuk memeriksa algoritma. |
| Tipe data | Himpunan nilai dan operasi yang berlaku, serta ukuran memorinya. |
| Variabel | Tempat penyimpanan bernama di memori yang nilainya dapat berubah. |

# Daftar Pustaka

**Referensi RPS**

1. Pranata, Antony. *Algoritma dan Pemrograman*. Yogyakarta: J & J Learning, 2000.
2. Goodrich, Michael T., Roberto Tamassia, dan David M. Mount. *Data Structures and Algorithms in C++*, 2nd ed. Hoboken: John Wiley & Sons, 2011.
3. Mehlhorn, Kurt, dan Peter Sanders. *Algorithms and Data Structures: The Basic Toolbox*. Berlin: Springer, 2010.
4. Munir, Rinaldi. *Algoritma & Pemrograman dalam Bahasa Pascal dan C*. Bandung: Informatika, 2007.
5. Suryadi H.S. dan Agus Sumin. *Pengantar Algoritma dan Pemrograman: Teknik Diagram Alur dan Bahasa Basic Dasar*. Jakarta: Gunadarma, 1993.

**Referensi pendukung**

6. Knuth, Donald E. *The Art of Computer Programming, Vol. 1: Fundamental Algorithms*, 3rd ed. Addison-Wesley, 1997. (Lima ciri algoritma.)
7. Böhm, Corrado, dan Giuseppe Jacopini. "Flow Diagrams, Turing Machines and Languages with Only Two Formation Rules." *Communications of the ACM* 9(5), 1966, hlm. 366–371. (Tiga struktur dasar.)
8. Wirth, Niklaus. *Algorithms + Data Structures = Programs*. Prentice-Hall, 1976.
9. Wing, Jeannette M. "Computational Thinking." *Communications of the ACM* 49(3), 2006, hlm. 33–35.
10. ISO 5807:1985. *Information processing — Documentation symbols and conventions for data, program and system flowcharts*. International Organization for Standardization.
11. Polya, George. *How to Solve It*. Princeton University Press, 1945.
12. Stroustrup, Bjarne. *The C++ Programming Language*, 4th ed. Addison-Wesley, 2013.
13. cppreference.com. "C++ Operator Precedence" dan "Fundamental types". https://en.cppreference.com (diakses Desember 2026).

