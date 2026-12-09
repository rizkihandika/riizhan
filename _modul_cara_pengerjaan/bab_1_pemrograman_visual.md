# Pemrograman Visual

Bab ini menjelaskan cara mengerjakan UTS Pemrograman Visual langkah demi langkah. Semua penjelasan
mengacu pada pekerjaan yang sudah ada di folder `UTS_PemrogramanVisual/`: project program
**Kasir Restoran "Rumah Makan Nusantara"** (VB.NET), lembar jawaban Word, dan naskah video.
Bagian yang tidak bisa dibuat di server (screenshot, video, identitas, PDF, upload) dijelaskan
klik demi klik supaya bisa kamu selesaikan sendiri.

::: catatan
Teks soal asli UTS Pemrograman Visual **tidak tersimpan di repo** (tidak ada folder `bahan/` untuk
mata kuliah ini). Susunan tugas di bab ini diambil dari lembar jawaban yang sudah dibuat:
Soal 1 (Project Program, bobot 30), Soal 2 (Gambar dan Penjelasan Progres, bobot 30), dan
Soal 3 (Video Penjelasan Progres, bobot 40). Format file dan nama file kumpul juga tidak tercatat.
Karena itu, **buka lagi soal di LMS** dan cocokkan ketentuannya sebelum mengumpulkan.
:::

## Ringkasan Tugas

| Bagian | Yang diminta (menurut lembar jawaban) | Bobot | Status di repo |
|---|---|---|---|
| Soal 1 – Project Program | Membuat project aplikasi visual, lalu menjelaskan judul, tools, deskripsi, struktur project, dan materi yang dipakai | 30 | Selesai (kode + uraian) |
| Soal 2 – Gambar dan Penjelasan Progres | Screenshot tampilan program beserta penjelasannya | 30 | Teks penjelasan selesai, **5 screenshot belum** |
| Soal 3 – Video Penjelasan Progres | Video yang menjelaskan progres project, dikumpulkan berupa link | 40 | Naskah selesai, **video dan link belum** |

| Ketentuan | Keterangan |
|---|---|
| Batas kumpul | Minggu, 20 Desember 2026 pukul 23.59 WIB |
| Bentuk kumpul | Tidak tercatat di repo. Yang sudah disiapkan: lembar jawaban `.docx` (nanti disimpan sebagai PDF) |
| Nama file | Tidak tercatat di repo. Ikuti ketentuan di LMS |
| Identitas | Nama dan NIM dikosongkan, diisi sendiri |
| Akses video | Lembar jawaban menulis: "siapa saja yang memiliki link dapat melihat" |
| Durasi video | Naskah dibuat sekitar 5 menit (ini rencana, bukan ketentuan soal yang tercatat) |

## Yang Perlu Disiapkan

**Aplikasi dan alat**

1. Laptop atau PC dengan **Windows 10/11** (program Windows Forms hanya berjalan di Windows).
2. **Visual Studio 2022 Community** (gratis) atau Visual Studio 2019, dengan *workload*
   **.NET desktop development**. *Workload* adalah paket komponen yang dipilih saat instalasi.
3. **Microsoft Word** untuk mengisi lembar jawaban dan menyimpannya sebagai PDF.
4. Perekam layar: **OBS Studio** (gratis, disarankan). Alternatif: Xbox Game Bar bawaan Windows.
5. Mikrofon (bawaan laptop cukup) dan akun **Google Drive** atau **YouTube** untuk mengunggah video.

**File di repo yang dipakai**

| Path | Isi |
|---|---|
| `UTS_PemrogramanVisual/KasirRestoran/KasirRestoran.sln` | File *solution*. Buka file ini di Visual Studio |
| `UTS_PemrogramanVisual/KasirRestoran/KasirRestoran/FormUtama.vb` | Kode form utama (pesanan, total, menu) |
| `UTS_PemrogramanVisual/KasirRestoran/KasirRestoran/FormBayar.vb` | Kode dialog pembayaran tunai |
| `UTS_PemrogramanVisual/KasirRestoran/KasirRestoran/FormStruk.vb` | Kode form struk (tampil, simpan, buka) |
| `UTS_PemrogramanVisual/KasirRestoran/KasirRestoran/ModulUtil.vb` | Fungsi `Rupiah()` untuk format uang |
| `UTS_PemrogramanVisual/Jawaban_UTS_Pemrograman_Visual.docx` | Lembar jawaban Soal 1–3 |
| `UTS_PemrogramanVisual/Naskah_Video.md` | Naskah video sekitar 5 menit |
| `UTS_PemrogramanVisual/CATATAN_PROGRES.md` | Catatan keputusan dan sisa tugas |

