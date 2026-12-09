# Aljabar Linier

```{=html}
<style>
/* Penyesuaian tampilan matriks (kurung/garis determinan setinggi matriks) */
mrow:has(> mtable > mtr:nth-child(2)) > mo[stretchy="true"] { display: inline-block; transform: scaleY(2.3); }
mrow:has(> mtable > mtr:nth-child(3)) > mo[stretchy="true"] { transform: scaleY(3.5); }
mtd { padding: 0.12em 0.4em; }
</style>
```

Bab ini menjelaskan cara mengerjakan UTS Aljabar Linier langkah demi langkah.
Semua angka di sini sama dengan lembar jawaban yang sudah ada di repo.
File lembar jawabannya: `Jawaban_UTS_ALIN_ganjil.docx` di folder `UTS_AljabarLinier`.
Tujuannya agar kamu paham setiap langkah, bukan sekadar menyalin hasil.

## Ringkasan Tugas

| Hal | Keterangan |
|---|---|
| Mata kuliah | Aljabar Linier (kelas IF102) |
| Dosen | Ir. Endah Tri Esthi H., MMSI |
| Sifat ujian | Essay, 5 soal uraian (semuanya tentang matriks) |
| Waktu | 7 Des 2026 08.00 WIB s/d **Minggu, 20 Des 2026 pukul 23.59 WIB** |
| Set soal | Ada 2 set: **Ganjil** (halaman 1 soal) dan **Genap** (halaman 2 soal) |
| Aturan NIM | Isi 12 kotak dengan NIM. **X** = kotak kuning (ke-11), **Y** = kotak hijau (ke-12) |
| Batas panjang | **Maksimal 2 halaman** lembar jawaban |
| Huruf dan spasi | **Times New Roman 12 pt**, **spasi 1,0** |
| Format file | **PDF** |
| Nama file | `Nama_NIM_jenis soal`, contoh dari dosen: `Fesa_123_ganjil` |
| Kumpul di | LMS, pada sesi UTS yang disediakan |

Isi kelima soal set Ganjil:

| No | Yang diminta | Materi (RPS) |
|---|---|---|
| 1 | $(A+B)(A-B) - (A-B)(A+B)$ untuk matriks 2×2 | Sesi 3: operasi matriks |
| 2 | Transformasi elementer $B_3^{(2)}\,B_2^{(-3)}$ pada matriks 3×3 | Sesi 5: transformasi elementer |
| 3 | $\det(AB + C)$ dengan metode minor–kofaktor | Sesi 3 dan Sesi 7: perkalian matriks, determinan |
| 4 | $A^T - B$ (ada X dan Y) | Sesi 3: transpose dan pengurangan |
| 5 | $\det A$ dengan metode minor–kofaktor (ada X dan Y) | Sesi 7: determinan |

::: catatan
Lembar jawaban sudah selesai dihitung dan sudah dicek ulang.
Sisa pekerjaanmu hanya: mengisi **Nama**, menyimpan sebagai **PDF** dengan nama yang benar,
memastikan PDF tetap **2 halaman**, lalu **mengunggah** ke LMS.
Tetap pelajari langkahnya, supaya kamu bisa menjelaskan jawabanmu sendiri.
:::

## Yang Perlu Disiapkan

1. File lembar jawaban: `UTS_AljabarLinier/Jawaban_UTS_ALIN_ganjil.docx`.
2. File soal: `UTS_AljabarLinier/bahan/Soal_UTS_ALIN.pdf` (untuk mencocokkan angka).
3. Aplikasi pengolah kata: **Microsoft Word**, atau **LibreOffice Writer** (gratis).
   Keduanya bisa menyimpan langsung ke PDF.
4. NIM kamu: **250401010361**.
5. Akun LMS UNSIA yang aktif, dan koneksi internet yang stabil.
6. Kertas dan pensil (opsional) untuk mencoba menghitung ulang sendiri.

::: peringatan
Jangan membuka file `.docx` lewat Google Docs untuk diubah ke PDF.
Google Docs bisa menggeser tabel kecil yang dipakai untuk menulis matriks,
sehingga matriks bisa berantakan dan halaman bisa bertambah menjadi 3.
Pakai Word atau LibreOffice.
:::

## Menentukan X, Y, dan Jenis Soal dari NIM

Bagian "Soal Ujian" pada PDF soal berisi 12 kotak kosong.
Kotak ke-11 berwarna **kuning** dan diberi huruf **X**.
Kotak ke-12 berwarna **hijau** dan diberi huruf **Y**.
Soal berkata: ganti simbol X dan Y dengan angka NIM pada kotak kuning (X) dan hijau (Y).

