Imports Microsoft.Data.Sqlite

Public Class FormRiwayatPenjualan

    Private Sub TampilPenjualan()

        Try
            Using conn As SqliteConnection = GetConnection()
                conn.Open()

                Dim sql As String =
                    "SELECT p.IdPenjualan,
                            p.TanggalPenjualan, 
                            COALESCE(p.NamaPelanggan, 'Pelanggan Umum') AS NamaPelanggan,
                            p.Total,
                    FROM Penjualan p 
                    WHERE CAST(p.IdPenjualan AS TEXT) LIKE $cari
                        OR p.TanggalPenjualan LIKE $cari
                        OR COALESCE(p.NamaPelanggan, '') LIKE $cari
                    ORDER BY p.IdPenjualan DESC                         
                    "

                Using cmd As New SqliteCommand(sql, conn)

                    cmd.Parameters.AddWithValue(
                        "$cari", "%" & txtCari.Text.Trim() & "%")

                    Using reader = cmd.ExecuteReader()

                        Dim dt As New DataTable()
                        dt.Load(reader)
                        DataGridView1.DataSource = dt

                    End Using

                End Using

            End Using

        Catch ex As Exception

        End Try


    End Sub

    Private Sub FormRiwayatPenjualan_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class