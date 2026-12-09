# Pemrograman Dasar

Bab ini menjelaskan cara mengerjakan UTS **Pemrograman Dasar** (kelas IF102, dosen Dr. Tri Wahyu
Widyaningsih, S.Kom., MMSI). Semua jawaban sudah ada di repo, di folder `UTS_DasarPemrograman/`.
Tugas Anda tinggal tiga: **memahami** jawabannya, **mengisi identitas**, lalu **mengekspor dan
mengunggah PDF**.

Bab ini mengikuti lembar jawaban `Jawaban_UTS_DasarPemrograman.docx` apa adanya. Jadi yang Anda baca
di sini sama dengan yang nanti Anda kumpulkan.

## Ringkasan Tugas

UTS ini berisi 5 soal: 1 soal esai singkat, 3 soal menulis algoritma, dan 1 soal flowchart.

| No | Yang diminta | Poin | Bentuk jawaban di repo |
|---|---|---|---|
| 1 | Alasan algoritma dirancang sebelum program | 5% | 1 paragraf |
| 2 | Algoritma menjumlahkan 5 bilangan yang dikuadratkan dulu + penelusuran untuk 1, 2, 3, 4, 5 | 25% | Pseudocode `JumlahKuadrat` + tabel penelusuran |
| 3 | Algoritma menghitung diskon (0%, 10%, 15%) | 25% | Pseudocode `HitungDiskon` + 2 contoh hitung |
| 4 | Algoritma nilai akhir (30% UTS + 40% UAS + 30% Tugas) dan grade A/B/C/D | 25% | Pseudocode `NilaiMahasiswa` + 2 contoh hitung |
| 5 | Flowchart dari algoritma soal 4 | 20% | Gambar flowchart (halaman 4) |

Ketentuan penting dari lembar soal:

| Ketentuan | Isi |
|---|---|
| Sifat | Mandiri, dikerjakan **individu** |
| Format kumpul | File **PDF** |
| Nama file | `UTS_PD_Nama.pdf`, contoh dari soal: `UTS_PD_RiadSahara.pdf` |
| Batas waktu | **Minggu, 20 Desember 2026 pukul 23.59 WIB** |
| Perpanjangan | **Tidak ada.** File yang lewat batas tidak diterima |

::: catatan
Di soal mata kuliah ini disebut **Pemrograman Dasar**. Di RPS namanya **Dasar Pemrograman**.
Keduanya mata kuliah yang sama. Folder repo memakai nama `UTS_DasarPemrograman/`.
:::

## Yang Perlu Disiapkan

1. **Berkas jawaban**: `UTS_DasarPemrograman/Jawaban_UTS_DasarPemrograman.docx` (4 halaman A4).
2. **Nama lengkap dan NIM** Anda, persis seperti di data kampus.
3. **Aplikasi pengolah kata** yang bisa menyimpan ke PDF. Pilih salah satu:
   Microsoft Word, LibreOffice Writer, atau Google Docs (lewat Google Drive di browser).
4. **Akun LMS UNSIA** yang bisa login, dan koneksi internet yang stabil.
5. (Opsional) **Lembar soal** `UTS_DasarPemrograman/bahan/Soal_UTS_DasarPemrograman.pdf`,
   untuk membandingkan soal dengan jawaban.

Berkas pendukung lain di folder yang sama:

| Berkas | Gunanya |
|---|---|
| `program/flowchart_soal5.png` | Gambar flowchart soal 5 (sudah tertempel di docx) |
| `program/flowchart_soal5.dot` | "Sumber" gambar flowchart, hanya perlu bila ingin mengubah gambar |
| `CATATAN_PROGRES.md` | Catatan keputusan, asumsi, dan sisa tugas |

::: catatan
Anda tidak perlu menginstal Dev-C++ atau menulis program C++ untuk UTS ini. Semua soal meminta
**algoritma** (pseudocode) dan **flowchart**, bukan program.
:::

## Pola Umum: Cara Menyusun Algoritma

Soal 2, 3, dan 4 dikerjakan dengan pola yang sama. Pahami pola ini sekali, lalu pakai untuk
ketiganya.

1. **Baca soal, cari Input–Proses–Output (IPO).** Apa yang dimasukkan pengguna? Apa yang dihitung?
   Apa yang ditampilkan?
2. **Tentukan variabel.** Setiap data yang disimpan butuh satu variabel dengan nama jelas dan
   tipe data (`integer` untuk bilangan bulat, `real` untuk bilangan pecahan, `char` untuk satu huruf).
3. **Pilih struktur.** Langkah berurutan saja (runtunan)? Ada pilihan (percabangan `if`)?
   Ada langkah yang diulang (perulangan `for`)?