**Langkah 1. Tulis NIM satu digit per kotak.**

| Kotak ke- | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 | 11 (kuning) | 12 (hijau) |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Digit | 2 | 5 | 0 | 4 | 0 | 1 | 0 | 1 | 0 | 3 | **6** | **1** |

NIM 250401010361 punya tepat 12 digit, jadi pas mengisi 12 kotak.

**Langkah 2. Baca X dan Y.**

- X = digit di kotak ke-11 = **6**.
- Y = digit di kotak ke-12 = **1**.
- Soal no 5 juga memakai $X + Y = 6 + 1 = 7$.

**Langkah 3. Tentukan jenis soal (Ganjil atau Genap).**

Digit terakhir NIM adalah **1**, yaitu bilangan ganjil.
Maka yang dikerjakan adalah **set Ganjil**, dan nama file memakai kata `ganjil`.

::: catatan
Soal tidak menulis aturan pemilihan set secara tertulis.
Lembar jawaban memakai aturan yang paling umum: digit terakhir NIM ganjil berarti set Ganjil.
Jika dosen atau pengumuman di LMS menetapkan aturan lain, ikuti dosen.
Hanya soal no 4 dan no 5 yang memakai X dan Y. Soal no 1–3 tidak berubah.
:::

::: peringatan
- Salah mengambil kotak. X dan Y adalah **dua digit terakhir** NIM, bukan dua digit pertama.
- Lupa mengganti X di **semua** tempat. Pada soal no 4, X muncul di matriks A dan juga di B
  (sebagai $-X$). Y juga muncul di dua tempat (sebagai $Y$ dan $-Y$).
- Mengira $-X$ sama dengan $X$. Dengan X = 6, $-X = -6$ dan $-Y = -1$.
:::

## Soal 1: Operasi Penjumlahan, Pengurangan, dan Perkalian Matriks

### Apa yang diminta

Diketahui
$$A = \begin{bmatrix} 1 & 1 \\ -1 & 1 \end{bmatrix}, \qquad B = \begin{bmatrix} 1 & 0 \\ 0 & 1 \end{bmatrix}.$$
Hitung $(A+B)(A-B) - (A-B)(A+B)$.

### Konsep yang dipakai

- **Penjumlahan/pengurangan matriks:** jumlahkan atau kurangkan entri yang **posisinya sama**.
- **Perkalian matriks 2×2:** entri baris ke-$i$, kolom ke-$j$ = baris $i$ matriks kiri "dikali" kolom $j$ matriks kanan.

$$\begin{bmatrix} a & b \\ c & d \end{bmatrix}\begin{bmatrix} p & q \\ r & s \end{bmatrix} = \begin{bmatrix} ap + br & aq + bs \\ cp + dr & cq + ds \end{bmatrix}$$

- Perkalian matriks **umumnya tidak komutatif**: $PQ$ belum tentu sama dengan $QP$.
  Karena itu kita harus menghitung kedua perkalian, tidak boleh langsung menebak hasilnya.

### Langkah hitung

**Langkah 1. Hitung $A + B$.** Jumlahkan entri seposisi.
$$A + B = \begin{bmatrix} 1+1 & 1+0 \\ -1+0 & 1+1 \end{bmatrix} = \begin{bmatrix} 2 & 1 \\ -1 & 2 \end{bmatrix}$$

**Langkah 2. Hitung $A - B$.** Kurangkan entri seposisi.
$$A - B = \begin{bmatrix} 1-1 & 1-0 \\ -1-0 & 1-1 \end{bmatrix} = \begin{bmatrix} 0 & 1 \\ -1 & 0 \end{bmatrix}$$

**Langkah 3. Hitung $(A+B)(A-B)$.** Matriks kiri $\begin{bmatrix} 2 & 1 \\ -1 & 2 \end{bmatrix}$, matriks kanan $\begin{bmatrix} 0 & 1 \\ -1 & 0 \end{bmatrix}$.

- Baris 1 × kolom 1: $2\cdot 0 + 1\cdot(-1) = 0 - 1 = -1$
- Baris 1 × kolom 2: $2\cdot 1 + 1\cdot 0 = 2 + 0 = 2$
- Baris 2 × kolom 1: $(-1)\cdot 0 + 2\cdot(-1) = 0 - 2 = -2$
- Baris 2 × kolom 2: $(-1)\cdot 1 + 2\cdot 0 = -1 + 0 = -1$

$$(A+B)(A-B) = \begin{bmatrix} -1 & 2 \\ -2 & -1 \end{bmatrix}$$

