' [Sesi 6] Custom dialog untuk pembayaran tunai.
' Ditampilkan dengan ShowDialog() dan mengembalikan DialogResult.OK / Cancel.
Public Class FormBayar

    ' Diisi oleh FormUtama sebelum dialog ditampilkan
    Public Property Total As Decimal

    ' Dibaca oleh FormUtama setelah dialog ditutup dengan OK
    Public Property UangDiterima As Decimal
    Public Property Kembalian As Decimal

    Private Sub FormBayar_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblTotal.Text = Rupiah(Total)
        lblKembalian.Text = Rupiah(0D)
    End Sub

    ' Hanya menerima input angka
    Private Sub txtUang_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtUang.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtUang_TextChanged(sender As Object, e As EventArgs) Handles txtUang.TextChanged
        Dim uang As Decimal
        If Decimal.TryParse(txtUang.Text, uang) AndAlso uang >= Total Then
            lblKembalian.Text = Rupiah(uang - Total)
        Else
            lblKembalian.Text = Rupiah(0D)
        End If
    End Sub

    Private Sub btnUangPas_Click(sender As Object, e As EventArgs) Handles btnUangPas.Click
        txtUang.Text = Math.Ceiling(Total).ToString("0")
    End Sub

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click
        Dim uang As Decimal
        If Not Decimal.TryParse(txtUang.Text, uang) OrElse uang < Total Then
            MessageBox.Show("Uang yang diterima kurang dari total pembayaran.", "Pembayaran",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUang.Focus()
            Return
        End If

        UangDiterima = uang
        Kembalian = uang - Total
        Me.DialogResult = DialogResult.OK
    End Sub

End Class
