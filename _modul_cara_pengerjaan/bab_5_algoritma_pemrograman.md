# Algoritma dan Pemrograman

Bab ini memandu kamu mengerjakan UTS Algoritma dan Pemrograman dari awal sampai file PDF terunggah.
Kelima program dan lembar jawabannya sudah tersedia di folder `UTS_AlgoritmaPemrograman/`.
Tugasmu sekarang: memahami cara kerja tiap program, menjalankannya sendiri, mengambil 7 screenshot,
mengisi identitas, lalu mengumpulkan PDF.

## Ringkasan Tugas

| Hal | Keterangan |
|---|---|
| Mata kuliah | Algoritma dan Pemrograman (kelas IF102) |
| Dosen | Yunan Fauzi Wijaya, S.Kom., MMSI |
| Sifat ujian | Mandiri, *questions base*, materi sesi 1 sampai 7 |
| Bahasa & alat | C++ dengan Dev-C++ (aplikasi di komputer) atau cpp.sh (situs web) |
| Format kumpul | Satu file PDF, identitas ditulis lengkap |
| Nama file | `UTS_Nama MK_NAMA_NIM`, yaitu `UTS_Algoritma dan Pemrograman_NAMA_NIM.pdf` |
| Batas kumpul | Minggu, 20 Desember 2026 pukul 23.59 WIB |
| Larangan | Copy-paste/plagiat dari teman (meta file dan riwayat file diperiksa) |

Isi soal dan bobotnya:

| No | Yang diminta | Materi | Bobot | Screenshot |
|---|---|---|---|---|
| 1 | Jelaskan `cin >>`, `getline`, dan `endl`; program nama lengkap + umur tahun depan | Input/output | 15 | 1 |
| 2 | Program nilai akhir (30% tugas + 30% UTS + 40% UAS) dan grade A/B/C/D | Tipe data, `if` | 20 | 2 (dua data uji) |
| 3 | Temukan minimal 5 kesalahan program, jelaskan, tulis versi benar | Struktur dasar, `if` | 20 | 1 |
| 4 | Input n bilangan dengan `for`; tampilkan jumlah, rata-rata, terbesar | Perulangan `for` | 20 | 1 |
| 5 | Pola segitiga terbalik, angka genap diganti `*`, uji n = 5 dan n = 3 | Nested loop, `%` | 25 | 2 (n = 5 dan n = 3) |

File yang sudah ada di repo:

| File | Isi |
|---|---|
| `Jawaban_UTS_AlgoPro.docx` | Lembar jawaban lengkap: penjelasan, kode, data uji, output, dan 7 kotak kosong untuk screenshot |
| `program/soal1.cpp` ... `soal5.cpp` | Kode program tiap soal (sudah diuji, tanpa error) |
| `program/output_uji.txt` | Contoh output asli tiap program, dipakai sebagai acuan saat screenshot |

::: ringkasan
Jawaban tertulis sudah lengkap. Sisa pekerjaanmu: (1) pahami tiap program, (2) jalankan sendiri,
(3) ambil 7 screenshot dan tempel ke lembar jawaban, (4) isi Nama dan NIM, (5) simpan sebagai PDF
dengan nama yang benar, (6) unggah sebelum batas waktu.
:::

## Yang Perlu Disiapkan

1. **Lembar jawaban** `Jawaban_UTS_AlgoPro.docx` (buka dengan Microsoft Word atau LibreOffice Writer).
2. **Kode program** `soal1.cpp` sampai `soal5.cpp` dari folder `program/`. Kode yang sama juga tercetak
   di lembar jawaban dan di bab ini.
3. **Tempat menjalankan program.** Pilih salah satu:
   - **Dev-C++** (disarankan bila memakai laptop/PC Windows), atau
   - **compiler online**: cpp.sh atau onlinegdb.com (cukup browser, tanpa instal).
4. **Alat screenshot**: tombol `Win + Shift + S` atau aplikasi Snipping Tool (Windows).
5. Nama lengkap dan NIM kamu, untuk diisi di kop lembar jawaban.

### Memasang dan membuka Dev-C++

1. Unduh **Embarcadero Dev-C++** (gratis) dari situs resminya atau dari SourceForge.
   Versi lama Orwell Dev-C++ 5.11 juga bisa dipakai.
2. Jalankan file instalasi. Pilih bahasa, setujui lisensi, lalu klik *Next* sampai selesai
   (pengaturan bawaan sudah cukup, compiler MinGW/GCC ikut terpasang).
3. Buka Dev-C++. Saat pertama kali dibuka, pilih bahasa tampilan dan tema, lalu klik *OK*.
4. Membuat file baru: menu **File > New > Source File** (atau `Ctrl + N`).
5. Menyimpan: **File > Save As** (atau `Ctrl + S`). Beri nama, misalnya `soal1.cpp`,
   dan pastikan jenis file **C++ source files (*.cpp)**.
6. Menjalankan: menu **Execute > Compile & Run** (atau tombol `F11`).
   Program dikompilasi dulu, lalu jendela hitam (konsol) muncul.