4. **Tulis pseudocode** dengan format **Judul – Deklarasi – Deskripsi** (gaya Rinaldi Munir, sesuai
   materi sesi 2 dan 4).
5. **Uji dengan tangan (trace).** Ambil satu masukan contoh, jalankan langkah demi langkah di kertas,
   cocokkan hasilnya dengan hitungan manual.

Kerangka pseudocode yang dipakai di semua jawaban:

```text
PROGRAM NamaProgram
{ penjelasan singkat apa yang dikerjakan program }

DEKLARASI
   namaVariabel : tipe      { arti variabel }

DESKRIPSI
   read(...)                { input }
   ...                      { proses }
   write(...)               { output }
```

Arti beberapa notasi:

| Notasi | Arti | Contoh |
|---|---|---|
| `←` | Isi (assignment): nilai di kanan disimpan ke variabel di kiri | `jumlah ← 0` |
| `read(x)` | Minta pengguna memasukkan nilai, simpan ke `x` | `read(total)` |
| `write(x)` | Tampilkan nilai `x` ke layar | `write(jumlah)` |
| `{ ... }` | Komentar, tidak dijalankan | `{ pencacah }` |
| `if ... then ... else ... endif` | Percabangan | lihat soal 3 dan 4 |
| `for i ← 1 to 5 do ... endfor` | Perulangan sebanyak 5 kali | lihat soal 2 |

## Soal 1: Mengapa Algoritma Dirancang Lebih Dulu

### Apa yang diminta

> Menurut Saudara, mengapa perancangan algoritma perlu dilakukan sebelum merancang program? (5%)

Ini soal esai pendek. Tidak ada hitungan. Yang dinilai adalah alasan yang masuk akal.

### Konsep

- **Algoritma** = urutan langkah logis untuk menyelesaikan masalah.
- **Program** = algoritma yang sudah diterjemahkan ke bahasa pemrograman (misalnya C++).

Jadi algoritma adalah "rencana", program adalah "pelaksanaannya". Rencana dibuat dulu supaya
pelaksanaannya tidak salah arah.

### Langkah menyusun jawaban

1. Mulai dengan **definisi** algoritma dan program, lalu hubungkan keduanya.
2. Tulis **3–4 alasan** utama. Jawaban di repo memakai alasan ini:
   - Fokus ke **masalah** (input, proses, output) tanpa terganggu **sintaks** bahasa.
   - Rancangan (pseudocode/flowchart) **mudah dicek** dengan penelusuran (*tracing*), sehingga
     kesalahan logika ketemu sebelum menulis kode.
   - Algoritma **tidak terikat bahasa**, bisa diterjemahkan ke bahasa apa pun.
   - Algoritma menjadi **dokumentasi** yang mudah dipahami orang lain.
3. Tutup dengan **kesimpulan** satu kalimat: pembuatan program jadi lebih cepat, terarah, dan benar.

### Inti jawaban akhir

Jawaban di docx berupa satu paragraf. Kalimat penutupnya:

> "... algoritma tidak terikat pada satu bahasa, sehingga dapat diterjemahkan ke bahasa apa pun
> (misalnya C++ di Dev-C++) dan mudah dipahami orang lain sebagai dokumentasi. Hasilnya, pembuatan
> program menjadi lebih cepat, terarah, dan benar."

::: catatan
Soal bertanya "menurut Saudara". Anda boleh menyesuaikan kalimatnya dengan gaya bahasa Anda sendiri,
asalkan keempat alasan di atas tetap ada. Jangan sampai jawabannya jadi lebih dari satu paragraf
panjang; poinnya hanya 5%.
:::

## Soal 2: Menjumlahkan 5 Bilangan yang Dikuadratkan

### Apa yang diminta

> Tuliskan algoritma untuk menjumlahkan 5 bilangan. Sebelum dijumlahkan, masing-masing bilangan
> dikuadratkan terlebih dahulu! Serta lakukan penelusuran algoritma jika bilangan yang diberikan
> adalah 1, 2, 3, 4, 5! (25%)

Ada **dua** tugas di soal ini: (1) menulis algoritma, dan (2) membuat **penelusuran** (tabel trace)
untuk masukan 1, 2, 3, 4, 5. Jangan lupa bagian kedua.

### Konsep

- **Kuadrat** suatu bilangan = bilangan itu dikali dirinya sendiri. Contoh: kuadrat 3 = 3 × 3 = 9.
- **Perulangan `for`** dipakai karena banyaknya bilangan **sudah pasti**, yaitu 5.
- **Akumulator**: variabel `jumlah` yang mula-mula 0, lalu setiap putaran ditambah hasil kuadrat.

### Langkah menyusun jawaban

