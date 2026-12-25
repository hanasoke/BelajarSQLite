Imports Microsoft.Data.Sqlite
Imports System.Data
Imports System.Globalization

Public Class FormPemakaianBarang

    Private dtDetail As New DataTable()

    Private ReadOnly rupiahCulture As CultureInfo =
        CultureInfo.GetCultureInfo("id-ID")

    ' =====================================
    ' MEMBUAT KERANJANG PEMAKAIAN
    ' =====================================
    Private Sub BuatKeranjang()

        dtDetail.Columns.Add("IdBarang", GetType(Integer))
        dtDetail.Columns.Add("KodeBarang", GetType(String))
        dtDetail.Columns.Add("NamaBarang", GetType(String))
        dtDetail.Columns.Add("StokTersedia", GetType(Integer))
        dtDetail.Columns.Add("Jumlah", GetType(Integer))

        dgvDetail.DataSource = dtDetail

        AturGrid()

    End Sub

    ' =====================================
    ' LOAD BARANG
    ' =====================================
    Private Sub LoadBarang()

        Try

            Using conn = GetConnection()

                conn.Open()

                Dim sql As String =
                    "SELECT IdBarang, KodeBarang, " &
                    "NamaBarang, Stok " &
                    "FROM Barang " &
                    "WHERE Stok > 0 " &
                    "ORDER BY NamaBarang"

                Using cmd As New SqliteCommand(sql, conn)

                    Dim dt As New DataTable()

                    Using reader = cmd.ExecuteReader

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
                "Gagal membuat barang: " & ex.Message
            )

        End Try

    End Sub

    ' =====================================
    ' FORMAT GRID
    ' =====================================
    Private Sub AturGrid()

        With dgvDetail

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

        If dgvDetail.Columns.Count > 0 Then

            dgvDetail.Columns("idBarang").Visible = False

            dgvDetail.Columns("KodeBarang").HeaderText =
                "Kode Barang"

            dgvDetail.Columns("NamaBarang").HeaderText =
                "Nama Barang"

            dgvDetail.Columns("StokTersedia").HeaderText =
                "Stok Tersedia"

            dgvDetail.Columns("Jumlah").HeaderText =
                "Jumlah Dipakai"

        End If

    End Sub

    Private Sub FormPemakaianBarang_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub txtStok_TextChanged(sender As Object, e As EventArgs) Handles txtStok.TextChanged

    End Sub

    ' =====================================
    ' MENAMPILKAN STOK BARANG
    ' =====================================
    Private Sub cmbBarang_SelectedIndexChanged(
        sender As Object, e As EventArgs
    ) Handles cmbBarang.SelectedIndexChanged

        If cmbBarang.SelectedIndex < 0 Then
            txtStok.Clear()
            Return
        End If

        Dim barang As DataRowView =
            TryCast(cmbBarang.SelectedItem, DataRowView)

        If barang Is Nothing Then Return

        txtStok.Text =
            barang("Stok").ToString()

    End Sub

    Private Sub btnTambah_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnTambah.Click

        If cmbBarang.SelectedIndex < 0 Then

            MessageBox.Show("Pilih barang terlebih dahulu!")
            Return

        End If

        Dim jumlah As Integer

        If Not Integer.TryParse(txtJumlah.Text, jumlah) _
            OrElse jumlah <= 0 Then

            MessageBox.Show(
                "Jumlah pemakaian harus lebih dari 0!"
            )
        End If

    End Sub
End Class