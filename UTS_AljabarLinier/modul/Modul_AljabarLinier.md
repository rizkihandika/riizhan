---
title: "Aljabar Linier"
subtitle: "Modul Belajar Mandiri: Vektor, Matriks, Transformasi Elementer, Rank, dan Determinan"
matkul: "Mata Kuliah Aljabar Linier (2 SKS)"
dosen: "Ambros Magnus Rudolf Mekeng, S.T., M.T. (pengampu menurut RPS)"
semester: "Informatika PJJ UNSIA · Semester Ganjil 2026/2027"
sumber: "Disusun berdasarkan RPS mata kuliah"
toc: true
---

<style>
math { font-family: "TeX Gyre Termes Math", "TeX Gyre Pagella Math", "STIX Two Math", "Latin Modern Math", math; }
mtable > mtr > mtd { padding: 0.12em 0.45em; }
td math, th math { font-size: 1em; }
mo[stretchy="true"][form="prefix"] { margin-right: -0.12em; }
mo[stretchy="true"][form="postfix"] { margin-left: -0.12em; }
</style>

# Pendahuluan: Peta Mata Kuliah

## Identitas mata kuliah

| Komponen | Keterangan (sesuai RPS) |
|------|--------------|
| Program studi | Informatika |
| Mata kuliah | Aljabar Linier |
| Semester / beban | Semester 1 / 2 SKS |
| Ranah topik | Matematika dan Statistika |
| Dosen pengampu (di RPS) | Ambros Magnus Rudolf Mekeng, S.T., M.T. |
| Media pembelajaran | Moodle (LMS), PC/laptop |
| Modus | *Full online learning*: video, modul, tugas mandiri, kuis, video conference, tanya jawab di LMS |

**Deskripsi mata kuliah (RPS).** Mata kuliah Aljabar Linier membahas tentang vektor, matriks, sistem persamaan linier, dan transformasi vektor linier. Mahasiswa diharapkan mendapatkan pengetahuan matematika, melatih logika, dan mengasah kemampuan *problem solving* untuk memecahkan suatu masalah.

## Capaian pembelajaran (ringkas)

Capaian Pembelajaran Lulusan (CPL) yang dibebankan pada mata kuliah ini, menurut RPS:

- **Pengetahuan:** memahami konsep dan teori (1) matematika untuk memecahkan masalah logika dan penerapannya di bidang IT, (2) vektor dan ruang vektor, (3) matriks, (4) sistem persamaan linier, dan (5) transformasi vektor linier, beserta penerapannya.
- **Keterampilan umum:** menerapkan vektor dan matriks untuk menyusun dan menganalisis data; menerapkan sistem persamaan linier dan transformasi linier untuk pemodelan; menginterpretasikan dan menyajikan konsep yang dipelajari.
- **Keterampilan khusus:** menerapkan analisis matematis dan pemikiran logis, kritis, sistematis, dan inovatif.
- **Sikap:** bertanggung jawab secara mandiri, mampu bekerja sama, dan menjunjung etika akademik.

::: catatan
Daftar CP-MK pada dokumen RPS yang tersedia berisi butir tentang sistem bilangan, limit, turunan, dan integral. Butir itu tampaknya tersalin dari RPS mata kuliah lain (kalkulus) dan tidak cocok dengan isi Aljabar Linier. Karena itu modul ini memakai **kemampuan akhir (Sub-CPMK) dan indikator tiap sesi** di RPS sebagai acuan tujuan belajar.
:::

## Rencana 16 sesi

| Sesi | Topik (RPS) | Kemampuan akhir yang diharapkan |
|--|--------|-----------------|
| 1 | Pendahuluan Aljabar Linier | Menjelaskan gambaran vektor, matriks, SPL, ruang vektor, dan transformasi vektor linier |
| 2 | Vektor | Menjelaskan pengertian vektor, menyatakannya secara ilmu ukur dan dalam koordinat ruang dimensi 1, 2, 3, $n$; menghitung operasi vektor |
| 3 | Definisi dan operasi matriks | Kesamaan matriks, penjumlahan, perkalian skalar, perkalian matriks, hukum-hukum operasi, transpos dan sifatnya |
| 4 | Jenis matriks | Menyebutkan, menjelaskan, dan memberi contoh jenis-jenis matriks |
| 5 | Transformasi elementer | Operasi elementer baris dan kolom, matriks ekuivalen |
| 6 | Rank matriks | Pengertian rank dan cara menetapkan nilainya |
| 7 | Determinan matriks | Determinan orde 2 dan 3, minor–kofaktor, ekspansi Laplace, sifat-sifat determinan, matriks singular/non-singular |
| 8 | **UTS** | Materi sesi 1–7 |
| 9 | Matriks adjoin | Pengertian dan cara mencari adjoin |
| 10 | Matriks invers | Invers dengan adjoin dan dengan transformasi elementer |
| 11 | SPL homogen | Jawab trivial dan non-trivial, syarat ada solusi non-trivial |
| 12 | SPL non-homogen | Penyelesaian SPL, aturan Cramer |
| 13 | Ruang vektor | Ruang vektor bagian, bebas linier dan bergantung linier |
| 14 | Kombinasi linier | Kombinasi linier, basis, dan dimensi |
| 15 | Transformasi vektor linier | Matriks baku, peta dan prapeta, ruang peta dan ruang nol, produk transformasi |
| 16 | **UAS** | Materi sesi 9–15 |

## Penilaian

| Komponen | Bobot | Keterangan dari RPS |
|-------|---|-------------|
| Sikap dan perilaku | 10% | kehadiran, keaktifan diskusi, etika |
| Tugas individu/kelompok | 30% | Project 1 (sesi 4, 10%), Tugas 1 (sesi 7, 5%), Project (sesi 12, 10%), Tugas 2 (sesi 15, 5%) |
| UTS | 30% | minggu ke-8, materi sesi 1–7 |
| UAS | 30% | minggu ke-16, materi sesi 9–15 |

Rentang nilai huruf di RPS: A (80–100), A− (77–79,99), B+ (74–76,99), B (71–73,99), B− (68–70,99), C+ (64–67,99), C (56–63,99), D (46–55,99), E ($\le$ 45,99).

## Cara memakai modul ini

1. Mulai dari **Materi Prasyarat**. Kesalahan paling sering di aljabar linier bukan konsep sulit, melainkan **salah tanda negatif** dan salah hitung pecahan.
2. Pelajari sesi 1–7 berurutan. Setiap sesi berisi tujuan, penjelasan bertahap, contoh hitung **langkah demi langkah**, kotak *kesalahan umum*, ringkasan, dan latihan.
3. Kerjakan latihan dengan kertas dan pensil **sebelum** melihat Kunci Jawaban di bagian akhir.
4. Menjelang UTS, baca bab **Persiapan UTS**: ringkasan rumus, strategi menjawab soal esai/hitungan, dan soal campuran.
5. Sesi 9–15 cukup dibaca gambaran besarnya agar paham ke mana materi sesi 1–7 akan dipakai.

Semua contoh hitung di modul ini sudah diperiksa ulang dengan program Python (aritmetika pecahan eksak), jadi Anda dapat memakainya sebagai acuan untuk mencocokkan hasil sendiri.

::: catatan
**Notasi yang dipakai.** Matriks ditulis dengan huruf kapital ($A, B, C$), elemennya dengan huruf kecil berindeks ($a_{ij}$ = elemen baris ke-$i$ kolom ke-$j$). Vektor ditulis $\vec{u}$ atau $\mathbf{u}$. Operasi elementer baris ditulis $B_{ij}$, $B_i^{(k)}$, $B_{ij}^{(k)}$ dan operasi kolom $K_{ij}$, $K_i^{(k)}$, $K_{ij}^{(k)}$, mengikuti buku referensi RPS (Suryadi & Harini). Determinan ditulis $\det A$ atau $\left|\,A\,\right|$.
:::

## Peta keterkaitan materi

```dot "Gambar 1. Alur keterkaitan materi Aljabar Linier (sesi 1–7 bahan UTS, sesi 9–15 bahan UAS)"
digraph G {
  rankdir=TB; size="6.6,5.6"; nodesep=0.3; ranksep=0.4;
  node [fontname="Liberation Sans", fontsize=10, shape=box, style="rounded,filled", fillcolor="#e6edf5", color="#12355b"];
  edge [color="#5a6f86", arrowsize=0.7];
  pra [label="Prasyarat\n(bilangan, pecahan,\nsigma, SPL, sifat operasi)", fillcolor="#fff8e6", color="#b08a2e"];
  s1 [label="S1 Pendahuluan"]; s2 [label="S2 Vektor"]; s3 [label="S3 Operasi matriks\n& transpos"];
  s4 [label="S4 Jenis matriks"]; s5 [label="S5 Transformasi\nelementer"]; s6 [label="S6 Rank"];
  s7 [label="S7 Determinan"];
  node [fillcolor="#f2f4f7", color="#8a96a3"];
  s9 [label="S9 Adjoin"]; s10 [label="S10 Invers"]; s11 [label="S11 SPL homogen"];
  s12 [label="S12 SPL non-homogen\n(Cramer)"]; s13 [label="S13 Ruang vektor"]; s14 [label="S14 Kombinasi linier,\nbasis, dimensi"];
  s15 [label="S15 Transformasi\nvektor linier"];
  pra -> s1 -> s2 -> s3 -> s4; s3 -> s5 -> s6; s5 -> s7; s4 -> s7;
  s7 -> s9 -> s10; s5 -> s10; s6 -> s11; s7 -> s12; s11 -> s12;
  s2 -> s13 -> s14 -> s15; s6 -> s14; s3 -> s15;
}
```

Sesi 2–4 membangun "bahasa" (vektor dan matriks beserta operasinya). Sesi 5 memberi "alat kerja" utama, yaitu operasi baris/kolom elementer, yang dipakai untuk menghitung rank (sesi 6), memudahkan determinan (sesi 7), mencari invers (sesi 10), dan menyelesaikan SPL (sesi 11–12). Determinan (sesi 7) menjadi dasar adjoin, invers, dan aturan Cramer.

# Materi Prasyarat

Bab ini mengulang matematika sekolah yang **langsung** dipakai di sesi 1–7. Jika Anda sudah lancar, kerjakan saja latihan di akhir bab untuk memastikan.

## P.1 Bilangan bulat dan aturan tanda

Hampir semua hitungan matriks berupa penjumlahan hasil kali bilangan bulat. Aturan tanda:

| Operasi | Aturan | Contoh |
|-------|-----------|-----------|
| Perkalian/pembagian | tanda sama $\Rightarrow$ positif, tanda beda $\Rightarrow$ negatif | $(\mathord{-}4)(\mathord{-}6) = 24$, $\;(\mathord{-}3)(5) = \mathord{-}15$ |
| Mengurangi bilangan negatif | $a - (\mathord{-}b) = a + b$ | $-3 - (\mathord{-}5) = \mathord{-}3 + 5 = 2$ |
| Tanda di depan kurung | $-(a - b) = \mathord{-}a + b$ | $-(0 - 5) = 5$ |
| Pangkat | $-a^2 = \mathord{-}(a^2)$, berbeda dengan $(\mathord{-}a)^2$ | $-2^2 = \mathord{-}4$, $\;(\mathord{-}2)^2 = 4$ |
| Urutan operasi | kurung, pangkat, kali/bagi, lalu tambah/kurang | $3 - 2\cdot(\mathord{-}4) = 3 + 8 = 11$ |

::: contoh
Bentuk $ad - bc$ (nanti menjadi rumus determinan orde 2) dengan $a = 2, b = \mathord{-}1, c = 5, d = \mathord{-}3$:
$$ad - bc = (2)(\mathord{-}3) - (\mathord{-}1)(5) = \mathord{-}6 - (\mathord{-}5) = \mathord{-}6 + 5 = \mathord{-}1.$$
Kebiasaan baik: **tulis setiap bilangan negatif di dalam kurung** saat disubstitusikan, lalu hitung satu per satu.
:::

## P.2 Pecahan

Operasi baris elementer sering memakai pengali pecahan seperti $\tfrac12$ atau $-\tfrac17$.

- Jumlah/kurang: samakan penyebut. $\tfrac23 + \tfrac56 = \tfrac46 + \tfrac56 = \tfrac96 = \tfrac32$.
- Kali: pembilang kali pembilang, penyebut kali penyebut, lalu sederhanakan. $\left(\mathord{-}\tfrac34\right)\cdot\tfrac29 = \mathord{-}\tfrac{6}{36} = \mathord{-}\tfrac16$.
- Bagi: kalikan dengan kebalikan. $\tfrac35 \div \left(\mathord{-}\tfrac67\right) = \tfrac35\cdot\left(\mathord{-}\tfrac76\right) = \mathord{-}\tfrac{21}{30} = \mathord{-}\tfrac{7}{10}$.
- Campuran: $1 - \left(\mathord{-}\tfrac12\right)(4) = 1 + 2 = 3$.

## P.3 Notasi indeks dan sigma

Elemen tabel bilangan diberi dua indeks: $a_{ij}$ berarti baris ke-$i$, kolom ke-$j$. Jadi $a_{23}$ adalah elemen baris 2 kolom 3 (bukan "dua puluh tiga").

Notasi sigma meringkas penjumlahan berulang:
$$\sum_{k=1}^{3} k^2 = 1^2 + 2^2 + 3^2 = 14, \qquad \sum_{k=1}^{3} a_{2k}\,b_{k1} = a_{21}b_{11} + a_{22}b_{21} + a_{23}b_{31}.$$
Bentuk kedua adalah **rumus elemen hasil kali matriks** yang akan dipakai di sesi 3: indeks $k$ "berjalan" sepanjang baris 2 matriks pertama dan sepanjang kolom 1 matriks kedua.

## P.4 Sistem persamaan linier (SPL) 2 dan 3 variabel

Persamaan linier adalah persamaan yang variabelnya berpangkat satu dan tidak saling dikalikan, misalnya $2x - y + 3z = 4$.

::: contoh
**SPL 2 variabel (eliminasi).** Selesaikan $x + 2y = 7$ dan $3x - y = 7$.

Kalikan persamaan kedua dengan 2: $6x - 2y = 14$. Jumlahkan dengan persamaan pertama: $7x = 21$, jadi $x = 3$. Substitusi: $3 + 2y = 7 \Rightarrow y = 2$.
Cek: $3 + 2(2) = 7$ dan $3(3) - 2 = 7$. Benar.
:::

::: contoh
**SPL 3 variabel.** Selesaikan
$$\begin{aligned} x + y + z &= 6 \quad (1)\\ 2x - y + z &= 3 \quad (2)\\ x + 2y - z &= 2 \quad (3)\end{aligned}$$

Eliminasi $x$: (2) $-$ 2$\times$(1) memberi $-3y - z = \mathord{-}9$ (4); (3) $-$ (1) memberi $y - 2z = \mathord{-}4$ (5).
Dari (5): $y = 2z - 4$. Substitusi ke (4): $-3(2z - 4) - z = \mathord{-}9 \Rightarrow \mathord{-}7z + 12 = \mathord{-}9 \Rightarrow z = 3$.
Maka $y = 2(3) - 4 = 2$ dan dari (1) $x = 6 - 2 - 3 = 1$. Solusi: $(x, y, z) = (1, 2, 3)$.
:::

Perhatikan bahwa langkah "persamaan (2) dikurangi 2 kali persamaan (1)" persis sama dengan **operasi baris elementer** $B_{21}^{(\mathord{-}2)}$ yang dipelajari di sesi 5. SPL di atas akan diselesaikan lagi dengan matriks di sesi 5.

## P.5 Koordinat, Pythagoras, dan akar

Titik pada bidang ditulis $(x, y)$, di ruang $(x, y, z)$. Jarak titik $(x, y)$ ke titik asal adalah $\sqrt{x^2 + y^2}$ (teorema Pythagoras), di ruang $\sqrt{x^2 + y^2 + z^2}$. Contoh: $\sqrt{3^2 + 4^2} = 5$ dan $\sqrt{2^2 + (\mathord{-}1)^2 + 2^2} = \sqrt{9} = 3$. Ingat bahwa kuadrat bilangan negatif selalu positif.

## P.6 Sifat-sifat operasi bilangan

| Sifat | Penjumlahan | Perkalian |
|----|--------|------|
| Komutatif | $a + b = b + a$ | $ab = ba$ |
| Asosiatif | $(a + b) + c = a + (b + c)$ | $(ab)c = a(bc)$ |
| Distributif | $a(b + c) = ab + ac$ | |
| Identitas | $a + 0 = a$ | $a\cdot 1 = a$ |
| Invers | $a + (\mathord{-}a) = 0$ | $a\cdot\tfrac1a = 1$ untuk $a \neq 0$ |

Pada bilangan real, jika $ab = 0$ maka $a = 0$ atau $b = 0$. Di sesi 3 kita akan melihat bahwa **matriks tidak selalu memenuhi** sifat komutatif perkalian dan sifat "hasil kali nol" ini. Pengurangan pun tidak komutatif: $5 - 2 \neq 2 - 5$.

::: peringatan
- Menulis $-3 - 5 = \mathord{-}2$ (seharusnya $-8$) atau $-3 \cdot \mathord{-}2 = \mathord{-}6$ (seharusnya $6$).
- Lupa bahwa $-(a - b) = \mathord{-}a + b$, sehingga tanda suku kedua tidak dibalik.
- Menyederhanakan pecahan dengan "mencoret" suku penjumlahan, misalnya $\frac{2 + 3}{2} \neq 3$.
:::

::: latihan
1. Hitung: (a) $-7 - (\mathord{-}12)$; (b) $(\mathord{-}3)(4) - (\mathord{-}2)(\mathord{-}5)$; (c) $-3^2 + (\mathord{-}3)^2$.
2. Hitung: (a) $\tfrac34 - \tfrac56$; (b) $\left(\mathord{-}\tfrac23\right)\cdot\tfrac94$; (c) $2 - \tfrac13\cdot(\mathord{-}6)$.
3. Tuliskan lengkap $\sum_{k=1}^{3} a_{1k}b_{k2}$, lalu hitung $\sum_{i=1}^{4}(2i - 1)$.
4. Selesaikan (a) $2x - y = 1$, $x + 3y = 11$; (b) $x - y + 2z = 5$, $2x + y - z = 1$, $x + 2y + z = 8$.
5. Hitung panjang $\sqrt{1^2 + (\mathord{-}2)^2 + 2^2}$ dan jarak titik $(1, 2)$ ke $(4, 6)$.
6. Beri contoh yang menunjukkan bahwa pembagian bilangan tidak komutatif.
:::

# Sesi 1: Pendahuluan Aljabar Linier

::: ringkasan
**Tujuan belajar.** Setelah sesi ini Anda dapat menjelaskan secara garis besar apa itu vektor, matriks, sistem persamaan linier (SPL), ruang vektor, dan transformasi vektor linier, serta memberi contoh penerapannya di bidang informatika.
:::

## 1.1 Apa itu aljabar linier?

*Aljabar* adalah cabang matematika yang memakai simbol untuk mewakili bilangan dan aturan pengolahannya. Kata *linier* merujuk pada hubungan "garis lurus": variabel hanya berpangkat satu dan hanya dijumlahkan atau dikalikan dengan konstanta, misalnya $3x - 2y + z = 5$. Tidak ada $x^2$, $xy$, $\sin x$, atau $\sqrt{x}$.

Aljabar linier mempelajari objek-objek berikut beserta operasinya:

| Objek | Gambaran singkat | Sesi |
|-----|--------------|--|
| Vektor | besaran yang punya besar dan arah; ditulis sebagai daftar bilangan $(u_1, u_2, \dots, u_n)$ | 2 |
| Matriks | susunan bilangan berbentuk persegi panjang (baris dan kolom) | 3–7, 9–10 |
| Sistem persamaan linier | beberapa persamaan linier yang harus dipenuhi bersamaan | 11–12 |
| Ruang vektor | himpunan vektor yang "tertutup" terhadap penjumlahan dan perkalian skalar | 13–14 |
| Transformasi vektor linier | fungsi yang memetakan vektor ke vektor dan mempertahankan sifat linier | 15 |

Kelima objek ini saling terkait. Sebuah SPL dapat ditulis ringkas sebagai persamaan matriks $A\mathbf{x} = \mathbf{b}$; kolom-kolom matriks adalah vektor; dan setiap matriks $m\times n$ dapat dipandang sebagai transformasi linier dari $\mathbb{R}^n$ ke $\mathbb{R}^m$.

## 1.2 Dari masalah nyata ke bentuk matriks

::: contoh
**Masalah harga.** Dua apel dan tiga jeruk berharga Rp19.000, sedangkan empat apel dan satu jeruk berharga Rp23.000. Misalkan harga satu apel $a$ dan satu jeruk $j$ (dalam rupiah). Diperoleh SPL
$$2a + 3j = 19000, \qquad 4a + j = 23000.$$
Bentuk matriksnya:
$$\begin{bmatrix} 2 & 3\\ 4 & 1\end{bmatrix}\begin{bmatrix} a\\ j\end{bmatrix} = \begin{bmatrix} 19000\\ 23000\end{bmatrix}.$$
Matriks kiri disebut **matriks koefisien**, $\begin{bmatrix} a\\ j\end{bmatrix}$ **vektor variabel**, dan ruas kanan **vektor konstanta**. Penyelesaiannya $a = 5000$, $j = 3000$ (cek: $2(5000) + 3(3000) = 19000$ dan $4(5000) + 3000 = 23000$).
:::

## 1.3 Aljabar linier di informatika

- **Pengolahan citra.** Citra *grayscale* adalah matriks intensitas piksel 0–255. Membuat citra negatif berarti mengganti setiap elemen $p$ dengan $255 - p$:
$$P = \begin{bmatrix}10 & 200 & \phantom{0}35 \\ \phantom{0}0 & 128 & 255 \\ 90 & \phantom{0}60 & \phantom{0}30\end{bmatrix}, \qquad 255 - P = \begin{bmatrix}245 & \phantom{0}55 & 220 \\ 255 & 127 & \phantom{00}0 \\ 165 & 195 & 225\end{bmatrix}$$
- **Grafika komputer dan game.** Memutar, memperbesar, dan menggeser objek 2D/3D dilakukan dengan mengalikan matriks transformasi dengan vektor koordinat. Rotasi $90^\circ$ berlawanan arah jarum jam memetakan titik $(3, 1)$ ke $(\mathord{-}1, 3)$:
$$\begin{bmatrix}0 & \mathord{-}1 \\ 1 & \phantom{-}0\end{bmatrix}\begin{bmatrix}3 \\ 1\end{bmatrix} = \begin{bmatrix}\mathord{-}1 \\ \phantom{-}3\end{bmatrix}$$
- **Kecerdasan buatan.** Data latih disimpan sebagai matriks (baris = sampel, kolom = fitur). Jaringan syaraf tiruan (referensi RPS: Siang, 2005) pada dasarnya adalah rangkaian perkalian matriks bobot dengan vektor masukan. Logika fuzzy (Naba, 2009) juga memakai operasi matriks relasi.
- **Kriptografi.** *Hill cipher* menyandikan teks dengan mengalikan vektor huruf dengan matriks kunci; dekripsi memerlukan matriks invers.
- **Mesin pencari dan jaringan.** Graf (jaringan pertemanan, tautan halaman web) dinyatakan sebagai matriks ketetanggaan; peringkat halaman dihitung dengan operasi matriks.

::: ringkasan
- Aljabar linier mempelajari vektor, matriks, SPL, ruang vektor, dan transformasi linier.
- "Linier" berarti variabel berpangkat satu, hanya dijumlahkan dan dikalikan konstanta.
- Banyak masalah informatika (citra, grafika, AI, kriptografi) dimodelkan dengan matriks dan vektor.
:::

::: latihan
1. Sebutkan lima pokok bahasan Aljabar Linier menurut RPS dan jelaskan masing-masing dalam satu kalimat.
2. Manakah yang merupakan persamaan linier? (a) $2x - 7y = 3$; (b) $x^2 + y = 1$; (c) $xy = 4$; (d) $\tfrac12 x_1 - x_2 + 5x_3 = 0$.
3. Tiga buku dan dua pulpen berharga Rp40.000, satu buku dan empat pulpen berharga Rp30.000. Tuliskan SPL-nya dan bentuk matriks $A\mathbf{x} = \mathbf{b}$ (tidak perlu diselesaikan).
4. Sebutkan tiga penerapan aljabar linier di bidang informatika selain yang dibahas di atas atau jelaskan salah satunya lebih rinci.
:::

# Sesi 2: Vektor

::: ringkasan
**Tujuan belajar (RPS).** Menjelaskan pengertian vektor; menyatakan vektor secara ilmu ukur (geometris); menghitung hasil operasi dua vektor atau lebih; menjelaskan vektor di ruang berdimensi satu, dua, tiga, dan $n$; menyatakan vektor dalam susunan koordinat.
:::

## 2.1 Skalar dan vektor

**Skalar** adalah besaran yang cukup dinyatakan dengan satu bilangan (besar saja), misalnya suhu $30^\circ$C, massa 5 kg, atau nilai ujian 80. **Vektor** adalah besaran yang memiliki **besar (panjang) dan arah**, misalnya perpindahan "5 km ke timur laut", kecepatan, atau gaya.

**Secara ilmu ukur (geometris)**, vektor digambarkan sebagai **ruas garis berarah** (anak panah). Pangkal anak panah disebut **titik pangkal**, ujungnya **titik ujung**. Vektor dari titik $P$ ke titik $Q$ ditulis $\overrightarrow{PQ}$. Panjang anak panah menyatakan besar vektor, arah panah menyatakan arah vektor.

- Dua vektor **sama** jika panjang dan arahnya sama, walaupun letaknya berbeda (vektor dapat digeser sejajar).
- **Vektor negatif** $-\vec{u}$ memiliki panjang sama dengan $\vec{u}$ tetapi arahnya berlawanan.
- **Vektor nol** $\vec{0}$ memiliki panjang 0 dan arahnya sembarang.

## 2.2 Vektor dalam koordinat (dimensi 1, 2, 3, dan $n$)

Jika pangkal vektor diletakkan di titik asal $O$, vektor cukup dinyatakan dengan koordinat ujungnya. Vektor seperti ini disebut **vektor posisi**.