1. **Identifikasi IPO.**

   | Bagian | Isi |
   |---|---|
   | Input | 5 bilangan, dibaca satu per satu |
   | Proses | Kuadratkan tiap bilangan, tambahkan ke jumlah |
   | Output | Jumlah semua hasil kuadrat |

2. **Tentukan variabel** (semua `integer`):
   `i` (pencacah 1 s.d. 5), `bilangan` (bilangan yang dibaca), `kuadrat` (hasil kuadrat),
   `jumlah` (total hasil kuadrat).
3. **Beri nilai awal** `jumlah ← 0`. Ini wajib, karena jumlah dimulai dari nol.
4. **Buat perulangan** `for i ← 1 to 5`. Di dalamnya ada 3 langkah: baca bilangan, hitung kuadrat,
   tambahkan ke jumlah.
5. **Tampilkan hasil** `write(jumlah)` **setelah** perulangan selesai (di luar `for`).
6. **Buat tabel penelusuran** dengan kolom i, bilangan, kuadrat, jumlah.

### Inti jawaban akhir

```text
PROGRAM JumlahKuadrat
{ Membaca 5 bilangan, mengkuadratkan setiap bilangan,
  lalu menjumlahkan hasil kuadratnya }

DEKLARASI
   i        : integer   { pencacah perulangan, 1 s.d. 5 }
   bilangan : integer   { bilangan yang dibaca }
   kuadrat  : integer   { hasil kuadrat bilangan }
   jumlah   : integer   { jumlah hasil kuadrat }

DESKRIPSI
   jumlah ← 0
   for i ← 1 to 5 do
      read(bilangan)
      kuadrat ← bilangan * bilangan
      jumlah ← jumlah + kuadrat
   endfor
   write(jumlah)
```

### Penelusuran (trace) untuk 1, 2, 3, 4, 5

Cara membuat tabel: satu baris untuk keadaan **awal**, lalu satu baris untuk **setiap putaran**.
Di setiap baris, tulis nilai variabel **setelah** langkah di dalam perulangan dijalankan.

| i | bilangan | kuadrat | jumlah |
|---|---|---|---|
| Awal | – | – | 0 |
| 1 | 1 | 1 × 1 = 1 | 0 + 1 = 1 |
| 2 | 2 | 2 × 2 = 4 | 1 + 4 = 5 |
| 3 | 3 | 3 × 3 = 9 | 5 + 9 = 14 |
| 4 | 4 | 4 × 4 = 16 | 14 + 16 = 30 |
| 5 | 5 | 5 × 5 = 25 | 30 + 25 = 55 |

Setelah putaran ke-5, perulangan berhenti dan `write(jumlah)` menampilkan **55**.
Cek manual: 1 + 4 + 9 + 16 + 25 = 55. Cocok.

::: peringatan
- Lupa `jumlah ← 0` di awal. Tanpa nilai awal, isi `jumlah` tidak jelas dan hasilnya bisa salah.
- Menaruh `write(jumlah)` **di dalam** perulangan. Akibatnya jumlah tercetak 5 kali, bukan sekali.
- Menjumlahkan dulu baru mengkuadratkan: (1+2+3+4+5)² = 225. Ini **salah**; soal meminta tiap
  bilangan dikuadratkan dulu, baru dijumlahkan.
- Lupa membuat tabel penelusuran. Padahal itu setengah dari permintaan soal.
:::

## Soal 3: Menghitung Diskon

### Apa yang diminta

> Tuliskan algoritma untuk menghitung diskon: (a) total pembelian < 200.000 tidak memperoleh
> diskon; (b) 200.000 sampai 1.000.000 memperoleh diskon 10%; (c) total pembelian ≥ 1.000.000
> memperoleh diskon 15%. (25%)

### Konsep

- **Percabangan** (`if–then–else`): program memilih satu jalan dari beberapa kemungkinan.
- Ada **3 kemungkinan** (0%, 10%, 15%), jadi dipakai **if–else bertingkat** (if di dalam else).
- **Operator perbandingan**: `<` (kurang dari), `≥` (lebih dari atau sama dengan).

### Asumsi tentang batas 1.000.000

Perhatikan bahwa angka 1.000.000 muncul di dua aturan: aturan (b) "sampai 1.000.000" dan
aturan (c) "≥ 1.000.000". Satu nilai tidak boleh mendapat dua diskon. Jawaban di repo memutuskan:

- total **≥ 1.000.000** mendapat **15%** (ikut aturan c), dan
- diskon **10%** berlaku untuk **200.000 ≤ total < 1.000.000**.

Asumsi ini **ditulis di lembar jawaban**, sehingga dosen tahu alasannya.