**Langkah 4. Hitung $(A-B)(A+B)$.** Sekarang urutannya dibalik: kiri $\begin{bmatrix} 0 & 1 \\ -1 & 0 \end{bmatrix}$, kanan $\begin{bmatrix} 2 & 1 \\ -1 & 2 \end{bmatrix}$.

- Baris 1 × kolom 1: $0\cdot 2 + 1\cdot(-1) = 0 - 1 = -1$
- Baris 1 × kolom 2: $0\cdot 1 + 1\cdot 2 = 0 + 2 = 2$
- Baris 2 × kolom 1: $(-1)\cdot 2 + 0\cdot(-1) = -2 + 0 = -2$
- Baris 2 × kolom 2: $(-1)\cdot 1 + 0\cdot 2 = -1 + 0 = -1$

$$(A-B)(A+B) = \begin{bmatrix} -1 & 2 \\ -2 & -1 \end{bmatrix}$$

**Langkah 5. Kurangkan hasil Langkah 3 dengan hasil Langkah 4.**
$$\begin{bmatrix} -1 & 2 \\ -2 & -1 \end{bmatrix} - \begin{bmatrix} -1 & 2 \\ -2 & -1 \end{bmatrix} = \begin{bmatrix} -1-(-1) & 2-2 \\ -2-(-2) & -1-(-1) \end{bmatrix} = \begin{bmatrix} 0 & 0 \\ 0 & 0 \end{bmatrix}$$

### Hasil akhir

$$(A+B)(A-B) - (A-B)(A+B) = \begin{bmatrix} 0 & 0 \\ 0 & 0 \end{bmatrix} = O \text{ (matriks nol)}$$

::: ringkasan
**Mengapa hasilnya nol?** $B$ adalah matriks identitas $I$. Matriks identitas bisa ditukar urutannya
dengan matriks apa pun: $AB = BA = A$. Akibatnya $(A+B)(A-B)$ dan $(A-B)(A+B)$ sama-sama
bernilai $A^2 - B^2$, sehingga selisihnya nol.

**Cara mengecek:** hitung $A^2 - I$. $A^2 = \begin{bmatrix} 1\cdot1 + 1\cdot(-1) & 1\cdot1 + 1\cdot1 \\ (-1)\cdot1 + 1\cdot(-1) & (-1)\cdot1 + 1\cdot1 \end{bmatrix} = \begin{bmatrix} 0 & 2 \\ -2 & 0 \end{bmatrix}$,
lalu $A^2 - I = \begin{bmatrix} -1 & 2 \\ -2 & -1 \end{bmatrix}$. Cocok dengan Langkah 3 dan 4.
:::

::: peringatan
- Langsung menulis "hasilnya 0" tanpa menghitung. Soal dinilai dari **cara**. Tulis semua langkah.
- Mengalikan matriks entri demi entri (misalnya $2\cdot 0$, $1\cdot 1$, ...). Itu salah.
  Perkalian matriks selalu **baris kali kolom**.
- Salah tanda saat mengalikan bilangan negatif, misalnya $(-1)\cdot(-1)$ ditulis $-1$. Yang benar $+1$.
:::

## Soal 2: Transformasi Elementer Baris

### Apa yang diminta

Tentukan matriks hasil transformasi $B_3^{(2)}\,{}_2^{(-3)}$ pada
$$A = \begin{bmatrix} 2 & -1 & 3 \\ 1 & 4 & -2 \\ -3 & 2 & 5 \end{bmatrix}.$$

### Konsep yang dipakai

Transformasi elementer baris adalah operasi sederhana pada baris matriks.
Huruf **B** berarti **baris**. Notasi $B_i^{(k)}$ berarti: **baris ke-$i$ dikali bilangan $k$**
(baris lain tidak berubah).

Lembar jawaban membaca notasi soal sebagai **dua operasi berurutan**:

1. $B_3^{(2)}$: baris ke-3 dikali 2.
2. $B_2^{(-3)}$: baris ke-2 dikali $-3$.

::: catatan
Tafsiran ini adalah **asumsi** dan sudah ditulis satu kalimat di lembar jawaban, supaya dosen tahu
cara kamu membaca notasinya. Jika di materi Sesi 5 dosen memakai arti notasi yang berbeda,
tanyakan kepada dosen di forum sebelum batas waktu.
:::

### Langkah hitung

**Langkah 1. Lakukan $B_3^{(2)}$.** Hanya baris 3 yang berubah.
Baris 3 lama $= (-3,\ 2,\ 5)$. Kalikan setiap angkanya dengan 2:
$$2\cdot(-3,\ 2,\ 5) = (2\cdot(-3),\ 2\cdot 2,\ 2\cdot 5) = (-6,\ 4,\ 10)$$
Hasil setelah $B_3^{(2)}$ (baris 1 dan 2 tetap):
$$\begin{bmatrix} 2 & -1 & 3 \\ 1 & 4 & -2 \\ -3 & 2 & 5 \end{bmatrix} \;\Rightarrow\; \begin{bmatrix} 2 & -1 & 3 \\ 1 & 4 & -2 \\ -6 & 4 & 10 \end{bmatrix}$$

