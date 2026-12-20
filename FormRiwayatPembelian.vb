Imports Microsoft.Data.Sqlite
Imports System.Data
Imports System.Globalization

Public Class FormRiwayatPembelian

    Private ReadOnly rupiahCulture As CultureInfo =
        CultureInfo.GetCultureInfo("id-ID")

    ' =====================================
    ' MENAMPILKAN RIWAYAT PEMBELIAN
    ' =====================================
    Private Sub TampilPembelian()
        Try
            Using conn = GetConnection()

                conn.Open()

                Dim sql As String =
                    "SELECT p.IdPembelian, " &
                    "p.TanggalPembelian, " &
                    "s.NamaSupplier, " &
                    "p.Total " &
                    "FROM Pembelian p " &
                    "INNER JOIN Supplier s " &
                    "ON p.IdSupplier = s.IdSupplier " &
                    "WHERE CAST(p.IdPembelian AS TEXT) LIKE $cari " &
                    "OR s.NamaSupplier LIKE $cari " &
                    "OR p.TanggalPembelian LIKE $cari " &
                    "ORDER BY p.IdPembelian DESC"

                Using cmd As New SqliteCommand(sql, conn)

                    cmd.Parameters.AddWithValue(
                        "$cari",
                        "%" & txtCari.Text.Trim() & "%"
                    )

                    Using adapter As New SqliteDataAdapter(cmd)

                        Dim dt As New DataTable()

                        adapter.Fill(dt)

                        dgvPembelian.DataSource = dt
                    End Using

                End Using

            End Using

            AturGrid()

        Catch ex As Exception

            MessageBox.Show(
                "Gagal menampilkan riwayat pembelian: " &
                ex.Message
            )

        End Try

    End Sub

    ' =====================================
    ' FORMAT DATAGRIDVIEW
    ' =====================================

    Private Sub AturGrid()

        With dgvPembelian

            .ReadOnly = True
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .SelectionMode =
                DataGridViewSelectionMode.FullRowSelect





        End With

    End Sub

    Private Sub FormRiwayatPembelian_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class