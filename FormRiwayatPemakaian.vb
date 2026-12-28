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

            AturGrid()

        Catch ex As Exception
            MessageBox.Show(
                "Gagal menampilkan riwayat pemakaian: " &
                ex.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )
        End Try

    End Sub

    ' =====================================
    ' FORMAT DATAGRIDVIEW
    ' =====================================
    Private Sub AturGrid()

        With dgvPemakaian

            .ReadOnly = True
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .SelectionMode =
                DataGridViewSelectionMode.FullRowSelect

            .MultiSelect = False

            .AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill

            .RowHeadersVisible = False

        End With

        If dgvPemakaian.Columns.Count > 0 Then

            dgvPemakaian.Columns("idPemakaian").HeaderText =
                "Nomor Pemakaian"

            dgvPemakaian.Columns("TanggalPemakaian").HeaderText =
                "Tanggal Pemakaian"

            dgvPemakaian.Columns("Keterangan").HeaderText =
                "Keterangan"

            dgvPemakaian.Columns("TotalItem").HeaderText =
                "Total Barang"

            dgvPemakaian.Columns("TotalItem").DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight

        End If

    End Sub

    Private Sub FormRiwayatPemakaian_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        TampilPemakaian()

    End Sub

    ' =====================================
    ' PENCARIAN
    ' =====================================
    Private Sub txtCari_TextChanged(
        sender As Object, e As EventArgs
    ) Handles txtCari.TextChanged

        TampilPemakaian()

    End Sub

    Private Sub btnCari_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnCari.Click

        TampilPemakaian()

    End Sub

    ' =====================================
    ' REFRESH
    ' =====================================
    Private Sub Button2_Click(
        sender As Object,
        e As EventArgs
    ) Handles Button2.Click

        txtCari.Clear()
        TampilPemakaian()

    End Sub

    ' =====================================
    ' MELIHAT DETAIL PEMAKAIAN
    ' =====================================
    Private Sub btnLihatDetail_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnLihatDetail.Click

        If dgvPemakaian.CurrentRow Is Nothing Then

            MessageBox.Show(
                "Pilih transaksi pemakaian terlebih dahulu!"
            )

            Return

        End If

        Dim idPemakaian As Integer =
            Convert.ToInt32(
                dgvPemakaian.CurrentRow.Cells(
                    "IdPemakaian"
                ).Value
            )

        Dim form As New FormDetailPemakaian(idPemakaian)

        form.ShowDialog()

    End Sub

    ' =====================================
    ' HAPUS RIWAYAT PEMAKAIAN
    ' SEKALIGUS MENGEMBALIKAN STOK
    ' =====================================
    Private Sub btnHapus_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnHapus.Click

        ' Periksa apakah transaksi dipilih
        If dgvPemakaian.CurrentRow Is Nothing Then

            MessageBox.Show(
                "Pilih transaksi pemakaian yang ingin dihapus!",
                "Peringatan",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            Return

        End If

        Dim idPemakaian As Integer =
            Convert.ToInt32(
                dgvPemakaian.CurrentRow.Cells(
                    "IdPemakaian"
                ).Value
            )

        'Konfirmasi Penghapusan
        Dim konfirmasi As DialogResult =
            MessageBox.Show(
                "Apakah Anda yakin ingin menghapus transaksi pemakaian nomor " &
                idPemakaian & "?" &
                Environment.NewLine &
                Environment.NewLine &
                "Stok barang akan dikembalikan sesuai jumlah pemakaian.",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

        If konfirmasi <> DialogResult.Yes Then
            Return
        End If

        Try

            Using conn = GetConnection()

                conn.Open()

                Using transaction = conn.BeginTransaction()

                    Try

                        ' Ambil detail barang yang pernah dipakai
                        Dim sqlDetail As String =
                            "SELECT IdBarang, Jumlah " &
                            "FROM DetailPemakaian " &
                            "WHERE IdPemakaian = $id"

                        Dim dt As New DataTable()

                        Using cmd As New SqliteCommand(
                            sqlDetail, conn, transaction
                        )

                            cmd.Parameters.AddWithValue(
                                "$id", idPemakaian
                            )

                            Using reader = cmd.ExecuteReader()

                                dt.Load(reader)

                            End Using

                        End Using

                        ' Kembalikan stok setiap barang
                        For Each row As DataRow In dt.Rows

                            Dim idBarang As Integer =
                                Convert.ToInt32(row("IdBarang"))

                            Dim jumlah As Integer =
                                Convert.ToInt32(row("Jumlah"))

                            Dim sqlStok As String =
                                "UPDATE Barang " &
                                "SET Stok = Stok + $jumlah " &
                                "WHERE IdBarang = $idBarang"

                            Using cmdStok As New SqliteCommand(
                                sqlStok, conn, transaction
                            )

                                cmdStok.Parameters.AddWithValue(
                                    "$jumlah", jumlah
                                )

                                cmdStok.Parameters.AddWithValue(
                                    "$idBarang", idBarang
                                )

                                Dim affected As Integer =
                                    cmdStok.ExecuteNonQuery()

                                If affected <> 1 Then

                                    Throw New Exception(
                                        "Barang dengan ID " &
                                        idBarang &
                                        " tidak ditemukan."
                                    )

                                End If

                            End Using

                        Next

                        ' Hapus detail pemakaian terlebih dahulu
                        Dim sqlHapusDetail As String =
                            "DELETE FROM DetailPemakaian " &
                            "WHERE IdPemakaian = $id"

                        Using cmd As New SqliteCommand(
                            sqlHapusDetail, conn, transaction
                        )

                            cmd.Parameters.AddWithValue(
                                "$id", idPemakaian
                            )

                            cmd.ExecuteNonQuery()

                        End Using

                        ' Hapus header pemakaian
                        Dim sqlHapusHeader As String =
                            "DELETE FROM Pemakaian " &
                            "WHERE IdPemakaian = $id"

                        Using cmd As New SqliteCommand(
                            sqlHapusHeader, conn, transaction
                        )

                            cmd.Parameters.AddWithValue(
                                "$id", idPemakaian
                            )

                            Dim affected As Integer =
                                cmd.ExecuteNonQuery()

                            If affected <> 1 Then

                                Throw New Exception(
                                    "Transaksi pemakaian tidak ditemukan."
                                )

                            End If

                        End Using

                        ' Simpan seluruh perubahan
                        transaction.Commit()

                    Catch

                        transaction.Rollback()

                        Throw

                    End Try

                End Using

            End Using

            MessageBox.Show(
                "Riwayat pemakaian berhasil dihapus!" &
                Environment.NewLine &
                "Stok barang telah dikembalikan.",
                "Berhasil",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )

            ' Refresh data
            TampilPemakaian()

        Catch ex As Exception

            MessageBox.Show(
                "Gagal menghapus riwayat pemakaian: " &
                ex.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

        End Try




    End Sub
End Class