**Langkah 2. Lakukan $B_2^{(-3)}$ pada matriks hasil Langkah 1.** Hanya baris 2 yang berubah.
Baris 2 $= (1,\ 4,\ -2)$. Kalikan setiap angkanya dengan $-3$:
$$-3\cdot(1,\ 4,\ -2) = (-3\cdot 1,\ -3\cdot 4,\ -3\cdot(-2)) = (-3,\ -12,\ 6)$$
Hasil setelah $B_2^{(-3)}$ (baris 1 dan 3 tetap):
$$\begin{bmatrix} 2 & -1 & 3 \\ 1 & 4 & -2 \\ -6 & 4 & 10 \end{bmatrix} \;\Rightarrow\; \begin{bmatrix} 2 & -1 & 3 \\ -3 & -12 & 6 \\ -6 & 4 & 10 \end{bmatrix}$$

### Hasil akhir

$$\text{Matriks hasil transformasi} = \begin{bmatrix} 2 & -1 & 3 \\ -3 & -12 & 6 \\ -6 & 4 & 10 \end{bmatrix}$$

::: ringkasan
**Cara mengecek:**

- Baris 1 harus **sama persis** dengan baris 1 matriks awal, yaitu $(2, -1, 3)$. Cocok.
- Bagi baris 3 hasil dengan 2: $(-6, 4, 10) \div 2 = (-3, 2, 5)$, sama dengan baris 3 awal. Cocok.
- Bagi baris 2 hasil dengan $-3$: $(-3, -12, 6) \div (-3) = (1, 4, -2)$, sama dengan baris 2 awal. Cocok.
- Karena kedua operasi menyentuh baris yang berbeda, urutan pengerjaannya tidak mengubah hasil akhir.
:::

::: peringatan
- Mengalikan **kolom** ke-3, bukan **baris** ke-3. Huruf B berarti baris.
- Lupa mengalikan semua entri dalam satu baris. Ketiga angka harus ikut dikali.
- Salah tanda: $-3 \cdot (-2) = +6$, bukan $-6$.
:::

## Soal 3: Determinan AB + C dengan Minor–Kofaktor

### Apa yang diminta

$$A = \begin{bmatrix} 1 & 2 & 3 \\ 6 & 4 & 3 \\ 2 & 5 & 4 \end{bmatrix},\quad B = \begin{bmatrix} 3 & 5 & 2 \\ 4 & 3 & 3 \\ 5 & 4 & 4 \end{bmatrix},\quad C = \begin{bmatrix} 4 & 2 & 1 \\ 3 & 2 & 1 \\ 4 & 1 & 1 \end{bmatrix}$$
Tentukan determinan dari $AB + C$ dengan metode minor–kofaktor.

### Konsep yang dipakai

1. **Perkalian matriks 3×3:** entri baris $i$ kolom $j$ = jumlah dari (entri baris $i$ di $A$) × (entri kolom $j$ di $B$).
2. **Determinan 2×2:** $\begin{vmatrix} a & b \\ c & d \end{vmatrix} = ad - bc$.
3. **Minor** $M_{ij}$: determinan matriks 2×2 yang tersisa setelah **baris $i$ dan kolom $j$ dicoret**.
4. **Kofaktor:** $C_{ij} = (-1)^{i+j} M_{ij}$. Untuk baris 1, pola tandanya $+,\ -,\ +$.
5. **Ekspansi kofaktor baris ke-1:**
$$\det M = a_{11}C_{11} + a_{12}C_{12} + a_{13}C_{13}$$

Urutan kerjanya: hitung $AB$, lalu $AB + C$, lalu determinannya.

### Langkah hitung

**Langkah 1. Hitung $AB$.** Setiap entri adalah baris $A$ dikali kolom $B$ (tiga perkalian lalu dijumlah).

