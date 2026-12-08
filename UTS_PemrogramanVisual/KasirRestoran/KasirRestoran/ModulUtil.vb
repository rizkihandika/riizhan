Imports System.Globalization

' Modul berisi fungsi bantu yang dipakai oleh semua form.
Module ModulUtil

    Private ReadOnly budayaIndonesia As New CultureInfo("id-ID")

    ' Mengubah angka menjadi format Rupiah, contoh: 25000 -> "Rp 25.000"
    Public Function Rupiah(nilai As Decimal) As String
        Return "Rp " & nilai.ToString("N0", budayaIndonesia)
    End Function

End Module