::: catatan
Saat soal punya batas yang tumpang tindih atau kurang jelas, jangan diam saja. Tulis asumsi Anda
dalam satu kalimat di jawaban. Itu tanda Anda membaca soal dengan teliti.
:::

### Langkah menyusun jawaban

1. **Identifikasi IPO.**

   | Bagian | Isi |
   |---|---|
   | Input | Total pembelian |
   | Proses | Tentukan persen diskon, hitung diskon, hitung yang harus dibayar |
   | Output | Besar diskon dan total bayar |

2. **Tentukan variabel** (semua `real`, karena bisa pecahan): `total`, `persen`, `diskon`, `bayar`.
3. **Susun percabangan dari batas terkecil.**
   - Cek dulu `total < 200000`. Jika benar, persen = 0.
   - Jika salah, berarti total sudah ≥ 200.000. Cek lagi `total < 1000000`. Jika benar, persen = 0.10.
   - Jika salah juga, berarti total ≥ 1.000.000, persen = 0.15.
4. **Hitung** `diskon ← persen * total`, lalu `bayar ← total - diskon`.
   (Menghitung `bayar` adalah tambahan kecil agar hasilnya lebih jelas.)
5. **Tampilkan** `write(diskon, bayar)`.
6. Tambahkan **contoh perhitungan** singkat.

### Inti jawaban akhir

```text
PROGRAM HitungDiskon
{ Membaca total pembelian, menentukan persentase diskon,
  lalu menghitung besar diskon dan total yang harus dibayar }

DEKLARASI
   total  : real   { total pembelian (Rp) }
   persen : real   { persentase diskon: 0, 0.10, atau 0.15 }
   diskon : real   { besar diskon (Rp) }
   bayar  : real   { total setelah dikurangi diskon (Rp) }

DESKRIPSI
   read(total)
   if total < 200000 then
      persen ← 0                 { tidak mendapat diskon }
   else
      if total < 1000000 then
         persen ← 0.10           { 200.000 ≤ total < 1.000.000 }
      else
         persen ← 0.15           { total ≥ 1.000.000 }
      endif
   endif
   diskon ← persen * total
   bayar ← total - diskon
   write(diskon, bayar)
```

### Trace contoh: total = 500.000

| Langkah | Pemeriksaan / perhitungan | Hasil |
|---|---|---|
| `read(total)` | pengguna mengetik 500000 | total = 500.000 |
| `total < 200000 ?` | 500.000 < 200.000 | **Salah** → masuk `else` |
| `total < 1000000 ?` | 500.000 < 1.000.000 | **Benar** → persen = 0.10 |
| `diskon ← persen * total` | 0,10 × 500.000 | diskon = 50.000 |
| `bayar ← total - diskon` | 500.000 − 50.000 | bayar = 450.000 |
| `write(diskon, bayar)` | – | tampil 50.000 dan 450.000 |

Contoh kedua di lembar jawaban: **total = 1.000.000** → kedua pemeriksaan bernilai Salah → persen
15% → diskon = 150.000, bayar = 850.000.

::: contoh
Untuk mengecek batas, coba beberapa nilai di sekitar angka batas (cukup untuk latihan, tidak perlu
ditulis di lembar jawaban):

| total | Cabang yang dipilih | persen | diskon | bayar |
|---|---|---|---|---|
| 150.000 | total < 200.000 | 0% | 0 | 150.000 |
| 199.999 | total < 200.000 | 0% | 0 | 199.999 |
| 200.000 | 200.000 ≤ total < 1.000.000 | 10% | 20.000 | 180.000 |
| 1.000.000 | total ≥ 1.000.000 | 15% | 150.000 | 850.000 |
| 1.500.000 | total ≥ 1.000.000 | 15% | 225.000 | 1.275.000 |
:::

::: peringatan
- Menulis tiga `if` terpisah dengan batas yang tumpang tindih, misalnya `total <= 1000000` untuk 10%
  dan `total >= 1000000` untuk 15%. Nilai 1.000.000 lalu memenuhi dua syarat sekaligus.
- Menulis diskon 10% sebagai `10`, bukan `0.10`. Hasilnya diskon jadi 10 kali total.
- Hanya menampilkan persen, tanpa menghitung besar diskon dalam rupiah.
:::

## Soal 4: Nilai Akhir dan Grade Mahasiswa

### Apa yang diminta

> Tuliskan algoritma untuk menghitung nilai mahasiswa: (a) Nilai = 30% UTS + 40% UAS + 30% Tugas;
> (b) grade A jika nilai 85–100, B jika 75–84,99, C jika 60–74,99, dan D jika < 60. (25%)

### Konsep

- **Rata-rata berbobot**: tiap komponen dikali bobotnya (30% = 0.3, 40% = 0.4), lalu dijumlahkan.
  Total bobot 0.3 + 0.4 + 0.3 = 1, jadi hasilnya tetap berskala 0–100.