| Entri | Hitungan | Hasil |
|---|---|---|
| baris 1, kolom 1 | $1\cdot3 + 2\cdot4 + 3\cdot5 = 3 + 8 + 15$ | 26 |
| baris 1, kolom 2 | $1\cdot5 + 2\cdot3 + 3\cdot4 = 5 + 6 + 12$ | 23 |
| baris 1, kolom 3 | $1\cdot2 + 2\cdot3 + 3\cdot4 = 2 + 6 + 12$ | 20 |
| baris 2, kolom 1 | $6\cdot3 + 4\cdot4 + 3\cdot5 = 18 + 16 + 15$ | 49 |
| baris 2, kolom 2 | $6\cdot5 + 4\cdot3 + 3\cdot4 = 30 + 12 + 12$ | 54 |
| baris 2, kolom 3 | $6\cdot2 + 4\cdot3 + 3\cdot4 = 12 + 12 + 12$ | 36 |
| baris 3, kolom 1 | $2\cdot3 + 5\cdot4 + 4\cdot5 = 6 + 20 + 20$ | 46 |
| baris 3, kolom 2 | $2\cdot5 + 5\cdot3 + 4\cdot4 = 10 + 15 + 16$ | 41 |
| baris 3, kolom 3 | $2\cdot2 + 5\cdot3 + 4\cdot4 = 4 + 15 + 16$ | 35 |

$$AB = \begin{bmatrix} 26 & 23 & 20 \\ 49 & 54 & 36 \\ 46 & 41 & 35 \end{bmatrix}$$

**Langkah 2. Hitung $AB + C$.** Jumlahkan entri seposisi.
$$AB + C = \begin{bmatrix} 26+4 & 23+2 & 20+1 \\ 49+3 & 54+2 & 36+1 \\ 46+4 & 41+1 & 35+1 \end{bmatrix} = \begin{bmatrix} 30 & 25 & 21 \\ 52 & 56 & 37 \\ 50 & 42 & 36 \end{bmatrix}$$

Sebut matriks ini $M$. Jadi $a_{11} = 30$, $a_{12} = 25$, $a_{13} = 21$.

**Langkah 3. Hitung minor baris 1.**

- $M_{11}$: coret baris 1 dan kolom 1. Sisa $\begin{vmatrix} 56 & 37 \\ 42 & 36 \end{vmatrix}$.
  $$M_{11} = 56\cdot36 - 37\cdot42 = 2016 - 1554 = 462$$
- $M_{12}$: coret baris 1 dan kolom 2. Sisa $\begin{vmatrix} 52 & 37 \\ 50 & 36 \end{vmatrix}$.
  $$M_{12} = 52\cdot36 - 37\cdot50 = 1872 - 1850 = 22$$
- $M_{13}$: coret baris 1 dan kolom 3. Sisa $\begin{vmatrix} 52 & 56 \\ 50 & 42 \end{vmatrix}$.
  $$M_{13} = 52\cdot42 - 56\cdot50 = 2184 - 2800 = -616$$

**Langkah 4. Ubah minor menjadi kofaktor** dengan pola tanda $+,\ -,\ +$.

- $C_{11} = (-1)^{1+1}\cdot 462 = +462$
- $C_{12} = (-1)^{1+2}\cdot 22 = -22$
- $C_{13} = (-1)^{1+3}\cdot(-616) = -616$

**Langkah 5. Jumlahkan entri baris 1 × kofaktornya.**
$$\det(AB + C) = 30\cdot462 + 25\cdot(-22) + 21\cdot(-616) = 13860 - 550 - 12936 = 374$$

### Hasil akhir

$$\det(AB + C) = 374$$

::: ringkasan
**Cara mengecek dengan aturan Sarrus** (hanya untuk mengecek di kertas buram; jawaban tetap memakai minor–kofaktor):

- Tiga diagonal turun: $30\cdot56\cdot36 + 25\cdot37\cdot50 + 21\cdot52\cdot42 = 60480 + 46250 + 45864 = 152594$
- Tiga diagonal naik: $21\cdot56\cdot50 + 30\cdot37\cdot42 + 25\cdot52\cdot36 = 58800 + 46620 + 46800 = 152220$
- Selisih: $152594 - 152220 = 374$. Sama dengan hasil minor–kofaktor.
:::

::: peringatan
- Menghitung $\det(AB + C)$ sebagai $\det A \cdot \det B + \det C$. **Itu salah.**
  Di soal ini $\det A = 31$, $\det B = -3$, $\det C = 1$, sehingga $31\cdot(-3) + 1 = -92$, bukan 374.
  Determinan **tidak** bisa dipecah untuk penjumlahan matriks.
- Lupa tanda minus pada $C_{12}$. Kofaktor posisi (1,2) selalu berlawanan tanda dengan minornya.
- Salah urutan perkalian: yang diminta $AB$, bukan $BA$. Hasilnya berbeda.
- Soal meminta **metode minor–kofaktor**. Jika hanya menulis Sarrus, nilai cara bisa berkurang.
:::

## Soal 4: Transpose dan Pengurangan Matriks

### Apa yang diminta

