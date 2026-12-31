Imports System.Globalization

Public Class FormPenjualan

    Private dtDetail As New DataTable()

    Private ReadOnly rupiahCulture As CultureInfo =
        CultureInfo.GetCultureInfo("id-ID")

    ' =====================================
    ' MEMBUAT KERANJANG PENJUALAN
    ' =====================================

    Private Sub BuatKeranjang()

        dtDetail = New DataTable()

        dtDetail.Columns.Add("IdBarang", GetType(Integer))





    End Sub


    Private Sub FormPenjualan_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class