| Ruang | Bentuk vektor | Contoh | Gambaran |
|----|---------|------|---------|
| $\mathbb{R}^1$ (garis) | $(u_1)$ | $(\mathord{-}3)$ | panah di garis bilangan |
| $\mathbb{R}^2$ (bidang) | $(u_1, u_2) = u_1\mathbf{i} + u_2\mathbf{j}$ | $(3, 1)$ | panah di bidang $xy$ |
| $\mathbb{R}^3$ (ruang) | $(u_1, u_2, u_3) = u_1\mathbf{i} + u_2\mathbf{j} + u_3\mathbf{k}$ | $(2, \mathord{-}3, 1)$ | panah di ruang $xyz$ |
| $\mathbb{R}^n$ | $(u_1, u_2, \dots, u_n)$ | $(1, 0, \mathord{-}2, 3, 1)$ | tidak dapat digambar untuk $n > 3$, tetapi operasinya sama |

Di sini $\mathbf{i} = (1, 0, 0)$, $\mathbf{j} = (0, 1, 0)$, $\mathbf{k} = (0, 0, 1)$ adalah **vektor satuan baku** searah sumbu $x$, $y$, $z$. Bilangan $u_1, u_2, \dots$ disebut **komponen** vektor. Vektor juga dapat ditulis tegak sebagai **vektor kolom** $\begin{bmatrix}u_1\\ u_2\\ u_3\end{bmatrix}$ atau mendatar sebagai **vektor baris** $\begin{bmatrix}u_1 & u_2 & u_3\end{bmatrix}$; ini menjadi jembatan ke matriks di sesi 3.

**Vektor antara dua titik.** Jika $P(p_1, p_2, p_3)$ dan $Q(q_1, q_2, q_3)$, maka
$$\overrightarrow{PQ} = (q_1 - p_1,\; q_2 - p_2,\; q_3 - p_3) \qquad(\text{ujung dikurangi pangkal}).$$

::: contoh
$P(1, \mathord{-}2, 3)$ dan $Q(4, 2, \mathord{-}1)$. Maka $\overrightarrow{PQ} = (4 - 1,\; 2 - (\mathord{-}2),\; \mathord{-}1 - 3) = (3, 4, \mathord{-}4)$ dan panjangnya $\|\overrightarrow{PQ}\| = \sqrt{3^2 + 4^2 + (\mathord{-}4)^2} = \sqrt{41}$.
:::

Vektor di $\mathbb{R}^n$ dengan $n$ besar sangat umum di informatika: data seorang mahasiswa (nilai sikap, tugas, UTS, UAS) adalah vektor di $\mathbb{R}^4$; citra berukuran $28\times 28$ piksel dapat dipandang sebagai vektor di $\mathbb{R}^{784}$.

## 2.3 Operasi pada vektor

Misalkan $\vec{u} = (u_1, \dots, u_n)$, $\vec{v} = (v_1, \dots, v_n)$, dan $k$ skalar.

| Operasi | Rumus | Makna geometris |
|----|----------|--------|
| Penjumlahan | $\vec{u} + \vec{v} = (u_1 + v_1, \dots, u_n + v_n)$ | aturan segitiga/jajargenjang |
| Pengurangan | $\vec{u} - \vec{v} = \vec{u} + (\mathord{-}\vec{v})$ | vektor dari ujung $\vec v$ ke ujung $\vec u$ |
| Perkalian skalar | $k\vec{u} = (ku_1, \dots, ku_n)$ | panjang dikali $|k|$; arah dibalik jika $k < 0$ |
| Panjang (norma) | $\|\vec{u}\| = \sqrt{u_1^2 + \dots + u_n^2}$ | panjang anak panah |
| Hasil kali titik | $\vec{u}\cdot\vec{v} = u_1v_1 + \dots + u_nv_n$ | $\|\vec u\|\,\|\vec v\|\cos\theta$ |

Penjumlahan dan pengurangan hanya terdefinisi untuk vektor **berdimensi sama**.

<figure>
<svg width="330" height="235" viewBox="0 0 330 235" xmlns="http://www.w3.org/2000/svg" font-family="Liberation Sans" font-size="12">
<defs><marker id="ah" markerWidth="8" markerHeight="8" refX="7" refY="4" orient="auto"><path d="M0,0 L8,4 L0,8 z" fill="context-stroke"/></marker>
<marker id="ab" markerWidth="8" markerHeight="8" refX="7" refY="4" orient="auto"><path d="M0,0 L8,4 L0,8 z" fill="#12355b"/></marker>
<marker id="ar" markerWidth="8" markerHeight="8" refX="7" refY="4" orient="auto"><path d="M0,0 L8,4 L0,8 z" fill="#b03030"/></marker>
<marker id="ag" markerWidth="8" markerHeight="8" refX="7" refY="4" orient="auto"><path d="M0,0 L8,4 L0,8 z" fill="#23753a"/></marker></defs>
<g stroke="#dde3ea" stroke-width="1">
<line x1="40" y1="40" x2="40" y2="200"/><line x1="80" y1="40" x2="80" y2="200"/><line x1="120" y1="40" x2="120" y2="200"/><line x1="160" y1="40" x2="160" y2="200"/><line x1="200" y1="40" x2="200" y2="200"/><line x1="240" y1="40" x2="240" y2="200"/>
<line x1="40" y1="200" x2="280" y2="200"/><line x1="40" y1="160" x2="280" y2="160"/><line x1="40" y1="120" x2="280" y2="120"/><line x1="40" y1="80" x2="280" y2="80"/><line x1="40" y1="40" x2="280" y2="40"/></g>
<line x1="40" y1="200" x2="290" y2="200" stroke="#555" stroke-width="1.2"/><line x1="40" y1="210" x2="40" y2="30" stroke="#555" stroke-width="1.2"/>
<text x="292" y="204">x</text><text x="36" y="26">y</text>
<text x="76" y="216">1</text><text x="116" y="216">2</text><text x="156" y="216">3</text><text x="196" y="216">4</text><text x="236" y="216">5</text>
<text x="28" y="164">1</text><text x="28" y="124">2</text><text x="28" y="84">3</text>
<line x1="40" y1="200" x2="158" y2="160.7" stroke="#12355b" stroke-width="2.2" marker-end="url(#ab)"/>
<line x1="40" y1="200" x2="79" y2="122" stroke="#b03030" stroke-width="2.2" marker-end="url(#ar)"/>
<line x1="160" y1="160" x2="199" y2="82" stroke="#b03030" stroke-width="1.6" stroke-dasharray="5,4" marker-end="url(#ar)"/>
<line x1="40" y1="200" x2="198" y2="81.5" stroke="#23753a" stroke-width="2.4" marker-end="url(#ag)"/>
<text x="110" y="196" fill="#12355b" font-weight="bold">u = (3, 1)</text>
<text x="44" y="112" fill="#b03030" font-weight="bold">v = (1, 2)</text>
<text x="182" y="126" fill="#b03030">v (digeser)</text>
<text x="206" y="78" fill="#23753a" font-weight="bold">u + v = (4, 3)</text>
</svg>
<figcaption>Gambar 2. Penjumlahan vektor dengan aturan segitiga: pangkal v diletakkan di ujung u.</figcaption>
</figure>

::: contoh
**Operasi di $\mathbb{R}^3$.** Diberikan $\vec{a} = (2, \mathord{-}3, 1)$ dan $\vec{b} = (\mathord{-}1, 2, 4)$.

- $\vec a + \vec b = (2 + (\mathord{-}1),\; \mathord{-}3 + 2,\; 1 + 4) = (1, \mathord{-}1, 5)$
- $\vec a - \vec b = (2 - (\mathord{-}1),\; \mathord{-}3 - 2,\; 1 - 4) = (3, \mathord{-}5, \mathord{-}3)$
- $3\vec a - 2\vec b = (6, \mathord{-}9, 3) - (\mathord{-}2, 4, 8) = (6 + 2,\; \mathord{-}9 - 4,\; 3 - 8) = (8, \mathord{-}13, \mathord{-}5)$
- $\|\vec a\| = \sqrt{2^2 + (\mathord{-}3)^2 + 1^2} = \sqrt{14}$, $\;\|\vec b\| = \sqrt{(\mathord{-}1)^2 + 2^2 + 4^2} = \sqrt{21}$
- $\vec a\cdot\vec b = (2)(\mathord{-}1) + (\mathord{-}3)(2) + (1)(4) = \mathord{-}2 - 6 + 4 = \mathord{-}4$
- Sudut: $\cos\theta = \dfrac{\vec a\cdot\vec b}{\|\vec a\|\,\|\vec b\|} = \dfrac{-4}{\sqrt{14}\sqrt{21}} \approx$ −0,2333, sehingga $\theta \approx$ 103,5$^\circ$ (tumpul, karena hasil kali titik negatif).
:::

**Vektor satuan** adalah vektor dengan panjang 1. Vektor satuan searah $\vec u \neq \vec 0$ diperoleh dengan membagi $\vec u$ dengan panjangnya: $\hat{u} = \dfrac{\vec u}{\|\vec u\|}$. Contoh: $\vec u = (2, \mathord{-}1, 2)$ memiliki panjang $\sqrt{4 + 1 + 4} = 3$, maka $\hat u = \left(\tfrac23, \mathord{-}\tfrac13, \tfrac23\right)$.

**Ortogonal (tegak lurus).** Dua vektor tak-nol tegak lurus jika dan hanya jika hasil kali titiknya nol. Contoh: $(1, 2, \mathord{-}1)\cdot(3, \mathord{-}1, 1) = 3 - 2 - 1 = 0$, jadi keduanya tegak lurus.

**Hasil kali silang** (khusus $\mathbb{R}^3$) menghasilkan vektor yang tegak lurus terhadap kedua vektor asal:
$$\vec a\times\vec b = (a_2b_3 - a_3b_2,\;\; a_3b_1 - a_1b_3,\;\; a_1b_2 - a_2b_1).$$
Untuk $\vec a = (2, \mathord{-}3, 1)$, $\vec b = (\mathord{-}1, 2, 4)$:
$$\vec a\times\vec b = \big((\mathord{-}3)(4) - (1)(2),\;\; (1)(\mathord{-}1) - (2)(4),\;\; (2)(2) - (\mathord{-}3)(\mathord{-}1)\big) = (\mathord{-}14, \mathord{-}9, 1).$$
Cek: $\vec a\cdot(\vec a\times\vec b) = \mathord{-}28 + 27 + 1 = 0$. Rumus ini nanti dapat diingat dengan bantuan determinan (sesi 7).

## 2.4 Sifat-sifat operasi vektor

Untuk vektor $\vec u, \vec v, \vec w$ di $\mathbb{R}^n$ dan skalar $k, l$:

1. $\vec u + \vec v = \vec v + \vec u$ (komutatif) dan $(\vec u + \vec v) + \vec w = \vec u + (\vec v + \vec w)$ (asosiatif)
2. $\vec u + \vec 0 = \vec u$ dan $\vec u + (\mathord{-}\vec u) = \vec 0$
3. $k(\vec u + \vec v) = k\vec u + k\vec v$ dan $(k + l)\vec u = k\vec u + l\vec u$ (distributif)
4. $k(l\vec u) = (kl)\vec u$ dan $1\vec u = \vec u$
5. $\vec u\cdot\vec v = \vec v\cdot\vec u$, $\;\vec u\cdot(\vec v + \vec w) = \vec u\cdot\vec v + \vec u\cdot\vec w$, $\;\vec u\cdot\vec u = \|\vec u\|^2 \ge 0$

Sifat 1–4 adalah "aturan main" yang kelak (sesi 13) dijadikan definisi **ruang vektor**.

::: contoh
**Vektor di $\mathbb{R}^5$.** $\vec x = (1, 0, \mathord{-}2, 3, 1)$, $\vec y = (2, \mathord{-}1, 1, 0, 4)$.
$\vec x + \vec y = (3, \mathord{-}1, \mathord{-}1, 3, 5)$; $\;\vec x\cdot\vec y = 2 + 0 - 2 + 0 + 4 = 4$; $\;\|\vec x\| = \sqrt{1 + 0 + 4 + 9 + 1} = \sqrt{15}$.
:::

::: contoh
**Penerapan: nilai akhir sebagai hasil kali titik.** Bobot penilaian (sikap, tugas, UTS, UAS) = $\vec w = (\text{0,1};\ \text{0,3};\ \text{0,3};\ \text{0,3})$. Nilai seorang mahasiswa $\vec n = (80, 75, 70, 85)$. Nilai akhir:
$$\vec w\cdot\vec n = \text{0,1}(80) + \text{0,3}(75) + \text{0,3}(70) + \text{0,3}(85) = 8 + \text{22,5} + 21 + \text{25,5} = 77,$$
yang menurut rubrik RPS bernilai huruf A$-$.
:::

::: peringatan
- Menjumlahkan vektor berbeda dimensi, misalnya $(1, 2) + (3, 4, 5)$: **tidak terdefinisi**.
- Menghitung panjang $\sqrt{(\mathord{-}3)^2}$ sebagai $-3$; panjang tidak pernah negatif.
- Membalik urutan saat mencari $\overrightarrow{PQ}$: yang benar $Q - P$ (ujung dikurangi pangkal).
- Menganggap hasil kali titik menghasilkan vektor. Hasil kali **titik** menghasilkan **skalar**; hasil kali **silang** menghasilkan **vektor**.
:::

::: ringkasan
- Vektor = besar + arah; geometris: anak panah; aljabar: daftar komponen $(u_1, \dots, u_n)$.
- $\overrightarrow{PQ} = Q - P$; $\|\vec u\| = \sqrt{\sum u_i^2}$; $\hat u = \vec u/\|\vec u\|$.
- Operasi komponen demi komponen: $\vec u \pm \vec v$, $k\vec u$. Hasil kali titik $\sum u_iv_i$ (skalar), nol berarti tegak lurus.
- Hasil kali silang di $\mathbb{R}^3$ memberi vektor yang tegak lurus kedua vektor.
:::

::: latihan
1. Diberikan $\vec u = (1, \mathord{-}3, 2)$ dan $\vec v = (4, 0, \mathord{-}1)$. Hitung $\vec u + \vec v$, $2\vec u - 3\vec v$, $\vec u\cdot\vec v$, dan $\|\vec u\|$.
2. $P(2, \mathord{-}1, 0)$ dan $Q(5, 3, \mathord{-}12)$. Tentukan $\overrightarrow{PQ}$, panjangnya, dan vektor satuan searah $\overrightarrow{PQ}$.
3. Tentukan $k$ agar $(k, 2, \mathord{-}1)$ tegak lurus $(3, k, 4)$.
4. Hitung $(1, 2, 0)\times(0, 1, 3)$.
5. Tentukan sudut antara $(1, 1)$ dan $(1, 0)$.
6. Jelaskan perbedaan skalar dan vektor, lalu berikan satu contoh vektor di $\mathbb{R}^4$ dari kehidupan sehari-hari.
:::

# Sesi 3: Definisi dan Operasi Matriks

::: ringkasan
**Tujuan belajar (RPS).** Menjelaskan pengertian matriks; membuat bentuk matriks dari vektor; menetapkan kesamaan dua matriks; melakukan penjumlahan, perkalian skalar, dan perkalian matriks; menyebutkan hukum-hukum operasi matriks; menentukan transpos dan menyebutkan sifat-sifatnya (contoh dengan ukuran paling besar $3\times 3$).
:::

## 3.1 Pengertian matriks

**Matriks** adalah susunan bilangan berbentuk persegi panjang yang diatur dalam **baris** (mendatar) dan **kolom** (tegak), diapit kurung siku (atau kurung biasa). Bilangan di dalamnya disebut **elemen** (entri). Matriks dengan $m$ baris dan $n$ kolom dikatakan berukuran atau ber**ordo** $m\times n$ (dibaca "$m$ kali $n$"):
$$A = [a_{ij}]_{m\times n} = \begin{bmatrix} a_{11} & a_{12} & \cdots & a_{1n}\\ a_{21} & a_{22} & \cdots & a_{2n}\\ \vdots & \vdots & \ddots & \vdots\\ a_{m1} & a_{m2} & \cdots & a_{mn}\end{bmatrix}$$

Indeks pertama selalu **baris**, indeks kedua selalu **kolom**.

::: contoh
$A = \begin{bmatrix} 2 & -1 & 0\\ 3 & 4 & -5\end{bmatrix}$ berordo $2\times 3$ (2 baris, 3 kolom, 6 elemen).
Elemen: $a_{11} = 2$, $a_{12} = \mathord{-}1$, $a_{13} = 0$, $a_{21} = 3$, $a_{22} = 4$, $a_{23} = \mathord{-}5$.
Baris ke-2 adalah $\begin{bmatrix}3 & 4 & -5\end{bmatrix}$; kolom ke-3 adalah $\begin{bmatrix}0\\ -5\end{bmatrix}$.
:::

**Matriks dari vektor.** Vektor baris adalah matriks $1\times n$, vektor kolom adalah matriks $n\times 1$. Sebaliknya, beberapa vektor berdimensi sama dapat disusun menjadi matriks: vektor $\vec u_1 = (1, 2, 0)$, $\vec u_2 = (\mathord{-}1, 3, 4)$ sebagai baris menghasilkan $\begin{bmatrix}1 & 2 & 0\\ -1 & 3 & 4\end{bmatrix}$ ($2\times 3$), dan sebagai kolom menghasilkan $\begin{bmatrix}1 & -1\\ 2 & 3\\ 0 & 4\end{bmatrix}$ ($3\times 2$). Tabel data (misalnya jumlah barang terjual per hari) juga langsung dapat ditulis sebagai matriks.

## 3.2 Kesamaan dua matriks

Dua matriks $A = [a_{ij}]$ dan $B = [b_{ij}]$ **sama** ($A = B$) jika dan hanya jika (1) ordonya sama dan (2) semua elemen yang seletak sama: $a_{ij} = b_{ij}$ untuk setiap $i, j$.

::: contoh
Tentukan $x$ dan $y$ jika $\begin{bmatrix} x + y & 3\\ -1 & 2x - y\end{bmatrix} = \begin{bmatrix} 5 & 3\\ -1 & 4\end{bmatrix}$.

Elemen seletak disamakan: $x + y = 5$ dan $2x - y = 4$ (elemen lain sudah sama). Jumlahkan kedua persamaan: $3x = 9$, jadi $x = 3$ dan $y = 5 - 3 = 2$.
:::

Matriks $\begin{bmatrix}1 & 2\end{bmatrix}$ dan $\begin{bmatrix}1\\ 2\end{bmatrix}$ **tidak sama** walaupun elemennya sama, karena ordonya berbeda ($1\times 2$ dan $2\times 1$).

## 3.3 Penjumlahan dan pengurangan

Jika $A$ dan $B$ **berordo sama**, maka $A + B = [a_{ij} + b_{ij}]$ dan $A - B = [a_{ij} - b_{ij}]$: elemen seletak dijumlahkan/dikurangkan. Matriks berordo berbeda **tidak dapat** dijumlahkan.

::: contoh
$A = \begin{bmatrix} 1 & -2 & 3\\ 0 & 4 & -1\end{bmatrix}$, $B = \begin{bmatrix} -3 & 5 & 2\\ 6 & -2 & 1\end{bmatrix}$.
$$A + B = \begin{bmatrix}1 & \mathord{-}2 & \phantom{-}3 \\ 0 & \phantom{-}4 & \mathord{-}1\end{bmatrix} + \begin{bmatrix}\mathord{-}3 & \phantom{-}5 & 2 \\ \phantom{-}6 & \mathord{-}2 & 1\end{bmatrix} = \begin{bmatrix}1+(\mathord{-}3) & -2+5 & 3+2 \\ 0+6 & 4+(\mathord{-}2) & -1+1\end{bmatrix} = \begin{bmatrix}\mathord{-}2 & 3 & 5 \\ \phantom{-}6 & 2 & 0\end{bmatrix}$$
$$A - B = \begin{bmatrix}1-(\mathord{-}3) & -2-5 & 3-2 \\ 0-6 & 4-(\mathord{-}2) & -1-1\end{bmatrix} = \begin{bmatrix}\phantom{-}4 & \mathord{-}7 & \phantom{-}1 \\ \mathord{-}6 & \phantom{-}6 & \mathord{-}2\end{bmatrix}$$
:::

## 3.4 Perkalian skalar

Untuk skalar (bilangan) $k$: $kA = [k\,a_{ij}]$, yaitu **setiap** elemen dikalikan $k$. Khususnya $(\mathord{-}1)A = \mathord{-}A$, dan $A - B = A + (\mathord{-}B)$.

::: contoh
Dengan $A$ dan $B$ di atas:
$$3A - 2B = \begin{bmatrix}3 & \phantom{0}\mathord{-}6 & \phantom{-}9 \\ 0 & \phantom{-}12 & \mathord{-}3\end{bmatrix} - \begin{bmatrix}\phantom{0}\mathord{-}6 & \phantom{-}10 & 4 \\ \phantom{-}12 & \phantom{0}\mathord{-}4 & 2\end{bmatrix} = \begin{bmatrix}\phantom{-0}9 & \mathord{-}16 & \phantom{-}5 \\ \mathord{-}12 & \phantom{-}16 & \mathord{-}5\end{bmatrix}$$
:::

## 3.5 Perkalian dua matriks

**Syarat:** $AB$ terdefinisi jika **banyak kolom $A$ = banyak baris $B$**. Jika $A$ berordo $m\times n$ dan $B$ berordo $n\times p$, hasilnya berordo $m\times p$:
$$A_{m\times \underline{n}}\; B_{\underline{n}\times p} = C_{m\times p}, \qquad c_{ij} = \sum_{k=1}^{n} a_{ik}b_{kj} = a_{i1}b_{1j} + a_{i2}b_{2j} + \cdots + a_{in}b_{nj}.$$

Cara mengingat: **elemen $c_{ij}$ = baris ke-$i$ dari $A$ "dikali titik" dengan kolom ke-$j$ dari $B$** (kalikan pasangan elemen yang seurutan, lalu jumlahkan).

```dot "Gambar 3. Elemen c₂₁ diperoleh dari baris 2 matriks P dan kolom 1 matriks Q"
digraph G {
  rankdir=LR; size="6.2,1.6"; node [fontname="Liberation Sans", fontsize=11];
  b [shape=box, style="rounded,filled", fillcolor="#e6edf5", label="baris 2 dari P\n(3, 0, 2)"];
  k [shape=box, style="rounded,filled", fillcolor="#f0f9f1", label="kolom 1 dari Q\n(2, -1, 4)"];
  x [shape=ellipse, label="3·2 + 0·(-1) + 2·4"];
  c [shape=box, style="rounded,filled", fillcolor="#fff8e6", label="c₂₁ = 14"];
  b -> x; k -> x; x -> c;
}
```

::: contoh
**Ordo $2\times 3$ dikali $3\times 2$.** $P = \begin{bmatrix}1 & 2 & -1\\ 3 & 0 & 2\end{bmatrix}$, $Q = \begin{bmatrix}2 & 1\\ -1 & 3\\ 4 & 0\end{bmatrix}$. Syarat terpenuhi (kolom $P$ = 3 = baris $Q$), hasil berordo $2\times 2$:
$$PQ = \begin{bmatrix}1 & 2 & \mathord{-}1 \\ 3 & 0 & \phantom{-}2\end{bmatrix}\begin{bmatrix}\phantom{-}2 & 1 \\ \mathord{-}1 & 3 \\ \phantom{-}4 & 0\end{bmatrix} = \begin{bmatrix}1\cdot 2 + 2\cdot (\mathord{-}1) + (\mathord{-}1)\cdot 4 & 1\cdot 1 + 2\cdot 3 + (\mathord{-}1)\cdot 0 \\ 3\cdot 2 + 0\cdot (\mathord{-}1) + 2\cdot 4 & 3\cdot 1 + 0\cdot 3 + 2\cdot 0\end{bmatrix} = \begin{bmatrix}\phantom{0}\mathord{-}4 & 7 \\ \phantom{-}14 & 3\end{bmatrix}$$

Sebaliknya $QP$ berordo $(3\times 2)(2\times 3) = 3\times 3$. Elemen-elemennya:

| Kolom 1 | Kolom 2 | Kolom 3 |
|---|---|---|
| $d_{11} = 2\cdot 1 + 1\cdot 3 = 5$ | $d_{12} = 2\cdot 2 + 1\cdot 0 = 4$ | $d_{13} = 2\cdot (\mathord{-}1) + 1\cdot 2 = 0$ |
| $d_{21} = (\mathord{-}1)\cdot 1 + 3\cdot 3 = 8$ | $d_{22} = (\mathord{-}1)\cdot 2 + 3\cdot 0 = \mathord{-}2$ | $d_{23} = (\mathord{-}1)\cdot (\mathord{-}1) + 3\cdot 2 = 7$ |
| $d_{31} = 4\cdot 1 + 0\cdot 3 = 4$ | $d_{32} = 4\cdot 2 + 0\cdot 0 = 8$ | $d_{33} = 4\cdot (\mathord{-}1) + 0\cdot 2 = \mathord{-}4$ |

$$QP = \begin{bmatrix}5 & \phantom{-}4 & \phantom{-}0 \\ 8 & \mathord{-}2 & \phantom{-}7 \\ 4 & \phantom{-}8 & \mathord{-}4\end{bmatrix}$$

Jelas $PQ \neq QP$ (bahkan ordonya berbeda).
:::

::: contoh
**Ordo $3\times 3$ dikali $3\times 3$.**
$$A = \begin{bmatrix}\phantom{-}1 & 2 & \mathord{-}1 \\ \phantom{-}0 & 3 & \phantom{-}2 \\ \mathord{-}2 & 1 & \phantom{-}4\end{bmatrix}, \qquad B = \begin{bmatrix}\phantom{-}2 & \phantom{-}0 & 1 \\ \mathord{-}1 & \phantom{-}3 & 2 \\ \phantom{-}1 & \mathord{-}2 & 0\end{bmatrix}$$