7. Ketik input di jendela konsol, tekan `Enter`. Setelah program selesai muncul tulisan
   `Process exited after ... seconds with return value 0` dan `Press any key to continue . . .`.
   Itu normal. Tekan tombol apa saja untuk menutup konsol.

::: catatan
Bila kompilasi gagal, Dev-C++ menampilkan pesan di tab **Compiler** di bagian bawah, lengkap dengan
nomor baris yang salah. Baris itu juga diberi warna merah di editor. Perbaiki dari error paling atas dulu.
:::

### Alternatif: compiler online

Pakai cara ini bila tidak bisa memasang Dev-C++ (misalnya memakai laptop kantor atau Chromebook).

**cpp.sh**

1. Buka `https://cpp.sh` di browser.
2. Hapus contoh kode yang ada di editor, lalu tempel atau ketik kode programmu.
3. Klik tombol **Run**.
4. Ketik input di panel output/konsol, lalu tekan `Enter`.

**onlinegdb.com**

1. Buka `https://www.onlinegdb.com`.
2. Di kanan atas, pada pilihan *Language*, pilih **C++**.
3. Hapus contoh kode, tempel atau ketik kode programmu.
4. Klik **Run**. Panel konsol muncul di bagian bawah. Klik panel itu, ketik input, tekan `Enter`.

::: catatan
Petunjuk soal melarang copy-paste dan plagiat. Sebaiknya **ketik sendiri** kode programnya sambil membaca
penjelasan di bab ini. Selain mengurangi risiko, mengetik sendiri membuat kamu paham setiap baris,
sehingga siap bila dosen bertanya.
:::

### Cara umum mengambil screenshot

Setiap soal meminta "screenshot program dan outputnya". Artinya gambar harus memperlihatkan
**kode** dan **hasil jalannya program** (termasuk input yang kamu ketik).

1. Jalankan program sampai output lengkap tampil. Jangan tutup jendela konsol dulu.
2. Atur jendela: geser jendela konsol ke samping editor kode sehingga kode dan output terlihat bersama.
   Di onlinegdb/cpp.sh, kode dan output sudah tampil dalam satu halaman.
3. Tekan `Win + Shift + S`. Layar meredup.
4. Seret kotak seleksi menutupi kode dan output. Gambar otomatis tersalin (clipboard).
5. Buka lembar jawaban, klik di dalam kotak screenshot yang sesuai, tekan `Ctrl + V`.

Bila kode terlalu panjang untuk satu layar, ambil dua potongan (kode, lalu output) dan tempel keduanya
di kotak yang sama.

::: peringatan
- Screenshot hanya berisi output tanpa kode, atau hanya kode tanpa output. Soal meminta keduanya.
- Konsol sudah ditutup sebelum di-screenshot, sehingga output hilang. Ambil screenshot dulu, baru tutup.
- Menyimpan file dengan akhiran `.c` atau tanpa akhiran. Simpan sebagai `.cpp` agar dikompilasi sebagai C++.
:::

## Soal 1: cin, getline, endl, dan Program Nama + Umur

### Apa yang diminta

Soal 1 punya dua bagian:

1. **Penjelasan teori**: beda `cin >>` dan `getline(cin, ...)`, serta fungsi `endl` pada `cout`.
2. **Program**: minta pengguna mengetik **nama lengkap** (boleh ada spasi) dan **umur**, lalu tampilkan
   sapaan dan **umur tahun depan**.

### Penjelasan teori

| Perintah | Cara kerja | Cocok untuk |
|---|---|---|
| `cin >> x` | Membaca input sampai bertemu spasi, tab, atau `Enter`. Sisanya tertinggal di *buffer* (antrean input) | Angka, satu kata |
| `getline(cin, s)` | Membaca **satu baris penuh** sampai `Enter`, spasi ikut terbaca. Hasilnya disimpan ke variabel `string` | Kalimat, nama lengkap |
| `endl` | Pindah ke baris baru (seperti `"\n"`) sekaligus mengosongkan (*flush*) buffer output, jadi teks langsung tampil | Mengakhiri baris output |

::: contoh
Apa yang terjadi bila nama lengkap dibaca dengan `cin >>`? Program kecil ini menunjukkannya.

```cpp
#include <iostream>
#include <string>
using namespace std;

int main()
{
    string nama;
    cout << "Masukkan nama lengkap : ";
    cin >> nama;
    cout << "Yang terbaca: " << nama << endl;
    return 0;
}
```

```text
Masukkan nama lengkap : Andi Pratama Putra
Yang terbaca: Andi
```

Yang masuk ke variabel hanya `Andi`. Kata `Pratama Putra` tertinggal di buffer.
Karena itu Soal 1 memakai `getline`.
:::

### Rancangan program

| Bagian | Isi |
|---|---|
| Input | `nama` (tipe `string`, dibaca dengan `getline`), `umur` (tipe `int`, dibaca dengan `cin >>`) |
| Proses | Hitung `umur + 1` |
| Output | Sapaan "Halo, *nama*!", umur sekarang, umur tahun depan |

