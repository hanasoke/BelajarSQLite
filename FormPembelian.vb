Imports Microsoft.Data.Sqlite
Imports System.Data
Imports System.Globalization

Public Class FormPembelian

    Private dtDetail As New DataTable()

    ' =========================================
    ' 1. MEMBUAT KERANJANG PEMBELIAN
    ' =========================================
    Private Sub BuatKeranjang()

        dtDetail = New DataTable()

        dtDetail.Columns.Add("IdBarang", GetType(Integer))
        dtDetail.Columns.Add("KodeBarang", GetType(String))
        dtDetail.Columns.Add("NamaBarang", GetType(String))
        dtDetail.Columns.Add("Jumlah", GetType(Integer))
        dtDetail.Columns.Add("Harga", GetType(Decimal))
        dtDetail.Columns.Add("Subtotal", GetType(Decimal))

        dgvDetail.DataSource = dtDetail

    End Sub

    ' =========================================
    ' 2. LOAD DATA SUPPLIER
    ' =========================================
    Private Sub LoadSupplier()
        Try
            Using conn = GetConnection()
                conn.Open()
                Dim sql As String =
                    "SELECT IdSupplier, NamaSupplier FROM Supplier " &
                    "ORDER BY NamaSupplier"

                Using cmd As New SqliteCommand(sql, conn)

                    Using reader = cmd.ExecuteReader()

                        Dim dt As New DataTable()
                        dt.Load(reader)

                        cmbSupplier.DataSource = dt
                        cmbSupplier.DisplayMember = "NamaSupplier"
                        cmbSupplier.ValueMember = "IdSupplier"
                        cmbSupplier.SelectedIndex = -1

                    End Using

                End Using

            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal memuat supplier: " & ex.Message)
        End Try
    End Sub

    ' =========================================
    ' 3. LOAD DATA BARANG
    ' =========================================
    Private Sub LoadBarang()

        Try

            Using conn = GetConnection()

                conn.Open()

                Dim sql As String =
                    "SELECT IdBarang, KodeBarang, NamaBarang, HargaBeli " &
                    "FROM Barang ORDER BY NamaBarang"

                Using cmd As New SqliteCommand(sql, conn)

                    Using reader = cmd.ExecuteReader()

                        Dim dt As New DataTable()
                        dt.Load(reader)

                        cmbBarang.DataSource = dt
                        cmbBarang.DisplayMember = "NamaBarang"
                        cmbBarang.ValueMember = "IdBarang"
                        cmbBarang.SelectedIndex = -1

                    End Using

                End Using

            End Using

        Catch ex As Exception

            MessageBox.Show("Gagal memuat barang: " & ex.Message)

        End Try

    End Sub

    Private Sub btnTambah_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnTambah.Click

    End Sub

    Private Sub btnHapusDetail_Click(sender As Object, e As EventArgs) Handles btnHapusDetail.Click

    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click

    End Sub

    Private Sub dgvDetail_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDetail.CellContentClick

    End Sub


    Private Sub cmbSupplier_SelectedIndexChanged(
        sender As Object,
        e As EventArgs
    ) Handles cmbSupplier.SelectedIndexChanged



    End Sub

    ' =========================================
    ' 4. MENGAMBIL HARGA BELI BARANG
    ' =========================================
    Private Sub cmbBarang_SelectedIndexChanged(
        sender As Object,
        e As EventArgs
    ) Handles cmbBarang.SelectedIndexChanged

        If cmbBarang.SelectedIndex < 0 Then Return

        Dim selectedRow As DataRowView =
            TryCast(cmbBarang.SelectedItem, DataRowView)

        If selectedRow Is Nothing Then Return

        Dim harga As Decimal =
            Convert.ToDecimal(selectedRow("HargaBeli"))

        txtHarga.Text = harga.ToString(
            CultureInfo.CurrentCulture
        )

    End Sub

    ' =========================================
    ' 6. MENGHITUNG TOTAL PEMBELIAN
    ' =========================================
    Private Sub HitungTotal()

        Dim total As Decimal = 0

        For Each row As DataRow In dtDetail.Rows

            total += Convert.ToDecimal(row("Subtotal"))

        Next

        lblTotal.Text =
            "Total: " & total.ToString("C2")

    End Sub


    ' =========================================
    ' 9. RESET FORM
    ' =========================================
    Private Sub ResetForm()

        dtDetail.Rows.Clear()

        cmbSupplier.SelectedIndex = -1
        cmbBarang.SelectedIndex = -1

        txtJumlah.Clear()
        txtHarga.Clear()

        dtpTanggal.Value = DateTime.Now

        HitungTotal()

    End Sub

    ' =========================================
    ' 10. LOAD FORM
    ' =========================================
    Private Sub FormPembelian_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        dtpTanggal.Format =
            DateTimePickerFormat.Custom

        dtpTanggal.CustomFormat =
            "dd-MM-yyyy"

        dgvDetail.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect

        dgvDetail.MultiSelect = False
        dgvDetail.ReadOnly = True
        dgvDetail.AllowUserToAddRows = False

        dgvDetail.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill

        BuatKeranjang()
        LoadSupplier()
        LoadBarang()
        HitungTotal()

    End Sub

    Private Sub btnReset_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnReset.Click

        ResetForm()

    End Sub
End Class