- **If–else bertingkat 3 lapis** untuk memilih satu dari 4 grade.
- **Urutan pemeriksaan dari batas tertinggi** (85, lalu 75, lalu 60) dengan operator `≥`.

### Asumsi yang dipakai

Lembar jawaban menulis dua asumsi dalam satu kalimat:

1. Nilai UTS, UAS, dan Tugas berskala **0–100**.
2. Grade diperiksa dengan `≥` dari batas tertinggi: A jika ≥ 85, B jika ≥ 75, C jika ≥ 60,
   selain itu D. Dengan cara ini **tidak ada nilai yang terlewat** di antara batas. Contoh: nilai
   84,995 tidak masuk "85–100" dan tidak masuk "75–84,99" bila dibaca harfiah, tetapi dengan `≥` nilai
   itu tetap mendapat B.

### Langkah menyusun jawaban

1. **Identifikasi IPO.**

   | Bagian | Isi |
   |---|---|
   | Input | Nilai UTS, UAS, Tugas |
   | Proses | Hitung nilai akhir berbobot, tentukan grade |
   | Output | Nilai akhir dan grade |

2. **Tentukan variabel**: `uts, uas, tugas : real`, `nilai : real`, `grade : char`
   (`char` karena grade hanya satu huruf).
3. **Tulis rumus** `nilai ← 0.3 * uts + 0.4 * uas + 0.3 * tugas`.
4. **Susun percabangan dari atas.** Jika `nilai ≥ 85` → A. Jika tidak, cek `nilai ≥ 75` → B.
   Jika tidak, cek `nilai ≥ 60` → C. Jika semua gagal → D.
5. **Tampilkan** `write(nilai, grade)`.
6. Tambahkan **contoh perhitungan**.

### Inti jawaban akhir

```text
PROGRAM NilaiMahasiswa
{ Membaca nilai UTS, UAS, dan Tugas, menghitung nilai akhir,
  lalu menentukan grade A, B, C, atau D }

DEKLARASI
   uts, uas, tugas : real   { nilai komponen, 0 s.d. 100 }
   nilai           : real   { nilai akhir }
   grade           : char   { 'A', 'B', 'C', atau 'D' }

DESKRIPSI
   read(uts, uas, tugas)
   nilai ← 0.3 * uts + 0.4 * uas + 0.3 * tugas
   if nilai ≥ 85 then
      grade ← 'A'                  { 85 – 100 }
   else
      if nilai ≥ 75 then
         grade ← 'B'               { 75 – 84,99 }
      else
         if nilai ≥ 60 then
            grade ← 'C'            { 60 – 74,99 }
         else
            grade ← 'D'            { kurang dari 60 }
         endif
      endif
   endif
   write(nilai, grade)
```

### Trace contoh: UTS = 70, UAS = 65, Tugas = 80

| Langkah | Pemeriksaan / perhitungan | Hasil |
|---|---|---|
| `read(uts, uas, tugas)` | pengguna mengetik 70, 65, 80 | uts = 70, uas = 65, tugas = 80 |
| Hitung nilai | 0,3 × 70 + 0,4 × 65 + 0,3 × 80 = 21 + 26 + 24 | nilai = 71 |
| `nilai ≥ 85 ?` | 71 ≥ 85 | **Salah** → ke `else` |
| `nilai ≥ 75 ?` | 71 ≥ 75 | **Salah** → ke `else` |
| `nilai ≥ 60 ?` | 71 ≥ 60 | **Benar** → grade = 'C' |
| `write(nilai, grade)` | – | tampil 71 dan C |

Contoh lain di lembar jawaban: **UTS = 80, UAS = 90, Tugas = 85** → 24 + 36 + 25,5 = **85,5**.
Pemeriksaan pertama (85,5 ≥ 85) langsung Benar, jadi grade = **A** dan pemeriksaan lain dilewati.

::: peringatan
- Memeriksa dari batas terendah dengan `≥`, misalnya `if nilai ≥ 60 then grade ← 'C'` paling dulu.
  Nilai 90 juga ≥ 60, sehingga ikut mendapat C. Urutan harus dari batas **tertinggi**.
- Menulis bobot sebagai `30 * uts` (tanpa membagi 100). Nilai akhirnya jadi ribuan.
- Memakai `integer` untuk `nilai`. Nilai seperti 85,5 bisa terpotong menjadi 85.
:::

## Soal 5: Flowchart dari Algoritma Soal 4

### Apa yang diminta

> Berdasarkan soal nomor 4, buatlah flowchart dari algoritma tersebut! (20%)