### Langkah menulis program

1. Tulis `#include <iostream>` (untuk `cin`/`cout`) dan `#include <string>` (untuk tipe `string`).
2. Tulis `using namespace std;` agar tidak perlu menulis `std::` di depan `cout`, `cin`, dan `string`.
3. Di dalam `main()`, deklarasikan `string nama;` dan `int umur;`.
4. Tampilkan pertanyaan nama, lalu baca dengan `getline(cin, nama);`.
5. Tampilkan pertanyaan umur, lalu baca dengan `cin >> umur;`.
6. Tampilkan sapaan, umur sekarang, dan `umur + 1`. Akhiri tiap baris dengan `endl`.
7. Tutup dengan `return 0;`.

### Kode lengkap (`soal1.cpp`)

```cpp
// Soal 1 - Input nama lengkap (getline) dan umur (cin)
#include <iostream>
#include <string>
using namespace std;

int main()
{
    string nama;
    int umur;

    cout << "Masukkan nama lengkap : ";
    getline(cin, nama);     // membaca satu baris penuh, spasi ikut terbaca
    cout << "Masukkan umur         : ";
    cin >> umur;            // membaca angka sampai spasi/Enter

    cout << endl;
    cout << "Halo, " << nama << "! Selamat datang." << endl;
    cout << "Umur Anda sekarang " << umur << " tahun." << endl;
    cout << "Tahun depan umur Anda " << umur + 1 << " tahun." << endl;

    return 0;
}
```

### Penjelasan bagian penting

| Baris kode | Artinya |
|---|---|
| `string nama;` | Wadah teks untuk nama lengkap. `int` tidak bisa menyimpan huruf |
| `getline(cin, nama);` | Membaca seluruh baris yang diketik, misalnya `Andi Pratama Putra` |
| `cin >> umur;` | Membaca angka umur |
| `cout << endl;` | Mencetak satu baris kosong sebagai pemisah input dan output |
| `umur + 1` | Dihitung langsung di dalam `cout`, nilai `umur` sendiri tidak berubah |

::: catatan
Urutan baca di program ini sengaja **nama dulu, baru umur**. Bila dibalik (`cin >> umur` lalu
`getline`), tombol `Enter` setelah umur masih tertinggal di buffer dan langsung "dimakan" oleh `getline`,
sehingga nama terbaca kosong. Solusinya: tambahkan `cin.ignore();` sebelum `getline`.
Hal ini sudah dijelaskan juga di lembar jawaban.
:::

### Contoh input dan output

Data uji: nama `Andi Pratama Putra`, umur `19`.

```text
Masukkan nama lengkap : Andi Pratama Putra
Masukkan umur         : 19

Halo, Andi Pratama Putra! Selamat datang.
Umur Anda sekarang 19 tahun.
Tahun depan umur Anda 20 tahun.
```

### Screenshot yang harus diambil

- **Screenshot 1**: kode `soal1.cpp` + output dengan input `Andi Pratama Putra` dan `19`.
- Tempel di lembar jawaban bagian **1.d Screenshot program dan output**.
- Boleh memakai nama dan umurmu sendiri. Bila begitu, ganti juga baris "Data uji" di bagian 1.c
  dan di kotak screenshot agar sama dengan gambar.

## Soal 2: Nilai Akhir dan Grade

### Apa yang diminta

Program meminta nilai **tugas**, **UTS**, dan **UAS**, lalu:

- menghitung nilai akhir = 30% tugas + 30% UTS + 40% UAS,
- menentukan grade: A (85 ke atas), B (70 sampai kurang dari 85), C (55 sampai kurang dari 70),
  D (di bawah 55),
- menyatakan grade D **tidak lulus**, grade lain lulus,
- diuji dengan **dua data berbeda** (dua screenshot).

### Rancangan program

| Bagian | Isi |
|---|---|
| Input | `tugas`, `uts`, `uas` (tipe `float`, karena nilai bisa berkoma) |
| Proses | `nilaiAkhir = 0.3*tugas + 0.3*uts + 0.4*uas`; tentukan `grade` (tipe `char`) dengan `if - else if - else` |
| Output | Nilai akhir (2 angka di belakang koma), grade, keterangan LULUS / TIDAK LULUS |

Persentase diubah menjadi bilangan desimal: 30% = 0.3 dan 40% = 0.4.

### Langkah menulis program

1. Tulis `#include <iostream>` dan `#include <iomanip>` (untuk `setprecision`).
2. Deklarasikan `float tugas, uts, uas, nilaiAkhir;` dan `char grade;`.
3. Minta tiga nilai dengan pasangan `cout` + `cin >>`.
4. Hitung `nilaiAkhir` dengan rumus di atas.
5. Tentukan grade **mulai dari batas tertinggi**: `>= 85` A, `>= 70` B, `>= 55` C, selain itu D.
6. Atur tampilan 2 angka desimal dengan `fixed << setprecision(2)`.
7. Tampilkan nilai akhir dan grade.
8. Dengan `if (grade == 'D')`, tampilkan TIDAK LULUS; selain itu LULUS.

