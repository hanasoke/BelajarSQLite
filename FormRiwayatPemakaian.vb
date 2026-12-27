Imports System.Xml
Imports Microsoft.Data.Sqlite

Public Class FormRiwayatPemakaian

    ' =====================================
    ' MENAMPILKAN RIWAYAT PEMAKAIAN
    ' =====================================
    Private Sub TampilPemakaian()

        Try

            Using conn = GetConnection()

                conn.Open()

                Dim sql As String =
                    "SELECT IdPemakaian, " &
                    "TanggalPemakaian, " &
                    "Keterangan, " &
                    "TotalItem " &
                    "FROM Pemakaian " &
                    "WHERE CAST(IdPemakaian AS TEXT) LIKE $cari " &
                    "OR TanggalPemakaian LIKE $cari " &
                    "OR COALESCE(Keterangan, '') LIKE $cari " &
                    "ORDER BY IdPemakaian DESC"

                Using cmd As New SqliteCommand(sql, conn)

                    cmd.Parameters.AddWithValue(
                        "$cari",
                        "%" & txtCari.Text.Trim() & "%"
                    )

                    Dim dt As New DataTable()

                    Using reader = cmd.ExecuteReader()

                        dt.Load(reader)

                    End Using

                    dgvPemakaian.DataSource = dt

                End Using

            End Using

        Catch ex As Exception

        End Try


    End Sub

    Private Sub FormRiwayatPemakaian_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class