Artinya: algoritma `NilaiMahasiswa` di soal 4 digambar ulang dalam bentuk **diagram alir**.
Isinya harus **sama persis** alurnya dengan pseudocode soal 4.

### Konsep: simbol flowchart

Flowchart menggambarkan langkah dengan bentuk-bentuk standar (materi sesi 3). Simbol yang dipakai
di jawaban:

| Simbol | Bentuk | Arti | Di flowchart soal 5 |
|---|---|---|---|
| Terminator | Persegi panjang bersudut bulat | Awal / akhir alur | "Mulai", "Selesai" |
| Input/Output | Jajar genjang | Memasukkan atau menampilkan data | "Input uts, uas, tugas", "Output nilai, grade" |
| Proses | Persegi panjang | Perhitungan atau pengisian variabel | rumus nilai, "grade ← 'A'" dst. |
| Keputusan (decision) | Belah ketupat | Pertanyaan dengan jawaban Ya/Tidak | "nilai ≥ 85 ?", "nilai ≥ 75 ?", "nilai ≥ 60 ?" |
| Garis alir | Panah | Arah urutan langkah | menghubungkan semua simbol |

### Langkah menyusun flowchart

Terjemahkan pseudocode soal 4 baris demi baris:

| Baris pseudocode | Menjadi simbol |
|---|---|
| (awal algoritma) | Terminator "Mulai" |
| `read(uts, uas, tugas)` | Jajar genjang "Input uts, uas, tugas" |
| `nilai ← 0.3 * uts + ...` | Persegi panjang berisi rumus |
| `if nilai ≥ 85` | Belah ketupat pertama |
| `grade ← 'A'` | Persegi panjang di cabang **Ya** keputusan pertama |
| `else if nilai ≥ 75` | Belah ketupat kedua, di cabang **Tidak** keputusan pertama |
| `grade ← 'B'` / `'C'` | Persegi panjang di cabang **Ya** keputusan kedua / ketiga |
| `else grade ← 'D'` | Persegi panjang di cabang **Tidak** keputusan ketiga |
| `endif` (tiga kali) | Semua cabang **bergabung** ke satu titik |
| `write(nilai, grade)` | Jajar genjang "Output nilai, grade" |
| (akhir algoritma) | Terminator "Selesai" |

Aturan penting saat menggambar:

1. Setiap belah ketupat punya **tepat dua** panah keluar, diberi label **Ya** dan **Tidak**.
2. Di jawaban, cabang **Ya** keluar ke **kanan** (menuju grade A/B/C), cabang **Tidak** turun
   ke **bawah** (menuju pemeriksaan berikutnya).
3. Keempat cabang grade **bergabung kembali** sebelum simbol Output, sehingga Output hanya ada
   **satu**. Ini sesuai dengan `write(nilai, grade)` yang hanya ada satu di pseudocode.

### Inti jawaban akhir

Gambar di bawah ini dibuat dari berkas `program/flowchart_soal5.dot` di repo (hanya jenis hurufnya
disesuaikan untuk modul). Gambar yang ada di docx adalah `program/flowchart_soal5.png`, dengan alur
yang sama.

```dot "Gambar 3.1. Flowchart Soal 5: menghitung nilai dan grade mahasiswa"
digraph Flowchart_Soal5 {
    graph [layout=neato, splines=line, bgcolor="white", pad=0.15, size="6.5,8"];
    node  [fontname="Liberation Sans", fontsize=13, style=filled, fillcolor="white", penwidth=1.4, margin="0.15,0.06"];
    edge  [fontname="Liberation Sans", fontsize=12, penwidth=1.3, arrowsize=0.8];

    mulai   [label="Mulai",   shape=box, style="rounded,filled", width=1.4, pos="0,0!"];
    selesai [label="Selesai", shape=box, style="rounded,filled", width=1.4, pos="0,-8.5!"];

    input  [label="Input uts, uas, tugas", shape=parallelogram, pos="0,-0.95!"];
    output [label="Output nilai, grade",   shape=parallelogram, pos="0,-7.55!"];

    hitung [label="nilai ← 0.3 × uts + 0.4 × uas + 0.3 × tugas", shape=box, pos="0,-1.9!"];
    gA [label="grade ← 'A'", shape=box, pos="3.2,-2.95!"];
    gB [label="grade ← 'B'", shape=box, pos="3.2,-4.0!"];
    gC [label="grade ← 'C'", shape=box, pos="3.2,-5.05!"];
    gD [label="grade ← 'D'", shape=box, pos="0,-6.05!"];

    d1 [label="nilai ≥ 85 ?", shape=diamond, margin="0.05,0.03", pos="0,-2.95!"];
    d2 [label="nilai ≥ 75 ?", shape=diamond, margin="0.05,0.03", pos="0,-4.0!"];
    d3 [label="nilai ≥ 60 ?", shape=diamond, margin="0.05,0.03", pos="0,-5.05!"];

    node [shape=point, width=0.02, height=0.02, label=""];
    jA [pos="4.5,-2.95!"];
    jB [pos="4.5,-4.0!"];
    jC [pos="4.5,-5.05!"];
    jM [pos="4.5,-6.8!"];
    m  [pos="0,-6.8!"];

    mulai -> input -> hitung -> d1;
    d1 -> d2 [taillabel="Tidak", labelangle=-75, labeldistance=2.6];
    d2 -> d3 [taillabel="Tidak", labelangle=-75, labeldistance=2.6];
    d3 -> gD [taillabel="Tidak", labelangle=-75, labeldistance=2.6];
    d1 -> gA [label="Ya"];
    d2 -> gB [label="Ya"];
    d3 -> gC [label="Ya"];

    gA -> jA [arrowhead=none];
    gB -> jB [arrowhead=none];
    gC -> jC [arrowhead=none];
    jA -> jB [arrowhead=none];
    jB -> jC [arrowhead=none];
    jC -> jM [arrowhead=none];
    jM -> m;
    gD -> m  [arrowhead=none];
    m -> output -> selesai;
}
```

