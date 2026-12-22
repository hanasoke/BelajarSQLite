Imports Microsoft.Data.Sqlite
Imports System.Data
Imports System.Globalization

Public Class FormDetailPembelian

    Private ReadOnly idPembelian As Integer

    Private ReadOnly rupiahCulture As CultureInfo =
        CultureInfo.GetCultureInfo("id-ID")

    ' =====================================
    ' CONSTRUCTOR
    ' =====================================
    Public Sub New(id As Integer)

        InitializeComponent()

        idPembelian = id

    End Sub

    ' =====================================
    ' FORM LOAD
    ' =====================================
    Private Sub FormDetailPembelian_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

    End Sub

    ' =====================================
    ' MENAMPILKAN HEADER TRANSAKSI
    ' =====================================
    Private Sub TampilHeader()

        Try
            Using conn = GetConnection()

                conn.Open()

                Dim sql As String =
                    "SELECT b.KodeBarang, " &
                    "b.NamaBarang, " &
                    "d.Jumlah, " &
                    "d.Harga, " &
                    "d.Subtotal " &
                    "FROM DetailPembelian d " &
                    "INNER JOIN Barang b " &
                    "ON d.IdBarang = b.IdBarang " &
                    "WHERE d.IdPembelian = $id " &
                    "ORDER BY d.IdDetail"

            End Using

        Catch ex As Exception

        End Try

    End Sub


End Class