### Kode lengkap (`soal2.cpp`)

```cpp
// Soal 2 - Menghitung nilai akhir dan grade mahasiswa
#include <iostream>
#include <iomanip>
using namespace std;

int main()
{
    float tugas, uts, uas, nilaiAkhir;
    char grade;

    cout << "Masukkan nilai tugas : ";
    cin >> tugas;
    cout << "Masukkan nilai UTS   : ";
    cin >> uts;
    cout << "Masukkan nilai UAS   : ";
    cin >> uas;

    // 30% tugas + 30% UTS + 40% UAS
    nilaiAkhir = 0.3 * tugas + 0.3 * uts + 0.4 * uas;

    if (nilaiAkhir >= 85)
        grade = 'A';
    else if (nilaiAkhir >= 70)
        grade = 'B';
    else if (nilaiAkhir >= 55)
        grade = 'C';
    else
        grade = 'D';

    cout << fixed << setprecision(2);   // 2 angka di belakang koma
    cout << endl;
    cout << "Nilai akhir : " << nilaiAkhir << endl;
    cout << "Grade       : " << grade << endl;

    if (grade == 'D')
        cout << "Keterangan  : TIDAK LULUS" << endl;
    else
        cout << "Keterangan  : LULUS" << endl;

    return 0;
}
```

### Penjelasan bagian penting

- **Mengapa urutan `if` dari atas ke bawah sudah cukup?** Bila `nilaiAkhir >= 85` salah, berarti nilainya
  pasti di bawah 85. Jadi `else if (nilaiAkhir >= 70)` otomatis berarti "70 sampai kurang dari 85".
  Kita tidak perlu menulis `nilaiAkhir >= 70 && nilaiAkhir < 85`.
- `char grade;` menyimpan satu huruf. Huruf ditulis dengan tanda kutip tunggal: `'A'`, `'D'`.
- `grade == 'D'` memakai **dua** tanda sama dengan karena ini perbandingan.
- `fixed << setprecision(2)` membuat `82.5` tampil sebagai `82.50`.

::: contoh
Hitungan manual kedua data uji (cocokkan dengan output program):

| Data uji | Tugas | UTS | UAS | Perhitungan | Nilai akhir | Grade | Keterangan |
|---|---|---|---|---|---|---|---|
| 1 | 80 | 75 | 90 | 24 + 22,5 + 36 | 82,50 | B | LULUS |
| 2 | 50 | 45 | 60 | 15 + 13,5 + 24 | 52,50 | D | TIDAK LULUS |
:::

### Contoh input dan output

Data uji 1 (lulus): tugas 80, UTS 75, UAS 90.

```text
Masukkan nilai tugas : 80
Masukkan nilai UTS   : 75
Masukkan nilai UAS   : 90

Nilai akhir : 82.50
Grade       : B
Keterangan  : LULUS
```

Data uji 2 (tidak lulus): tugas 50, UTS 45, UAS 60.

```text
Masukkan nilai tugas : 50
Masukkan nilai UTS   : 45
Masukkan nilai UAS   : 60

Nilai akhir : 52.50
Grade       : D
Keterangan  : TIDAK LULUS
```

::: peringatan
- Mengetik nilai berkoma dengan koma, misalnya `82,5`. C++ memakai **titik**: `82.5`.
- Menulis `0,3` di dalam rumus. Di kode juga harus `0.3`.
- Memakai `int` untuk nilai akhir, sehingga 82,5 terpotong menjadi 82.
:::

### Screenshot yang harus diambil

- **Screenshot 2**: kode + output data uji 1 (80, 75, 90). Tempel di **kotak pertama** bagian 2.d.
- **Screenshot 3**: kode + output data uji 2 (50, 45, 60). Tempel di **kotak kedua** bagian 2.d.
- Program dijalankan dua kali (`F11` dua kali di Dev-C++, atau **Run** dua kali di situs online).

## Soal 3: Mencari dan Memperbaiki Kesalahan Program

### Apa yang diminta

Soal memberi program yang salah. Kamu harus:

1. menemukan **minimal 5** kesalahan,
2. menjelaskan setiap kesalahan dengan **kalimat sendiri**,
3. menulis program yang sudah diperbaiki dan menampilkan screenshot outputnya.

### Program pada soal (diberi nomor baris)

Nomor baris ditambahkan agar mudah menunjuk letak kesalahan.

```text
 1  #include <iostream>
 2  using namespace std
 3  int main()
 4  {
 5  int angka
 6  cout << "Masukkan angka: ";
 7  cin << angka;
 8  if (angka > 0);
 9  {
10  cout << "Positif";
11  }
12  else if (angka = 0)
13  cout << "Nol";
14  else
15  cout << "Negatif"
16  return 0;
17  }
```

### Cara menemukan kesalahan

1. **Baca baris demi baris.** Cek tiga hal: titik koma `;` di akhir pernyataan, arah operator `<<` / `>>`,
   dan beda `=` (mengisi) dengan `==` (membandingkan).