### Trace pada flowchart: UTS = 70, UAS = 65, Tugas = 80

Ikuti panah dengan jari Anda:

1. **Mulai** → **Input**: uts = 70, uas = 65, tugas = 80.
2. **Proses**: nilai = 21 + 26 + 24 = 71.
3. **nilai ≥ 85 ?** → 71 ≥ 85 Salah → ikuti panah **Tidak** (turun).
4. **nilai ≥ 75 ?** → 71 ≥ 75 Salah → ikuti panah **Tidak** (turun).
5. **nilai ≥ 60 ?** → 71 ≥ 60 Benar → ikuti panah **Ya** (ke kanan) → **grade ← 'C'**.
6. Dari kotak grade C, ikuti garis kanan ke bawah sampai titik gabungan.
7. **Output**: tampil 71 dan C → **Selesai**.

Hasilnya sama dengan trace pseudocode soal 4. Itu tanda flowchart dan algoritma sudah konsisten.

::: peringatan
- Memakai persegi panjang untuk Input/Output. Input/Output harus jajar genjang.
- Belah ketupat tanpa label Ya/Tidak, atau hanya punya satu panah keluar.
- Membuat empat simbol Output terpisah (satu per grade) dan empat "Selesai". Tidak salah fatal,
  tetapi tidak sama dengan pseudocode soal 4 yang hanya punya satu `write`.
- Isi flowchart berbeda dengan algoritma soal 4 (misalnya urutan batasnya dibalik).
:::

::: catatan
Gambar flowchart sudah tertempel di halaman 4 docx. Anda **tidak perlu** menggambar ulang.
Bila ingin mengubah gambar (opsional), edit `program/flowchart_soal5.dot`, lalu render ulang
dengan perintah `dot -Tpng -Gdpi=200 flowchart_soal5.dot -o flowchart_soal5.png` (butuh program
Graphviz), dan ganti gambar di docx.
:::

## Langkah Penyelesaian Akhir

Ikuti urutan ini. Total waktu sekitar 15–20 menit.

### A. Isi identitas

1. Buka folder `UTS_DasarPemrograman/`, klik dua kali `Jawaban_UTS_DasarPemrograman.docx`.
2. Bila muncul pita kuning **"Protected View"** di Word, klik **Enable Editing**.
3. Di kop halaman 1, cari baris **Nama : ..........................................**
4. Blok (sorot) titik-titiknya saja, lalu ketik nama lengkap Anda.
5. Lakukan hal yang sama untuk baris **NIM : ...**
6. Jangan mengubah baris kop lain (Mata Kuliah, Prodi, Kelas, Dosen). Isinya sudah sesuai soal.

### B. Periksa isi

7. Gulir sampai akhir. Pastikan ada **4 halaman**: soal 1–5 lengkap, tiga pseudocode tampil dalam
   kotak abu-abu, tabel penelusuran soal 2 utuh, dan **flowchart di halaman 4** tampil utuh.
8. Bila ingin, ubah kalimat jawaban soal 1 dengan gaya bahasa Anda sendiri (isi tetap sama).
9. Simpan docx: tekan **Ctrl + S**.

### C. Ekspor ke PDF

Nama file PDF wajib: **`UTS_PD_` + nama Anda tanpa spasi + `.pdf`**.
Contoh: nama "Budi Santoso" → `UTS_PD_BudiSantoso.pdf`.

**Microsoft Word (Windows):**

