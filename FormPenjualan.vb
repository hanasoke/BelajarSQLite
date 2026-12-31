Imports System.Globalization
Imports Microsoft.Data.Sqlite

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
        dtDetail.Columns.Add("KodeBarang", GetType(String))
        dtDetail.Columns.Add("NamaBarang", GetType(String))
        dtDetail.Columns.Add("Jumlah", GetType(Integer))
        dtDetail.Columns.Add("Harga", GetType(Decimal))
        dtDetail.Columns.Add("Subtotal", GetType(Decimal))

        dgvDetail.DataSource = dtDetail

        AturGrid()

    End Sub

    ' =====================================
    ' MEMUAT BARANG
    ' =====================================
    Private Sub LoadBarang()

        Try

            Using conn = GetConnection()

                conn.Open()

                Dim sql As String =
                    "SELECT IdBarang, KodeBarang, " &
                    "NamaBarang, Stok, HargaJual " &
                    "FROM Barang " &
                    "WHERE Stok > 0 " &
                    "ORDER BY NamaBarang"

                Using cmd As New SqliteCommand(sql, conn)

                    Dim dt As New DataTable()

                    Using reader = cmd.ExecuteReader()

                        dt.Load(reader)

                    End Using

                    cmbBarang.DataSource = dt
                    cmbBarang.DisplayMember = "NamaBarang"
                    cmbBarang.ValueMember = "IdBarang"
                    cmbBarang.SelectedIndex = -1

                End Using

            End Using

        Catch ex As Exception

            MessageBox.Show(
                "Gagal memuat barang: " & ex.Message
            )

        End Try

    End Sub


    ' =====================================
    ' FORMAT DATAGRIDVIEW
    ' =====================================
    Private Sub AturGrid()
        With dgvDetail

        End With
    End Sub


    Private Sub FormPenjualan_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class