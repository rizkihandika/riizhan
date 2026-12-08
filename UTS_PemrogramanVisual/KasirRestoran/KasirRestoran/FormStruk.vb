' [Sesi 6] Form baru yang dipakai ulang (re-using form):
' - menampilkan struk transaksi baru (dari tombol BAYAR)
' - menampilkan struk lama yang dibuka lewat menu File > Buka Struk
Public Class FormStruk

    ' Folder awal saat menyimpan struk (diisi dari FormUtama)
    Public Property FolderAwal As String = ""

    Public Sub TampilkanTeks(judul As String, isi As String)
        Me.Text = judul
        rtbStruk.Text = isi
    End Sub

    Public Sub BukaFile(namaFile As String)
        rtbStruk.LoadFile(namaFile, RichTextBoxStreamType.PlainText)
        Me.Text = "Struk - " & IO.Path.GetFileName(namaFile)
    End Sub

    ' [Sesi 5] Save File Dialog
    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        dlgSimpan.InitialDirectory = FolderAwal
        dlgSimpan.FileName = "Struk_" & DateTime.Now.ToString("yyyyMMdd_HHmmss") & ".txt"
        If dlgSimpan.ShowDialog() = DialogResult.OK Then
            rtbStruk.SaveFile(dlgSimpan.FileName, RichTextBoxStreamType.PlainText)
            MessageBox.Show("Struk berhasil disimpan:" & vbCrLf & dlgSimpan.FileName, "Simpan Struk",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnTutup_Click(sender As Object, e As EventArgs) Handles btnTutup.Click
        Me.Close()
    End Sub

End Class