10. Klik **File** → **Save As** → **Browse** (atau **This PC**).
11. Pada kotak **Save as type**, pilih **PDF (\*.pdf)**.
12. Pada kotak **File name**, ketik `UTS_PD_NamaAnda` (Word menambahkan `.pdf` sendiri).
13. Pastikan pilihan **Optimize for: Standard** terpilih, lalu klik **Save**.

**LibreOffice Writer:**

10. Klik **File** → **Export As** → **Export as PDF...**
11. Klik **Export**, lalu ketik nama `UTS_PD_NamaAnda` dan klik **Save**.

**Google Docs (tanpa Word):**

10. Buka Google Drive, klik **+ Baru** → **Upload file**, pilih docx-nya.
11. Klik dua kali file yang terunggah, lalu **Buka dengan** → **Google Dokumen**.
12. Isi Nama/NIM di sini bila belum.
13. Klik **File** → **Download** → **Dokumen PDF (.pdf)**.
14. Ganti nama file hasil unduhan menjadi `UTS_PD_NamaAnda.pdf`.

### D. Cek PDF

15. Buka PDF hasil ekspor. Pastikan: nama dan NIM tampil, 4 halaman, panah `←` dan tanda `≥` tampil
    benar, flowchart tidak terpotong.

### E. Unggah ke LMS

16. Login ke LMS UNSIA, buka mata kuliah **Pemrograman Dasar** (kelas IF102).
17. Cari tautan/aktivitas pengumpulan **UTS**, lalu klik.
18. Klik tombol untuk menambah kiriman (biasanya **Add submission** / **Tambahkan pengumpulan**).
    Nama tombol di LMS bisa sedikit berbeda.
19. Seret file `UTS_PD_NamaAnda.pdf` ke kotak unggah, atau klik ikon unggah lalu pilih file.
20. Klik **Save changes** / **Simpan**. Bila ada tombol **Submit assignment** / **Kirim**, klik juga
    dan konfirmasi.
21. Pastikan status berubah menjadi **terkirim** (*Submitted for grading* atau sejenisnya), dan nama
    file yang tampil benar. Ambil tangkapan layar sebagai bukti.

::: peringatan
- Lupa mengganti titik-titik Nama/NIM sebelum ekspor PDF.
- Nama file memakai spasi atau format lain, misalnya `UTS PD Budi.pdf` atau `Jawaban_UTS.pdf`.
- Mengunggah file `.docx`, bukan `.pdf`.
- Menunggu malam terakhir. Batasnya **Minggu, 20 Desember 2026 pukul 23.59 WIB** dan tidak ada
  perpanjangan. Unggah paling lambat sehari sebelumnya.
:::

::: ringkasan
- Soal 1: satu paragraf, 4 alasan (fokus masalah, mudah dicek, tidak terikat bahasa, dokumentasi).
- Soal 2: `for` 5 kali, `jumlah ← 0` di awal, trace 1 → 5 → 14 → 30 → **55**.
- Soal 3: if–else bertingkat dari batas terkecil; asumsi 1.000.000 dapat 15%.
- Soal 4: nilai = 0.3·UTS + 0.4·UAS + 0.3·Tugas; if–else bertingkat dari batas tertinggi (85, 75, 60).
- Soal 5: flowchart soal 4 dengan terminator, jajar genjang, persegi panjang, belah ketupat Ya/Tidak.
- Sisa tugas Anda: isi Nama/NIM → ekspor `UTS_PD_NamaAnda.pdf` → unggah ke LMS sebelum batas waktu.
:::

## Checklist Sebelum Kumpul

- [ ] Nama lengkap sudah diisi di kop (titik-titik sudah hilang).
- [ ] NIM sudah diisi dan dicek ulang angkanya.
- [ ] Kop lain (Mata Kuliah, Prodi, Kelas IF102, Dosen) tidak berubah.
- [ ] Soal 1–5 semuanya ada jawabannya.
- [ ] Soal 2 memuat pseudocode **dan** tabel penelusuran dengan hasil akhir 55.
- [ ] Asumsi soal 3 (batas 1.000.000) dan asumsi soal 4 (skala 0–100, perbandingan ≥) masih ada.
- [ ] Flowchart soal 5 tampil utuh di halaman 4.
- [ ] File sudah diekspor ke **PDF** (bukan docx).
- [ ] Nama file persis `UTS_PD_NamaAnda.pdf`, tanpa spasi.
- [ ] PDF sudah dibuka dan dicek: 4 halaman, simbol `←` dan `≥` tampil, tidak ada yang terpotong.
- [ ] File sudah diunggah ke LMS dan statusnya **terkirim**.
- [ ] Diunggah sebelum **Minggu, 20 Desember 2026 pukul 23.59 WIB**.