File `*.Designer.vb` berisi kode tata letak form. File ini dibuat otomatis oleh Visual Studio
saat kita menyusun form, jadi tidak perlu diedit manual.

### Memasang Visual Studio

1. Buka `visualstudio.microsoft.com`, unduh **Visual Studio Community**.
2. Jalankan file installer. Pada tab **Workloads**, centang **.NET desktop development**.
3. Klik **Install**, tunggu sampai selesai, lalu masuk (*sign in*) dengan akun Microsoft bila diminta.

### Memindahkan project ke laptop

1. Unduh isi repo ke laptop (misalnya dari halaman repo: tombol **Code → Download ZIP**).
2. Klik kanan file ZIP → **Properties**. Jika ada kotak **Unblock** di bagian bawah, centang lalu **OK**.
   Ini mencegah Windows memblokir file hasil unduhan.
3. Klik kanan ZIP → **Extract All…** → **Extract**.
4. Masuk ke folder hasil ekstrak, lalu `UTS_PemrogramanVisual\KasirRestoran\`.

## Soal 1 – Project Program (Bobot 30)

### Apa yang diminta

Membuat sebuah project aplikasi berbasis tampilan (visual) dan menjelaskannya di lembar jawaban:
judul, tools, deskripsi, struktur project, serta materi kuliah yang diterapkan. Project di repo
menerapkan materi RPS sesi 1–6, ditambah sesi 7 (variabel, konstanta, operator, *enum*).

### Konsep yang dipakai

| Istilah | Arti sederhana | Contoh di project |
|---|---|---|
| Windows Forms | Jenis aplikasi desktop berjendela di .NET | Project `KasirRestoran` |
| Form | Satu jendela aplikasi | `FormUtama`, `FormBayar`, `FormStruk` |
| Control | Komponen di atas form | Button, TextBox, ComboBox, ListView |
| Property | Sifat control yang bisa diatur | `Text`, `Font`, `ForeColor`, `Name` |
| Event | Kejadian yang dialami control | Tombol diklik (`Click`), nilai berubah |
| Event handler | Prosedur yang dijalankan saat event terjadi | `btnTambah_Click` |
| Module | Tempat fungsi yang dipakai bersama semua form | `ModulUtil` |

Inti pemrograman visual adalah **pemrograman berbasis event** (*event-driven*): program diam
menunggu, lalu menjalankan kode tertentu ketika pengguna melakukan sesuatu. Di VB.NET, kata
kunci `Handles` menghubungkan sebuah prosedur dengan event-nya.

```vbnet
Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
    ' kode di sini jalan setiap tombol "Tambah Pesanan" diklik