| Kolom 1 | Kolom 2 | Kolom 3 |
|---|---|---|
| $c_{11} = 1\cdot 2 + 2\cdot (\mathord{-}1) + (\mathord{-}1)\cdot 1 = \mathord{-}1$ | $c_{12} = 1\cdot 0 + 2\cdot 3 + (\mathord{-}1)\cdot (\mathord{-}2) = 8$ | $c_{13} = 1\cdot 1 + 2\cdot 2 + (\mathord{-}1)\cdot 0 = 5$ |
| $c_{21} = 0\cdot 2 + 3\cdot (\mathord{-}1) + 2\cdot 1 = \mathord{-}1$ | $c_{22} = 0\cdot 0 + 3\cdot 3 + 2\cdot (\mathord{-}2) = 5$ | $c_{23} = 0\cdot 1 + 3\cdot 2 + 2\cdot 0 = 6$ |
| $c_{31} = (\mathord{-}2)\cdot 2 + 1\cdot (\mathord{-}1) + 4\cdot 1 = \mathord{-}1$ | $c_{32} = (\mathord{-}2)\cdot 0 + 1\cdot 3 + 4\cdot (\mathord{-}2) = \mathord{-}5$ | $c_{33} = (\mathord{-}2)\cdot 1 + 1\cdot 2 + 4\cdot 0 = 0$ |

$$AB = \begin{bmatrix}\mathord{-}1 & \phantom{-}8 & 5 \\ \mathord{-}1 & \phantom{-}5 & 6 \\ \mathord{-}1 & \mathord{-}5 & 0\end{bmatrix}$$
:::

## 3.6 Hukum-hukum operasi matriks

Untuk matriks $A, B, C$ yang ordonya sesuai dan skalar $k, l$ berlaku:

| No | Hukum | Rumus |
|-|---------|--------------|
| 1 | Komutatif penjumlahan | $A + B = B + A$ |
| 2 | Asosiatif penjumlahan | $(A + B) + C = A + (B + C)$ |
| 3 | Identitas dan lawan | $A + O = A$, $\;A + (\mathord{-}A) = O$ |
| 4 | Distributif skalar | $k(A + B) = kA + kB$, $\;(k + l)A = kA + lA$, $\;k(lA) = (kl)A$ |
| 5 | Asosiatif perkalian | $(AB)C = A(BC)$ |
| 6 | Distributif perkalian | $A(B + C) = AB + AC$, $\;(A + B)C = AC + BC$ |
| 7 | Skalar dan perkalian | $k(AB) = (kA)B = A(kB)$ |
| 8 | Identitas perkalian | $AI = IA = A$ ($I$ matriks identitas, sesi 4) |

Yang **tidak berlaku umum** pada matriks (berbeda dengan bilangan real):

- **Tidak komutatif:** umumnya $AB \neq BA$. Jika kebetulan $AB = BA$, dikatakan $A$ dan $B$ *komutatif*.
- $AB = O$ **tidak** berarti $A = O$ atau $B = O$.
- $AB = AC$ **tidak** berarti $B = C$ (tidak boleh "mencoret" $A$).
- Akibat sifat tidak komutatif: $(A + B)^2 = A^2 + AB + BA + B^2$ (bukan $A^2 + 2AB + B^2$) dan $(A + B)(A - B) = A^2 - AB + BA - B^2$ (bukan $A^2 - B^2$).

::: contoh
**Pembuktian dengan angka bahwa $AB \neq BA$ dan uraian $(A+B)(A-B)$.**
$$A = \begin{bmatrix}2 & 1 \\ 0 & 3\end{bmatrix}, \qquad B = \begin{bmatrix}1 & \mathord{-}1 \\ 2 & \phantom{-}0\end{bmatrix}$$
$$AB = \begin{bmatrix}4 & \mathord{-}2 \\ 6 & \phantom{-}0\end{bmatrix} \quad\text{tetapi}\quad BA = \begin{bmatrix}2 & \mathord{-}2 \\ 4 & \phantom{-}2\end{bmatrix}$$
Sekarang hitung $(A + B)(A - B) - (A - B)(A + B)$ langkah demi langkah.

*Langkah 1: jumlah dan selisih.*
$$A + B = \begin{bmatrix}3 & 0 \\ 2 & 3\end{bmatrix}, \qquad A - B = \begin{bmatrix}\phantom{-}1 & 2 \\ \mathord{-}2 & 3\end{bmatrix}$$
*Langkah 2: kedua hasil kali.*
$$(A+B)(A-B) = \begin{bmatrix}3 & 0 \\ 2 & 3\end{bmatrix}\begin{bmatrix}\phantom{-}1 & 2 \\ \mathord{-}2 & 3\end{bmatrix} = \begin{bmatrix}3\cdot 1 + 0\cdot (\mathord{-}2) & 3\cdot 2 + 0\cdot 3 \\ 2\cdot 1 + 3\cdot (\mathord{-}2) & 2\cdot 2 + 3\cdot 3\end{bmatrix} = \begin{bmatrix}\phantom{-}3 & \phantom{0}6 \\ \mathord{-}4 & 13\end{bmatrix}$$
$$(A-B)(A+B) = \begin{bmatrix}\phantom{-}1 & 2 \\ \mathord{-}2 & 3\end{bmatrix}\begin{bmatrix}3 & 0 \\ 2 & 3\end{bmatrix} = \begin{bmatrix}1\cdot 3 + 2\cdot 2 & 1\cdot 0 + 2\cdot 3 \\ (\mathord{-}2)\cdot 3 + 3\cdot 2 & (\mathord{-}2)\cdot 0 + 3\cdot 3\end{bmatrix} = \begin{bmatrix}7 & 6 \\ 0 & 9\end{bmatrix}$$
*Langkah 3: selisihnya.*
$$(A+B)(A-B) - (A-B)(A+B) = \begin{bmatrix}\phantom{-}3 & \phantom{0}6 \\ \mathord{-}4 & 13\end{bmatrix} - \begin{bmatrix}7 & 6 \\ 0 & 9\end{bmatrix} = \begin{bmatrix}\mathord{-}4 & 0 \\ \mathord{-}4 & 4\end{bmatrix}$$
*Cek dengan aljabar.* $(A+B)(A-B) = A^2 - AB + BA - B^2$ dan $(A-B)(A+B) = A^2 + AB - BA - B^2$, sehingga selisihnya $= 2(BA - AB)$:
$$AB = \begin{bmatrix}4 & \mathord{-}2 \\ 6 & \phantom{-}0\end{bmatrix}, \quad BA = \begin{bmatrix}2 & \mathord{-}2 \\ 4 & \phantom{-}2\end{bmatrix}, \quad 2(BA - AB) = 2\begin{bmatrix}\mathord{-}2 & 0 \\ \mathord{-}2 & 2\end{bmatrix} = \begin{bmatrix}\mathord{-}4 & 0 \\ \mathord{-}4 & 4\end{bmatrix}$$
Hasilnya cocok. Perhatikan pula bahwa
$$A^2 - B^2 = \begin{bmatrix}4 & 5 \\ 0 & 9\end{bmatrix} - \begin{bmatrix}\mathord{-}1 & \mathord{-}1 \\ \phantom{-}2 & \mathord{-}2\end{bmatrix} = \begin{bmatrix}\phantom{-}5 & \phantom{0}6 \\ \mathord{-}2 & 11\end{bmatrix} \neq (A+B)(A-B)$$
Kesimpulan umum: selisih tersebut bernilai $O$ **hanya jika** $A$ dan $B$ komutatif ($AB = BA$).
:::

::: contoh
**$AB = O$ padahal $A \neq O$ dan $B \neq O$.**
$$AB = \begin{bmatrix}1 & 2 \\ 2 & 4\end{bmatrix}\begin{bmatrix}\phantom{-}2 & \mathord{-}4 \\ \mathord{-}1 & \phantom{-}2\end{bmatrix} = \begin{bmatrix}1\cdot 2 + 2\cdot (\mathord{-}1) & 1\cdot (\mathord{-}4) + 2\cdot 2 \\ 2\cdot 2 + 4\cdot (\mathord{-}1) & 2\cdot (\mathord{-}4) + 4\cdot 2\end{bmatrix} = \begin{bmatrix}0 & 0 \\ 0 & 0\end{bmatrix}$$
:::

**Pangkat matriks persegi.** $A^2 = AA$, $A^3 = A^2A$, dan seterusnya (hanya untuk matriks persegi).
$$A = \begin{bmatrix}1 & 1 \\ 0 & 1\end{bmatrix},\quad A^2 = AA = \begin{bmatrix}1 & 2 \\ 0 & 1\end{bmatrix},\quad A^3 = A^2A = \begin{bmatrix}1 & 3 \\ 0 & 1\end{bmatrix}$$

::: contoh
**Penerapan: total penjualan.** Matriks $J$ memuat jumlah barang terjual pada dua hari (baris) untuk tiga jenis barang (kolom), dan vektor kolom $h$ memuat harga per barang (rupiah). Total pendapatan per hari:
$$Jh = \begin{bmatrix}5 & 2 & 3 \\ 4 & 6 & 1\end{bmatrix}\begin{bmatrix}3000 \\ 5000 \\ 2000\end{bmatrix} = \begin{bmatrix}5\cdot 3000 + 2\cdot 5000 + 3\cdot 2000 \\ 4\cdot 3000 + 6\cdot 5000 + 1\cdot 2000\end{bmatrix} = \begin{bmatrix}31000 \\ 44000\end{bmatrix}$$
Hari pertama Rp31.000 dan hari kedua Rp44.000.
:::

## 3.7 Transpos matriks

