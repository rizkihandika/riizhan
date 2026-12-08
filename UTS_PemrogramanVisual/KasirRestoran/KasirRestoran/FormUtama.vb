Imports System.Drawing.Drawing2D

' Form utama aplikasi kasir.
' Komentar [Sesi n] menunjukkan materi RPS yang dipakai pada bagian tersebut.
Public Class FormUtama

    ' [Sesi 7] Konstanta, Enum, dan variabel
    Private Const PAJAK As Decimal = 0.1D
    Private Const LEBAR_STRUK As Integer = 40

    Private Enum MetodeBayar
        Tunai
        QRIS
    End Enum

    ' Harga menu, urutannya sama dengan isi cboMenu
    Private ReadOnly hargaMenu() As Decimal = {20000D, 25000D, 15000D, 18000D, 5000D, 10000D}

    Private subtotalPesanan As Decimal = 0D
    Private nilaiDiskon As Decimal = 0D
    Private nilaiPajak As Decimal = 0D
    Private totalBayar As Decimal = 0D
    Private folderStruk As String = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)

    Private Sub FormUtama_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboMenu.SelectedIndex = 0
        HitungTotal()
    End Sub

    ' [Sesi 4] Paint event: menggambar header bergradasi
    Private Sub pnlHeader_Paint(sender As Object, e As PaintEventArgs) Handles pnlHeader.Paint
        Dim area As Rectangle = pnlHeader.ClientRectangle
        If area.Width = 0 OrElse area.Height = 0 Then Return

        Using kuas As New LinearGradientBrush(area, Color.DarkRed, Color.Orange, LinearGradientMode.Horizontal)
            e.Graphics.FillRectangle(kuas, area)
        End Using
        Using fontJudul As New Font("Segoe UI", 18, FontStyle.Bold), fontKecil As New Font("Segoe UI", 9)
            e.Graphics.DrawString("KASIR RESTORAN", fontJudul, Brushes.White, 12, 4)
            e.Graphics.DrawString("Rumah Makan Nusantara  |  " & DateTime.Now.ToString("dd/MM/yyyy"), fontKecil, Brushes.White, 15, 38)
        End Using
    End Sub

    Private Sub pnlHeader_Resize(sender As Object, e As EventArgs) Handles pnlHeader.Resize
        pnlHeader.Invalidate()
    End Sub

    ' [Sesi 3] Common control: ComboBox
    Private Sub cboMenu_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboMenu.SelectedIndexChanged
        If cboMenu.SelectedIndex >= 0 Then
            lblHarga.Text = Rupiah(hargaMenu(cboMenu.SelectedIndex))
        End If
    End Sub

    ' [Sesi 4] Button event
    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        If cboMenu.SelectedIndex < 0 Then
            MessageBox.Show("Pilih menu terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' [Sesi 7] Operator aritmatika
        Dim harga As Decimal = hargaMenu(cboMenu.SelectedIndex)
        Dim jumlah As Integer = CInt(nudJumlah.Value)
        Dim subtotal As Decimal = harga * jumlah

        Dim item As New ListViewItem(cboMenu.Text)
        item.SubItems.Add(Rupiah(harga))
        item.SubItems.Add(jumlah.ToString())
        item.SubItems.Add(Rupiah(subtotal))
        item.Tag = subtotal
        lvPesanan.Items.Add(item)

        subtotalPesanan += subtotal
        HitungTotal()
        nudJumlah.Value = 1
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If lvPesanan.SelectedItems.Count = 0 Then
            MessageBox.Show("Pilih item pada daftar pesanan yang akan dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim item As ListViewItem = lvPesanan.SelectedItems(0)
        subtotalPesanan -= CDec(item.Tag)
        item.Remove()
        HitungTotal()
    End Sub

    ' [Sesi 4] Scroll bar untuk persentase diskon
    Private Sub hsbDiskon_ValueChanged(sender As Object, e As EventArgs) Handles hsbDiskon.ValueChanged
        lblDiskon.Text = hsbDiskon.Value & "%"
        HitungTotal()
    End Sub

    Private Sub HitungTotal()
        nilaiDiskon = subtotalPesanan * hsbDiskon.Value / 100D
        nilaiPajak = (subtotalPesanan - nilaiDiskon) * PAJAK
        totalBayar = subtotalPesanan - nilaiDiskon + nilaiPajak

        lblSubtotal.Text = Rupiah(subtotalPesanan)
        lblPotongan.Text = "- " & Rupiah(nilaiDiskon)
        lblPajak.Text = Rupiah(nilaiPajak)
        lblTotal.Text = Rupiah(totalBayar)
    End Sub

    Private Sub btnBayar_Click(sender As Object, e As EventArgs) Handles btnBayar.Click
        If lvPesanan.Items.Count = 0 Then
            MessageBox.Show("Belum ada pesanan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim metode As MetodeBayar = If(rbTunai.Checked, MetodeBayar.Tunai, MetodeBayar.QRIS)
        Dim uangDiterima As Decimal = totalBayar
        Dim kembalian As Decimal = 0D

        If metode = MetodeBayar.Tunai Then
            ' [Sesi 6] Custom dialog
            Using frmBayar As New FormBayar()
                frmBayar.Total = totalBayar
                If frmBayar.ShowDialog(Me) <> DialogResult.OK Then Return
                uangDiterima = frmBayar.UangDiterima
                kembalian = frmBayar.Kembalian
            End Using
        Else
            ' [Sesi 5] MessageBox dengan tombol Yes/No
            Dim jawab As DialogResult = MessageBox.Show("Konfirmasi pembayaran QRIS sebesar " & Rupiah(totalBayar) & "?",
                                                        "Pembayaran QRIS", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If jawab = DialogResult.No Then Return
        End If

        ' [Sesi 6] Membuat dan menampilkan form baru
        Using frmStruk As New FormStruk()
            frmStruk.FolderAwal = folderStruk
            frmStruk.TampilkanTeks("Struk Pembayaran", BuatStruk(metode, uangDiterima, kembalian))
            frmStruk.ShowDialog(Me)
        End Using

        TransaksiBaru()
    End Sub

    Private Function BuatStruk(metode As MetodeBayar, uangDiterima As Decimal, kembalian As Decimal) As String
        Dim garis As String = New String("-"c, LEBAR_STRUK)
        Dim namaPelanggan As String = txtPelanggan.Text.Trim()
        If namaPelanggan = "" Then namaPelanggan = "Umum"

        Dim struk As String = "RUMAH MAKAN NUSANTARA" & vbCrLf
        struk &= garis & vbCrLf
        struk &= "Tanggal   : " & DateTime.Now.ToString("dd/MM/yyyy HH:mm") & vbCrLf
        struk &= "Pelanggan : " & namaPelanggan & vbCrLf
        struk &= "No. Meja  : " & nudMeja.Value.ToString() & vbCrLf
        struk &= garis & vbCrLf

        For Each item As ListViewItem In lvPesanan.Items
            struk &= item.Text & vbCrLf
            struk &= BarisStruk("  " & item.SubItems(2).Text & " x " & item.SubItems(1).Text, item.SubItems(3).Text)
        Next

        struk &= garis & vbCrLf
        struk &= BarisStruk("Subtotal", Rupiah(subtotalPesanan))
        struk &= BarisStruk("Diskon " & hsbDiskon.Value & "%", "- " & Rupiah(nilaiDiskon))
        struk &= BarisStruk("Pajak 10%", Rupiah(nilaiPajak))
        struk &= BarisStruk("TOTAL", Rupiah(totalBayar))
        struk &= garis & vbCrLf
        struk &= BarisStruk("Metode Bayar", metode.ToString())
        If metode = MetodeBayar.Tunai Then
            struk &= BarisStruk("Uang Diterima", Rupiah(uangDiterima))
            struk &= BarisStruk("Kembalian", Rupiah(kembalian))
        End If
        struk &= garis & vbCrLf
        struk &= "Terima kasih atas kunjungan Anda!" & vbCrLf
        Return struk
    End Function

    ' Teks kiri rata kiri, teks kanan rata kanan dalam satu baris struk
    Private Function BarisStruk(kiri As String, kanan As String) As String
        Return kiri.PadRight(Math.Max(0, LEBAR_STRUK - kanan.Length)) & kanan & vbCrLf
    End Function

    Private Sub btnBaru_Click(sender As Object, e As EventArgs) Handles btnBaru.Click
        If lvPesanan.Items.Count > 0 Then
            Dim jawab As DialogResult = MessageBox.Show("Hapus semua pesanan dan mulai transaksi baru?", "Transaksi Baru",
                                                        MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If jawab = DialogResult.No Then Return
        End If
        TransaksiBaru()
    End Sub

    Private Sub TransaksiBaru()
        lvPesanan.Items.Clear()
        subtotalPesanan = 0D
        txtPelanggan.Clear()
        nudMeja.Value = 1
        cboMenu.SelectedIndex = 0
        nudJumlah.Value = 1
        rbTunai.Checked = True
        hsbDiskon.Value = 0
        HitungTotal()
        txtPelanggan.Focus()
    End Sub

    ' ===== [Sesi 4] Menu events & [Sesi 5] Dialog =====

    Private Sub mnuBukaStruk_Click(sender As Object, e As EventArgs) Handles mnuBukaStruk.Click
        dlgBuka.InitialDirectory = folderStruk
        If dlgBuka.ShowDialog() = DialogResult.OK Then
            ' [Sesi 6] Re-using form: FormStruk dipakai ulang untuk membuka struk tersimpan
            Dim frmStruk As New FormStruk()
            frmStruk.FolderAwal = folderStruk
            frmStruk.BukaFile(dlgBuka.FileName)
            frmStruk.Show(Me)
        End If
    End Sub

    Private Sub mnuFolderStruk_Click(sender As Object, e As EventArgs) Handles mnuFolderStruk.Click
        dlgFolder.SelectedPath = folderStruk
        If dlgFolder.ShowDialog() = DialogResult.OK Then
            folderStruk = dlgFolder.SelectedPath
            MessageBox.Show("Folder struk diubah ke:" & vbCrLf & folderStruk, "Folder Struk",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub mnuKeluar_Click(sender As Object, e As EventArgs) Handles mnuKeluar.Click
        Me.Close()
    End Sub

    Private Sub mnuWarnaLatar_Click(sender As Object, e As EventArgs) Handles mnuWarnaLatar.Click
        dlgWarna.Color = Me.BackColor
        If dlgWarna.ShowDialog() = DialogResult.OK Then
            Me.BackColor = dlgWarna.Color
        End If
    End Sub

    Private Sub mnuFontPesanan_Click(sender As Object, e As EventArgs) Handles mnuFontPesanan.Click
        dlgFont.Font = lvPesanan.Font
        If dlgFont.ShowDialog() = DialogResult.OK Then
            lvPesanan.Font = dlgFont.Font
        End If
    End Sub

    Private Sub mnuTentang_Click(sender As Object, e As EventArgs) Handles mnuTentang.Click
        MessageBox.Show("Kasir Restoran v1.0" & vbCrLf & "Project UTS Pemrograman Visual (VB.NET)",
                        "Tentang Aplikasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub FormUtama_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Dim jawab As DialogResult = MessageBox.Show("Yakin ingin keluar dari aplikasi?", "Konfirmasi",
                                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If jawab = DialogResult.No Then
            e.Cancel = True
        End If
    End Sub

End Class
