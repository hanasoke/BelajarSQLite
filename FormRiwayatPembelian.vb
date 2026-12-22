Imports Microsoft.Data.Sqlite
Imports System.Data
Imports System.Globalization

Public Class FormRiwayatPembelian

    Private ReadOnly idPembelian As Integer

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

                    Dim dt As New DataTable()

                    Using reader = cmd.ExecuteReader()

                        dt.Load(reader)

                    End Using

                    dgvPembelian.DataSource = dt

                End Using

            End Using

            AturGrid()

        Catch ex As Exception

            MessageBox.Show(
                "Gagal menampilkan riwayat pembelian: " &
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

        With dgvPembelian

            .ReadOnly = True
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .SelectionMode =
                DataGridViewSelectionMode.FullRowSelect

            .MultiSelect = False
            .AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnMode.Fill

            .RowHeadersVisible = False

        End With

        If dgvPembelian.Columns.Contains("IdPembelian") Then

            dgvPembelian.Columns("IdPembelian").HeaderText =
                "Nomor Transaksi"

            dgvPembelian.Columns("TanggalPembelian").HeaderText =
                "Tanggal Pembelian"

            dgvPembelian.Columns("NamaSupplier").HeaderText =
                "Supplier"

            dgvPembelian.Columns("Total").DefaultCellStyle.Format =
                "C0"

            dgvPembelian.Columns("Total").DefaultCellStyle.FormatProvider =
                rupiahCulture

            dgvPembelian.Columns("Total").DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight

        End If

    End Sub

    ' =====================================
    ' FORM LOAD
    ' =====================================
    Private Sub FormRiwayatPembelian_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        TampilPembelian()

    End Sub

    Private Sub btnCari_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnCari.Click

        TampilPembelian()

    End Sub

    ' =====================================
    ' REFRESH DATA
    ' =====================================
    Private Sub btnRefresh_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnRefresh.Click

        txtCari.Clear()
        TampilPembelian()

    End Sub

    ' =====================================
    ' MELIHAT DETAIL PEMBELIAN
    ' =====================================
    Private Sub btnDetail_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnDetail.Click

        If dgvPembelian.CurrentRow Is Nothing Then

            MessageBox.Show(
                "Pilih transaksi terlebih dahulu!"
            )

            Return

        End If

        Dim idPembelian As Integer =
            Convert.ToInt32(
                dgvPembelian.CurrentRow.Cells(
                    "IdPembelian"
                ).Value
            )

        Dim form As New FormDetailPembelian(idPembelian)

        form.ShowDialog()

    End Sub

    Private Sub dgvPembelian_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPembelian.CellContentClick

    End Sub
End Class