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

        'Dim form As New FormDetailPemakaian(idPemakaian)

        'Form.ShowDialog()

    End Sub
End Class