$$A = \begin{bmatrix} 2 & -5 & X \\ 8 & -7 & -10 \\ Y & 8 & 3 \end{bmatrix},\qquad B = \begin{bmatrix} -X & 4 & 8 \\ -6 & 12 & 10 \\ 7 & -15 & -Y \end{bmatrix}$$
Tentukan $A^T - B$.

(Di soal, matriks ditulis dengan kurung biasa $( \ )$. Artinya sama dengan kurung siku.)

### Konsep yang dipakai

- **Transpose** $A^T$: baris menjadi kolom. Baris 1 dari $A$ menjadi kolom 1 dari $A^T$, dan seterusnya.
  Rumusnya: entri $(i,j)$ di $A^T$ = entri $(j,i)$ di $A$.
- **Pengurangan:** kurangkan entri seposisi.

### Langkah hitung

**Langkah 1. Ganti X dan Y.** X = 6 dan Y = 1, jadi $-X = -6$ dan $-Y = -1$.
$$A = \begin{bmatrix} 2 & -5 & 6 \\ 8 & -7 & -10 \\ 1 & 8 & 3 \end{bmatrix},\qquad B = \begin{bmatrix} -6 & 4 & 8 \\ -6 & 12 & 10 \\ 7 & -15 & -1 \end{bmatrix}$$

**Langkah 2. Hitung $A^T$.** Tulis setiap baris $A$ sebagai kolom.

- Baris 1 $A$ = $(2, -5, 6)$ → kolom 1 $A^T$
- Baris 2 $A$ = $(8, -7, -10)$ → kolom 2 $A^T$
- Baris 3 $A$ = $(1, 8, 3)$ → kolom 3 $A^T$

$$A^T = \begin{bmatrix} 2 & 8 & 1 \\ -5 & -7 & 8 \\ 6 & -10 & 3 \end{bmatrix}$$

**Langkah 3. Hitung $A^T - B$ entri demi entri.**
$$A^T - B = \begin{bmatrix} 2-(-6) & 8-4 & 1-8 \\ -5-(-6) & -7-12 & 8-10 \\ 6-7 & -10-(-15) & 3-(-1) \end{bmatrix}$$

Hitung satu per satu:

- Baris 1: $2 + 6 = 8$; $\ 8 - 4 = 4$; $\ 1 - 8 = -7$
- Baris 2: $-5 + 6 = 1$; $\ -7 - 12 = -19$; $\ 8 - 10 = -2$
- Baris 3: $6 - 7 = -1$; $\ -10 + 15 = 5$; $\ 3 + 1 = 4$

### Hasil akhir

$$A^T - B = \begin{bmatrix} 8 & 4 & -7 \\ 1 & -19 & -2 \\ -1 & 5 & 4 \end{bmatrix}$$

::: ringkasan
**Cara mengecek:**

- Diagonal utama tidak berubah saat ditranspose: diagonal $A$ dan $A^T$ sama-sama $(2, -7, 3)$. Cocok.
- Cek balik: hasil + $B$ harus sama dengan $A^T$. Contoh entri (1,1): $8 + (-6) = 2$. Entri (2,2): $-19 + 12 = -7$.
  Entri (3,3): $4 + (-1) = 3$. Semua cocok dengan $A^T$.
:::

::: peringatan
- Langsung menghitung $A - B$ tanpa transpose. Hasilnya akan berbeda.
- Mengurangi bilangan negatif: $2 - (-6) = 2 + 6 = 8$, bukan $-4$.
- Salah menaruh X dan Y: X ada di pojok kanan atas $A$ dan pojok kiri atas $B$ (sebagai $-X$);
  Y ada di pojok kiri bawah $A$ dan pojok kanan bawah $B$ (sebagai $-Y$).
:::

## Soal 5: Determinan Matriks dengan Minor–Kofaktor

### Apa yang diminta

$$A = \begin{bmatrix} 2 & -5 & X \\ Y & -7 & -10 \\ 8 & X+Y & 9 \end{bmatrix}$$
Tentukan $\det A$ dengan metode minor–kofaktor.

### Konsep yang dipakai

Sama seperti Soal 3: minor $M_{1j}$, kofaktor $C_{1j} = (-1)^{1+j}M_{1j}$, lalu
$\det A = a_{11}C_{11} + a_{12}C_{12} + a_{13}C_{13}$.

### Langkah hitung

**Langkah 1. Ganti X dan Y.** X = 6, Y = 1, X + Y = 7.
$$A = \begin{bmatrix} 2 & -5 & 6 \\ 1 & -7 & -10 \\ 8 & 7 & 9 \end{bmatrix}$$
Jadi $a_{11} = 2$, $a_{12} = -5$, $a_{13} = 6$.