2. **Biarkan compiler membantu.** Ketik kode asli di Dev-C++ lalu tekan `F11`. Compiler akan menunjukkan
   error beserta nomor barisnya. Contoh pesan dari compiler GCC (yang juga dipakai Dev-C++):

```text
soal3_asli.cpp:2:20: error: expected ';' before 'int'
soal3_asli.cpp:6:1: error: expected initializer before 'cout'
soal3_asli.cpp:7:8: error: 'angka' was not declared in this scope
soal3_asli.cpp:12:1: error: 'else' without a previous 'if'
soal3_asli.cpp:15:18: error: expected ';' before 'return'
```

3. Perbaiki error paling atas, kompilasi lagi, lalu ulangi. Satu kesalahan bisa memunculkan error
   di baris lain. Contoh: error di baris 7 (`'angka' was not declared`) sebenarnya akibat titik koma
   yang hilang di baris 5.
4. Ada kesalahan yang **tidak** dilaporkan sebagai error, yaitu `angka = 0` di baris 12. Kesalahan
   seperti ini hanya ketahuan bila kamu memahami logikanya.

### Daftar kesalahan dan perbaikannya

Lembar jawaban mencatat 6 kesalahan (lebih dari minimal 5):

| No | Baris | Kesalahan | Perbaikan |
|---|---|---|---|
| 1 | 2 | `using namespace std` tidak diakhiri titik koma | `using namespace std;` |
| 2 | 5 | Deklarasi `int angka` tidak diakhiri titik koma | `int angka;` |
| 3 | 7 | Arah operator salah: `<<` untuk output, input memakai `>>` | `cin >> angka;` |
| 4 | 8 | Titik koma setelah `if (...)` membuat `if` kosong; blok `{ }` tidak lagi dikontrol `if`, dan `else` di baris 12 kehilangan pasangan | `if (angka > 0)` tanpa `;` |
| 5 | 12 | `angka = 0` adalah penugasan (mengisi angka dengan 0), bukan perbandingan; kondisinya selalu salah | `else if (angka == 0)` |
| 6 | 15 | `cout << "Negatif"` tidak diakhiri titik koma | `cout << "Negatif";` |

Tambahan (bukan error): output tidak diakhiri `endl`, sehingga hasil menempel dengan teks berikutnya di
konsol. Pada versi perbaikan ditambahkan `<< endl`.

::: catatan
Soal meminta penjelasan **dengan kalimat sendiri**. Tabel di atas dan di lembar jawaban boleh kamu
tulis ulang memakai gaya bahasamu, asalkan isinya tetap benar. Ini juga menghindari kesan copy-paste.
:::

### Kode yang sudah diperbaiki (`soal3.cpp`)

```cpp
// Soal 3 - Program yang sudah diperbaiki
#include <iostream>
using namespace std;

int main()
{
    int angka;
    cout << "Masukkan angka: ";
    cin >> angka;
    if (angka > 0)
    {
        cout << "Positif" << endl;
    }
    else if (angka == 0)
        cout << "Nol" << endl;
    else
        cout << "Negatif" << endl;
    return 0;
}
```

Alur program: baca `angka`, lalu periksa tiga kemungkinan berurutan: lebih dari 0 (Positif),
sama dengan 0 (Nol), selain itu (Negatif).

### Contoh input dan output

Jalankan program **tiga kali** agar ketiga cabang `if` teruji: input `7`, `0`, dan `-3`.

```text
Masukkan angka: 7
Positif
```

```text
Masukkan angka: 0
Nol
```

```text
Masukkan angka: -3
Negatif
```

### Screenshot yang harus diambil

- **Screenshot 4**: kode perbaikan + output. Tempel di lembar jawaban bagian **3.e**.
- Kotak ini mencantumkan contoh input 7, 0, dan -3. Jalankan tiga kali, ambil potongan output tiap kali,
  lalu tempel ketiganya berdampingan atau bertumpuk di kotak yang sama. Minimal satu potongan
  harus memperlihatkan kodenya.

## Soal 4: Jumlah, Rata-rata, dan Bilangan Terbesar dengan for

### Apa yang diminta

1. Minta jumlah bilangan `n`.
2. Dengan perulangan **`for`**, minta pengguna mengetik `n` buah bilangan.
3. Tampilkan **jumlah**, **rata-rata**, dan **bilangan terbesar**.

### Rancangan program

| Bagian | Isi |
|---|---|
| Input | `n` (`int`), lalu `n` kali `bil` (`int`) di dalam `for` |
| Proses | Setiap putaran: `jumlah = jumlah + bil`; bila `bil` lebih besar dari `terbesar`, ganti `terbesar`. Setelah `for`: `rata = jumlah / n` (berkoma, `float`) |
| Output | Jumlah, rata-rata (2 desimal), bilangan terbesar |

Program ini **tidak memakai array**, karena array baru dipelajari setelah UTS. Setiap bilangan langsung
diproses saat dibaca, jadi tidak perlu disimpan semuanya.

### Langkah menulis program