End Sub
```

Hubungan antarform di project ini terlihat pada gambar berikut.

```dot "Gambar 1. Alur antarform pada program Kasir Restoran"
digraph G {
  size="6.5,6"; rankdir=LR;
  node[fontname="Liberation Sans", fontsize=11, shape=box, style="rounded"];
  edge[fontname="Liberation Sans", fontsize=9];
  U[label="FormUtama\n(pesanan & total)"];
  B[label="FormBayar\n(custom dialog)"];
  Q[label="MessageBox\nYes/No"];
  S[label="FormStruk\n(tampil & simpan)"];
  O[label="OpenFileDialog"];
  U -> B [label="BAYAR, Tunai"];
  U -> Q [label="BAYAR, QRIS"];
  B -> S [label="OK"];
  Q -> S [label="Yes"];
  U -> O [label="File > Buka Struk"];
  O -> S [label="file .txt"];
}
```

### Langkah pengerjaan (cara project ini dibuat)

Project di repo sudah jadi. Langkah berikut menjelaskan urutan pembuatannya, supaya kamu paham
dan bisa menjelaskannya di video.

1. **Membuat project (sesi 1).** Visual Studio → **Create a new project** → pilih
   **Windows Forms App (.NET Framework)** dengan bahasa **Visual Basic** → nama `KasirRestoran`,
   framework **.NET Framework 4.8** → **Create**.
2. **Menambah form dan modul (sesi 6).** Menu **Project → Add Form (Windows Forms)** untuk
   `FormBayar` dan `FormStruk`. Menu **Project → Add Module** untuk `ModulUtil`.
3. **Menyusun tampilan (sesi 2–3).** Seret control dari **Toolbox** ke form. Kelompokkan dengan
   *container control*, yaitu control wadah: **GroupBox** (Data Pelanggan, Pilih Menu, Pembayaran)
   dan **Panel** (header dan kotak total).
4. **Mengatur property dan nama (sesi 2).** Pilih control, lalu ubah di jendela **Properties**:
   `Text`, `Font`, `ForeColor`, dan terutama `Name`. Nama diberi awalan sesuai jenis control:

   | Awalan | Jenis | Contoh |
   |---|---|---|
   | `btn` | Button | `btnTambah`, `btnBayar` |
   | `txt` | TextBox | `txtPelanggan` |
   | `cbo` | ComboBox | `cboMenu` |
   | `nud` | NumericUpDown | `nudJumlah`, `nudMeja` |
   | `rb` | RadioButton | `rbTunai`, `rbQris` |
   | `lv` / `rtb` | ListView / RichTextBox | `lvPesanan`, `rtbStruk` |
   | `hsb` | HScrollBar | `hsbDiskon` |

5. **Menulis kode event (sesi 4).** Klik dua kali sebuah tombol di Designer. Visual Studio membuat
   kerangka `..._Click` secara otomatis. Isi kodenya, misalnya menambah pesanan ke daftar:

   ```vbnet
   Dim harga As Decimal = hargaMenu(cboMenu.SelectedIndex)
   Dim jumlah As Integer = CInt(nudJumlah.Value)
   Dim subtotal As Decimal = harga * jumlah

   Dim item As New ListViewItem(cboMenu.Text)
   item.SubItems.Add(Rupiah(harga))
   item.SubItems.Add(jumlah.ToString())
   item.SubItems.Add(Rupiah(subtotal))
   item.Tag = subtotal          ' simpan angka asli untuk dipakai saat hapus item
   lvPesanan.Items.Add(item)
   ```

6. **Menghitung total (sesi 4 dan 7).** Diskon diatur dengan **HScrollBar** (batang geser
   mendatar) bernilai 0–50. Setiap nilainya berubah, event `ValueChanged` memanggil `HitungTotal`.
   Pajak dibuat sebagai **konstanta** (`Const PAJAK As Decimal = 0.1D`), yaitu nilai tetap yang
   tidak berubah selama program berjalan.

   ```vbnet
   Private Sub HitungTotal()
       nilaiDiskon = subtotalPesanan * hsbDiskon.Value / 100D
       nilaiPajak = (subtotalPesanan - nilaiDiskon) * PAJAK
       totalBayar = subtotalPesanan - nilaiDiskon + nilaiPajak
       ...
   End Sub
   ```

   ::: contoh
   Pesanan: Nasi Goreng 2 × Rp 20.000 dan Es Teh Manis 2 × Rp 5.000, diskon digeser ke 10%.

   - Subtotal = 40.000 + 10.000 = **Rp 50.000**
   - Diskon = 50.000 × 10 / 100 = **Rp 5.000**
   - Pajak = (50.000 − 5.000) × 0,1 = **Rp 4.500**
   - Total = 50.000 − 5.000 + 4.500 = **Rp 49.500**

   Jika uang tunai Rp 50.000, kembalian = **Rp 500**. Angka ini bisa dipakai saat mengambil
   screenshot dan merekam video.
   :::

7. **Menggambar header dengan Paint event (sesi 4).** Event `Paint` terjadi setiap kali sebuah
   control perlu digambar ulang. Di dalamnya, objek `e.Graphics` dipakai untuk mewarnai panel
   dengan gradasi merah ke oranye dan menulis judul.

   ```vbnet
   Private Sub pnlHeader_Paint(sender As Object, e As PaintEventArgs) _
           Handles pnlHeader.Paint
       Dim area As Rectangle = pnlHeader.ClientRectangle
       Using kuas As New LinearGradientBrush(area, Color.DarkRed, Color.Orange,
                                             LinearGradientMode.Horizontal)
           e.Graphics.FillRectangle(kuas, area)
       End Using
       ...   ' DrawString: "KASIR RESTORAN" dan tanggal hari ini
   End Sub
   ```

   `Using ... End Using` membuat objek lalu membebaskan memorinya otomatis setelah selesai dipakai.

8. **MessageBox dan dialog bawaan (sesi 5).** `MessageBox` menampilkan pesan singkat. Dengan
   tombol `YesNo`, hasil klik pengguna dikembalikan sebagai `DialogResult`:

   ```vbnet
   Dim jawab As DialogResult = MessageBox.Show("Konfirmasi pembayaran QRIS sebesar " &
       Rupiah(totalBayar) & "?", "Pembayaran QRIS", MessageBoxButtons.YesNo,
       MessageBoxIcon.Question)
   If jawab = DialogResult.No Then Return
   ```

   Dialog bawaan lain dipakai dengan pola yang sama: `If dlgX.ShowDialog() = DialogResult.OK Then ...`.

   | Dialog | Dipakai untuk | Letak |
   |---|---|---|
   | OpenFileDialog | Memilih file struk lama | File → Buka Struk… |
   | SaveFileDialog | Menyimpan struk ke `.txt` | Tombol Simpan… di FormStruk |
   | FolderBrowserDialog | Memilih folder penyimpanan struk | File → Atur Folder Struk… |
   | ColorDialog | Mengganti warna latar form | Tampilan → Warna Latar… |
   | FontDialog | Mengganti font daftar pesanan | Tampilan → Font Daftar Pesanan… |

9. **Custom dialog dan re-using form (sesi 6).** *Custom dialog* adalah form buatan sendiri yang
   berperan seperti kotak dialog. `FormBayar` ditampilkan dengan `ShowDialog` (form utama
   menunggu sampai dialog ditutup). Data dikirim lewat *property* `Total`, dan hasilnya dibaca
   kembali dari `UangDiterima` serta `Kembalian`:

   ```vbnet
   Using frmBayar As New FormBayar()
       frmBayar.Total = totalBayar
       If frmBayar.ShowDialog(Me) <> DialogResult.OK Then Return
       uangDiterima = frmBayar.UangDiterima
       kembalian = frmBayar.Kembalian
   End Using
   ```

   Di `FormBayar`, tombol OK mengisi `Me.DialogResult = DialogResult.OK` sehingga dialog tertutup.
   Tombol Batal memiliki property `DialogResult = Cancel`. Tombol Enter dan Esc juga berfungsi
   karena `AcceptButton = btnOK` dan `CancelButton = btnBatal`.

   *Re-using form* berarti satu form dipakai untuk beberapa keperluan. `FormStruk` dipakai untuk
   menampilkan struk baru (setelah bayar) **dan** struk lama (dari File → Buka Struk).

10. **Enum dan fungsi bersama (sesi 7).** *Enum* adalah daftar nilai bernama, supaya kode lebih
    mudah dibaca daripada memakai angka 0/1:

    ```vbnet
    Private Enum MetodeBayar
        Tunai
        QRIS
    End Enum
    ```

    Fungsi `Rupiah()` di `ModulUtil` mengubah angka menjadi teks uang, misalnya `25000` menjadi
    `Rp 25.000`. Karena ada di *module*, fungsi ini bisa dipanggil dari semua form.

### Membuka dan menjalankan project

1. Klik dua kali `KasirRestoran.sln`, atau dari Visual Studio: **File → Open → Project/Solution…**
   lalu pilih file tersebut.
2. Jika muncul pesan bahwa **.NET Framework 4.8 targeting pack** belum ada, buka
   **Visual Studio Installer → Modify** → centang **.NET desktop development** → **Modify**.
3. Tekan **F5** (atau tombol hijau **Start**). Jendela "Kasir Restoran - Rumah Makan Nusantara"
   akan muncul.
4. Untuk melihat desain form: di **Solution Explorer**, klik dua kali `FormUtama.vb`.
   Untuk melihat kodenya: klik kanan `FormUtama.vb` → **View Code** (atau tekan **F7**).

::: catatan
Tampilan form belum pernah dilihat langsung (server tidak bisa menjalankan Windows Forms).
Periksa sekali di Visual Studio. Jika ada control yang bertumpuk atau terpotong, rapikan dengan
menyeret control tersebut di Designer, lalu jalankan ulang.
:::

### Hasil akhir Soal 1

Di lembar jawaban, Soal 1 sudah berisi: judul project, tools (Visual Studio, VB.NET, Windows Forms
App .NET Framework 4.8), deskripsi aplikasi, tabel struktur project (FormUtama, FormBayar,
FormStruk, ModulUtil), tabel penerapan materi sesi 1–6, dan catatan tambahan materi sesi 7.
Tidak ada yang perlu kamu ubah di bagian ini, kecuali jika soal di LMS meminta hal lain.

::: peringatan
- Membuka file `.vb` satu per satu, bukan file `.sln`. Akibatnya Designer dan tombol Start tidak berfungsi.
- Menjalankan langsung dari dalam file ZIP tanpa diekstrak dulu.
- Lupa memasang *workload* .NET desktop development sehingga project gagal dimuat.
- Mengganti `Name` control di Properties tanpa menyesuaikan kodenya, sehingga muncul error.
:::

## Soal 2 – Gambar dan Penjelasan Progres (Bobot 30)

### Apa yang diminta

Menunjukkan progres program lewat gambar (screenshot) disertai penjelasan. Lembar jawaban sudah
berisi teks progres, lima keterangan gambar, dan rencana pengembangan setelah UTS (Try...Catch,
array/collection, file dan direktori, pencetakan struk). Yang belum ada hanya **gambarnya**:
lima kotak bertuliskan *[Tempel screenshot ... di sini]*.

### Konsep yang dipakai

Screenshot adalah bukti bahwa program benar-benar berjalan. Karena itu screenshot diambil dari
program yang sedang dijalankan (F5), bukan dari tampilan Designer. Setiap gambar harus cocok
dengan keterangan di bawahnya.

### Cara mengambil dan menempel screenshot

1. Tekan **Windows + Shift + S**. Layar meredup dan muncul bilah kecil di atas.
2. Pilih mode **Window** (jendela), lalu klik jendela yang ingin diambil. Atau pilih mode
   **Rectangle** dan seret kotak di sekitar area yang diinginkan.
3. Gambar otomatis tersalin (*copy*) ke *clipboard*, yaitu memori sementara untuk salin-tempel.
4. Di Word, klik di dalam kotak yang sesuai, hapus teks *[Tempel screenshot ... di sini]*,
   lalu tekan **Ctrl + V**.
5. Jika gambar terlalu besar, klik gambarnya, lalu seret titik sudutnya ke dalam. Biarkan tulisan
   "Gambar n. ..." tetap berada di bawah kotak.

### Urutan pengambilan lima screenshot

Urutan ini disusun agar cepat, karena setelah pembayaran selesai pesanan otomatis dikosongkan.

1. **Gambar 1 – Form Utama.** Jalankan program. Isi Nama Pelanggan (misalnya Budi) dan No. Meja 3.
   Pilih Nasi Goreng, jumlah 2, klik **Tambah Pesanan**. Pilih Es Teh Manis, jumlah 2, klik
   **Tambah Pesanan**. Geser diskon sampai **10%**. Total harus **Rp 49.500**. Ambil screenshot
   seluruh jendela.
2. **Gambar 2 – Form Pembayaran Tunai.** Pastikan **Tunai** terpilih, klik **BAYAR**. Pada dialog,
   ketik `50000` di Uang Diterima. Kembalian menjadi Rp 500. Ambil screenshot dialog ini
   (boleh bersama form utama di belakangnya).
3. **Gambar 4 – Form Struk.** Klik **OK** di dialog. Form Struk muncul. Ambil screenshot. Lalu klik
   **Simpan…**, simpan file `.txt` (misalnya di Documents), klik OK pada pesan berhasil, lalu **Tutup**.
   File ini juga berguna untuk demo Buka Struk di video.
4. **Gambar 3 – Konfirmasi QRIS.** Tambahkan satu pesanan lagi. Pilih **QRIS**, klik **BAYAR**.
   Muncul MessageBox "Konfirmasi pembayaran QRIS sebesar ...?". Ambil screenshot, lalu klik
   **No** (atau Yes jika ingin melihat struknya).
5. **Gambar 5 – Menu Tampilan dan Dialog.** Klik **Tampilan → Warna Latar…** sehingga ColorDialog
   terbuka di atas form. Ambil screenshot. Boleh menambah gambar kedua di kotak yang sama, misalnya
   menu **Tampilan** yang sedang terbuka atau FontDialog.

::: catatan
Jika menu yang terbuka hilang saat menekan Windows + Shift + S, buka menu itu lagi lalu tekan
tombol **PrtScn** (seluruh layar tersalin). Tempel di Word, lalu potong dengan
**Picture Format → Crop**.
:::

### Hasil akhir Soal 2

Lima kotak terisi gambar yang sesuai keterangannya. Teks penjelasan dan rencana pengembangan tidak
perlu diubah. Saat menutup program, akan muncul pertanyaan "Yakin ingin keluar dari aplikasi?".
Ini memang bagian dari program (event `FormClosing`), jadi pilih **Yes**.

::: peringatan
- Mengambil screenshot dari Designer (form belum dijalankan), padahal yang diminta progres program.
- Gambar tidak sesuai urutan keterangan, misalnya Gambar 3 berisi form struk.
- Menempel gambar di luar kotak sehingga tata letak lembar jawaban berantakan.
:::

## Soal 3 – Video Penjelasan Progres (Bobot 40)

### Apa yang diminta

Membuat video yang menjelaskan progres project, mengunggahnya, lalu menempel **link** video di
lembar jawaban. Lembar jawaban menyebut tempat unggah Google Drive, OneDrive, atau YouTube dengan
akses "siapa saja yang memiliki link dapat melihat". Bagian ini berbobot paling besar (40).

### Konsep yang dipakai

Video adalah demonstrasi langsung: program dijalankan sambil dijelaskan, lalu kode penting
ditunjukkan. Isi video mengikuti `Naskah_Video.md`:

| Waktu | Yang ditampilkan | Yang dijelaskan |
|---|---|---|
| 0:00–0:30 | Judul / wajah | Salam, nama dan NIM, judul project, tools |
| 0:30–1:15 | Solution Explorer, desain FormUtama | 3 form + 1 modul, common dan container controls, penamaan control |
| 1:15–2:30 | Program dijalankan (F5) | Isi pelanggan, tambah 2–3 menu, hapus 1 item, geser diskon, header dari event Paint |
| 2:30–3:15 | Klik BAYAR (Tunai) | Custom dialog, tombol "Uang Pas", kembalian, coba uang kurang → MessageBox |
| 3:15–3:45 | Form Struk | Simpan (SaveFileDialog), File → Buka Struk (OpenFileDialog) |
| 3:45–4:15 | QRIS dan menu Tampilan | Konfirmasi Yes/No, ColorDialog, FontDialog, FolderBrowserDialog |
| 4:15–4:45 | Kode | `btnTambah_Click`, `pnlHeader_Paint`, `btnBayar_Click` |
| 4:45–5:00 | Penutup | Progres saat ini dan rencana: Try...Catch, array, file, cetak struk |

::: contoh
Contoh kalimat saat menunjukkan kode `btnBayar_Click`:
"Saat tombol BAYAR diklik dan metode Tunai dipilih, program membuka FormBayar dengan ShowDialog.
Form utama menunggu sampai dialog ditutup. Jika hasilnya OK, uang diterima dan kembalian diambil
dari dialog, lalu struk ditampilkan di FormStruk."
:::

### Langkah merekam dengan OBS Studio

1. Unduh OBS Studio dari `obsproject.com`, instal, lalu buka. Jika muncul *Auto-Configuration
   Wizard*, pilih **Optimize just for recording**.
2. Di kotak **Sources**, klik **+** → **Display Capture** → **OK** → pilih monitor → **OK**.
   Seluruh layar kini terekam, termasuk perpindahan dari Visual Studio ke program.
3. Bicara sebentar dan pastikan bar **Mic/Aux** di **Audio Mixer** bergerak.
4. Buka **Settings → Output**. Atur **Recording Path** (folder hasil) dan **Recording Format** ke
   **mp4**. Klik **OK**.
5. (Opsional) Untuk menampilkan wajah di awal: **+** → **Video Capture Device** → pilih webcam.
6. Siapkan dulu: Visual Studio terbuka dengan project, file struk `.txt` sudah pernah disimpan,
   dan jendela lain yang tidak perlu ditutup.
7. Klik **Start Recording**, ikuti naskah, lalu klik **Stop Recording**.
8. Buka hasilnya lewat **File → Show Recordings** dan tonton ulang. Pastikan suara jelas dan
   tulisan di layar terbaca.

::: catatan
Xbox Game Bar (Windows + Alt + R) hanya merekam satu jendela aplikasi yang aktif saat rekaman
dimulai. Karena video ini berpindah antara Visual Studio dan program, OBS dengan Display Capture
lebih aman.
:::

### Mengunggah video dan menempel link

1. Buka `drive.google.com` → **New → File upload** → pilih file video. Tunggu sampai selesai.
2. Klik kanan video → **Share → Share**. Pada **General access**, ubah menjadi
   **Anyone with the link** (siapa saja yang memiliki link), peran **Viewer**.
3. Klik **Copy link** → **Done**.
4. Jika memakai YouTube: unggah lewat **Create → Upload video**, lalu pilih visibilitas
   **Unlisted** (tidak publik, tetapi bisa dibuka lewat link).
5. Uji link di jendela penyamaran browser (**Ctrl + Shift + N**). Video harus bisa diputar tanpa login.
6. Di lembar jawaban, pada baris **Link video:**, hapus titik-titik lalu tekan **Ctrl + V**.
   Tekan spasi agar Word mengubahnya menjadi link yang bisa diklik.

::: peringatan
- Akses Google Drive masih "Restricted", sehingga dosen tidak bisa membuka video.
- Video hanya memutar program tanpa penjelasan kode, padahal naskah meminta penjelasan event,
  dialog, dan penggunaan form.
- Lupa menyebut nama dan NIM di awal video.
:::

## Langkah Penyelesaian Akhir

1. Ekstrak repo di laptop Windows, buka `KasirRestoran.sln`, jalankan dengan **F5**, dan pastikan
   semua fitur berjalan.
2. Ambil lima screenshot sesuai urutan di Soal 2, tempel di kotak masing-masing di
   `Jawaban_UTS_Pemrograman_Visual.docx`.
3. Rekam video sesuai naskah, unggah, atur akses link, lalu tempel link di Soal 3.
4. Isi **Nama** dan **NIM** di kop lembar jawaban (ganti titik-titiknya).
5. Buka lagi soal di LMS. Cocokkan bentuk tugas, nama file, dan cara kumpul. Jika soal meminta
   file project juga, hapus folder `bin`, `obj`, dan `.vs` di dalam `KasirRestoran` (jika ada),
   lalu klik kanan folder `KasirRestoran` → **Compress to ZIP file** (Windows 10:
   **Send to → Compressed (zipped) folder**).
6. Simpan lembar jawaban sebagai PDF: **File → Save As → Browse** → pada **Save as type** pilih
   **PDF (\*.pdf)** → beri nama sesuai ketentuan LMS → **Save**.
7. Buka PDF hasilnya. Periksa: lima gambar tampil, link video bisa diklik, nama dan NIM terisi.
8. Unggah file ke LMS sebelum **Minggu, 20 Desember 2026 pukul 23.59 WIB**. Jangan menunggu
   menit terakhir.

## Checklist Sebelum Kumpul

- [ ] Project `KasirRestoran` bisa dibuka dan dijalankan (F5) tanpa error di laptop sendiri
- [ ] Gambar 1 (Form Utama) sampai Gambar 5 (Menu Tampilan dan Dialog) sudah ditempel dan sesuai keterangan
- [ ] Video sudah direkam: ada perkenalan, demo transaksi, demo struk, menu Tampilan, penjelasan kode, dan rencana
- [ ] Link video bisa dibuka di jendela penyamaran tanpa login
- [ ] Link video sudah ditempel di Soal 3
- [ ] Nama dan NIM sudah diisi
- [ ] Ketentuan di LMS (bentuk file, nama file, lampiran project) sudah dicocokkan
- [ ] Lembar jawaban sudah disimpan sebagai PDF dan dicek ulang isinya
- [ ] File sudah diunggah sebelum 20 Desember 2026 pukul 23.59 WIB