**Langkah 2. Hitung minor baris 1.**

- $M_{11}$: coret baris 1, kolom 1. Sisa $\begin{vmatrix} -7 & -10 \\ 7 & 9 \end{vmatrix}$.
  $$M_{11} = (-7)\cdot9 - (-10)\cdot7 = -63 - (-70) = -63 + 70 = 7$$
- $M_{12}$: coret baris 1, kolom 2. Sisa $\begin{vmatrix} 1 & -10 \\ 8 & 9 \end{vmatrix}$.
  $$M_{12} = 1\cdot9 - (-10)\cdot8 = 9 - (-80) = 9 + 80 = 89$$
- $M_{13}$: coret baris 1, kolom 3. Sisa $\begin{vmatrix} 1 & -7 \\ 8 & 7 \end{vmatrix}$.
  $$M_{13} = 1\cdot7 - (-7)\cdot8 = 7 - (-56) = 7 + 56 = 63$$

**Langkah 3. Ubah minor menjadi kofaktor** (pola $+,\ -,\ +$).

- $C_{11} = (-1)^{1+1}\cdot 7 = 7$
- $C_{12} = (-1)^{1+2}\cdot 89 = -89$
- $C_{13} = (-1)^{1+3}\cdot 63 = 63$

**Langkah 4. Jumlahkan entri baris 1 × kofaktornya.**
$$\det A = 2\cdot7 + (-5)\cdot(-89) + 6\cdot63 = 14 + 445 + 378 = 837$$

### Hasil akhir

$$\det A = 837$$

::: ringkasan
**Cara mengecek dengan aturan Sarrus:**

- Tiga diagonal turun: $2\cdot(-7)\cdot9 + (-5)\cdot(-10)\cdot8 + 6\cdot1\cdot7 = -126 + 400 + 42 = 316$
- Tiga diagonal naik: $6\cdot(-7)\cdot8 + 2\cdot(-10)\cdot7 + (-5)\cdot1\cdot9 = -336 - 140 - 45 = -521$
- Selisih: $316 - (-521) = 316 + 521 = 837$. Sama dengan hasil minor–kofaktor.
:::

::: peringatan
- $(-5)\cdot(-89)$ hasilnya **positif** 445. Negatif kali negatif = positif.
- Menulis $-63 - (-70) = -133$. Yang benar $-63 + 70 = 7$.
- Lupa mengganti $X + Y$ di baris 3. Nilainya 7, bukan 6 dan bukan 1.
:::

## Langkah Penyelesaian Akhir

Lembar jawaban sudah berisi kop, NIM, jenis soal, dan jawaban no 1–5.
Yang masih kosong hanya **Nama**. Ikuti langkah berikut.

### A. Mengisi nama

1. Buka folder `UTS_AljabarLinier`, lalu klik dua kali file `Jawaban_UTS_ALIN_ganjil.docx`.
2. Jika muncul pita kuning **"Protected View"** (Word), klik **Enable Editing**.
3. Di bagian kop, cari baris **`Nama : ……………………………`**.
4. Blok (sorot) titik-titiknya saja dengan mouse, lalu ketik nama lengkapmu.
   Jangan menghapus tanda titik dua dan jangan menekan **Enter**.
5. Periksa baris lain di kop: **NIM : 250401010361** dan **Jenis soal : Ganjil (X = 6, Y = 1)** sudah benar.
6. Simpan: tekan **Ctrl + S**. Jika ditanya format, pilih tetap **Word Document (.docx)**.

### B. Memastikan huruf dan spasi

1. Tekan **Ctrl + A** (pilih semua).
2. Lihat kotak font di tab **Home**: harus tertulis **Times New Roman** dan ukuran **12**.
   Jika ada yang berbeda (misalnya nama yang kamu ketik ikut font lain), pilih Times New Roman dan 12.
3. Jangan mengubah spasi atau ukuran tabel. Lembar jawaban sudah memakai spasi 1,0.
4. Klik di mana saja untuk membatalkan pilihan.

### C. Menyimpan sebagai PDF

Nama file mengikuti pola `Nama_NIM_jenis soal`. Untukmu: **`NamaKamu_250401010361_ganjil`**
(ganti `NamaKamu` dengan namamu, misalnya nama depan tanpa spasi, seperti contoh dosen `Fesa_123_ganjil`).

**Jika memakai Microsoft Word:**

1. Klik **File** → **Export** → **Create PDF/XPS Document** → **Create PDF/XPS**.
   (Cara lain: **File** → **Save As** → pada "Save as type" pilih **PDF (\*.pdf)**.)