1. Sertakan `<iostream>` dan `<iomanip>`.
2. Deklarasikan `int n, i, bil, jumlah, terbesar;` dan `float rata;`.
3. Baca `n`. Bila `n <= 0`, tampilkan pesan dan hentikan program dengan `return 0;`
   (mencegah pembagian dengan nol).
4. Beri nilai awal `jumlah = 0;` dan `terbesar = 0;`.
5. Tulis `for (i = 1; i <= n; i++)`. Di dalamnya: tampilkan "Bilangan ke-i", baca `bil`,
   tambahkan ke `jumlah`, lalu perbarui `terbesar`.
6. Setelah perulangan, hitung `rata = (float) jumlah / n;`.
7. Tampilkan ketiga hasil.

### Kode lengkap (`soal4.cpp`)

```cpp
// Soal 4 - Jumlah, rata-rata, dan bilangan terbesar dengan for
#include <iostream>
#include <iomanip>
using namespace std;

int main()
{
    int n, i, bil, jumlah, terbesar;
    float rata;

    cout << "Masukkan jumlah bilangan (n) : ";
    cin >> n;

    if (n <= 0)
    {
        cout << "Nilai n harus lebih dari 0." << endl;
        return 0;
    }

    jumlah = 0;
    terbesar = 0;
    for (i = 1; i <= n; i++)
    {
        cout << "Bilangan ke-" << i << " : ";
        cin >> bil;
        jumlah = jumlah + bil;
        if (i == 1 || bil > terbesar)   // bilangan pertama jadi patokan
            terbesar = bil;
    }

    rata = (float) jumlah / n;

    cout << endl;
    cout << "Jumlah            : " << jumlah << endl;
    cout << fixed << setprecision(2);
    cout << "Rata-rata         : " << rata << endl;
    cout << "Bilangan terbesar : " << terbesar << endl;

    return 0;
}
```

### Penjelasan bagian penting

- `for (i = 1; i <= n; i++)` berarti: mulai dari `i = 1`, ulangi selama `i <= n`, dan setiap selesai
  satu putaran `i` bertambah 1. Jadi badan perulangan berjalan tepat `n` kali.
- `if (i == 1 || bil > terbesar)`: pada putaran pertama, bilangan pertama **selalu** dijadikan patokan
  terbesar. Putaran berikutnya, `terbesar` hanya diganti bila ada bilangan yang lebih besar.
  Dengan cara ini program tetap benar walaupun semua bilangan negatif.
- `(float) jumlah / n`: `jumlah` dan `n` sama-sama `int`. Pembagian `int / int` membuang angka di belakang
  koma (58 / 5 = 11). Tanda `(float)` mengubah `jumlah` menjadi bilangan berkoma dulu, sehingga hasilnya 11.6.

::: contoh
Jejak (*trace*) variabel untuk data uji 12, -4, 25, 7, 18:

| Putaran `i` | `bil` | `jumlah` | `terbesar` |
|---|---|---|---|
| 1 | 12 | 12 | 12 (patokan awal) |
| 2 | -4 | 8 | 12 |
| 3 | 25 | 33 | 25 |
| 4 | 7 | 40 | 25 |
| 5 | 18 | 58 | 25 |

Rata-rata = 58 / 5 = 11,60.
:::

### Contoh input dan output

Data uji: `n = 5`, bilangan `12, -4, 25, 7, 18`.

```text
Masukkan jumlah bilangan (n) : 5
Bilangan ke-1 : 12
Bilangan ke-2 : -4
Bilangan ke-3 : 25
Bilangan ke-4 : 7
Bilangan ke-5 : 18

Jumlah            : 58
Rata-rata         : 11.60
Bilangan terbesar : 25
```

Bila `n` diisi `0`, program berhenti dengan pesan:

```text
Masukkan jumlah bilangan (n) : 0
Nilai n harus lebih dari 0.
```

Uji tambahan (semua negatif) untuk membuktikan `terbesar` tetap benar:

```text
Masukkan jumlah bilangan (n) : 3
Bilangan ke-1 : -5
Bilangan ke-2 : -2
Bilangan ke-3 : -9

Jumlah            : -16
Rata-rata         : -5.33
Bilangan terbesar : -2
```

::: peringatan
- Memberi nilai awal `terbesar = 0` **tanpa** syarat `i == 1`. Bila semua bilangan negatif,
  hasil terbesar salah menjadi 0.
- Lupa `jumlah = 0` sebelum perulangan, sehingga jumlah berisi nilai acak.
- Menulis `rata = jumlah / n;` tanpa `(float)`, sehingga rata-rata kehilangan angka di belakang koma.
:::

### Screenshot yang harus diambil

- **Screenshot 5**: kode `soal4.cpp` + output dengan `n = 5` dan bilangan `12, -4, 25, 7, 18`.
- Tempel di lembar jawaban bagian **4.d**.

## Soal 5: Pola Segitiga Terbalik dengan Nested Loop

### Apa yang diminta