**Transpos** dari $A_{m\times n}$, ditulis $A^T$ (kadang $A'$ atau $A^t$), adalah matriks $n\times m$ yang diperoleh dengan **menukar baris menjadi kolom**: baris ke-$i$ dari $A$ menjadi kolom ke-$i$ dari $A^T$. Dalam indeks: $(A^T)_{ij} = a_{ji}$.

$$A = \begin{bmatrix}1 & \mathord{-}2 & \phantom{-}0 \\ 4 & \phantom{-}3 & \mathord{-}5\end{bmatrix}_{2\times 3} \quad\Longrightarrow\quad A^T = \begin{bmatrix}\phantom{-}1 & \phantom{-}4 \\ \mathord{-}2 & \phantom{-}3 \\ \phantom{-}0 & \mathord{-}5\end{bmatrix}_{3\times 2}$$

**Sifat-sifat transpos:**

1. $(A^T)^T = A$
2. $(A + B)^T = A^T + B^T$ (juga untuk pengurangan)
3. $(kA)^T = kA^T$
4. $(AB)^T = B^TA^T$ (**urutan dibalik**)

::: contoh
**Memeriksa sifat 4** dengan $P$ dan $Q$ dari subbab 3.5 ($PQ$ sudah dihitung):
$$(PQ)^T = \begin{bmatrix}\phantom{0}\mathord{-}4 & 7 \\ \phantom{-}14 & 3\end{bmatrix}^T = \begin{bmatrix}\mathord{-}4 & 14 \\ \phantom{-}7 & \phantom{0}3\end{bmatrix}$$
$$Q^TP^T = \begin{bmatrix}2 & \mathord{-}1 & 4 \\ 1 & \phantom{-}3 & 0\end{bmatrix}\begin{bmatrix}\phantom{-}1 & 3 \\ \phantom{-}2 & 0 \\ \mathord{-}1 & 2\end{bmatrix} = \begin{bmatrix}\mathord{-}4 & 14 \\ \phantom{-}7 & \phantom{0}3\end{bmatrix}$$
Keduanya sama. Perhatikan bahwa $P^TQ^T$ berordo $(3\times 2)(2\times 3) = 3\times 3$, jadi jelas tidak sama dengan $(PQ)^T$ yang berordo $2\times 2$.
:::

::: contoh
**Menghitung $A^T - B$ untuk matriks $3\times 3$.**
$$A = \begin{bmatrix}3 & \mathord{-}1 & \phantom{-}4 \\ 0 & \phantom{-}2 & \mathord{-}6 \\ 5 & \phantom{-}7 & \mathord{-}2\end{bmatrix}, \qquad B = \begin{bmatrix}\phantom{-}1 & \phantom{-}4 & \mathord{-}3 \\ \mathord{-}2 & \phantom{-}0 & \phantom{-}5 \\ \phantom{-}6 & \mathord{-}1 & \phantom{-}8\end{bmatrix}$$
*Langkah 1: transpos $A$* (baris 1 $A$ menjadi kolom 1, dan seterusnya):
$$A^T = \begin{bmatrix}\phantom{-}3 & \phantom{-}0 & \phantom{-}5 \\ \mathord{-}1 & \phantom{-}2 & \phantom{-}7 \\ \phantom{-}4 & \mathord{-}6 & \mathord{-}2\end{bmatrix}$$
*Langkah 2: kurangkan elemen seletak* (hati-hati dengan tanda negatif):
$$A^T - B = \begin{bmatrix}3-1 & 0-4 & 5-(\mathord{-}3) \\ -1-(\mathord{-}2) & 2-0 & 7-5 \\ 4-6 & -6-(\mathord{-}1) & -2-8\end{bmatrix} = \begin{bmatrix}\phantom{-}2 & \mathord{-}4 & \phantom{-0}8 \\ \phantom{-}1 & \phantom{-}2 & \phantom{-0}2 \\ \mathord{-}2 & \mathord{-}5 & \mathord{-}10\end{bmatrix}$$
:::

::: peringatan
- Mengalikan matriks "elemen dengan elemen" seperti penjumlahan. Perkalian matriks adalah **baris kali kolom**.
- Mengalikan tanpa memeriksa syarat ordo; atau menganggap $AB = BA$.
- Menulis $(AB)^T = A^TB^T$; yang benar $B^TA^T$.
- Saat transpos, menukar elemen diagonal; elemen diagonal $a_{11}, a_{22}, \dots$ **tetap di tempatnya**.
- Salah tanda pada pengurangan: $a - (\mathord{-}b) = a + b$. Biasakan menulis $-(\mathord{-}6)$ lalu $+6$.
:::

::: ringkasan
- $A = [a_{ij}]_{m\times n}$; $i$ = baris, $j$ = kolom. Sama: ordo sama dan elemen seletak sama.
- $A \pm B$: ordo sama, elemen seletak. $kA$: semua elemen dikali $k$.
- $A_{m\times n}B_{n\times p} = C_{m\times p}$ dengan $c_{ij} = \sum_k a_{ik}b_{kj}$; umumnya $AB \neq BA$.
- $A^T$: baris jadi kolom; $(A^T)^T = A$, $(A+B)^T = A^T + B^T$, $(kA)^T = kA^T$, $(AB)^T = B^TA^T$.
:::

::: latihan
1. Tentukan $a, b, c, d$ jika $\begin{bmatrix} 2a & b - 1\\ c + 2 & 3\end{bmatrix} = \begin{bmatrix} 6 & 4\\ -1 & d - 2\end{bmatrix}$.
2. $A = \begin{bmatrix}2 & -1\\ 0 & 3\end{bmatrix}$, $B = \begin{bmatrix}1 & 4\\ -2 & 1\end{bmatrix}$. Hitung $2A + 3B$, $AB$, dan $BA$. Apakah $A$ dan $B$ komutatif?
3. $A$ berordo $2\times 3$, $B$ berordo $3\times 4$, $C$ berordo $4\times 2$. Manakah yang terdefinisi beserta ordonya: $AB$, $BA$, $BC$, $AC$, $CA$, $ABC$?
4. Hitung $2A^T - B$ untuk
$$A = \begin{bmatrix}1 & \mathord{-}2 & \phantom{-}4 \\ 0 & \phantom{-}3 & \mathord{-}1 \\ 5 & \phantom{-}2 & \phantom{-}6\end{bmatrix},\qquad B = \begin{bmatrix}\phantom{-}2 & \phantom{-}0 & \mathord{-}3 \\ \phantom{-}1 & \mathord{-}4 & \phantom{-}2 \\ \mathord{-}1 & \phantom{-}5 & \phantom{-}0\end{bmatrix}$$
5. Dengan $A, B$ dari soal 2, periksa bahwa $(AB)^T = B^TA^T$.
6. Jika $A = \begin{bmatrix}1 & -1\\ 2 & 0\end{bmatrix}$, hitung $A^2 - 2A + 3I$.
:::

# Sesi 4: Jenis-jenis Matriks

::: ringkasan
**Tujuan belajar (RPS).** Menyebutkan jenis-jenis matriks, menjelaskan pengertian setiap jenis, dan memberikan contohnya.
:::

## 4.1 Gambaran pengelompokan

```dot "Gambar 4. Pengelompokan jenis matriks yang dibahas"
digraph G {
  rankdir=TB; size="6.6,3.6"; nodesep=0.18; ranksep=0.35;
  node [fontname="Liberation Sans", fontsize=10, shape=box, style="rounded,filled", fillcolor="#e6edf5", color="#12355b"];
  edge [color="#5a6f86", arrowsize=0.6];
  M [label="Matriks"];
  U [label="Menurut bentuk"]; P [label="Matriks persegi\n(n × n)"]; S [label="Menurut sifat\n(persegi)"];
  M -> U; M -> P; P -> S;
  node [fillcolor="#f7f9fb"];
  U -> {nol [label="nol"]; baris [label="baris"]; kolom [label="kolom"]};
  P -> {seg [label="segitiga atas/bawah"]; diag [label="diagonal"]};
  diag -> skal [label=""]; skal [label="skalar"]; skal -> iden; iden [label="identitas"];
  S -> {sim [label="simetris"]; mir [label="miring simetris"]; idem [label="idempoten"]; nil [label="nilpoten"]; inv [label="involutori"]; ort [label="ortogonal"]};
}
```

## 4.2 Jenis menurut bentuk dan letak elemen

| Jenis | Pengertian | Contoh |
|-------|------------|-------|
| Matriks nol $O$ | semua elemen 0 | $\begin{bmatrix}0 & 0 & 0\\ 0 & 0 & 0\end{bmatrix}$ |
| Matriks baris | hanya satu baris ($1\times n$) | $\begin{bmatrix}4 & -1 & 7\end{bmatrix}$ |
| Matriks kolom | hanya satu kolom ($m\times 1$) | $\begin{bmatrix}2\\ 0\\ -5\end{bmatrix}$ |
| Matriks persegi (bujur sangkar) | banyak baris = banyak kolom ($n\times n$) | $\begin{bmatrix}1 & 3\\ -2 & 5\end{bmatrix}$ |
| Matriks segitiga atas | persegi, semua elemen **di bawah** diagonal utama 0 ($a_{ij} = 0$ untuk $i > j$) | $\begin{bmatrix}1 & 2 & -1\\ 0 & 3 & 4\\ 0 & 0 & 2\end{bmatrix}$ |
| Matriks segitiga bawah | persegi, semua elemen **di atas** diagonal utama 0 ($a_{ij} = 0$ untuk $i < j$) | $\begin{bmatrix}5 & 0 & 0\\ 1 & -2 & 0\\ 4 & 0 & 3\end{bmatrix}$ |
| Matriks diagonal | persegi, semua elemen di luar diagonal utama 0 | $\begin{bmatrix}3 & 0 & 0\\ 0 & -1 & 0\\ 0 & 0 & 6\end{bmatrix}$ |
| Matriks skalar | diagonal dengan elemen diagonal sama ($kI$) | $\begin{bmatrix}4 & 0\\ 0 & 4\end{bmatrix}$ |
| Matriks identitas (satuan) $I_n$ | diagonal dengan semua elemen diagonal 1 | $I_3 = \begin{bmatrix}1 & 0 & 0\\ 0 & 1 & 0\\ 0 & 0 & 1\end{bmatrix}$ |

**Diagonal utama** matriks persegi adalah elemen $a_{11}, a_{22}, \dots, a_{nn}$. Jumlah elemen diagonal utama disebut **teras** (*trace*): $\operatorname{tr}(A) = a_{11} + a_{22} + \dots + a_{nn}$. Contoh: $\operatorname{tr}\begin{bmatrix}1 & 3\\ -2 & 5\end{bmatrix} = 1 + 5 = 6$.

Hubungan: setiap matriks identitas adalah matriks skalar, setiap matriks skalar adalah matriks diagonal, dan setiap matriks diagonal sekaligus segitiga atas dan segitiga bawah.

::: contoh
**Hasil kali dua matriks segitiga atas tetap segitiga atas.**
$$\begin{bmatrix}1 & 2 & \mathord{-}1 \\ 0 & 3 & \phantom{-}4 \\ 0 & 0 & \phantom{-}2\end{bmatrix}\begin{bmatrix}2 & \phantom{-}0 & 1 \\ 0 & \mathord{-}1 & 5 \\ 0 & \phantom{-}0 & 3\end{bmatrix} = \begin{bmatrix}2 & \mathord{-}2 & \phantom{0}8 \\ 0 & \mathord{-}3 & 27 \\ 0 & \phantom{-}0 & \phantom{0}6\end{bmatrix}$$
:::

## 4.3 Jenis menurut sifat (matriks persegi)

| Jenis | Syarat | Keterangan |
|----|------|---------|
| Simetris | $A^T = A$ ($a_{ij} = a_{ji}$) | "cermin" terhadap diagonal utama |
| Miring simetris (antisimetris) | $A^T = \mathord{-}A$ ($a_{ij} = \mathord{-}a_{ji}$) | diagonal utamanya pasti 0 |
| Idempoten | $A^2 = A$ | dikuadratkan tidak berubah |
| Nilpoten | $A^k = O$ untuk suatu bilangan bulat positif $k$ | $k$ terkecil disebut indeks |
| Involutori | $A^2 = I$ | $A$ adalah invers dirinya sendiri |
| Ortogonal | $AA^T = A^TA = I$ | transposnya sama dengan inversnya |

::: contoh
**Simetris dan miring simetris.** $\begin{bmatrix}1 & 2 & -3\\ 2 & 0 & 5\\ -3 & 5 & 4\end{bmatrix}$ simetris (elemen $a_{12} = a_{21} = 2$, $a_{13} = a_{31} = \mathord{-}3$, $a_{23} = a_{32} = 5$). $\begin{bmatrix}0 & 2 & -3\\ -2 & 0 & 4\\ 3 & -4 & 0\end{bmatrix}$ miring simetris (diagonal 0, elemen seberang berlawanan tanda).

Untuk sembarang matriks $A$ (bahkan tidak persegi), $AA^T$ selalu simetris:
$$A = \begin{bmatrix}1 & \phantom{-}2 \\ 3 & \phantom{-}4 \\ 0 & \mathord{-}1\end{bmatrix},\qquad AA^T = \begin{bmatrix}1 & \phantom{-}2 \\ 3 & \phantom{-}4 \\ 0 & \mathord{-}1\end{bmatrix}\begin{bmatrix}1 & 3 & \phantom{-}0 \\ 2 & 4 & \mathord{-}1\end{bmatrix} = \begin{bmatrix}\phantom{-0}5 & \phantom{-}11 & \mathord{-}2 \\ \phantom{-}11 & \phantom{-}25 & \mathord{-}4 \\ \phantom{0}\mathord{-}2 & \phantom{0}\mathord{-}4 & \phantom{-}1\end{bmatrix}$$
:::

::: contoh
**Setiap matriks persegi = simetris + miring simetris.** $A = S + K$ dengan $S = \tfrac12(A + A^T)$ (simetris) dan $K = \tfrac12(A - A^T)$ (miring simetris).
$$A = \begin{bmatrix}2 & \phantom{-}4 & \mathord{-}1 \\ 0 & \phantom{-}3 & \phantom{-}6 \\ 5 & \mathord{-}2 & \phantom{-}1\end{bmatrix}, \qquad A^T = \begin{bmatrix}\phantom{-}2 & 0 & \phantom{-}5 \\ \phantom{-}4 & 3 & \mathord{-}2 \\ \mathord{-}1 & 6 & \phantom{-}1\end{bmatrix}$$
$$S = \tfrac{1}{2}(A + A^T) = \tfrac{1}{2}\begin{bmatrix}4 & 4 & 4 \\ 4 & 6 & 4 \\ 4 & 4 & 2\end{bmatrix} = \begin{bmatrix}2 & 2 & 2 \\ 2 & 3 & 2 \\ 2 & 2 & 1\end{bmatrix}$$
$$K = \tfrac{1}{2}(A - A^T) = \tfrac{1}{2}\begin{bmatrix}\phantom{-}0 & \phantom{-}4 & \mathord{-}6 \\ \mathord{-}4 & \phantom{-}0 & \phantom{-}8 \\ \phantom{-}6 & \mathord{-}8 & \phantom{-}0\end{bmatrix} = \begin{bmatrix}\phantom{-}0 & \phantom{-}2 & \mathord{-}3 \\ \mathord{-}2 & \phantom{-}0 & \phantom{-}4 \\ \phantom{-}3 & \mathord{-}4 & \phantom{-}0\end{bmatrix}$$
$$S + K = \begin{bmatrix}2 & \phantom{-}4 & \mathord{-}1 \\ 0 & \phantom{-}3 & \phantom{-}6 \\ 5 & \mathord{-}2 & \phantom{-}1\end{bmatrix} = A \;\checkmark$$
:::

::: contoh
**Idempoten.**
$$A = \begin{bmatrix}\phantom{-}2 & \mathord{-}2 & \mathord{-}4 \\ \mathord{-}1 & \phantom{-}3 & \phantom{-}4 \\ \phantom{-}1 & \mathord{-}2 & \mathord{-}3\end{bmatrix}, \qquad A^2 = \begin{bmatrix}\phantom{-}2 & \mathord{-}2 & \mathord{-}4 \\ \mathord{-}1 & \phantom{-}3 & \phantom{-}4 \\ \phantom{-}1 & \mathord{-}2 & \mathord{-}3\end{bmatrix} = A$$
**Nilpoten berindeks 3** ($A^2 \neq O$ tetapi $A^3 = O$):
$$A = \begin{bmatrix}\phantom{-}1 & \phantom{-}1 & \phantom{-}3 \\ \phantom{-}5 & \phantom{-}2 & \phantom{-}6 \\ \mathord{-}2 & \mathord{-}1 & \mathord{-}3\end{bmatrix},\quad A^2 = \begin{bmatrix}\phantom{-}0 & \phantom{-}0 & \phantom{-}0 \\ \phantom{-}3 & \phantom{-}3 & \phantom{-}9 \\ \mathord{-}1 & \mathord{-}1 & \mathord{-}3\end{bmatrix},\quad A^3 = \begin{bmatrix}0 & 0 & 0 \\ 0 & 0 & 0 \\ 0 & 0 & 0\end{bmatrix}$$
**Involutori.**
$$A = \begin{bmatrix}0 & \phantom{-}1 & \mathord{-}1 \\ 4 & \mathord{-}3 & \phantom{-}4 \\ 3 & \mathord{-}3 & \phantom{-}4\end{bmatrix}, \qquad A^2 = \begin{bmatrix}1 & 0 & 0 \\ 0 & 1 & 0 \\ 0 & 0 & 1\end{bmatrix} = I_3$$
**Ortogonal.**
$$A = \begin{bmatrix}\frac{3}{5} & -\frac{4}{5} \\ \frac{4}{5} & \frac{3}{5}\end{bmatrix}, \qquad AA^T = \begin{bmatrix}\frac{3}{5} & -\frac{4}{5} \\ \frac{4}{5} & \frac{3}{5}\end{bmatrix}\begin{bmatrix}\frac{3}{5} & \frac{4}{5} \\ -\frac{4}{5} & \frac{3}{5}\end{bmatrix} = \begin{bmatrix}1 & 0 \\ 0 & 1\end{bmatrix} = I_2$$
Matriks ortogonal $2\times 2$ seperti ini menyatakan rotasi di bidang; panjang vektor tidak berubah ketika dikalikan dengannya.
:::

Jenis lain yang akan muncul di sesi berikutnya: **matriks eselon baris** (sesi 5–6), **matriks singular/non-singular** (sesi 7), **matriks adjoin** (sesi 9), dan **matriks invers** (sesi 10).

::: peringatan
- Menyebut matriks diagonal hanya jika semua elemen diagonalnya tak-nol. Elemen diagonal boleh 0; syaratnya hanya elemen **di luar** diagonal bernilai 0.
- Tertukar segitiga atas/bawah. Segitiga **atas**: bagian yang tidak nol ada di **atas** (nolnya di bawah diagonal).
- Menyimpulkan idempoten/nilpoten tanpa menghitung $A^2$ (atau $A^3$) secara lengkap.
- Menganggap jenis-jenis sifat berlaku untuk matriks non-persegi (simetris, idempoten, dan lainnya hanya untuk matriks persegi).
:::

::: ringkasan
- Menurut bentuk: nol, baris, kolom, persegi, segitiga atas/bawah, diagonal, skalar, identitas.
- Menurut sifat: simetris ($A^T = A$), miring simetris ($A^T = \mathord{-}A$), idempoten ($A^2 = A$), nilpoten ($A^k = O$), involutori ($A^2 = I$), ortogonal ($AA^T = I$).
- $A = \tfrac12(A + A^T) + \tfrac12(A - A^T)$; $AA^T$ selalu simetris; $\operatorname{tr}(A)$ = jumlah diagonal utama.
:::

::: latihan
1. Sebutkan jenis setiap matriks (boleh lebih dari satu): $P = \begin{bmatrix}7 & 0\\ 0 & 7\end{bmatrix}$, $Q = \begin{bmatrix}2 & 0 & 0\\ 1 & 3 & 0\\ 0 & 4 & 1\end{bmatrix}$, $R = \begin{bmatrix}0 & -5\\ 5 & 0\end{bmatrix}$, $S = \begin{bmatrix}1 & 4\\ 4 & -2\end{bmatrix}$.
2. Tunjukkan bahwa $A = \begin{bmatrix}\mathord{-}1 & \phantom{-}3 & \phantom{-}5 \\ \phantom{-}1 & \mathord{-}3 & \mathord{-}5 \\ \mathord{-}1 & \phantom{-}3 & \phantom{-}5\end{bmatrix}$ idempoten.
3. Tentukan $x, y, z$ agar $\begin{bmatrix}1 & x & 3\\ 2 & 4 & y\\ z & -5 & 6\end{bmatrix}$ simetris.
4. Nyatakan $A = \begin{bmatrix}1 & 3\\ -1 & 4\end{bmatrix}$ sebagai jumlah matriks simetris dan miring simetris.
5. Tunjukkan bahwa $\begin{bmatrix}0 & 1\\ 0 & 0\end{bmatrix}$ nilpoten dan $\begin{bmatrix}1 & 0\\ 0 & -1\end{bmatrix}$ involutori.
6. Hitung teras $\begin{bmatrix}3 & -1 & 2\\ 4 & 0 & 5\\ 1 & 7 & -6\end{bmatrix}$.
:::

# Sesi 5: Transformasi Elementer

::: ringkasan
**Tujuan belajar (RPS).** Menyebutkan bentuk transformasi elementer pada baris atau kolom suatu matriks; melakukan operasi elementer baris, kolom, serta baris dan kolom secara efektif; menjelaskan pengertian matriks ekuivalen dan memberi contoh.
:::

## 5.1 Tiga jenis transformasi elementer

**Transformasi (operasi) elementer** adalah perubahan sederhana pada baris atau kolom matriks yang **tidak merusak informasi penting** di dalamnya (misalnya solusi SPL dan rank tetap sama). Ada tiga jenis, masing-masing untuk baris ($B$) dan kolom ($K$):

| Jenis | Notasi baris | Notasi kolom | Arti |
|----|---|---|----------|
| 1. Menukar | $B_{ij}$ | $K_{ij}$ | tukar baris (kolom) ke-$i$ dengan baris (kolom) ke-$j$ |
| 2. Mengalikan | $B_i^{(k)}$ | $K_i^{(k)}$ | kalikan setiap elemen baris (kolom) ke-$i$ dengan skalar $k \neq 0$ |
| 3. Menambah | $B_{ij}^{(k)}$ | $K_{ij}^{(k)}$ | baris (kolom) ke-$i$ ditambah $k$ kali baris (kolom) ke-$j$ |

Cara membaca notasi jenis 3: $B_{31}^{(\mathord{-}2)}$ dibaca "baris ke-**3** diganti dengan baris ke-3 ditambah $(\mathord{-}2)$ kali baris ke-**1**". **Indeks pertama adalah baris yang berubah**; baris ke-$j$ hanya "dipinjam" dan tidak berubah. Ditulis juga $b_3 \leftarrow b_3 - 2b_1$.

::: catatan
Buku lain memakai notasi berbeda untuk operasi yang sama, misalnya $H_{ij}$, $H_i(k)$, $H_{ij}(k)$ (H dari *hitungan*), atau dalam buku berbahasa Inggris $R_i \leftrightarrow R_j$, $R_i \to kR_i$, $R_i \to R_i + kR_j$. Maknanya sama; yang penting pahami **baris mana yang berubah** dan **pengalinya**. Jika notasi di soal ditulis rapat atau meragukan, tuliskan tafsiran yang Anda pakai dalam satu kalimat sebelum menghitung.
:::

Mengapa $k \neq 0$ pada jenis 2? Karena mengalikan baris dengan 0 menghapus informasi dan tidak dapat dibalik.

## 5.2 Contoh setiap jenis operasi baris

$$A = \begin{bmatrix}1 & \phantom{-}2 & \mathord{-}1 \\ 3 & \phantom{-}0 & \phantom{-}2 \\ 2 & \mathord{-}3 & \phantom{-}4\end{bmatrix}$$

::: contoh
**Jenis 1, menukar baris.**

**Langkah 1.** $B_{13}$: tukar baris ke-1 dengan baris ke-3.
$$\begin{bmatrix}1 & \phantom{-}2 & \mathord{-}1 \\ 3 & \phantom{-}0 & \phantom{-}2 \\ 2 & \mathord{-}3 & \phantom{-}4\end{bmatrix} \xrightarrow{\;B_{13}\;} \begin{bmatrix}2 & \mathord{-}3 & \phantom{-}4 \\ 3 & \phantom{-}0 & \phantom{-}2 \\ 1 & \phantom{-}2 & \mathord{-}1\end{bmatrix}$$

:::

::: contoh
**Jenis 2, mengalikan baris dengan skalar.**

**Langkah 1.** $B_{2}^{(\mathord{-}3)}$: kalikan baris ke-2 dengan $-3$.
$$b_2:\ ((\mathord{-}3)\cdot 3,\; (\mathord{-}3)\cdot 0,\; (\mathord{-}3)\cdot 2) = (\mathord{-}9,\; 0,\; \mathord{-}6)$$
$$\begin{bmatrix}1 & \phantom{-}2 & \mathord{-}1 \\ 3 & \phantom{-}0 & \phantom{-}2 \\ 2 & \mathord{-}3 & \phantom{-}4\end{bmatrix} \xrightarrow{\;B_{2}^{(\mathord{-}3)}\;} \begin{bmatrix}\phantom{-}1 & \phantom{-}2 & \mathord{-}1 \\ \mathord{-}9 & \phantom{-}0 & \mathord{-}6 \\ \phantom{-}2 & \mathord{-}3 & \phantom{-}4\end{bmatrix}$$

:::

::: contoh
**Jenis 3, menambah baris dengan kelipatan baris lain.** Hitung elemen demi elemen: elemen baru = elemen lama baris ke-3 + $(\mathord{-}2)\times$ elemen seletak baris ke-1.

**Langkah 1.** $B_{31}^{(\mathord{-}2)}$: $b_3 \leftarrow b_3 + (\mathord{-}2)\,b_1$, artinya baris ke-3 ditambah $(\mathord{-}2)$ kali baris ke-1; baris ke-1 sendiri tetap.
$$b_3:\ (2+(\mathord{-}2)\cdot 1,\; \mathord{-}3+(\mathord{-}2)\cdot 2,\; 4+(\mathord{-}2)\cdot (\mathord{-}1)) = (0,\; \mathord{-}7,\; 6)$$
$$\begin{bmatrix}1 & \phantom{-}2 & \mathord{-}1 \\ 3 & \phantom{-}0 & \phantom{-}2 \\ 2 & \mathord{-}3 & \phantom{-}4\end{bmatrix} \xrightarrow{\;B_{31}^{(\mathord{-}2)}\;} \begin{bmatrix}1 & \phantom{-}2 & \mathord{-}1 \\ 3 & \phantom{-}0 & \phantom{-}2 \\ 0 & \mathord{-}7 & \phantom{-}6\end{bmatrix}$$

:::

## 5.3 Operasi elementer kolom

Operasi kolom bekerja sama persis, tetapi pada **kolom**. Contoh berikut melakukan tiga operasi kolom berturut-turut.

$$C = \begin{bmatrix}\phantom{-}1 & 2 & 0 \\ \mathord{-}1 & 3 & 4\end{bmatrix}$$

::: contoh
**Langkah 1.** $K_{12}$: tukar kolom ke-1 dengan kolom ke-2.
$$\begin{bmatrix}\phantom{-}1 & 2 & 0 \\ \mathord{-}1 & 3 & 4\end{bmatrix} \xrightarrow{\;K_{12}\;} \begin{bmatrix}2 & \phantom{-}1 & 0 \\ 3 & \mathord{-}1 & 4\end{bmatrix}$$

**Langkah 2.** $K_{3}^{(1/2)}$: kalikan kolom ke-3 dengan $\frac{1}{2}$.
$$k_3:\ ((\frac{1}{2})\cdot 0,\; (\frac{1}{2})\cdot 4) = (0,\; 2)$$
$$\begin{bmatrix}2 & \phantom{-}1 & 0 \\ 3 & \mathord{-}1 & 4\end{bmatrix} \xrightarrow{\;K_{3}^{(1/2)}\;} \begin{bmatrix}2 & \phantom{-}1 & 0 \\ 3 & \mathord{-}1 & 2\end{bmatrix}$$

**Langkah 3.** $K_{21}^{(1)}$: $k_2 \leftarrow k_2 + 1\,k_1$, artinya kolom ke-2 ditambah $1$ kali kolom ke-1; kolom ke-1 sendiri tetap.
$$k_2:\ (1+1\cdot 2,\; \mathord{-}1+1\cdot 3) = (3,\; 2)$$
$$\begin{bmatrix}2 & \phantom{-}1 & 0 \\ 3 & \mathord{-}1 & 2\end{bmatrix} \xrightarrow{\;K_{21}^{(1)}\;} \begin{bmatrix}2 & 3 & 0 \\ 3 & 2 & 2\end{bmatrix}$$

:::

## 5.4 Rangkaian operasi dan matriks ekuivalen

Beberapa operasi dapat dikerjakan **berurutan**; hasil satu langkah menjadi masukan langkah berikutnya. Dua matriks $A$ dan $B$ disebut **ekuivalen**, ditulis $A \sim B$, jika $B$ dapat diperoleh dari $A$ dengan sejumlah berhingga transformasi elementer (baris dan/atau kolom). Matriks yang ekuivalen mempunyai ordo dan rank yang sama.

::: contoh
**Rangkaian $B_{12},\ B_{31}^{(\mathord{-}2)},\ B_2^{(1/2)},\ B_{32}^{(\mathord{-}3)}$** pada
$$A = \begin{bmatrix}0 & \phantom{-}2 & 4 \\ 1 & \mathord{-}1 & 3 \\ 2 & \phantom{-}1 & 5\end{bmatrix}$$

**Langkah 1.** $B_{12}$: tukar baris ke-1 dengan baris ke-2.
$$\begin{bmatrix}0 & \phantom{-}2 & 4 \\ 1 & \mathord{-}1 & 3 \\ 2 & \phantom{-}1 & 5\end{bmatrix} \xrightarrow{\;B_{12}\;} \begin{bmatrix}1 & \mathord{-}1 & 3 \\ 0 & \phantom{-}2 & 4 \\ 2 & \phantom{-}1 & 5\end{bmatrix}$$

**Langkah 2.** $B_{31}^{(\mathord{-}2)}$: $b_3 \leftarrow b_3 + (\mathord{-}2)\,b_1$, artinya baris ke-3 ditambah $(\mathord{-}2)$ kali baris ke-1; baris ke-1 sendiri tetap.
$$b_3:\ (2+(\mathord{-}2)\cdot 1,\; 1+(\mathord{-}2)\cdot (\mathord{-}1),\; 5+(\mathord{-}2)\cdot 3) = (0,\; 3,\; \mathord{-}1)$$
$$\begin{bmatrix}1 & \mathord{-}1 & 3 \\ 0 & \phantom{-}2 & 4 \\ 2 & \phantom{-}1 & 5\end{bmatrix} \xrightarrow{\;B_{31}^{(\mathord{-}2)}\;} \begin{bmatrix}1 & \mathord{-}1 & \phantom{-}3 \\ 0 & \phantom{-}2 & \phantom{-}4 \\ 0 & \phantom{-}3 & \mathord{-}1\end{bmatrix}$$

**Langkah 3.** $B_{2}^{(1/2)}$: kalikan baris ke-2 dengan $\frac{1}{2}$.
$$b_2:\ ((\frac{1}{2})\cdot 0,\; (\frac{1}{2})\cdot 2,\; (\frac{1}{2})\cdot 4) = (0,\; 1,\; 2)$$
$$\begin{bmatrix}1 & \mathord{-}1 & \phantom{-}3 \\ 0 & \phantom{-}2 & \phantom{-}4 \\ 0 & \phantom{-}3 & \mathord{-}1\end{bmatrix} \xrightarrow{\;B_{2}^{(1/2)}\;} \begin{bmatrix}1 & \mathord{-}1 & \phantom{-}3 \\ 0 & \phantom{-}1 & \phantom{-}2 \\ 0 & \phantom{-}3 & \mathord{-}1\end{bmatrix}$$

**Langkah 4.** $B_{32}^{(\mathord{-}3)}$: $b_3 \leftarrow b_3 + (\mathord{-}3)\,b_2$, artinya baris ke-3 ditambah $(\mathord{-}3)$ kali baris ke-2; baris ke-2 sendiri tetap.
$$b_3:\ (0+(\mathord{-}3)\cdot 0,\; 3+(\mathord{-}3)\cdot 1,\; \mathord{-}1+(\mathord{-}3)\cdot 2) = (0,\; 0,\; \mathord{-}7)$$
$$\begin{bmatrix}1 & \mathord{-}1 & \phantom{-}3 \\ 0 & \phantom{-}1 & \phantom{-}2 \\ 0 & \phantom{-}3 & \mathord{-}1\end{bmatrix} \xrightarrow{\;B_{32}^{(\mathord{-}3)}\;} \begin{bmatrix}1 & \mathord{-}1 & \phantom{-}3 \\ 0 & \phantom{-}1 & \phantom{-}2 \\ 0 & \phantom{-}0 & \mathord{-}7\end{bmatrix}$$


Ringkasnya:
$$\begin{bmatrix}0 & \phantom{-}2 & 4 \\ 1 & \mathord{-}1 & 3 \\ 2 & \phantom{-}1 & 5\end{bmatrix} \xrightarrow{B_{12}} \begin{bmatrix}1 & \mathord{-}1 & 3 \\ 0 & \phantom{-}2 & 4 \\ 2 & \phantom{-}1 & 5\end{bmatrix} \xrightarrow{B_{31}^{(\mathord{-}2)}} \begin{bmatrix}1 & \mathord{-}1 & \phantom{-}3 \\ 0 & \phantom{-}2 & \phantom{-}4 \\ 0 & \phantom{-}3 & \mathord{-}1\end{bmatrix}$$
$$ \xrightarrow{B_{2}^{(1/2)}} \begin{bmatrix}1 & \mathord{-}1 & \phantom{-}3 \\ 0 & \phantom{-}1 & \phantom{-}2 \\ 0 & \phantom{-}3 & \mathord{-}1\end{bmatrix} \xrightarrow{B_{32}^{(\mathord{-}3)}} \begin{bmatrix}1 & \mathord{-}1 & \phantom{-}3 \\ 0 & \phantom{-}1 & \phantom{-}2 \\ 0 & \phantom{-}0 & \mathord{-}7\end{bmatrix}$$
Hasil akhir berbentuk **eselon baris** (lihat 5.6).
:::

::: catatan
**Urutan menulis rangkaian.** Kerjakan operasi sesuai urutan yang diminta soal dan tulis matriks hasil setiap langkah. Jika rangkaian ditulis sebagai perkalian matriks elementer $E_2E_1A$ (subbab 5.5), operasi yang **paling dekat dengan $A$ (paling kanan)** dikerjakan lebih dulu. Urutan berpengaruh: $B_{12}$ lalu $B_{31}^{(\mathord{-}2)}$ umumnya memberi hasil berbeda dengan $B_{31}^{(\mathord{-}2)}$ lalu $B_{12}$.
:::

**Invers transformasi elementer.** Setiap operasi elementer dapat dibatalkan dengan operasi elementer sejenis:
$$B_{ij}^{-1} = B_{ij}, \qquad \left(B_i^{(k)}\right)^{-1} = B_i^{(1/k)}, \qquad \left(B_{ij}^{(k)}\right)^{-1} = B_{ij}^{(\mathord{-}k)}$$
(berlaku sama untuk $K$). Contoh: $B_{21}^{(\mathord{-}3)}$ dibatalkan oleh $B_{21}^{(3)}$:
$$\begin{bmatrix}1 & \phantom{-}2 & 0 \\ 3 & \mathord{-}1 & 4 \\ 2 & \phantom{-}5 & 1\end{bmatrix} \xrightarrow{B_{21}^{(\mathord{-}3)}} \begin{bmatrix}1 & \phantom{-}2 & 0 \\ 0 & \mathord{-}7 & 4 \\ 2 & \phantom{-}5 & 1\end{bmatrix} \xrightarrow{B_{21}^{(3)}} \begin{bmatrix}1 & \phantom{-}2 & 0 \\ 3 & \mathord{-}1 & 4 \\ 2 & \phantom{-}5 & 1\end{bmatrix}$$

## 5.5 Matriks elementer

**Matriks elementer** adalah matriks yang diperoleh dengan melakukan **satu** operasi elementer pada matriks identitas $I$. Sifat pentingnya:

- melakukan operasi elementer **baris** pada $A$ sama dengan mengalikan $A$ dari **kiri** dengan matriks elementernya ($EA$);
- melakukan operasi elementer **kolom** pada $A$ sama dengan mengalikan $A$ dari **kanan** ($AE$).

::: contoh
Ambil operasi $B_{21}^{(\mathord{-}3)}$ dan $A = \begin{bmatrix}1 & 2 & 0\\ 3 & -1 & 4\\ 2 & 5 & 1\end{bmatrix}$.
$$E = B_{21}^{(\mathord{-}3)}(I_3) = \begin{bmatrix}\phantom{-}1 & 0 & 0 \\ \mathord{-}3 & 1 & 0 \\ \phantom{-}0 & 0 & 1\end{bmatrix}$$
$$EA = \begin{bmatrix}\phantom{-}1 & 0 & 0 \\ \mathord{-}3 & 1 & 0 \\ \phantom{-}0 & 0 & 1\end{bmatrix}\begin{bmatrix}1 & \phantom{-}2 & 0 \\ 3 & \mathord{-}1 & 4 \\ 2 & \phantom{-}5 & 1\end{bmatrix} = \begin{bmatrix}1 & \phantom{-}2 & 0 \\ 0 & \mathord{-}7 & 4 \\ 2 & \phantom{-}5 & 1\end{bmatrix}$$
Bandingkan dengan melakukan operasinya langsung pada $A$:

**Langkah 1.** $B_{21}^{(\mathord{-}3)}$: $b_2 \leftarrow b_2 + (\mathord{-}3)\,b_1$, artinya baris ke-2 ditambah $(\mathord{-}3)$ kali baris ke-1; baris ke-1 sendiri tetap.
$$b_2:\ (3+(\mathord{-}3)\cdot 1,\; \mathord{-}1+(\mathord{-}3)\cdot 2,\; 4+(\mathord{-}3)\cdot 0) = (0,\; \mathord{-}7,\; 4)$$
$$\begin{bmatrix}1 & \phantom{-}2 & 0 \\ 3 & \mathord{-}1 & 4 \\ 2 & \phantom{-}5 & 1\end{bmatrix} \xrightarrow{\;B_{21}^{(\mathord{-}3)}\;} \begin{bmatrix}1 & \phantom{-}2 & 0 \\ 0 & \mathord{-}7 & 4 \\ 2 & \phantom{-}5 & 1\end{bmatrix}$$

Hasilnya sama.
:::

## 5.6 Bentuk eselon baris dan Gauss–Jordan

Matriks berbentuk **eselon baris** jika:

1. baris nol (jika ada) terletak paling bawah;
2. elemen tak-nol pertama setiap baris tak-nol (disebut **utama** atau *pivot*) terletak **lebih ke kanan** daripada elemen utama baris di atasnya, sehingga semua elemen di bawah elemen utama bernilai 0.

Jika juga setiap elemen utama bernilai 1 dan semua elemen lain di kolom elemen utama bernilai 0, bentuknya **eselon baris tereduksi**.

**Strategi Gauss** (menuju eselon baris), dikerjakan kolom demi kolom dari kiri:

1. Pastikan elemen utama di posisi kiri atas tidak nol (tukar baris bila perlu, $B_{ij}$). Jika ingin elemen utama 1, gunakan $B_i^{(k)}$ atau pilih baris yang sudah berawalan 1.
2. Nol-kan semua elemen di bawah elemen utama dengan $B_{ij}^{(k)}$, memakai $k = \mathord{-}\dfrac{\text{elemen yang akan dinolkan}}{\text{elemen utama}}$.
3. Pindah ke baris dan kolom berikutnya, ulangi.

**Gauss–Jordan** melanjutkan hingga eselon baris tereduksi: jadikan elemen utama 1, lalu nol-kan elemen **di atas** elemen utama (dari bawah ke atas).

::: contoh
**Melanjutkan contoh 5.4 hingga eselon baris tereduksi.**

**Langkah 5.** $B_{3}^{(\mathord{-}1/7)}$: kalikan baris ke-3 dengan $-\frac{1}{7}$.
$$b_3:\ ((\mathord{-}\frac{1}{7})\cdot 0,\; (\mathord{-}\frac{1}{7})\cdot 0,\; (\mathord{-}\frac{1}{7})\cdot (\mathord{-}7)) = (0,\; 0,\; 1)$$
$$\begin{bmatrix}1 & \mathord{-}1 & \phantom{-}3 \\ 0 & \phantom{-}1 & \phantom{-}2 \\ 0 & \phantom{-}0 & \mathord{-}7\end{bmatrix} \xrightarrow{\;B_{3}^{(\mathord{-}1/7)}\;} \begin{bmatrix}1 & \mathord{-}1 & 3 \\ 0 & \phantom{-}1 & 2 \\ 0 & \phantom{-}0 & 1\end{bmatrix}$$

**Langkah 6.** $B_{23}^{(\mathord{-}2)}$: $b_2 \leftarrow b_2 + (\mathord{-}2)\,b_3$, artinya baris ke-2 ditambah $(\mathord{-}2)$ kali baris ke-3; baris ke-3 sendiri tetap.
$$b_2:\ (0+(\mathord{-}2)\cdot 0,\; 1+(\mathord{-}2)\cdot 0,\; 2+(\mathord{-}2)\cdot 1) = (0,\; 1,\; 0)$$
$$\begin{bmatrix}1 & \mathord{-}1 & 3 \\ 0 & \phantom{-}1 & 2 \\ 0 & \phantom{-}0 & 1\end{bmatrix} \xrightarrow{\;B_{23}^{(\mathord{-}2)}\;} \begin{bmatrix}1 & \mathord{-}1 & 3 \\ 0 & \phantom{-}1 & 0 \\ 0 & \phantom{-}0 & 1\end{bmatrix}$$

**Langkah 7.** $B_{13}^{(\mathord{-}3)}$: $b_1 \leftarrow b_1 + (\mathord{-}3)\,b_3$, artinya baris ke-1 ditambah $(\mathord{-}3)$ kali baris ke-3; baris ke-3 sendiri tetap.
$$b_1:\ (1+(\mathord{-}3)\cdot 0,\; \mathord{-}1+(\mathord{-}3)\cdot 0,\; 3+(\mathord{-}3)\cdot 1) = (1,\; \mathord{-}1,\; 0)$$
$$\begin{bmatrix}1 & \mathord{-}1 & 3 \\ 0 & \phantom{-}1 & 0 \\ 0 & \phantom{-}0 & 1\end{bmatrix} \xrightarrow{\;B_{13}^{(\mathord{-}3)}\;} \begin{bmatrix}1 & \mathord{-}1 & 0 \\ 0 & \phantom{-}1 & 0 \\ 0 & \phantom{-}0 & 1\end{bmatrix}$$

**Langkah 8.** $B_{12}^{(1)}$: $b_1 \leftarrow b_1 + 1\,b_2$, artinya baris ke-1 ditambah $1$ kali baris ke-2; baris ke-2 sendiri tetap.
$$b_1:\ (1+1\cdot 0,\; \mathord{-}1+1\cdot 1,\; 0+1\cdot 0) = (1,\; 0,\; 0)$$
$$\begin{bmatrix}1 & \mathord{-}1 & 0 \\ 0 & \phantom{-}1 & 0 \\ 0 & \phantom{-}0 & 1\end{bmatrix} \xrightarrow{\;B_{12}^{(1)}\;} \begin{bmatrix}1 & 0 & 0 \\ 0 & 1 & 0 \\ 0 & 0 & 1\end{bmatrix}$$

Matriks $A$ ternyata ekuivalen dengan $I_3$. Ini menandakan $A$ mempunyai invers (sesi 10).
:::

## 5.7 Bentuk normal (kanonik)

Dengan menggabungkan operasi **baris dan kolom**, setiap matriks tak-nol $A_{m\times n}$ dapat diubah menjadi **bentuk normal**
$$N = \begin{bmatrix} I_r & O\\ O & O\end{bmatrix},$$
dengan $r$ = rank matriks (sesi 6).

::: contoh
$$A = \begin{bmatrix}1 & 2 & \mathord{-}1 & 3 \\ 2 & 4 & \phantom{-}1 & 0 \\ 3 & 6 & \phantom{-}0 & 3\end{bmatrix}$$
*Operasi baris* hingga eselon baris tereduksi:
$$\begin{bmatrix}1 & 2 & \mathord{-}1 & 3 \\ 2 & 4 & \phantom{-}1 & 0 \\ 3 & 6 & \phantom{-}0 & 3\end{bmatrix} \xrightarrow{B_{21}^{(\mathord{-}2)}} \begin{bmatrix}1 & 2 & \mathord{-}1 & \phantom{-}3 \\ 0 & 0 & \phantom{-}3 & \mathord{-}6 \\ 3 & 6 & \phantom{-}0 & \phantom{-}3\end{bmatrix} \xrightarrow{B_{31}^{(\mathord{-}3)}} \begin{bmatrix}1 & 2 & \mathord{-}1 & \phantom{-}3 \\ 0 & 0 & \phantom{-}3 & \mathord{-}6 \\ 0 & 0 & \phantom{-}3 & \mathord{-}6\end{bmatrix}$$
$$ \xrightarrow{B_{32}^{(\mathord{-}1)}} \begin{bmatrix}1 & 2 & \mathord{-}1 & \phantom{-}3 \\ 0 & 0 & \phantom{-}3 & \mathord{-}6 \\ 0 & 0 & \phantom{-}0 & \phantom{-}0\end{bmatrix} \xrightarrow{B_{2}^{(1/3)}} \begin{bmatrix}1 & 2 & \mathord{-}1 & \phantom{-}3 \\ 0 & 0 & \phantom{-}1 & \mathord{-}2 \\ 0 & 0 & \phantom{-}0 & \phantom{-}0\end{bmatrix} \xrightarrow{B_{12}^{(1)}} \begin{bmatrix}1 & 2 & 0 & \phantom{-}1 \\ 0 & 0 & 1 & \mathord{-}2 \\ 0 & 0 & 0 & \phantom{-}0\end{bmatrix}$$
*Operasi kolom* untuk menolkan sisa elemen dan merapikan letak angka 1:
$$\begin{bmatrix}1 & 2 & 0 & \phantom{-}1 \\ 0 & 0 & 1 & \mathord{-}2 \\ 0 & 0 & 0 & \phantom{-}0\end{bmatrix} \xrightarrow{K_{21}^{(\mathord{-}2)}} \begin{bmatrix}1 & 0 & 0 & \phantom{-}1 \\ 0 & 0 & 1 & \mathord{-}2 \\ 0 & 0 & 0 & \phantom{-}0\end{bmatrix} \xrightarrow{K_{41}^{(\mathord{-}1)}} \begin{bmatrix}1 & 0 & 0 & \phantom{-}0 \\ 0 & 0 & 1 & \mathord{-}2 \\ 0 & 0 & 0 & \phantom{-}0\end{bmatrix}$$
$$ \xrightarrow{K_{43}^{(2)}} \begin{bmatrix}1 & 0 & 0 & 0 \\ 0 & 0 & 1 & 0 \\ 0 & 0 & 0 & 0\end{bmatrix} \xrightarrow{K_{23}} \begin{bmatrix}1 & 0 & 0 & 0 \\ 0 & 1 & 0 & 0 \\ 0 & 0 & 0 & 0\end{bmatrix}$$
Bentuk normalnya $\begin{bmatrix} I_2 & O\\ O & O\end{bmatrix}$, jadi rank $A$ = 2.
:::

## 5.8 Penerapan: menyelesaikan SPL

SPL dapat ditulis sebagai **matriks lengkap** (*augmented*) $[A \mid \mathbf b]$; kolom terakhir adalah ruas kanan. Operasi **baris** elementer tidak mengubah solusi SPL (sama dengan mengolah persamaan), sedangkan operasi **kolom** tidak boleh dipakai untuk SPL karena mengacak variabel.

::: contoh
SPL dari Materi Prasyarat: $x + y + z = 6$, $2x - y + z = 3$, $x + 2y - z = 2$. Matriks lengkap (kolom ke-4 = ruas kanan):
$$\begin{bmatrix}1 & \phantom{-}1 & \phantom{-}1 & 6 \\ 2 & \mathord{-}1 & \phantom{-}1 & 3 \\ 1 & \phantom{-}2 & \mathord{-}1 & 2\end{bmatrix} \xrightarrow{B_{21}^{(\mathord{-}2)}} \begin{bmatrix}1 & \phantom{-}1 & \phantom{-}1 & \phantom{-}6 \\ 0 & \mathord{-}3 & \mathord{-}1 & \mathord{-}9 \\ 1 & \phantom{-}2 & \mathord{-}1 & \phantom{-}2\end{bmatrix} \xrightarrow{B_{31}^{(\mathord{-}1)}} \begin{bmatrix}1 & \phantom{-}1 & \phantom{-}1 & \phantom{-}6 \\ 0 & \mathord{-}3 & \mathord{-}1 & \mathord{-}9 \\ 0 & \phantom{-}1 & \mathord{-}2 & \mathord{-}4\end{bmatrix}$$
$$ \xrightarrow{B_{23}} \begin{bmatrix}1 & \phantom{-}1 & \phantom{-}1 & \phantom{-}6 \\ 0 & \phantom{-}1 & \mathord{-}2 & \mathord{-}4 \\ 0 & \mathord{-}3 & \mathord{-}1 & \mathord{-}9\end{bmatrix} \xrightarrow{B_{32}^{(3)}} \begin{bmatrix}1 & 1 & \phantom{-}1 & \phantom{-0}6 \\ 0 & 1 & \mathord{-}2 & \phantom{0}\mathord{-}4 \\ 0 & 0 & \mathord{-}7 & \mathord{-}21\end{bmatrix}$$
Baris terakhir berarti $-7z = \mathord{-}21$, jadi $z = 3$. Baris kedua: $y - 2z = \mathord{-}4 \Rightarrow y = 2$. Baris pertama: $x + y + z = 6 \Rightarrow x = 1$. Hasil sama dengan cara eliminasi biasa.
:::

::: peringatan
- Mengubah baris ke-$j$ pada $B_{ij}^{(k)}$. Yang berubah hanya baris ke-$i$ (indeks pertama).
- Tertukar $B_{21}^{(\mathord{-}2)}$ (baris 2 berubah) dengan $B_{12}^{(\mathord{-}2)}$ (baris 1 berubah).
- Mengalikan satu elemen saja pada $B_i^{(k)}$; semua elemen baris itu harus dikali $k$.
- Memakai baris yang sudah berubah dan yang belum berubah secara campur aduk dalam satu langkah. Kerjakan satu operasi, tulis matriksnya, baru lanjut.
- Salah tanda: $5 + (\mathord{-}2)(\mathord{-}3) = 5 + 6 = 11$, bukan $-1$.
- Memakai operasi kolom saat menyelesaikan SPL.
:::

::: ringkasan
- Tiga operasi: tukar ($B_{ij}$), kali skalar tak-nol ($B_i^{(k)}$), tambah kelipatan baris lain ($B_{ij}^{(k)}$); versi kolom $K$.
- Invers: $B_{ij}$, $B_i^{(1/k)}$, $B_{ij}^{(\mathord{-}k)}$. Matriks elementer: operasi pada $I$; baris $\leftrightarrow EA$, kolom $\leftrightarrow AE$.
- $A \sim B$ jika saling dapat diperoleh dengan operasi elementer. Tujuan umum: eselon baris (Gauss), eselon baris tereduksi (Gauss–Jordan), bentuk normal $\begin{bmatrix}I_r & O\\ O & O\end{bmatrix}$.
:::

::: latihan
1. Lakukan berturut-turut $B_{13}$, $B_2^{(\mathord{-}1)}$, $B_{32}^{(2)}$ pada $A = \begin{bmatrix}2 & \phantom{-}1 & \mathord{-}1 \\ 0 & \mathord{-}3 & \phantom{-}4 \\ 1 & \phantom{-}2 & \phantom{-}5\end{bmatrix}$. Tulis matriks setiap langkah.
2. Lakukan berturut-turut $K_{12}$, $K_3^{(2)}$, $K_{31}^{(\mathord{-}1)}$ pada $C = \begin{bmatrix}1 & \phantom{-}0 & 2 \\ 3 & \mathord{-}1 & 4\end{bmatrix}$.
3. Tuliskan invers dari operasi $B_{23}^{(5)}$, $B_2^{(\mathord{-}4)}$, dan $K_{13}$.
4. Ubah $A = \begin{bmatrix}1 & 2 & 1 \\ 2 & 5 & 3 \\ 1 & 3 & 4\end{bmatrix}$ menjadi eselon baris tereduksi (Gauss–Jordan).
5. Tentukan matriks elementer $E$ ($3\times 3$) untuk operasi $B_{31}^{(4)}$, lalu hitung $EA$ untuk $A = \begin{bmatrix}\phantom{-}1 & 0 & \phantom{-}2 \\ \phantom{-}0 & 1 & \mathord{-}1 \\ \mathord{-}2 & 3 & \phantom{-}0\end{bmatrix}$.
6. Mengapa $B_2^{(0)}$ tidak termasuk operasi elementer? Jelaskan.
:::

# Sesi 6: Rank Matriks

::: ringkasan
**Tujuan belajar (RPS).** Menjelaskan pengertian rank matriks dan menetapkan nilai rank suatu matriks.
:::

## 6.1 Pengertian rank

**Rank** (pangkat) matriks $A$, ditulis $r(A)$ atau $\operatorname{rank}(A)$, dapat didefinisikan dengan tiga cara yang hasilnya selalu sama:

1. **Lewat eselon baris:** banyaknya baris tak-nol setelah $A$ diubah ke bentuk eselon baris dengan operasi elementer.
2. **Lewat minor:** ordo terbesar dari minor (determinan submatriks persegi) yang tidak bernilai nol.
3. **Lewat kebebasan linier** (sesi 13): banyak maksimum baris (atau kolom) yang bebas linier.

Secara intuitif, rank mengukur **banyaknya baris yang benar-benar "baru"**, yaitu baris yang tidak dapat dibentuk dari kombinasi baris lain. Jika baris ke-2 = 2 $\times$ baris ke-1, baris ke-2 tidak menambah informasi.

**Sifat-sifat rank:**

- $0 \le r(A) \le \min(m, n)$ untuk $A_{m\times n}$; $r(A) = 0$ hanya untuk matriks nol.
- Operasi elementer tidak mengubah rank; matriks ekuivalen mempunyai rank sama.
- $r(A) = r(A^T)$ (rank baris = rank kolom).
- Untuk matriks persegi $n\times n$: $r(A) = n \iff \det A \neq 0$ (non-singular, sesi 7).

## 6.2 Menentukan rank dengan operasi baris elementer

Langkah: (1) ubah ke eselon baris; (2) hitung banyak baris yang tidak seluruhnya nol.

::: contoh
**Matriks $3\times 3$ dengan rank 2.**
$$A = \begin{bmatrix}1 & 2 & 3 \\ 2 & 4 & 6 \\ 1 & 0 & 1\end{bmatrix}$$

**Langkah 1.** $B_{21}^{(\mathord{-}2)}$: $b_2 \leftarrow b_2 + (\mathord{-}2)\,b_1$, artinya baris ke-2 ditambah $(\mathord{-}2)$ kali baris ke-1; baris ke-1 sendiri tetap.
$$b_2:\ (2+(\mathord{-}2)\cdot 1,\; 4+(\mathord{-}2)\cdot 2,\; 6+(\mathord{-}2)\cdot 3) = (0,\; 0,\; 0)$$
$$\begin{bmatrix}1 & 2 & 3 \\ 2 & 4 & 6 \\ 1 & 0 & 1\end{bmatrix} \xrightarrow{\;B_{21}^{(\mathord{-}2)}\;} \begin{bmatrix}1 & 2 & 3 \\ 0 & 0 & 0 \\ 1 & 0 & 1\end{bmatrix}$$

**Langkah 2.** $B_{31}^{(\mathord{-}1)}$: $b_3 \leftarrow b_3 + (\mathord{-}1)\,b_1$, artinya baris ke-3 ditambah $(\mathord{-}1)$ kali baris ke-1; baris ke-1 sendiri tetap.
$$b_3:\ (1+(\mathord{-}1)\cdot 1,\; 0+(\mathord{-}1)\cdot 2,\; 1+(\mathord{-}1)\cdot 3) = (0,\; \mathord{-}2,\; \mathord{-}2)$$
$$\begin{bmatrix}1 & 2 & 3 \\ 0 & 0 & 0 \\ 1 & 0 & 1\end{bmatrix} \xrightarrow{\;B_{31}^{(\mathord{-}1)}\;} \begin{bmatrix}1 & \phantom{-}2 & \phantom{-}3 \\ 0 & \phantom{-}0 & \phantom{-}0 \\ 0 & \mathord{-}2 & \mathord{-}2\end{bmatrix}$$

**Langkah 3.** $B_{23}$: tukar baris ke-2 dengan baris ke-3.
$$\begin{bmatrix}1 & \phantom{-}2 & \phantom{-}3 \\ 0 & \phantom{-}0 & \phantom{-}0 \\ 0 & \mathord{-}2 & \mathord{-}2\end{bmatrix} \xrightarrow{\;B_{23}\;} \begin{bmatrix}1 & \phantom{-}2 & \phantom{-}3 \\ 0 & \mathord{-}2 & \mathord{-}2 \\ 0 & \phantom{-}0 & \phantom{-}0\end{bmatrix}$$

Ada **2 baris tak-nol**, jadi $r(A) = 2$. Hal ini wajar: baris ke-2 $A$ adalah 2 kali baris ke-1.
:::

::: contoh
**Matriks $3\times 4$ dengan rank 3.**
$$B = \begin{bmatrix}\phantom{-}1 & \mathord{-}1 & 2 & 0 \\ \phantom{-}2 & \phantom{-}1 & 0 & 3 \\ \mathord{-}1 & \phantom{-}4 & 1 & 2\end{bmatrix}$$

**Langkah 1.** $B_{21}^{(\mathord{-}2)}$: $b_2 \leftarrow b_2 + (\mathord{-}2)\,b_1$, artinya baris ke-2 ditambah $(\mathord{-}2)$ kali baris ke-1; baris ke-1 sendiri tetap.
$$b_2:\ (2+(\mathord{-}2)\cdot 1,\; 1+(\mathord{-}2)\cdot (\mathord{-}1),\; 0+(\mathord{-}2)\cdot 2,\; 3+(\mathord{-}2)\cdot 0) = (0,\; 3,\; \mathord{-}4,\; 3)$$
$$\begin{bmatrix}\phantom{-}1 & \mathord{-}1 & 2 & 0 \\ \phantom{-}2 & \phantom{-}1 & 0 & 3 \\ \mathord{-}1 & \phantom{-}4 & 1 & 2\end{bmatrix} \xrightarrow{\;B_{21}^{(\mathord{-}2)}\;} \begin{bmatrix}\phantom{-}1 & \mathord{-}1 & \phantom{-}2 & 0 \\ \phantom{-}0 & \phantom{-}3 & \mathord{-}4 & 3 \\ \mathord{-}1 & \phantom{-}4 & \phantom{-}1 & 2\end{bmatrix}$$

**Langkah 2.** $B_{31}^{(1)}$: $b_3 \leftarrow b_3 + 1\,b_1$, artinya baris ke-3 ditambah $1$ kali baris ke-1; baris ke-1 sendiri tetap.
$$b_3:\ (\mathord{-}1+1\cdot 1,\; 4+1\cdot (\mathord{-}1),\; 1+1\cdot 2,\; 2+1\cdot 0) = (0,\; 3,\; 3,\; 2)$$
$$\begin{bmatrix}\phantom{-}1 & \mathord{-}1 & \phantom{-}2 & 0 \\ \phantom{-}0 & \phantom{-}3 & \mathord{-}4 & 3 \\ \mathord{-}1 & \phantom{-}4 & \phantom{-}1 & 2\end{bmatrix} \xrightarrow{\;B_{31}^{(1)}\;} \begin{bmatrix}1 & \mathord{-}1 & \phantom{-}2 & 0 \\ 0 & \phantom{-}3 & \mathord{-}4 & 3 \\ 0 & \phantom{-}3 & \phantom{-}3 & 2\end{bmatrix}$$

**Langkah 3.** $B_{32}^{(\mathord{-}1)}$: $b_3 \leftarrow b_3 + (\mathord{-}1)\,b_2$, artinya baris ke-3 ditambah $(\mathord{-}1)$ kali baris ke-2; baris ke-2 sendiri tetap.
$$b_3:\ (0+(\mathord{-}1)\cdot 0,\; 3+(\mathord{-}1)\cdot 3,\; 3+(\mathord{-}1)\cdot (\mathord{-}4),\; 2+(\mathord{-}1)\cdot 3) = (0,\; 0,\; 7,\; \mathord{-}1)$$
$$\begin{bmatrix}1 & \mathord{-}1 & \phantom{-}2 & 0 \\ 0 & \phantom{-}3 & \mathord{-}4 & 3 \\ 0 & \phantom{-}3 & \phantom{-}3 & 2\end{bmatrix} \xrightarrow{\;B_{32}^{(\mathord{-}1)}\;} \begin{bmatrix}1 & \mathord{-}1 & \phantom{-}2 & \phantom{-}0 \\ 0 & \phantom{-}3 & \mathord{-}4 & \phantom{-}3 \\ 0 & \phantom{-}0 & \phantom{-}7 & \mathord{-}1\end{bmatrix}$$

Ketiga baris tak-nol, jadi $r(B) = 3$ (nilai maksimum karena $\min(3, 4) = 3$).
:::

::: contoh
**Matriks $4\times 3$.**
$$C = \begin{bmatrix}1 & 2 & 1 \\ 2 & 3 & 1 \\ 3 & 5 & 2 \\ 1 & 1 & 0\end{bmatrix}$$
$$\begin{bmatrix}1 & 2 & 1 \\ 2 & 3 & 1 \\ 3 & 5 & 2 \\ 1 & 1 & 0\end{bmatrix} \xrightarrow{B_{21}^{(\mathord{-}2)}} \begin{bmatrix}1 & \phantom{-}2 & \phantom{-}1 \\ 0 & \mathord{-}1 & \mathord{-}1 \\ 3 & \phantom{-}5 & \phantom{-}2 \\ 1 & \phantom{-}1 & \phantom{-}0\end{bmatrix} \xrightarrow{B_{31}^{(\mathord{-}3)}} \begin{bmatrix}1 & \phantom{-}2 & \phantom{-}1 \\ 0 & \mathord{-}1 & \mathord{-}1 \\ 0 & \mathord{-}1 & \mathord{-}1 \\ 1 & \phantom{-}1 & \phantom{-}0\end{bmatrix}$$
$$ \xrightarrow{B_{41}^{(\mathord{-}1)}} \begin{bmatrix}1 & \phantom{-}2 & \phantom{-}1 \\ 0 & \mathord{-}1 & \mathord{-}1 \\ 0 & \mathord{-}1 & \mathord{-}1 \\ 0 & \mathord{-}1 & \mathord{-}1\end{bmatrix} \xrightarrow{B_{32}^{(\mathord{-}1)}} \begin{bmatrix}1 & \phantom{-}2 & \phantom{-}1 \\ 0 & \mathord{-}1 & \mathord{-}1 \\ 0 & \phantom{-}0 & \phantom{-}0 \\ 0 & \mathord{-}1 & \mathord{-}1\end{bmatrix} \xrightarrow{B_{42}^{(\mathord{-}1)}} \begin{bmatrix}1 & \phantom{-}2 & \phantom{-}1 \\ 0 & \mathord{-}1 & \mathord{-}1 \\ 0 & \phantom{-}0 & \phantom{-}0 \\ 0 & \phantom{-}0 & \phantom{-}0\end{bmatrix}$$
Tersisa 2 baris tak-nol, jadi $r(C) = 2$. Memang baris 3 = baris 1 + baris 2 dan baris 4 = baris 2 $-$ baris 1. Untuk memeriksa sifat $r(C) = r(C^T)$, Anda dapat mereduksi
$$C^T = \begin{bmatrix}1 & 2 & 3 & 1 \\ 2 & 3 & 5 & 1 \\ 1 & 1 & 2 & 0\end{bmatrix}$$
dan hasilnya juga 2 baris tak-nol.
:::

## 6.3 Menentukan rank dengan minor

**Minor berordo $k$** dari matriks $A$ adalah determinan submatriks $k\times k$ yang diperoleh dengan memilih $k$ baris dan $k$ kolom. Rank $A$ = $r$ jika ada minor berordo $r$ yang tidak nol dan **semua** minor berordo $r + 1$ bernilai nol. Cara ini praktis untuk matriks kecil; determinan dibahas rinci di sesi 7 (untuk $2\times 2$: $\begin{vmatrix}a & b\\ c & d\end{vmatrix} = ad - bc$).

::: contoh
Untuk $A$ pada contoh pertama 6.2, satu-satunya minor berordo 3 adalah $\det A$, dan nilainya 0; sedangkan minor berordo 2 dari baris 1, 3 dan kolom 1, 2 tidak nol:
$$\det A = \begin{vmatrix}1 & 2 & 3 \\ 2 & 4 & 6 \\ 1 & 0 & 1\end{vmatrix} = 0, \qquad \begin{vmatrix}1 & 2 \\ 1 & 0\end{vmatrix} = (1)(0) - (2)(1) = \mathord{-}2 \neq 0$$
Jadi $r(A) = 2$, sama dengan hasil cara eselon.
:::

## 6.4 Rank dengan parameter

::: contoh
Tentukan nilai $k$ agar $A = \begin{bmatrix}1 & 2 & 1\\ 2 & k & 3\\ 1 & 1 & 2\end{bmatrix}$ mempunyai rank 2.

$B_{21}^{(\mathord{-}2)}$: $b_2 = (2 - 2,\; k - 4,\; 3 - 2) = (0,\; k - 4,\; 1)$. $\;B_{31}^{(\mathord{-}1)}$: $b_3 = (0,\; \mathord{-}1,\; 1)$. $\;B_{23}$ (tukar agar elemen utama baris 2 berupa angka, bukan bentuk $k - 4$):
$$\begin{bmatrix}1 & 2 & 1\\ 0 & -1 & 1\\ 0 & k - 4 & 1\end{bmatrix} \xrightarrow{B_{32}^{(k-4)}} \begin{bmatrix}1 & 2 & 1\\ 0 & -1 & 1\\ 0 & 0 & 1 + (k - 4)\end{bmatrix} = \begin{bmatrix}1 & 2 & 1\\ 0 & -1 & 1\\ 0 & 0 & k - 3\end{bmatrix}.$$
Baris ke-3 menjadi nol tepat ketika $k - 3 = 0$. Jadi $r(A) = 2$ jika $k = 3$, dan $r(A) = 3$ untuk $k \neq 3$.
:::

## 6.5 Kegunaan rank

- **Konsistensi SPL** (sesi 11–12): SPL $A\mathbf x = \mathbf b$ mempunyai solusi jika dan hanya jika $r(A) = r([A \mid \mathbf b])$. Jika rank tersebut sama dengan banyak variabel, solusinya tunggal; jika lebih kecil, solusinya tak hingga banyak.
- **Invers** (sesi 10): matriks $n\times n$ mempunyai invers jika dan hanya jika rank-nya $n$.
- **Basis dan dimensi** (sesi 14): rank = dimensi ruang baris/kolom.

::: peringatan
- Menghitung baris tak-nol **sebelum** matriks berbentuk eselon. Rank baru boleh dibaca dari bentuk eselon.
- Menganggap rank = banyak baris. Rank bisa lebih kecil dari banyak baris.
- Menyimpulkan rank dari satu minor nol. Rank $= r$ jika **ada** minor ordo $r$ yang tak-nol dan **semua** minor ordo $r + 1$ nol.
- Lupa bahwa rank tidak mungkin melebihi $\min(m, n)$.
:::

::: ringkasan
- Rank = banyak baris tak-nol pada bentuk eselon = ordo minor tak-nol terbesar.
- $0 \le r(A) \le \min(m, n)$, $r(A) = r(A^T)$, operasi elementer tidak mengubah rank.
- Matriks persegi $n\times n$: rank penuh ($n$) $\iff \det A \neq 0$.
:::

::: latihan
1. Tentukan rank $\begin{bmatrix}1 & 2 & -1\\ 2 & 4 & -2\\ 3 & 6 & -3\end{bmatrix}$.
2. Tentukan rank $\begin{bmatrix}1 & -1 & 2 & 3\\ 2 & 1 & 0 & 1\\ 3 & 0 & 2 & 4\end{bmatrix}$ dengan operasi baris elementer.
3. Tentukan rank $\begin{bmatrix}2 & 1 & 3\\ 1 & 0 & 1\\ 0 & 1 & 2\end{bmatrix}$ dengan cara minor.
4. Tentukan $k$ agar $\begin{bmatrix}1 & 2 & 3\\ 2 & 5 & k\\ 1 & 1 & 4\end{bmatrix}$ berank 2.
5. Berapa rank maksimum matriks berordo $3\times 5$? Berapa rank minimum matriks $3\times 5$ yang bukan matriks nol? Jelaskan.
:::

# Sesi 7: Determinan Matriks

::: ringkasan
**Tujuan belajar (RPS).** Menjelaskan pengertian determinan (orde dua dan tiga); menyebutkan dan menjelaskan sifat-sifat determinan; menghitung determinan dengan minor–kofaktor, teorema Laplace (ekspansi baris/kolom), dan dengan memanfaatkan sifat-sifat determinan; membedakan matriks singular dan non-singular.
:::

## 7.1 Pengertian determinan

**Determinan** adalah sebuah **bilangan (skalar)** yang dihitung dari matriks **persegi** $A$, ditulis $\det A$ atau $\left|\,A\,\right|$. Determinan memberi informasi penting:

- $\det A \neq 0$ berarti $A$ mempunyai invers, rank-nya penuh, dan SPL $A\mathbf x = \mathbf b$ mempunyai solusi tunggal;
- secara geometris, $\left|\det A\,\right|$ untuk matriks $2\times 2$ adalah luas jajargenjang yang dibentuk oleh vektor-vektor barisnya ($3\times 3$: volume paralelepipedum).

Penulisan $\left|\,A\,\right|$ memakai **garis tegak**, berbeda dengan kurung siku matriks: $\begin{bmatrix}4 & -3\\ 2 & 5\end{bmatrix}$ adalah matriks, sedangkan $\begin{vmatrix}4 & -3\\ 2 & 5\end{vmatrix}$ adalah bilangan.

## 7.2 Determinan orde dua

$$\det\begin{bmatrix}a & b\\ c & d\end{bmatrix} = \begin{vmatrix}a & b\\ c & d\end{vmatrix} = ad - bc$$
(hasil kali diagonal utama dikurangi hasil kali diagonal samping).

::: contoh
$$\begin{vmatrix}4 & \mathord{-}3 \\ 2 & \phantom{-}5\end{vmatrix} = (4)(5) - (\mathord{-}3)(2) = 20 + 6 = 26$$
$$\begin{vmatrix}\mathord{-}2 & \phantom{-}7 \\ \phantom{-}3 & \mathord{-}1\end{vmatrix} = (\mathord{-}2)(\mathord{-}1) - (7)(3) = 2 - 21 = \mathord{-}19$$
:::

## 7.3 Determinan orde tiga dengan aturan Sarrus

Untuk matriks $3\times 3$, salin kolom ke-1 dan ke-2 di sebelah kanan matriks. Jumlahkan hasil kali tiga diagonal **turun** (kiri atas ke kanan bawah), lalu kurangi dengan jumlah hasil kali tiga diagonal **naik** (kiri bawah ke kanan atas):
$$\det A = a_{11}a_{22}a_{33} + a_{12}a_{23}a_{31} + a_{13}a_{21}a_{32} - a_{13}a_{22}a_{31} - a_{11}a_{23}a_{32} - a_{12}a_{21}a_{33}.$$

::: contoh
$$A = \begin{bmatrix}3 & \phantom{-}1 & \mathord{-}2 \\ 4 & \mathord{-}1 & \phantom{-}0 \\ 2 & \phantom{-}5 & \phantom{-}6\end{bmatrix}$$
$$\begin{vmatrix}3 & \phantom{-}1 & \mathord{-}2 \\ 4 & \mathord{-}1 & \phantom{-}0 \\ 2 & \phantom{-}5 & \phantom{-}6\end{vmatrix}\;\to\;\begin{array}{ccccc}3 & \phantom{-}1 & \mathord{-}2 & 3 & \phantom{-}1 \\ 4 & \mathord{-}1 & \phantom{-}0 & 4 & \mathord{-}1 \\ 2 & \phantom{-}5 & \phantom{-}6 & 2 & \phantom{-}5\end{array}$$
$$\begin{aligned}\text{diagonal turun }(+)&:\ (3)(\mathord{-}1)(6) + (1)(0)(2) + (\mathord{-}2)(4)(5) = \mathord{-}18 + 0 - 40 = \mathord{-}58\\\text{diagonal naik }(\mathord{-})&:\ (\mathord{-}2)(\mathord{-}1)(2) + (3)(0)(5) + (1)(4)(6) = 4 + 0 + 24 = 28\end{aligned}$$
$$\det A = (\mathord{-}58) - 28 = \mathord{-}86$$
:::

::: peringatan
Aturan Sarrus **hanya berlaku untuk matriks $3\times 3$**. Untuk $4\times 4$ ke atas gunakan ekspansi kofaktor atau operasi baris.
:::

## 7.4 Minor dan kofaktor

Untuk matriks persegi $A = [a_{ij}]$:

- **Minor** $M_{ij}$ adalah determinan submatriks yang tersisa setelah **baris ke-$i$ dan kolom ke-$j$ dihapus**.
- **Kofaktor** $C_{ij} = (\mathord{-}1)^{i+j}M_{ij}$. Faktor $(\mathord{-}1)^{i+j}$ bernilai $+1$ jika $i + j$ genap dan $-1$ jika $i + j$ ganjil, membentuk pola papan catur:
$$\begin{bmatrix} + & - & +\\ - & + & -\\ + & - & + \end{bmatrix}\qquad\qquad \begin{bmatrix} + & - & + & -\\ - & + & - & +\\ + & - & + & -\\ - & + & - & + \end{bmatrix}$$

Contoh: untuk $A$ di 7.3, $M_{23}$ diperoleh dengan menghapus baris 2 dan kolom 3: $M_{23} = \begin{vmatrix}3 & 1\\ 2 & 5\end{vmatrix} = 15 - 2 = 13$, dan $C_{23} = (\mathord{-}1)^{2+3}(13) = \mathord{-}13$.

## 7.5 Ekspansi Laplace (ekspansi kofaktor)

**Teorema Laplace.** Determinan sama dengan jumlah hasil kali setiap elemen pada **satu baris (atau satu kolom) mana pun** dengan kofaktornya:
$$\det A = \sum_{j=1}^{n} a_{ij}C_{ij} = a_{i1}C_{i1} + a_{i2}C_{i2} + \dots + a_{in}C_{in} \qquad(\text{ekspansi baris ke-}i)$$
$$\det A = \sum_{i=1}^{n} a_{ij}C_{ij} = a_{1j}C_{1j} + a_{2j}C_{2j} + \dots + a_{nj}C_{nj} \qquad(\text{ekspansi kolom ke-}j)$$

Baris atau kolom mana pun yang dipilih, hasilnya **sama**. Strategi cerdas: pilih baris/kolom yang **paling banyak memuat nol**, karena suku $0\cdot C_{ij}$ tidak perlu dihitung.

::: contoh
**Ekspansi sepanjang baris ke-1** untuk $A = \begin{bmatrix}3 & 1 & -2\\ 4 & -1 & 0\\ 2 & 5 & 6\end{bmatrix}$.
$$\det A = a_{11}C_{11} + a_{12}C_{12} + a_{13}C_{13}$$
$$\begin{aligned}M_{11} &= \begin{vmatrix}\mathord{-}1 & 0 \\ \phantom{-}5 & 6\end{vmatrix} = (\mathord{-}1)(6) - (0)(5) = \mathord{-}6, & C_{11} &= (\mathord{-}1)^{1+1}\cdot (\mathord{-}6) = \mathord{-}6 \\ M_{12} &= \begin{vmatrix}4 & 0 \\ 2 & 6\end{vmatrix} = (4)(6) - (0)(2) = 24, & C_{12} &= (\mathord{-}1)^{1+2}\cdot 24 = \mathord{-}24 \\ M_{13} &= \begin{vmatrix}4 & \mathord{-}1 \\ 2 & \phantom{-}5\end{vmatrix} = (4)(5) - (\mathord{-}1)(2) = 22, & C_{13} &= (\mathord{-}1)^{1+3}\cdot 22 = 22\end{aligned}$$
$$\det A = 3\cdot (\mathord{-}6) + 1\cdot (\mathord{-}24) + (\mathord{-}2)\cdot 22 = \mathord{-}18 - 24 - 44 = \mathord{-}86$$
:::

::: contoh
**Ekspansi sepanjang baris ke-2** (memuat satu nol) untuk matriks yang sama:
$$\det A = a_{21}C_{21} + a_{22}C_{22} + a_{23}C_{23}$$
$$\begin{aligned}M_{21} &= \begin{vmatrix}1 & \mathord{-}2 \\ 5 & \phantom{-}6\end{vmatrix} = (1)(6) - (\mathord{-}2)(5) = 16, & C_{21} &= (\mathord{-}1)^{2+1}\cdot 16 = \mathord{-}16 \\ M_{22} &= \begin{vmatrix}3 & \mathord{-}2 \\ 2 & \phantom{-}6\end{vmatrix} = (3)(6) - (\mathord{-}2)(2) = 22, & C_{22} &= (\mathord{-}1)^{2+2}\cdot 22 = 22 \\ M_{23} &= \begin{vmatrix}3 & 1 \\ 2 & 5\end{vmatrix} = (3)(5) - (1)(2) = 13, & C_{23} &= (\mathord{-}1)^{2+3}\cdot 13 = \mathord{-}13\end{aligned}$$
$$\det A = 4\cdot (\mathord{-}16) + (\mathord{-}1)\cdot 22 + 0\cdot (\mathord{-}13) = \mathord{-}64 - 22 + 0 = \mathord{-}86$$
**Ekspansi sepanjang kolom ke-3:**
$$\det A = a_{13}C_{13} + a_{23}C_{23} + a_{33}C_{33}$$
$$\begin{aligned}M_{13} &= \begin{vmatrix}4 & \mathord{-}1 \\ 2 & \phantom{-}5\end{vmatrix} = (4)(5) - (\mathord{-}1)(2) = 22, & C_{13} &= (\mathord{-}1)^{1+3}\cdot 22 = 22 \\ M_{23} &= \begin{vmatrix}3 & 1 \\ 2 & 5\end{vmatrix} = (3)(5) - (1)(2) = 13, & C_{23} &= (\mathord{-}1)^{2+3}\cdot 13 = \mathord{-}13 \\ M_{33} &= \begin{vmatrix}3 & \phantom{-}1 \\ 4 & \mathord{-}1\end{vmatrix} = (3)(\mathord{-}1) - (1)(4) = \mathord{-}7, & C_{33} &= (\mathord{-}1)^{3+3}\cdot (\mathord{-}7) = \mathord{-}7\end{aligned}$$
$$\det A = (\mathord{-}2)\cdot 22 + 0\cdot (\mathord{-}13) + 6\cdot (\mathord{-}7) = \mathord{-}44 + 0 - 42 = \mathord{-}86$$
Ketiga ekspansi dan aturan Sarrus memberikan hasil yang sama, $\det A = \mathord{-}86$. Menghitung dengan dua cara adalah **cara terbaik memeriksa jawaban**.
:::

Matriks semua kofaktor $A$ adalah
$$[C_{ij}] = \begin{bmatrix}\phantom{0}\mathord{-}6 & \mathord{-}24 & \phantom{-}22 \\ \mathord{-}16 & \phantom{-}22 & \mathord{-}13 \\ \phantom{0}\mathord{-}2 & \phantom{0}\mathord{-}8 & \phantom{0}\mathord{-}7\end{bmatrix}$$
(matriks ini nanti dipakai untuk adjoin di sesi 9). Menariknya, jika elemen suatu baris dikalikan dengan kofaktor **baris lain**, hasilnya selalu 0:
$$a_{11}C_{21} + a_{12}C_{22} + a_{13}C_{23} = 3\cdot (\mathord{-}16) + 1\cdot 22 + (\mathord{-}2)\cdot (\mathord{-}13) = \mathord{-}48 + 22 + 26 = 0$$

::: contoh
**Determinan $4\times 4$.**
$$A = \begin{bmatrix}1 & 0 & 2 & \mathord{-}1 \\ 3 & 0 & 0 & \phantom{-}5 \\ 2 & 1 & 4 & \mathord{-}3 \\ 1 & 0 & 5 & \phantom{-}0\end{bmatrix}$$
Kolom ke-2 memuat tiga nol, jadi ekspansi sepanjang kolom ke-2 hanya menyisakan satu suku: $\det A = a_{32}C_{32}$, dengan $a_{32} = 1$. Hapus baris 3 dan kolom 2:
$$M_{32} = \begin{vmatrix}1 & 2 & \mathord{-}1 \\ 3 & 0 & \phantom{-}5 \\ 1 & 5 & \phantom{-}0\end{vmatrix}$$
Hitung minor $3\times 3$ ini dengan ekspansi baris ke-1:
$$\det M_{32} = a_{11}C_{11} + a_{12}C_{12} + a_{13}C_{13}$$
$$\begin{aligned}M_{11} &= \begin{vmatrix}0 & 5 \\ 5 & 0\end{vmatrix} = (0)(0) - (5)(5) = \mathord{-}25, & C_{11} &= (\mathord{-}1)^{1+1}\cdot (\mathord{-}25) = \mathord{-}25 \\ M_{12} &= \begin{vmatrix}3 & 5 \\ 1 & 0\end{vmatrix} = (3)(0) - (5)(1) = \mathord{-}5, & C_{12} &= (\mathord{-}1)^{1+2}\cdot (\mathord{-}5) = 5 \\ M_{13} &= \begin{vmatrix}3 & 0 \\ 1 & 5\end{vmatrix} = (3)(5) - (0)(1) = 15, & C_{13} &= (\mathord{-}1)^{1+3}\cdot 15 = 15\end{aligned}$$
$$\det M_{32} = 1\cdot (\mathord{-}25) + 2\cdot 5 + (\mathord{-}1)\cdot 15 = \mathord{-}25 + 10 - 15 = \mathord{-}30$$
Maka
$$\det A = a_{32}C_{32} = (1)\cdot(\mathord{-}1)^{3+2}\cdot(\mathord{-}30) = (1)(\mathord{-}1)(\mathord{-}30) = 30$$
:::

## 7.6 Sifat-sifat determinan

Misalkan $A$ matriks persegi berordo $n$.

| No | Sifat | Kaitan dengan operasi elementer |
|-|---------------|--------|
| 1 | $\det A^T = \det A$ | sifat baris juga berlaku untuk kolom |
| 2 | Jika ada baris (kolom) yang semua elemennya 0, maka $\det A = 0$ | |
| 3 | Jika dua baris (kolom) sama atau sebanding, maka $\det A = 0$ | |
| 4 | Menukar dua baris (kolom) mengubah tanda determinan | $\det(B_{ij}A) = \mathord{-}\det A$ |
| 5 | Mengalikan satu baris (kolom) dengan $k$ mengalikan determinan dengan $k$ | $\det(B_i^{(k)}A) = k\det A$ |
| 6 | Menambah baris (kolom) dengan kelipatan baris (kolom) lain tidak mengubah determinan | $\det(B_{ij}^{(k)}A) = \det A$ |
| 7 | Determinan matriks segitiga (atau diagonal) = hasil kali elemen diagonal utama | $\det I = 1$ |
| 8 | $\det(kA) = k^n\det A$ | semua $n$ baris dikali $k$ |
| 9 | $\det(AB) = \det A\cdot\det B$ | |
| 10 | Jika $A$ mempunyai invers, $\det(A^{-1}) = \dfrac{1}{\det A}$ | |

::: contoh
**Memeriksa sifat 1, 4, 5, 6, dan 8 dengan angka.**
$$A = \begin{bmatrix}2 & \phantom{-}1 & 3 \\ 1 & \mathord{-}1 & 0 \\ 4 & \phantom{-}2 & 1\end{bmatrix}, \qquad \det A = 15$$

| Matriks | Operasi | Determinan | Sifat |
|----------|------|----|------|
| $A^T = \begin{bmatrix}2 & \phantom{-}1 & 4 \\ 1 & \mathord{-}1 & 2 \\ 3 & \phantom{-}0 & 1\end{bmatrix}$ | transpos | $15$ | tetap |
| $\begin{bmatrix}1 & \mathord{-}1 & 0 \\ 2 & \phantom{-}1 & 3 \\ 4 & \phantom{-}2 & 1\end{bmatrix}$ | $B_{12}$ | $-15$ | berganti tanda |
| $\begin{bmatrix}2 & \phantom{-}1 & 3 \\ 3 & \mathord{-}3 & 0 \\ 4 & \phantom{-}2 & 1\end{bmatrix}$ | $B_2^{(3)}$ | $45$ | dikali 3 |
| $\begin{bmatrix}2 & \phantom{-}1 & \phantom{-}3 \\ 1 & \mathord{-}1 & \phantom{-}0 \\ 0 & \phantom{-}0 & \mathord{-}5\end{bmatrix}$ | $B_{31}^{(\mathord{-}2)}$ | $15$ | tetap |
| $2A = \begin{bmatrix}4 & \phantom{-}2 & 6 \\ 2 & \mathord{-}2 & 0 \\ 8 & \phantom{-}4 & 2\end{bmatrix}$ | semua baris $\times 2$ | $120$ | dikali $2^3 = 8$ |
:::

::: contoh
**Sifat 3 dan 7.**
$$\begin{vmatrix}1 & \mathord{-}2 & 3 \\ 2 & \mathord{-}4 & 6 \\ 5 & \phantom{-}0 & 7\end{vmatrix} = 0 \quad(\text{baris 2} = 2\times\text{baris 1})$$
$$\begin{vmatrix}2 & \phantom{-}7 & \mathord{-}1 \\ 0 & \mathord{-}3 & \phantom{-}5 \\ 0 & \phantom{-}0 & \phantom{-}4\end{vmatrix} = (2)(\mathord{-}3)(4) = \mathord{-}24$$
:::

::: contoh
**Sifat 9, dan peringatan bahwa determinan tidak bersifat penjumlahan.**
$$A = \begin{bmatrix}2 & 1 \\ 1 & 3\end{bmatrix},\ B = \begin{bmatrix}1 & \mathord{-}2 \\ 4 & \phantom{-}0\end{bmatrix},\ AB = \begin{bmatrix}\phantom{0}6 & \mathord{-}4 \\ 13 & \mathord{-}2\end{bmatrix}$$
$$\det A = 5,\quad \det B = 8,\quad \det(AB) = (6)(\mathord{-}2) - (\mathord{-}4)(13) = 40 = (5)(8)$$
$$\det(A+B) = \begin{vmatrix}3 & \mathord{-}1 \\ 5 & \phantom{-}3\end{vmatrix} = (3)(3) - (\mathord{-}1)(5) = 14 \neq \det A + \det B = 13$$
:::

## 7.7 Menghitung determinan dengan operasi baris elementer

Gunakan operasi baris untuk mengubah $A$ menjadi **matriks segitiga atas**, lalu kalikan elemen diagonalnya, sambil **mencatat** efek setiap operasi (sifat 4–6):

- $B_{ij}$: kalikan dengan $-1$;
- $B_i^{(k)}$: determinan ikut terkali $k$, jadi $\det A = \dfrac{1}{k}\det(\text{hasil})$;
- $B_{ij}^{(k)}$: tidak berubah (paling aman dipakai).

::: contoh
$$A = \begin{bmatrix}\phantom{-}2 & 4 & \mathord{-}2 \\ \phantom{-}1 & 3 & \phantom{-}2 \\ \mathord{-}3 & 1 & \phantom{-}5\end{bmatrix}$$
$$\begin{bmatrix}\phantom{-}2 & 4 & \mathord{-}2 \\ \phantom{-}1 & 3 & \phantom{-}2 \\ \mathord{-}3 & 1 & \phantom{-}5\end{bmatrix} \xrightarrow{B_{1}^{(1/2)}} \begin{bmatrix}\phantom{-}1 & 2 & \mathord{-}1 \\ \phantom{-}1 & 3 & \phantom{-}2 \\ \mathord{-}3 & 1 & \phantom{-}5\end{bmatrix} \xrightarrow{B_{21}^{(\mathord{-}1)}} \begin{bmatrix}\phantom{-}1 & 2 & \mathord{-}1 \\ \phantom{-}0 & 1 & \phantom{-}3 \\ \mathord{-}3 & 1 & \phantom{-}5\end{bmatrix}$$
$$ \xrightarrow{B_{31}^{(3)}} \begin{bmatrix}1 & 2 & \mathord{-}1 \\ 0 & 1 & \phantom{-}3 \\ 0 & 7 & \phantom{-}2\end{bmatrix} \xrightarrow{B_{32}^{(\mathord{-}7)}} \begin{bmatrix}1 & 2 & \phantom{0}\mathord{-}1 \\ 0 & 1 & \phantom{-0}3 \\ 0 & 0 & \mathord{-}19\end{bmatrix}$$
Operasi yang dipakai: $B_1^{(1/2)}$ (determinan ikut terkali $\tfrac12$) lalu tiga operasi $B_{ij}^{(k)}$ (tidak berubah). Hasil akhirnya segitiga atas dengan determinan $(1)(1)(\mathord{-}19) = \mathord{-}19$. Maka
$$\tfrac12\det A = \mathord{-}19 \quad\Longrightarrow\quad \det A = 2\cdot(\mathord{-}19) = \mathord{-}38.$$
Cara lain yang setara: "keluarkan" faktor 2 dari baris pertama, $\det A = 2\begin{vmatrix}1 & 2 & -1\\ 1 & 3 & 2\\ -3 & 1 & 5\end{vmatrix}$.
:::

Cara ini sangat efisien untuk matriks besar. Untuk matriks $3\times 3$, gabungan keduanya sering paling praktis: buat beberapa nol dengan $B_{ij}^{(k)}$, lalu ekspansi kofaktor sepanjang baris/kolom yang banyak nolnya.

## 7.8 Contoh terpadu: determinan dari hasil operasi matriks

Soal sering meminta determinan dari ekspresi seperti $AB + C$. Kerjakan **berurutan**: hitung matriksnya dulu, baru determinannya. Tidak ada rumus pintas $\det(AB + C) = \det A\det B + \det C$.

::: contoh
Hitung $\det(AB + C)$ dengan ekspansi minor–kofaktor jika
$$A = \begin{bmatrix}\phantom{-}1 & 0 & 2 \\ \mathord{-}1 & 3 & 1 \\ \phantom{-}2 & 1 & 0\end{bmatrix},\quad B = \begin{bmatrix}2 & \phantom{-}1 & 0 \\ 0 & \mathord{-}1 & 3 \\ 1 & \phantom{-}2 & 1\end{bmatrix},\quad C = \begin{bmatrix}\phantom{-}1 & \mathord{-}2 & 0 \\ \phantom{-}3 & \phantom{-}0 & 1 \\ \mathord{-}1 & \phantom{-}1 & 2\end{bmatrix}$$
*Langkah 1: hitung $AB$* (baris kali kolom).

| Kolom 1 | Kolom 2 | Kolom 3 |
|---|---|---|
| $c_{11} = 1\cdot 2 + 0\cdot 0 + 2\cdot 1 = 4$ | $c_{12} = 1\cdot 1 + 0\cdot (\mathord{-}1) + 2\cdot 2 = 5$ | $c_{13} = 1\cdot 0 + 0\cdot 3 + 2\cdot 1 = 2$ |
| $c_{21} = (\mathord{-}1)\cdot 2 + 3\cdot 0 + 1\cdot 1 = \mathord{-}1$ | $c_{22} = (\mathord{-}1)\cdot 1 + 3\cdot (\mathord{-}1) + 1\cdot 2 = \mathord{-}2$ | $c_{23} = (\mathord{-}1)\cdot 0 + 3\cdot 3 + 1\cdot 1 = 10$ |
| $c_{31} = 2\cdot 2 + 1\cdot 0 + 0\cdot 1 = 4$ | $c_{32} = 2\cdot 1 + 1\cdot (\mathord{-}1) + 0\cdot 2 = 1$ | $c_{33} = 2\cdot 0 + 1\cdot 3 + 0\cdot 1 = 3$ |

*Langkah 2: jumlahkan dengan $C$.*
$$AB + C = \begin{bmatrix}\phantom{-}4 & \phantom{-}5 & \phantom{0}2 \\ \mathord{-}1 & \mathord{-}2 & 10 \\ \phantom{-}4 & \phantom{-}1 & \phantom{0}3\end{bmatrix} + \begin{bmatrix}\phantom{-}1 & \mathord{-}2 & 0 \\ \phantom{-}3 & \phantom{-}0 & 1 \\ \mathord{-}1 & \phantom{-}1 & 2\end{bmatrix} = \begin{bmatrix}5 & \phantom{-}3 & \phantom{0}2 \\ 2 & \mathord{-}2 & 11 \\ 3 & \phantom{-}2 & \phantom{0}5\end{bmatrix}$$
*Langkah 3: ekspansi kofaktor sepanjang baris ke-1.*
$$\det (AB+C) = a_{11}C_{11} + a_{12}C_{12} + a_{13}C_{13}$$
$$\begin{aligned}M_{11} &= \begin{vmatrix}\mathord{-}2 & 11 \\ \phantom{-}2 & \phantom{0}5\end{vmatrix} = (\mathord{-}2)(5) - (11)(2) = \mathord{-}32, & C_{11} &= (\mathord{-}1)^{1+1}\cdot (\mathord{-}32) = \mathord{-}32 \\ M_{12} &= \begin{vmatrix}2 & 11 \\ 3 & \phantom{0}5\end{vmatrix} = (2)(5) - (11)(3) = \mathord{-}23, & C_{12} &= (\mathord{-}1)^{1+2}\cdot (\mathord{-}23) = 23 \\ M_{13} &= \begin{vmatrix}2 & \mathord{-}2 \\ 3 & \phantom{-}2\end{vmatrix} = (2)(2) - (\mathord{-}2)(3) = 10, & C_{13} &= (\mathord{-}1)^{1+3}\cdot 10 = 10\end{aligned}$$
$$\det (AB+C) = 5\cdot (\mathord{-}32) + 3\cdot 23 + 2\cdot 10 = \mathord{-}160 + 69 + 20 = \mathord{-}71$$
*Langkah 4: cek dengan Sarrus.*
$$\begin{vmatrix}5 & \phantom{-}3 & \phantom{0}2 \\ 2 & \mathord{-}2 & 11 \\ 3 & \phantom{-}2 & \phantom{0}5\end{vmatrix}\;\to\;\begin{array}{ccccc}5 & \phantom{-}3 & \phantom{0}2 & 5 & \phantom{-}3 \\ 2 & \mathord{-}2 & 11 & 2 & \mathord{-}2 \\ 3 & \phantom{-}2 & \phantom{0}5 & 3 & \phantom{-}2\end{array}$$
$$\begin{aligned}\text{diagonal turun }(+)&:\ (5)(\mathord{-}2)(5) + (3)(11)(3) + (2)(2)(2) = \mathord{-}50 + 99 + 8 = 57\\\text{diagonal naik }(\mathord{-})&:\ (2)(\mathord{-}2)(3) + (5)(11)(2) + (3)(2)(5) = \mathord{-}12 + 110 + 30 = 128\end{aligned}$$
$$\det (AB+C) = 57 - 128 = \mathord{-}71$$
Jadi $\det(AB + C) = \mathord{-}71$. Sebagai pembanding, $\det A = \mathord{-}15$, $\det B = \mathord{-}11$, $\det C = 13$, sehingga $\det A\det B + \det C = 178$, jelas **berbeda**. Pintasan itu salah.
:::

## 7.9 Matriks singular dan non-singular

- Matriks persegi $A$ **singular** jika $\det A = 0$. Matriks singular **tidak mempunyai invers**, rank-nya kurang dari $n$, dan baris-barisnya saling bergantung.
- Matriks persegi $A$ **non-singular** jika $\det A \neq 0$. Matriks non-singular **mempunyai invers**, rank-nya $n$, dan SPL $A\mathbf x = \mathbf b$ mempunyai tepat satu solusi.

$$\det\begin{bmatrix}1 & 2 & 3 \\ 4 & 5 & 6 \\ 7 & 8 & 9\end{bmatrix} = 0\ (\text{singular}), \qquad \det\begin{bmatrix}4 & \mathord{-}3 \\ 2 & \phantom{-}5\end{bmatrix} = 26 \neq 0\ (\text{non-singular})$$

::: contoh
Tentukan $x$ agar $\begin{bmatrix} x & 2\\ 3 & x + 1\end{bmatrix}$ singular. Syarat: $x(x + 1) - 6 = 0 \iff x^2 + x - 6 = 0 \iff (x + 3)(x - 2) = 0$, jadi $x = 2$ atau $x = \mathord{-}3$.
:::

::: peringatan
- Lupa tanda $(\mathord{-}1)^{i+j}$ pada kofaktor, atau memakai pola tanda yang salah (posisi $(1,2)$, $(2,1)$, $(2,3)$, $(3,2)$ bertanda negatif).
- Salah menghapus baris/kolom saat membuat minor. Tutup baris $i$ dan kolom $j$ dengan jari, salin sisanya.
- Menerapkan Sarrus pada matriks $4\times 4$.
- Menulis $\det(kA) = k\det A$; yang benar $k^n\det A$.
- Menganggap $\det(A + B) = \det A + \det B$ atau $\det(AB + C) = \det A\det B + \det C$.
- Melakukan $B_i^{(k)}$ atau $B_{ij}$ saat menghitung determinan dengan operasi baris tanpa mencatat faktor $k$ atau perubahan tanda.
- Kesalahan tanda di $ad - bc$: $(4)(5) - (\mathord{-}3)(2) = 20 + 6$, bukan $20 - 6$.
:::

::: ringkasan
- $2\times 2$: $ad - bc$. $3\times 3$: Sarrus (hanya $3\times 3$) atau kofaktor.
- $M_{ij}$: hapus baris $i$ kolom $j$; $C_{ij} = (\mathord{-}1)^{i+j}M_{ij}$; $\det A = \sum_j a_{ij}C_{ij}$ (baris mana pun) $= \sum_i a_{ij}C_{ij}$ (kolom mana pun).
- Sifat: $\det A^T = \det A$; tukar baris $\to$ tanda berubah; kali baris dengan $k \to$ determinan $\times k$; tambah kelipatan baris $\to$ tetap; segitiga $\to$ hasil kali diagonal; $\det(kA) = k^n\det A$; $\det(AB) = \det A\det B$.
- Singular $\iff \det A = 0 \iff$ tidak punya invers.
:::

::: latihan
1. Hitung $\begin{vmatrix}5 & -2\\ 3 & 4\end{vmatrix}$ dan $\begin{vmatrix}-3 & -6\\ 2 & 4\end{vmatrix}$. Apa yang istimewa dari determinan kedua?
2. Hitung determinan $A = \begin{bmatrix}1 & -2 & 3\\ 2 & 0 & -1\\ 4 & 1 & 2\end{bmatrix}$ dengan aturan Sarrus, lalu periksa dengan ekspansi kofaktor sepanjang baris ke-2.
3. Hitung determinan $A = \begin{bmatrix}2 & \phantom{-}0 & 1 & 3 \\ 0 & \phantom{-}0 & 4 & 0 \\ 1 & \mathord{-}1 & 2 & 5 \\ 3 & \phantom{-}0 & 0 & 1\end{bmatrix}$ dengan memilih baris/kolom yang paling efisien.
4. Diketahui $A$ berordo $3\times 3$ dengan $\det A = \mathord{-}4$. Tentukan $\det A^T$, $\det(3A)$, $\det(B_{12}A)$, $\det(B_2^{(5)}A)$, $\det(B_{31}^{(7)}A)$, dan $\det(A^2)$.
5. Tentukan $x$ agar $\begin{vmatrix}x & 2\\ 3 & x - 1\end{vmatrix} = 0$.
6. Hitung $\begin{vmatrix}2 & 5 & -1 & 7\\ 0 & -3 & 4 & 1\\ 0 & 0 & 1 & 6\\ 0 & 0 & 0 & 4\end{vmatrix}$ tanpa ekspansi panjang. Sifat apa yang dipakai?
:::

# Gambaran Besar Setelah UTS (Sesi 9–15)

Bab ini hanya memberi gambaran agar Anda melihat ke mana materi sesi 1–7 akan dipakai. Pembahasan lengkapnya ada di perkuliahan setelah UTS.

## Sesi 9: Matriks adjoin

**Adjoin** (adjugate) matriks persegi $A$ adalah **transpos dari matriks kofaktornya**: $\operatorname{adj}A = [C_{ij}]^T$. Jadi seluruh keterampilan menghitung minor dan kofaktor dari sesi 7 dipakai langsung, ditambah transpos dari sesi 3. Untuk matriks $2\times 2$ hasilnya sederhana: $\operatorname{adj}\begin{bmatrix}a & b\\ c & d\end{bmatrix} = \begin{bmatrix}d & -b\\ -c & a\end{bmatrix}$ (tukar diagonal utama, ubah tanda diagonal samping). Sifat kuncinya: $A\,(\operatorname{adj}A) = (\det A)\,I$.

## Sesi 10: Matriks invers

Matriks $A^{-1}$ adalah **invers** dari $A$ jika $AA^{-1} = A^{-1}A = I$. Invers hanya ada untuk matriks **non-singular** ($\det A \neq 0$). Dua cara mencarinya:

1. **Dengan adjoin:** $A^{-1} = \dfrac{1}{\det A}\operatorname{adj}A$. Contoh:
$$A = \begin{bmatrix}4 & \mathord{-}3 \\ 2 & \phantom{-}5\end{bmatrix},\quad \operatorname{adj}A = \begin{bmatrix}\phantom{-}5 & 3 \\ \mathord{-}2 & 4\end{bmatrix},\quad A^{-1} = \frac{1}{\det A}\operatorname{adj}A = \frac{1}{26}\begin{bmatrix}\phantom{-}5 & 3 \\ \mathord{-}2 & 4\end{bmatrix}$$
2. **Dengan transformasi elementer (Gauss–Jordan):** bentuk $[A \mid I]$, lakukan operasi baris hingga ruas kiri menjadi $I$; ruas kanan otomatis menjadi $A^{-1}$. Ini memakai langsung keterampilan sesi 5 (contoh 5.6 menunjukkan matriks yang ekuivalen dengan $I$).

## Sesi 11: Sistem persamaan linier homogen

SPL **homogen** berbentuk $A\mathbf x = \mathbf 0$ (semua ruas kanan nol). SPL ini selalu mempunyai **jawab trivial** $\mathbf x = \mathbf 0$. Pertanyaan pentingnya: adakah **jawab non-trivial** (tidak semua nol)? Jawabannya ditentukan oleh rank (sesi 6) dan determinan (sesi 7): jawab non-trivial ada jika dan hanya jika $r(A) <$ banyak variabel; untuk $A$ persegi, jika dan hanya jika $\det A = 0$. Contoh: $x + 2y = 0$, $2x + 4y = 0$ mempunyai determinan koefisien $\begin{vmatrix}1 & 2\\ 2 & 4\end{vmatrix} = 0$, sehingga selain $(0, 0)$ ada jawab lain seperti $(2, \mathord{-}1)$.

## Sesi 12: Sistem persamaan linier non-homogen

SPL **non-homogen** $A\mathbf x = \mathbf b$ dengan $\mathbf b \neq \mathbf 0$ dapat tidak punya solusi, punya solusi tunggal, atau tak hingga banyak solusi (dibedakan dengan $r(A)$ dan $r([A \mid \mathbf b])$). Penyelesaiannya memakai eliminasi Gauss/Gauss–Jordan (sesi 5), invers ($\mathbf x = A^{-1}\mathbf b$), atau **aturan Cramer** untuk $\det A \neq 0$: $x_i = \dfrac{\det A_i}{\det A}$, dengan $A_i$ adalah $A$ yang kolom ke-$i$-nya diganti $\mathbf b$. Contoh untuk $2x + y = 5$, $x - 3y = \mathord{-}8$:
$$D = \begin{vmatrix}2 & \phantom{-}1 \\ 1 & \mathord{-}3\end{vmatrix} = \mathord{-}7,\quad D_x = \begin{vmatrix}\phantom{-}5 & \phantom{-}1 \\ \mathord{-}8 & \mathord{-}3\end{vmatrix} = \mathord{-}7,\quad D_y = \begin{vmatrix}2 & \phantom{-}5 \\ 1 & \mathord{-}8\end{vmatrix} = \mathord{-}21$$
$$x = \frac{D_x}{D} = \frac{-7}{-7} = 1,\qquad y = \frac{D_y}{D} = \frac{-21}{-7} = 3$$

## Sesi 13: Ruang vektor

**Ruang vektor** adalah himpunan objek (vektor) yang dapat dijumlahkan dan dikalikan skalar dengan memenuhi aturan-aturan seperti sifat operasi vektor di subbab 2.4. Contohnya $\mathbb{R}^n$, himpunan matriks $m\times n$, dan himpunan polinom. **Ruang vektor bagian** (subruang) adalah himpunan bagian yang tetap tertutup terhadap penjumlahan dan perkalian skalar. Himpunan vektor $\{\vec v_1, \dots, \vec v_k\}$ disebut **bebas linier** jika $c_1\vec v_1 + \dots + c_k\vec v_k = \vec 0$ hanya dipenuhi oleh $c_1 = \dots = c_k = 0$; jika tidak, **bergantung linier**. Pemeriksaannya berujung pada SPL homogen (sesi 11), rank (sesi 6), atau determinan (sesi 7).

## Sesi 14: Kombinasi linier, basis, dan dimensi

Vektor $\vec w$ adalah **kombinasi linier** dari $\vec v_1, \dots, \vec v_k$ jika $\vec w = c_1\vec v_1 + \dots + c_k\vec v_k$ untuk suatu skalar $c_i$. Contoh: $(7, 1) = 2(2, \mathord{-}1) + 3(1, 1)$. Mencari $c_i$ sama dengan menyelesaikan SPL. **Basis** suatu ruang vektor adalah himpunan vektor yang bebas linier dan dapat membentuk semua vektor di ruang itu; banyaknya vektor basis disebut **dimensi**. Basis baku $\mathbb{R}^3$ adalah $\{\mathbf i, \mathbf j, \mathbf k\}$ dari sesi 2, sehingga dimensinya 3. Dimensi ruang baris suatu matriks sama dengan rank-nya (sesi 6).

## Sesi 15: Transformasi vektor linier

**Transformasi linier** $T: \mathbb{R}^n \to \mathbb{R}^m$ adalah fungsi yang memenuhi $T(\vec u + \vec v) = T(\vec u) + T(\vec v)$ dan $T(k\vec u) = kT(\vec u)$. Setiap transformasi linier dapat ditulis sebagai perkalian dengan sebuah **matriks baku** $A$: $T(\vec x) = A\vec x$ (perkalian matriks sesi 3). Contohnya rotasi $90^\circ$ di sesi 1. Istilah penting: **peta** (bayangan) $T(\vec x)$ dan **prapeta** $\vec x$; **ruang peta** (*range*) dan **ruang nol** (*kernel*, himpunan $\vec x$ dengan $T(\vec x) = \vec 0$, yaitu solusi SPL homogen); **produk (komposisi) transformasi** $T_2\circ T_1$ yang matriksnya adalah hasil kali $A_2A_1$ (urutan penting, karena perkalian matriks tidak komutatif); serta **persamaan bayangan garis** setelah ditransformasikan.

::: ringkasan
Semua materi setelah UTS dibangun dari sesi 1–7: kofaktor dan transpos $\to$ adjoin; determinan dan operasi baris $\to$ invers dan Cramer; rank $\to$ SPL, bebas linier, dimensi; perkalian matriks $\to$ transformasi linier. Menguasai sesi 1–7 dengan baik berarti setengah jalan menuju UAS.
:::

# Persiapan UTS

## Ringkasan padat sesi 1–7

| Topik | Inti yang harus dikuasai |
|----|---------------|
| Vektor | $\overrightarrow{PQ} = Q - P$; $\vec u \pm \vec v$, $k\vec u$ per komponen; $\|\vec u\| = \sqrt{\sum u_i^2}$; $\vec u\cdot\vec v = \sum u_iv_i = \|\vec u\|\|\vec v\|\cos\theta$; tegak lurus $\iff \vec u\cdot\vec v = 0$ |
| Notasi matriks | $A = [a_{ij}]_{m\times n}$, $i$ baris, $j$ kolom; sama $\iff$ ordo sama dan elemen seletak sama |
| Jumlah, skalar | $A \pm B$ (ordo sama), $kA$ (semua elemen) |
| Perkalian | $(m\times n)(n\times p) = m\times p$; $c_{ij}$ = baris $i$ $\cdot$ kolom $j$; umumnya $AB \neq BA$ |
| Transpos | baris jadi kolom; $(A^T)^T = A$, $(A + B)^T = A^T + B^T$, $(kA)^T = kA^T$, $(AB)^T = B^TA^T$ |
| Jenis matriks | nol, baris, kolom, persegi, diagonal, skalar, identitas, segitiga atas/bawah, simetris, miring simetris, idempoten, nilpoten, involutori, ortogonal |
| Operasi elementer | $B_{ij}$ tukar; $B_i^{(k)}$ kali $k \neq 0$; $B_{ij}^{(k)}$: baris $i$ + $k\times$ baris $j$; kolom: $K$; invers $B_{ij}$, $B_i^{(1/k)}$, $B_{ij}^{(\mathord{-}k)}$ |
| Rank | banyak baris tak-nol pada bentuk eselon; ordo minor tak-nol terbesar; $\le \min(m,n)$ |
| Determinan | $ad - bc$; Sarrus ($3\times 3$ saja); $C_{ij} = (\mathord{-}1)^{i+j}M_{ij}$; $\det A = \sum_j a_{ij}C_{ij}$ |
| Sifat determinan | $\det A^T = \det A$; $B_{ij}$: $\times(\mathord{-}1)$; $B_i^{(k)}$: $\times k$; $B_{ij}^{(k)}$: tetap; segitiga: hasil kali diagonal; $\det(kA) = k^n\det A$; $\det(AB) = \det A\det B$ |
| Singular | $\det A = 0$ (tidak punya invers); non-singular $\det A \neq 0$ |

## Strategi menjawab soal

**Soal hitungan (paling sering).**

1. **Salin soal dengan teliti**, terutama tanda negatif dan posisi elemen. Jika soal memuat nilai yang bergantung pada data pribadi (misalnya digit NIM), substitusikan dulu dan tulis matriks hasil substitusinya.
2. **Tulis rumus atau definisi** yang dipakai sebelum menghitung (misalnya $C_{ij} = (\mathord{-}1)^{i+j}M_{ij}$). Pada soal esai, langkah dan rumus biasanya ikut dinilai.
3. **Kerjakan bertahap** dan tulis hasil antara: untuk $\det(AB + C)$, tulis $AB$, lalu $AB + C$, baru determinannya. Untuk rangkaian operasi elementer, tulis matriks setelah **setiap** operasi beserta notasinya.
4. **Bilangan negatif selalu dalam kurung** saat disubstitusikan: $(\mathord{-}2)(5) - (3)(\mathord{-}4)$.
5. **Periksa ulang dengan cara kedua:** determinan dengan Sarrus *dan* kofaktor (atau dua baris berbeda); perkalian matriks dengan memeriksa satu-dua elemen; transpos dengan memeriksa bahwa diagonal tidak berubah.
6. Jika notasi soal meragukan, **tulis asumsi** dalam satu kalimat, lalu kerjakan konsisten.

**Soal konsep/esai.** Jawab dengan pola: *definisi* $\to$ *syarat/sifat* $\to$ *contoh kecil dengan angka*. Contoh: "Matriks simetris adalah matriks persegi dengan $A^T = A$, misalnya $\begin{bmatrix}1 & 2\\ 2 & 5\end{bmatrix}$."

**Manajemen waktu dan format.** Baca aturan format lembar jawaban (batas halaman, jenis huruf, nama file) sebelum mulai. Kerjakan soal yang paling Anda kuasai terlebih dahulu, dan sisakan waktu untuk memeriksa tanda negatif.

## Soal latihan campuran (gaya ujian)

::: latihan
1. Diketahui
$$A = \begin{bmatrix}3 & \mathord{-}1 \\ 2 & \phantom{-}0\end{bmatrix},\qquad B = \begin{bmatrix}\phantom{-}1 & 2 \\ \mathord{-}1 & 1\end{bmatrix}$$
Hitung $(A + B)(A - B) - (A - B)(A + B)$. Apakah $A$ dan $B$ komutatif? Jelaskan hubungan jawaban Anda dengan $AB$ dan $BA$.
2. Lakukan rangkaian transformasi elementer baris $B_{13}$, kemudian $B_2^{(\mathord{-}2)}$, kemudian $B_{31}^{(3)}$ pada
$$A = \begin{bmatrix}\phantom{-}1 & \phantom{-}3 & \mathord{-}2 \\ \phantom{-}2 & \mathord{-}1 & \phantom{-}0 \\ \mathord{-}1 & \phantom{-}4 & \phantom{-}5\end{bmatrix}$$
Tuliskan matriks setelah setiap langkah.
3. Dengan metode minor–kofaktor, hitung $\det(AB - C)$ jika
$$A = \begin{bmatrix}\phantom{-}2 & 1 & 0 \\ \mathord{-}1 & 3 & 2 \\ \phantom{-}0 & 1 & 1\end{bmatrix},\quad B = \begin{bmatrix}1 & \phantom{-}0 & \phantom{-}2 \\ 3 & \mathord{-}1 & \phantom{-}1 \\ 0 & \phantom{-}2 & \mathord{-}1\end{bmatrix},\quad C = \begin{bmatrix}1 & 2 & 0 \\ 0 & 1 & 3 \\ 2 & 0 & 1\end{bmatrix}$$
4. Hitung $A^T - 2B$ jika
$$A = \begin{bmatrix}\phantom{-}4 & \mathord{-}2 & \phantom{-}1 \\ \phantom{-}0 & \phantom{-}5 & \mathord{-}3 \\ \mathord{-}6 & \phantom{-}2 & \phantom{-}7\end{bmatrix},\qquad B = \begin{bmatrix}\phantom{-}1 & \phantom{-}3 & \mathord{-}2 \\ \mathord{-}1 & \phantom{-}0 & \phantom{-}4 \\ \phantom{-}2 & \mathord{-}5 & \phantom{-}1\end{bmatrix}$$
5. Hitung determinan matriks berikut dengan ekspansi kofaktor sepanjang kolom ke-2, lalu periksa dengan aturan Sarrus.
$$A = \begin{bmatrix}\phantom{-}2 & \mathord{-}3 & \phantom{-}1 \\ \phantom{-}4 & \phantom{-}0 & \mathord{-}2 \\ \mathord{-}1 & \phantom{-}5 & \phantom{-}3\end{bmatrix}$$
6. Tentukan rank matriks berikut dengan operasi baris elementer.
$$A = \begin{bmatrix}1 & 2 & \mathord{-}1 & 3 \\ 2 & 5 & \phantom{-}1 & 4 \\ 3 & 7 & \phantom{-}0 & 7\end{bmatrix}$$
7. Matriks $A$ berordo $3\times 3$ dengan $\det A = 6$. Tentukan $\det(2A)$, $\det A^T$, $\det(B_{13}A)$, $\det(A^2)$, dan $\det(A^{-1})$.
8. Tentukan semua nilai $k$ agar $\begin{bmatrix}k & 1 & 0\\ 1 & k & 1\\ 0 & 1 & k\end{bmatrix}$ singular.
9. (Esai) Jelaskan perbedaan matriks singular dan non-singular serta akibatnya terhadap invers dan rank. Berikan satu contoh masing-masing berordo $2\times 2$.
:::

# Kunci Jawaban Latihan

## Materi Prasyarat

1. \(a) $-7 + 12 = 5$; (b) $-12 - 10 = \mathord{-}22$; (c) $-9 + 9 = 0$.
2. \(a) $\tfrac{9}{12} - \tfrac{10}{12} = \mathord{-}\tfrac{1}{12}$; (b) $-\tfrac{18}{12} = \mathord{-}\tfrac32$; (c) $2 + 2 = 4$.
3. $a_{11}b_{12} + a_{12}b_{22} + a_{13}b_{32}$; $\;1 + 3 + 5 + 7 = 16$.
4. \(a) $x = 2$, $y = 3$; (b) $x = 1$, $y = 2$, $z = 3$ (cek ke ketiga persamaan).
5. $\sqrt{1 + 4 + 4} = 3$; jarak $= \sqrt{3^2 + 4^2} = 5$.
6. Misalnya $6 \div 3 = 2$ tetapi $3 \div 6 = \tfrac12$.

## Sesi 1

1. Vektor, matriks, SPL, ruang vektor, transformasi vektor linier (lihat tabel 1.1).
2. \(a) dan (d) linier; (b) memuat $x^2$ dan (c) memuat $xy$, jadi tidak linier.
3. Misalkan harga buku $b$ dan pulpen $p$: $3b + 2p = 40000$, $b + 4p = 30000$, atau $\begin{bmatrix}3 & 2\\ 1 & 4\end{bmatrix}\begin{bmatrix}b\\ p\end{bmatrix} = \begin{bmatrix}40000\\ 30000\end{bmatrix}$.
4. Jawaban terbuka, misalnya kompresi citra, sistem rekomendasi (matriks pengguna–produk), analisis jaringan sosial, simulasi fisika dalam game.

## Sesi 2

1. $\vec u + \vec v = (5, \mathord{-}3, 1)$; $2\vec u - 3\vec v = (2 - 12,\; \mathord{-}6 - 0,\; 4 + 3) = (\mathord{-}10, \mathord{-}6, 7)$; $\vec u\cdot\vec v = 4 + 0 - 2 = 2$; $\|\vec u\| = \sqrt{14}$.
2. $\overrightarrow{PQ} = (3, 4, \mathord{-}12)$; $\|\overrightarrow{PQ}\| = \sqrt{9 + 16 + 144} = 13$; vektor satuan $\left(\tfrac{3}{13}, \tfrac{4}{13}, \mathord{-}\tfrac{12}{13}\right)$.
3. $3k + 2k - 4 = 0 \Rightarrow k = \tfrac45$.
4. $\big((2)(3) - (0)(1),\; (0)(0) - (1)(3),\; (1)(1) - (2)(0)\big) = (6, \mathord{-}3, 1)$.
5. $\cos\theta = \dfrac{1}{\sqrt2\cdot 1} = \dfrac{1}{\sqrt 2}$, jadi $\theta = 45^\circ$.
6. Skalar hanya besar, vektor besar dan arah. Contoh di $\mathbb{R}^4$: (jam tidur, jam belajar, jam kerja, jam olahraga) per hari, misalnya $(7, 3, 8, 1)$.

## Sesi 3

1. $2a = 6 \Rightarrow a = 3$; $b - 1 = 4 \Rightarrow b = 5$; $c + 2 = \mathord{-}1 \Rightarrow c = \mathord{-}3$; $3 = d - 2 \Rightarrow d = 5$.
2. $2A + 3B = \begin{bmatrix}\phantom{-}7 & 10 \\ \mathord{-}6 & \phantom{0}9\end{bmatrix}$, $AB = \begin{bmatrix}\phantom{-}4 & 7 \\ \mathord{-}6 & 3\end{bmatrix}$, $BA = \begin{bmatrix}\phantom{-}2 & 11 \\ \mathord{-}4 & \phantom{0}5\end{bmatrix}$. Karena $AB \neq BA$, $A$ dan $B$ tidak komutatif.
3. $AB$: $2\times 4$; $BA$: tidak terdefinisi (kolom $B$ = 4 $\neq$ baris $A$ = 2); $BC$: $3\times 2$; $AC$: tidak terdefinisi (3 $\neq$ 4); $CA$: $4\times 3$; $ABC$: $2\times 2$.
4. $A^T = \begin{bmatrix}\phantom{-}1 & \phantom{-}0 & 5 \\ \mathord{-}2 & \phantom{-}3 & 2 \\ \phantom{-}4 & \mathord{-}1 & 6\end{bmatrix}$, sehingga $2A^T - B = \begin{bmatrix}\phantom{-}0 & \phantom{-0}0 & 13 \\ \mathord{-}5 & \phantom{-}10 & \phantom{0}2 \\ \phantom{-}9 & \phantom{0}\mathord{-}7 & 12\end{bmatrix}$.
5. $(AB)^T = \begin{bmatrix}4 & \mathord{-}6 \\ 7 & \phantom{-}3\end{bmatrix}$ dan $B^TA^T = \begin{bmatrix}4 & \mathord{-}6 \\ 7 & \phantom{-}3\end{bmatrix}$, sama.
6. $A^2 = \begin{bmatrix}\mathord{-}1 & \mathord{-}1 \\ \phantom{-}2 & \mathord{-}2\end{bmatrix}$, sehingga $A^2 - 2A + 3I = \begin{bmatrix}\phantom{-}0 & 1 \\ \mathord{-}2 & 1\end{bmatrix}$.

## Sesi 4

1. $P$: skalar (juga diagonal, simetris, segitiga atas dan bawah); $Q$: segitiga bawah; $R$: miring simetris; $S$: simetris.
2. $A^2 = \begin{bmatrix}\mathord{-}1 & \phantom{-}3 & \phantom{-}5 \\ \phantom{-}1 & \mathord{-}3 & \mathord{-}5 \\ \mathord{-}1 & \phantom{-}3 & \phantom{-}5\end{bmatrix} = A$, jadi idempoten.
3. $x = 2$, $y = \mathord{-}5$, $z = 3$.
4. $S = \begin{bmatrix}1 & 1 \\ 1 & 4\end{bmatrix}$ (simetris), $K = \begin{bmatrix}\phantom{-}0 & 2 \\ \mathord{-}2 & 0\end{bmatrix}$ (miring simetris), $S + K = A$.
5. $\begin{bmatrix}0 & 1\\ 0 & 0\end{bmatrix}^2 = O$ (nilpoten indeks 2); $\begin{bmatrix}1 & 0\\ 0 & -1\end{bmatrix}^2 = I$ (involutori).
6. $3 + 0 + (\mathord{-}6) = \mathord{-}3$.

## Sesi 5

1. $$\begin{bmatrix}2 & \phantom{-}1 & \mathord{-}1 \\ 0 & \mathord{-}3 & \phantom{-}4 \\ 1 & \phantom{-}2 & \phantom{-}5\end{bmatrix} \xrightarrow{B_{13}} \begin{bmatrix}1 & \phantom{-}2 & \phantom{-}5 \\ 0 & \mathord{-}3 & \phantom{-}4 \\ 2 & \phantom{-}1 & \mathord{-}1\end{bmatrix}$$
$$ \xrightarrow{B_{2}^{(\mathord{-}1)}} \begin{bmatrix}1 & 2 & \phantom{-}5 \\ 0 & 3 & \mathord{-}4 \\ 2 & 1 & \mathord{-}1\end{bmatrix} \xrightarrow{B_{32}^{(2)}} \begin{bmatrix}1 & 2 & \phantom{-}5 \\ 0 & 3 & \mathord{-}4 \\ 2 & 7 & \mathord{-}9\end{bmatrix}$$
2. $$\begin{bmatrix}1 & \phantom{-}0 & 2 \\ 3 & \mathord{-}1 & 4\end{bmatrix} \xrightarrow{K_{12}} \begin{bmatrix}\phantom{-}0 & 1 & 2 \\ \mathord{-}1 & 3 & 4\end{bmatrix}$$
$$ \xrightarrow{K_{3}^{(2)}} \begin{bmatrix}\phantom{-}0 & 1 & 4 \\ \mathord{-}1 & 3 & 8\end{bmatrix} \xrightarrow{K_{31}^{(\mathord{-}1)}} \begin{bmatrix}\phantom{-}0 & 1 & 4 \\ \mathord{-}1 & 3 & 9\end{bmatrix}$$
3. Invers $B_{23}^{(5)}$ adalah $B_{23}^{(\mathord{-}5)}$; invers $B_2^{(\mathord{-}4)}$ adalah $B_2^{(\mathord{-}1/4)}$; invers $K_{13}$ adalah $K_{13}$ sendiri.
4. $$\begin{bmatrix}1 & 2 & 1 \\ 2 & 5 & 3 \\ 1 & 3 & 4\end{bmatrix} \xrightarrow{B_{21}^{(\mathord{-}2)}} \begin{bmatrix}1 & 2 & 1 \\ 0 & 1 & 1 \\ 1 & 3 & 4\end{bmatrix} \xrightarrow{B_{31}^{(\mathord{-}1)}} \begin{bmatrix}1 & 2 & 1 \\ 0 & 1 & 1 \\ 0 & 1 & 3\end{bmatrix}$$
$$ \xrightarrow{B_{32}^{(\mathord{-}1)}} \begin{bmatrix}1 & 2 & 1 \\ 0 & 1 & 1 \\ 0 & 0 & 2\end{bmatrix} \xrightarrow{B_{3}^{(1/2)}} \begin{bmatrix}1 & 2 & 1 \\ 0 & 1 & 1 \\ 0 & 0 & 1\end{bmatrix} \xrightarrow{B_{23}^{(\mathord{-}1)}} \begin{bmatrix}1 & 2 & 1 \\ 0 & 1 & 0 \\ 0 & 0 & 1\end{bmatrix}$$
$$ \xrightarrow{B_{13}^{(\mathord{-}1)}} \begin{bmatrix}1 & 2 & 0 \\ 0 & 1 & 0 \\ 0 & 0 & 1\end{bmatrix} \xrightarrow{B_{12}^{(\mathord{-}2)}} \begin{bmatrix}1 & 0 & 0 \\ 0 & 1 & 0 \\ 0 & 0 & 1\end{bmatrix}$$
5. $E = \begin{bmatrix}1 & 0 & 0 \\ 0 & 1 & 0 \\ 4 & 0 & 1\end{bmatrix}$, dan $EA = \begin{bmatrix}1 & 0 & \phantom{-}2 \\ 0 & 1 & \mathord{-}1 \\ 2 & 3 & \phantom{-}8\end{bmatrix}$ (baris 3 baru $= (\mathord{-}2, 3, 0) + 4(1, 0, 2) = (2, 3, 8)$).
6. Mengalikan baris dengan 0 menghapus informasi baris itu dan tidak dapat dibalik (tidak ada $B_2^{(1/0)}$); akibatnya matriks hasil tidak ekuivalen dengan matriks semula.

## Sesi 6

1. $B_{21}^{(\mathord{-}2)}$ dan $B_{31}^{(\mathord{-}3)}$ membuat baris 2 dan 3 menjadi nol; rank $= 1$.
2. $$\begin{bmatrix}1 & \mathord{-}1 & 2 & 3 \\ 2 & \phantom{-}1 & 0 & 1 \\ 3 & \phantom{-}0 & 2 & 4\end{bmatrix} \xrightarrow{B_{21}^{(\mathord{-}2)}} \begin{bmatrix}1 & \mathord{-}1 & \phantom{-}2 & \phantom{-}3 \\ 0 & \phantom{-}3 & \mathord{-}4 & \mathord{-}5 \\ 3 & \phantom{-}0 & \phantom{-}2 & \phantom{-}4\end{bmatrix}$$
$$ \xrightarrow{B_{31}^{(\mathord{-}3)}} \begin{bmatrix}1 & \mathord{-}1 & \phantom{-}2 & \phantom{-}3 \\ 0 & \phantom{-}3 & \mathord{-}4 & \mathord{-}5 \\ 0 & \phantom{-}3 & \mathord{-}4 & \mathord{-}5\end{bmatrix} \xrightarrow{B_{32}^{(\mathord{-}1)}} \begin{bmatrix}1 & \mathord{-}1 & \phantom{-}2 & \phantom{-}3 \\ 0 & \phantom{-}3 & \mathord{-}4 & \mathord{-}5 \\ 0 & \phantom{-}0 & \phantom{-}0 & \phantom{-}0\end{bmatrix}$$
   Dua baris tak-nol, rank $= 2$ (baris 3 = baris 1 + baris 2).
3. Minor ordo 3: $\det = 2(0 - 1) - 1(2 - 0) + 3(1 - 0) = \mathord{-}2 - 2 + 3 = \mathord{-}1 \neq 0$, jadi rank $= 3$.
4. $\det = 1(20 - k) - 2(8 - k) + 3(2 - 5) = k - 5$. Rank 2 jika $k = 5$ (untuk $k = 5$ masih ada minor ordo 2 tak-nol, misalnya $\begin{vmatrix}1 & 2\\ 2 & 5\end{vmatrix} = 1$).
5. Maksimum $\min(3, 5) = 3$; minimum untuk matriks tak-nol adalah 1.

## Sesi 7

1. $(5)(4) - (\mathord{-}2)(3) = 20 + 6 = 26$; $(\mathord{-}3)(4) - (\mathord{-}6)(2) = \mathord{-}12 + 12 = 0$. Determinan kedua nol karena baris-barisnya sebanding (baris 1 $= \mathord{-}\tfrac32\times$ baris 2): matriksnya singular.
2. Sarrus:
$$\begin{vmatrix}1 & \mathord{-}2 & \phantom{-}3 \\ 2 & \phantom{-}0 & \mathord{-}1 \\ 4 & \phantom{-}1 & \phantom{-}2\end{vmatrix}\;\to\;\begin{array}{ccccc}1 & \mathord{-}2 & \phantom{-}3 & 1 & \mathord{-}2 \\ 2 & \phantom{-}0 & \mathord{-}1 & 2 & \phantom{-}0 \\ 4 & \phantom{-}1 & \phantom{-}2 & 4 & \phantom{-}1\end{array}$$
$$\begin{aligned}\text{diagonal turun }(+)&:\ (1)(0)(2) + (\mathord{-}2)(\mathord{-}1)(4) + (3)(2)(1) = 0 + 8 + 6 = 14\\\text{diagonal naik }(\mathord{-})&:\ (3)(0)(4) + (1)(\mathord{-}1)(1) + (\mathord{-}2)(2)(2) = 0 - 1 - 8 = \mathord{-}9\end{aligned}$$
$$\det A = 14 - (\mathord{-}9) = 23$$
   Ekspansi baris ke-2:
$$\det A = a_{21}C_{21} + a_{22}C_{22} + a_{23}C_{23}$$
$$\begin{aligned}M_{21} &= \begin{vmatrix}\mathord{-}2 & 3 \\ \phantom{-}1 & 2\end{vmatrix} = (\mathord{-}2)(2) - (3)(1) = \mathord{-}7, & C_{21} &= (\mathord{-}1)^{2+1}\cdot (\mathord{-}7) = 7 \\ M_{22} &= \begin{vmatrix}1 & 3 \\ 4 & 2\end{vmatrix} = (1)(2) - (3)(4) = \mathord{-}10, & C_{22} &= (\mathord{-}1)^{2+2}\cdot (\mathord{-}10) = \mathord{-}10 \\ M_{23} &= \begin{vmatrix}1 & \mathord{-}2 \\ 4 & \phantom{-}1\end{vmatrix} = (1)(1) - (\mathord{-}2)(4) = 9, & C_{23} &= (\mathord{-}1)^{2+3}\cdot 9 = \mathord{-}9\end{aligned}$$
$$\det A = 2\cdot 7 + 0\cdot (\mathord{-}10) + (\mathord{-}1)\cdot (\mathord{-}9) = 14 + 0 + 9 = 23$$
3. Ekspansi baris ke-2 (hanya $a_{23} = 4$ tak-nol): $\det A = 4\cdot C_{23} = 4\cdot(\mathord{-}1)^{2+3}M_{23}$, dengan $M_{23} = \begin{vmatrix}2 & \phantom{-}0 & 3 \\ 1 & \mathord{-}1 & 5 \\ 3 & \phantom{-}0 & 1\end{vmatrix} = 7$ (ekspansi kolom ke-2: $(\mathord{-}1)\cdot(\mathord{-}1)^{2+2}\begin{vmatrix}2 & 3\\ 3 & 1\end{vmatrix} = (\mathord{-}1)(2 - 9) = 7$). Jadi $\det A = 4\cdot(\mathord{-}7) = \mathord{-}28$.
4. $\det A^T = \mathord{-}4$; $\det(3A) = 3^3(\mathord{-}4) = \mathord{-}108$; $\det(B_{12}A) = 4$; $\det(B_2^{(5)}A) = \mathord{-}20$; $\det(B_{31}^{(7)}A) = \mathord{-}4$; $\det(A^2) = (\mathord{-}4)^2 = 16$.
5. $x(x - 1) - 6 = 0 \iff x^2 - x - 6 = 0 \iff (x - 3)(x + 2) = 0$, jadi $x = 3$ atau $x = \mathord{-}2$.
6. Matriks segitiga atas: $(2)(\mathord{-}3)(1)(4) = \mathord{-}24$.

## Persiapan UTS

1. $A+B = \begin{bmatrix}4 & 1 \\ 1 & 1\end{bmatrix}$, $A-B = \begin{bmatrix}2 & \mathord{-}3 \\ 3 & \mathord{-}1\end{bmatrix}$, $(A+B)(A-B) = \begin{bmatrix}11 & \mathord{-}13 \\ \phantom{0}5 & \phantom{0}\mathord{-}4\end{bmatrix}$, $(A-B)(A+B) = \begin{bmatrix}\phantom{0}5 & \mathord{-}1 \\ 11 & \phantom{-}2\end{bmatrix}$, selisih $= \begin{bmatrix}\phantom{-}6 & \mathord{-}12 \\ \mathord{-}6 & \phantom{0}\mathord{-}6\end{bmatrix}$. Hasilnya bukan $O$, karena $AB = \begin{bmatrix}4 & 5 \\ 2 & 4\end{bmatrix}$, $BA = \begin{bmatrix}\phantom{-}7 & \mathord{-}1 \\ \mathord{-}1 & \phantom{-}1\end{bmatrix}$ tidak sama; selisih tersebut selalu sama dengan $2(BA - AB)$.
2. $$\begin{bmatrix}\phantom{-}1 & \phantom{-}3 & \mathord{-}2 \\ \phantom{-}2 & \mathord{-}1 & \phantom{-}0 \\ \mathord{-}1 & \phantom{-}4 & \phantom{-}5\end{bmatrix} \xrightarrow{B_{13}} \begin{bmatrix}\mathord{-}1 & \phantom{-}4 & \phantom{-}5 \\ \phantom{-}2 & \mathord{-}1 & \phantom{-}0 \\ \phantom{-}1 & \phantom{-}3 & \mathord{-}2\end{bmatrix}$$
$$ \xrightarrow{B_{2}^{(\mathord{-}2)}} \begin{bmatrix}\mathord{-}1 & 4 & \phantom{-}5 \\ \mathord{-}4 & 2 & \phantom{-}0 \\ \phantom{-}1 & 3 & \mathord{-}2\end{bmatrix} \xrightarrow{B_{31}^{(3)}} \begin{bmatrix}\mathord{-}1 & \phantom{0}4 & \phantom{0}5 \\ \mathord{-}4 & \phantom{0}2 & \phantom{0}0 \\ \mathord{-}2 & 15 & 13\end{bmatrix}$$
3. $AB = \begin{bmatrix}5 & \mathord{-}1 & \phantom{-}5 \\ 8 & \phantom{-}1 & \mathord{-}1 \\ 3 & \phantom{-}1 & \phantom{-}0\end{bmatrix}$, $AB - C = \begin{bmatrix}4 & \mathord{-}3 & \phantom{-}5 \\ 8 & \phantom{-}0 & \mathord{-}4 \\ 1 & \phantom{-}1 & \mathord{-}1\end{bmatrix}$.
$$\det (AB-C) = a_{11}C_{11} + a_{12}C_{12} + a_{13}C_{13}$$
$$\begin{aligned}M_{11} &= \begin{vmatrix}0 & \mathord{-}4 \\ 1 & \mathord{-}1\end{vmatrix} = (0)(\mathord{-}1) - (\mathord{-}4)(1) = 4, & C_{11} &= (\mathord{-}1)^{1+1}\cdot 4 = 4 \\ M_{12} &= \begin{vmatrix}8 & \mathord{-}4 \\ 1 & \mathord{-}1\end{vmatrix} = (8)(\mathord{-}1) - (\mathord{-}4)(1) = \mathord{-}4, & C_{12} &= (\mathord{-}1)^{1+2}\cdot (\mathord{-}4) = 4 \\ M_{13} &= \begin{vmatrix}8 & 0 \\ 1 & 1\end{vmatrix} = (8)(1) - (0)(1) = 8, & C_{13} &= (\mathord{-}1)^{1+3}\cdot 8 = 8\end{aligned}$$
$$\det (AB-C) = 4\cdot 4 + (\mathord{-}3)\cdot 4 + 5\cdot 8 = 16 - 12 + 40 = 44$$
4. $A^T = \begin{bmatrix}\phantom{-}4 & \phantom{-}0 & \mathord{-}6 \\ \mathord{-}2 & \phantom{-}5 & \phantom{-}2 \\ \phantom{-}1 & \mathord{-}3 & \phantom{-}7\end{bmatrix}$, $A^T - 2B = \begin{bmatrix}\phantom{-}2 & \mathord{-}6 & \mathord{-}2 \\ \phantom{-}0 & \phantom{-}5 & \mathord{-}6 \\ \mathord{-}3 & \phantom{-}7 & \phantom{-}5\end{bmatrix}$.
5. Ekspansi kolom ke-2:
$$\det A = a_{12}C_{12} + a_{22}C_{22} + a_{32}C_{32}$$
$$\begin{aligned}M_{12} &= \begin{vmatrix}\phantom{-}4 & \mathord{-}2 \\ \mathord{-}1 & \phantom{-}3\end{vmatrix} = (4)(3) - (\mathord{-}2)(\mathord{-}1) = 10, & C_{12} &= (\mathord{-}1)^{1+2}\cdot 10 = \mathord{-}10 \\ M_{22} &= \begin{vmatrix}\phantom{-}2 & 1 \\ \mathord{-}1 & 3\end{vmatrix} = (2)(3) - (1)(\mathord{-}1) = 7, & C_{22} &= (\mathord{-}1)^{2+2}\cdot 7 = 7 \\ M_{32} &= \begin{vmatrix}2 & \phantom{-}1 \\ 4 & \mathord{-}2\end{vmatrix} = (2)(\mathord{-}2) - (1)(4) = \mathord{-}8, & C_{32} &= (\mathord{-}1)^{3+2}\cdot (\mathord{-}8) = 8\end{aligned}$$
$$\det A = (\mathord{-}3)\cdot (\mathord{-}10) + 0\cdot 7 + 5\cdot 8 = 30 + 0 + 40 = 70$$
   Sarrus:
$$\begin{vmatrix}\phantom{-}2 & \mathord{-}3 & \phantom{-}1 \\ \phantom{-}4 & \phantom{-}0 & \mathord{-}2 \\ \mathord{-}1 & \phantom{-}5 & \phantom{-}3\end{vmatrix}\;\to\;\begin{array}{ccccc}\phantom{-}2 & \mathord{-}3 & \phantom{-}1 & \phantom{-}2 & \mathord{-}3 \\ \phantom{-}4 & \phantom{-}0 & \mathord{-}2 & \phantom{-}4 & \phantom{-}0 \\ \mathord{-}1 & \phantom{-}5 & \phantom{-}3 & \mathord{-}1 & \phantom{-}5\end{array}$$
$$\begin{aligned}\text{diagonal turun }(+)&:\ (2)(0)(3) + (\mathord{-}3)(\mathord{-}2)(\mathord{-}1) + (1)(4)(5) = 0 - 6 + 20 = 14\\\text{diagonal naik }(\mathord{-})&:\ (1)(0)(\mathord{-}1) + (2)(\mathord{-}2)(5) + (\mathord{-}3)(4)(3) = 0 - 20 - 36 = \mathord{-}56\end{aligned}$$
$$\det A = 14 - (\mathord{-}56) = 70$$
6. $$\begin{bmatrix}1 & 2 & \mathord{-}1 & 3 \\ 2 & 5 & \phantom{-}1 & 4 \\ 3 & 7 & \phantom{-}0 & 7\end{bmatrix} \xrightarrow{B_{21}^{(\mathord{-}2)}} \begin{bmatrix}1 & 2 & \mathord{-}1 & \phantom{-}3 \\ 0 & 1 & \phantom{-}3 & \mathord{-}2 \\ 3 & 7 & \phantom{-}0 & \phantom{-}7\end{bmatrix}$$
$$ \xrightarrow{B_{31}^{(\mathord{-}3)}} \begin{bmatrix}1 & 2 & \mathord{-}1 & \phantom{-}3 \\ 0 & 1 & \phantom{-}3 & \mathord{-}2 \\ 0 & 1 & \phantom{-}3 & \mathord{-}2\end{bmatrix} \xrightarrow{B_{32}^{(\mathord{-}1)}} \begin{bmatrix}1 & 2 & \mathord{-}1 & \phantom{-}3 \\ 0 & 1 & \phantom{-}3 & \mathord{-}2 \\ 0 & 0 & \phantom{-}0 & \phantom{-}0\end{bmatrix}$$
   Dua baris tak-nol, jadi rank $= 2$.
7. $\det(2A) = 2^3\cdot 6 = 48$; $\det A^T = 6$; $\det(B_{13}A) = \mathord{-}6$; $\det(A^2) = 36$; $\det(A^{-1}) = \tfrac16$.
8. Ekspansi baris ke-1: $k(k^2 - 1) - 1(k - 0) + 0 = k^3 - 2k = k(k^2 - 2)$. Singular jika $k = 0$, $k = \sqrt2$, atau $k = \mathord{-}\sqrt2$.
9. Singular: $\det A = 0$, tidak punya invers, rank $< n$, contoh $\begin{bmatrix}1 & 2\\ 2 & 4\end{bmatrix}$. Non-singular: $\det A \neq 0$, punya invers, rank $= n$, contoh $\begin{bmatrix}2 & 1\\ 1 & 1\end{bmatrix}$ (determinan 1).

# Glosarium

| Istilah | Arti singkat |
|----|------------|
| Adjoin | transpos matriks kofaktor; dipakai mencari invers |
| Diagonal utama | elemen $a_{11}, a_{22}, \dots, a_{nn}$ pada matriks persegi |
| Determinan | bilangan yang dihitung dari matriks persegi; nol berarti singular |
| Ekspansi Laplace | menghitung determinan sebagai $\sum a_{ij}C_{ij}$ sepanjang satu baris/kolom |
| Elemen (entri) | bilangan di dalam matriks, $a_{ij}$ |
| Eselon baris | bentuk bertangga: elemen utama tiap baris makin ke kanan, baris nol di bawah |
| Hasil kali titik | $\vec u\cdot\vec v = \sum u_iv_i$, menghasilkan skalar |
| Hasil kali silang | $\vec a\times\vec b$ di $\mathbb{R}^3$, menghasilkan vektor tegak lurus keduanya |
| Kofaktor | $C_{ij} = (\mathord{-}1)^{i+j}M_{ij}$ |
| Matriks ekuivalen | dua matriks yang dapat diperoleh satu dari yang lain dengan operasi elementer |
| Matriks elementer | hasil satu operasi elementer pada matriks identitas |
| Matriks identitas | matriks diagonal dengan elemen diagonal 1, ditulis $I$ |
| Minor | $M_{ij}$, determinan setelah baris $i$ dan kolom $j$ dihapus |
| Non-singular | matriks persegi dengan determinan tak-nol (punya invers) |
| Operasi elementer | tukar, kali skalar tak-nol, tambah kelipatan baris/kolom lain |
| Ordo | ukuran matriks, $m\times n$ |
| Rank | banyak baris tak-nol pada bentuk eselon; ordo minor tak-nol terbesar |
| Sarrus | cara cepat determinan $3\times 3$ dengan diagonal turun dan naik |
| Simetris | matriks dengan $A^T = A$ |
| Singular | matriks persegi dengan determinan nol (tidak punya invers) |
| SPL | sistem persamaan linier |
| Teras (*trace*) | jumlah elemen diagonal utama |
| Transpos | matriks yang baris dan kolomnya ditukar, $A^T$ |
| Vektor | besaran yang memiliki besar dan arah; daftar komponen $(u_1, \dots, u_n)$ |
| Vektor satuan | vektor dengan panjang 1 |

# Daftar Pustaka

**Referensi dalam RPS** (ditulis sesuai RPS):

1. Ayres, Frank. 1981. *Differential Equations*. Schaum's Outline Series. McGraw-Hill, Singapore.
2. Suryadi, H. S. & Harini, Machmudi S. 1984. *Teori dan Soal Pendahuluan Aljabar Linier*. Ghalia Indonesia, Jakarta.
3. Spiegel, Murray R. 1988. *Analisis Vektor*. Gelora Aksara Pratama, Jakarta.
4. Suryadi, H. S. 1991. *Pengantar Aljabar dan Geometri Analitik*. Penerbit Gunadarma, Jakarta.
5. Mundit, Armawi K. 1992. (judul tidak tercantum di RPS). CV. Armico, Bandung.
6. Siang, Jong Jek. 2005. *Jaringan Syaraf Tiruan dan Pemrogramannya Menggunakan Matlab*. Andi, Yogyakarta.
7. Naba, Agus. 2009. *Belajar Cepat Fuzzy Logic Menggunakan Matlab*. Andi, Yogyakarta.
8. Sutojo, T., Bowo, N., Erna, Z. A., dkk. 2010. *Teori dan Aplikasi Aljabar Linier dan Matriks*. Andi, Yogyakarta.

**Referensi umum tambahan:**

9. Anton, Howard & Rorres, Chris. 2014. *Elementary Linear Algebra: Applications Version*, 11th ed. Wiley.
10. Lipschutz, Seymour & Lipson, Marc. 2009. *Schaum's Outline of Linear Algebra*, 4th ed. McGraw-Hill.
11. Strang, Gilbert. 2016. *Introduction to Linear Algebra*, 5th ed. Wellesley-Cambridge Press.
12. Ayres, Frank. 1962. *Schaum's Outline of Theory and Problems of Matrices*. McGraw-Hill.