2. Pada kolom **File name**, ketik `NamaKamu_250401010361_ganjil`.
3. Pastikan "Save as type" = **PDF**, lalu klik **Publish** (atau **Save**).

**Jika memakai LibreOffice Writer:**

1. Klik **File** → **Export As** → **Export as PDF...**.
2. Pada jendela "PDF Options" langsung klik **Export** (pengaturan bawaan sudah cukup).
3. Ketik nama file `NamaKamu_250401010361_ganjil`, lalu klik **Save**.

### D. Memastikan PDF tetap 2 halaman

1. Buka file PDF yang baru dibuat (klik dua kali).
2. Lihat jumlah halaman di pojok atas pembaca PDF (misalnya "1 / 2"). Harus **2 halaman**.
3. Halaman 1 harus berisi kop + soal no 1 dan 2. Halaman 2 berisi soal no 3, 4, dan 5.
4. Gulir dan periksa semua matriks: angka tidak terpotong dan tanda minus terlihat.
5. Jika ternyata menjadi **3 halaman**, kembali ke file `.docx`, lalu:
   - tekan **Ctrl + Z** sampai perubahan yang tidak sengaja (misalnya Enter tambahan) hilang;
   - pastikan nama hanya mengisi **satu baris** (jika terlalu panjang, singkat nama tengah);
   - jangan menghapus pemisah halaman sebelum soal no 3;
   - ulangi langkah C.

::: catatan
Lembar jawaban sudah diuji: walaupun nama yang panjang diisi, hasilnya tetap 2 halaman,
dan kedua halaman masih punya sisa ruang. Jadi selama kamu hanya mengganti titik-titik nama,
batas 2 halaman aman.
:::

### E. Mengunggah ke LMS

Tampilan LMS bisa sedikit berbeda, tetapi alurnya biasanya seperti ini:

1. Masuk (login) ke LMS UNSIA dengan akun mahasiswamu.
2. Buka mata kuliah **Aljabar Linier** (kelas IF102).
3. Cari sesi/pertemuan **UTS** (pertemuan 8) dan klik tugas pengumpulan UTS.
4. Klik tombol untuk menambah jawaban, misalnya **Add submission / Tambahkan pengiriman**.
5. Seret (drag) file `NamaKamu_250401010361_ganjil.pdf` ke kotak unggah, atau klik ikon unggah lalu pilih filenya.
6. Klik **Save changes / Simpan perubahan**. Jika ada tombol **Submit / Kirim untuk dinilai**, klik juga dan konfirmasi.
7. Pastikan status berubah menjadi terkirim (misalnya "Submitted for grading").
8. Klik nama file yang sudah terunggah untuk mengunduhnya kembali, lalu buka.
   Pastikan isinya adalah lembar jawabanmu (petunjuk soal no 8: "pastikan file yang terupload adalah jawaban").
9. Lakukan semua ini **sebelum Minggu, 20 Des 2026 pukul 23.59 WIB**. Sebaiknya jangan menunggu hari terakhir.

## Checklist Sebelum Kumpul

- [ ] Saya paham X = 6 dan Y = 1 diambil dari dua digit terakhir NIM 250401010361.
- [ ] Saya mengerjakan set **Ganjil** (digit terakhir NIM = 1).
- [ ] Nama sudah diisi di kop lembar jawaban; NIM dan jenis soal sudah benar.
- [ ] Jawaban no 1: matriks nol $\begin{bmatrix} 0 & 0 \\ 0 & 0 \end{bmatrix}$.
- [ ] Jawaban no 2: $\begin{bmatrix} 2 & -1 & 3 \\ -3 & -12 & 6 \\ -6 & 4 & 10 \end{bmatrix}$ (dengan kalimat asumsi notasi).
- [ ] Jawaban no 3: $\det(AB + C) = 374$.
- [ ] Jawaban no 4: $A^T - B = \begin{bmatrix} 8 & 4 & -7 \\ 1 & -19 & -2 \\ -1 & 5 & 4 \end{bmatrix}$.
- [ ] Jawaban no 5: $\det A = 837$.
- [ ] Semua huruf Times New Roman 12, spasi 1,0.
- [ ] File berformat **PDF**, tepat **2 halaman** (tidak lebih).
- [ ] Nama file: `NamaKamu_250401010361_ganjil.pdf`.
- [ ] Matriks di PDF terbaca rapi, tidak ada angka atau tanda minus yang terpotong.
- [ ] File sudah diunggah ke LMS, status "terkirim", dan file yang terunggah sudah dibuka ulang untuk dicek.
- [ ] Semua selesai sebelum **Minggu, 20 Des 2026 pukul 23.59 WIB**.