Cetak pola segitiga terbalik dengan **nested loop** (perulangan di dalam perulangan). Jumlah baris
diketik pengguna. **Angka genap diganti tanda `*`**. Uji untuk `n = 5` dan `n = 3`.
Hint soal: pakai `if` dan operator sisa bagi `%`.

Contoh tampilan dari soal (n = 5):

```text
Masukkan Jumlah Baris : 5
1 * 3 * 5
1 * 3 *
1 * 3
1 *
1
```

### Rancangan program

Amati polanya dulu:

| Baris ke- | Isi | Banyak karakter |
|---|---|---|
| 1 | `1 * 3 * 5` | 5 |
| 2 | `1 * 3 *` | 4 |
| 3 | `1 * 3` | 3 |
| 4 | `1 *` | 2 |
| 5 | `1` | 1 |

Kesimpulan:

- Setiap baris selalu dimulai dari angka 1.
- Baris pertama berisi sampai `n`, lalu berkurang satu tiap baris. Jadi **perulangan luar** `i` berjalan
  **turun** dari `n` sampai 1, dan **perulangan dalam** `j` berjalan dari 1 sampai `i`.
- Untuk setiap `j`: bila genap (`j % 2 == 0`) cetak `*`, bila ganjil cetak angkanya.

| Bagian | Isi |
|---|---|
| Input | `n` (jumlah baris, `int`) |
| Proses | Loop luar `i = n` turun ke 1; loop dalam `j = 1` naik ke `i`; `if (j % 2 == 0)` pilih `*` atau `j` |
| Output | Pola segitiga terbalik |

### Langkah menulis program

1. Deklarasikan `int n, i, j;`, lalu baca `n` dengan pesan `Masukkan Jumlah Baris : ` (sama seperti contoh soal).
2. Tulis perulangan luar `for (i = n; i >= 1; i--)`.
3. Di dalamnya, tulis perulangan dalam `for (j = 1; j <= i; j++)`.
4. Di dalam perulangan dalam: bila `j % 2 == 0` cetak `"*"`, selain itu cetak `j`.
5. Masih di perulangan dalam: bila `j < i`, cetak satu spasi (spasi hanya **di antara** karakter).
6. Setelah perulangan dalam selesai, cetak `endl` untuk pindah baris.

### Kode lengkap (`soal5.cpp`)

```cpp
// Soal 5 - Pola segitiga terbalik, angka genap diganti *
#include <iostream>
using namespace std;

int main()
{
    int n, i, j;

    cout << "Masukkan Jumlah Baris : ";
    cin >> n;

    for (i = n; i >= 1; i--)          // baris: dari n turun sampai 1
    {
        for (j = 1; j <= i; j++)      // kolom: angka 1 sampai i
        {
            if (j % 2 == 0)
                cout << "*";          // angka genap diganti *
            else
                cout << j;            // angka ganjil ditampilkan

            if (j < i)
                cout << " ";          // spasi di antara karakter
        }
        cout << endl;
    }

    return 0;
}
```

### Penjelasan bagian penting

- `j % 2` menghasilkan **sisa bagi** `j` oleh 2. Bila sisanya 0, `j` genap (2, 4, 6, ...).
  Bila sisanya 1, `j` ganjil (1, 3, 5, ...).
- `i--` artinya `i` dikurangi 1 setiap putaran luar, sehingga baris makin pendek.
- `cout << endl;` diletakkan **di luar** perulangan dalam tetapi **di dalam** perulangan luar.
  Jadi pindah baris terjadi sekali setiap satu baris pola selesai.

::: contoh
Jejak untuk `n = 3`:

| `i` (baris) | `j` berjalan | Yang dicetak | Hasil baris |
|---|---|---|---|
| 3 | 1, 2, 3 | `1`, spasi, `*`, spasi, `3` | `1 * 3` |
| 2 | 1, 2 | `1`, spasi, `*` | `1 *` |
| 1 | 1 | `1` | `1` |
:::

### Contoh input dan output

Untuk `n = 5`:

```text
Masukkan Jumlah Baris : 5
1 * 3 * 5
1 * 3 *
1 * 3
1 *
1
```

Untuk `n = 3`:

```text
Masukkan Jumlah Baris : 3
1 * 3
1 *
1
```

::: peringatan
- Menaruh `cout << endl;` di dalam perulangan dalam, sehingga setiap karakter tercetak di baris sendiri.
- Membuat perulangan luar naik (`i = 1; i <= n; i++`), sehingga segitiganya tidak terbalik.
- Mengecek `i % 2` (nomor baris), padahal yang diganti `*` adalah angka di dalam baris, yaitu `j`.
:::

### Screenshot yang harus diambil

- **Screenshot 6**: kode `soal5.cpp` + output untuk `n = 5`. Tempel di **kotak pertama** bagian 5.d.
- **Screenshot 7**: kode + output untuk `n = 3`. Tempel di **kotak kedua** bagian 5.d.

## Langkah Penyelesaian Akhir

1. **Buka** `Jawaban_UTS_AlgoPro.docx` di Word. Baca lagi isi tiap nomor dan pastikan kamu paham.
2. **Jalankan** kelima program satu per satu (Dev-C++ atau situs online) dengan data uji di tabel di bawah.
3. **Ambil 7 screenshot** dan tempel ke kotak putus-putus yang sesuai:

| No | Program | Input yang diketik | Letak di lembar jawaban |
|---|---|---|---|
| 1 | `soal1.cpp` | `Andi Pratama Putra`, `19` | 1.d |
| 2 | `soal2.cpp` | `80`, `75`, `90` | 2.d, kotak pertama |
| 3 | `soal2.cpp` | `50`, `45`, `60` | 2.d, kotak kedua |
| 4 | `soal3.cpp` | `7`, `0`, `-3` (tiga kali jalan) | 3.e |
| 5 | `soal4.cpp` | `5`, lalu `12`, `-4`, `25`, `7`, `18` | 4.d |
| 6 | `soal5.cpp` | `5` | 5.d, kotak pertama |
| 7 | `soal5.cpp` | `3` | 5.d, kotak kedua |

4. **Tempel screenshot** dengan rapi:
   - Klik di dalam kotak, hapus tulisan `[Tempel screenshot kode + output di sini]`.
     Baris keterangan data uji boleh dibiarkan.
   - Tekan `Ctrl + V`.
   - Bila gambar terlalu besar, klik gambar lalu tarik **sudut** gambar (bukan sisi) agar proporsinya tetap.
5. **Isi identitas** di kop: ganti titik-titik pada **Nama** dan **NIM** dengan nama lengkap dan NIM kamu.
6. **Periksa** seluruh dokumen: tidak ada kotak yang masih berisi tulisan "Tempel screenshot",
   kode tidak terpotong, gambar terbaca.
7. **Simpan sebagai PDF**:
   - Word: **File > Save As**, pilih jenis **PDF (*.pdf)**. Atau **File > Export > Create PDF/XPS**.
   - LibreOffice: **File > Export as PDF**.
   - Nama file: `UTS_Algoritma dan Pemrograman_NAMA_NIM.pdf`.
     Contoh: `UTS_Algoritma dan Pemrograman_ANDI PRATAMA_2601234567.pdf`.
8. **Cek ukuran file.** Bila terlalu besar untuk LMS, kompres gambar di Word
   (klik gambar > **Picture Format > Compress Pictures**, pilih resolusi 150 ppi, centang "semua gambar"),
   lalu simpan ulang sebagai PDF. Bisa juga memilih opsi **Minimum size** saat menyimpan PDF.
9. **Buka file PDF** hasil simpan untuk memastikan semua halaman dan gambar tampil.
10. **Unggah** ke LMS pada tugas UTS Algoritma dan Pemrograman sebelum
    **Minggu, 20 Desember 2026 pukul 23.59 WIB**. Jangan menunggu menit terakhir.

::: catatan
Bila kamu mengubah data uji (misalnya memakai nama sendiri di Soal 1), sesuaikan juga teks data uji
dan contoh output di lembar jawaban agar sama dengan screenshot. Penilai akan membandingkan keduanya.
:::

::: peringatan
- Nama file tidak sesuai format, misalnya `UTS Algo.pdf`. Ikuti format `UTS_Nama MK_NAMA_NIM`.
- Mengunggah file `.docx`, padahal yang diminta PDF.
- Nama dan NIM masih berupa titik-titik.
- Screenshot ditempel di kotak yang salah (misalnya n = 3 di kotak n = 5).
:::

## Checklist Sebelum Kumpul

- [ ] Saya paham perbedaan `cin >>`, `getline`, dan fungsi `endl` (Soal 1).
- [ ] Kelima program sudah saya ketik dan jalankan sendiri tanpa error.
- [ ] Screenshot 1: Soal 1 (Andi Pratama Putra, 19) sudah ditempel di 1.d.
- [ ] Screenshot 2 dan 3: Soal 2 data uji 1 (80, 75, 90) dan data uji 2 (50, 45, 60) sudah ditempel di 2.d.
- [ ] Screenshot 4: Soal 3 (input 7, 0, -3) sudah ditempel di 3.e.
- [ ] Screenshot 5: Soal 4 (n = 5; 12, -4, 25, 7, 18) sudah ditempel di 4.d.
- [ ] Screenshot 6 dan 7: Soal 5 (n = 5 dan n = 3) sudah ditempel di 5.d.
- [ ] Setiap screenshot memperlihatkan kode **dan** output.
- [ ] Output di screenshot sama dengan output yang tertulis di lembar jawaban.
- [ ] Tidak ada lagi tulisan "[Tempel screenshot kode + output di sini]".
- [ ] Nama dan NIM sudah diisi di kop.
- [ ] File disimpan sebagai PDF dengan nama `UTS_Algoritma dan Pemrograman_NAMA_NIM.pdf`.
- [ ] PDF sudah dibuka ulang dan semua halaman terbaca.
- [ ] Ukuran file sesuai batas LMS (kompres bila perlu).
- [ ] File sudah diunggah sebelum Minggu, 20 Desember 2026 pukul 23.59 WIB.
