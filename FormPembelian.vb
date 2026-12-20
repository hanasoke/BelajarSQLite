Imports Microsoft.Data.Sqlite
Imports System.Data
Imports System.Globalization
Imports System.Globalizations

Public Class FormPembelian

    Private dtDetail As New DataTable()
    Private ReadOnly rupiahCulture As CultureInfo =
        CultureInfo.GetCultureInfo("id-ID")

    Private Sub AturFormatGrid()

        If dgvDetail.Columns.Count = 0 Then
            Return
        End If

        dgvDetail.Columns("Harga").DefaultCellStyle.Format = "C0"
        dgvDetail.Columns("Harga").DefaultCellStyle.FormatProvider =
        rupiahCulture

        dgvDetail.Columns("Subtotal").DefaultCellStyle.Format = "C0"
        dgvDetail.Columns("Subtotal").DefaultCellStyle.FormatProvider =
        rupiahCulture

        dgvDetail.Columns("Jumlah").DefaultCellStyle.Format = "N0"

        dgvDetail.Columns("Harga").DefaultCellStyle.Alignment =
        DataGridViewContentAlignment.MiddleRight

        dgvDetail.Columns("Subtotal").DefaultCellStyle.Alignment =
        DataGridViewContentAlignment.MiddleRight

    End Sub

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

        If cmbBarang.SelectedIndex < 0 Then

            MessageBox.Show("Pilih barang terlebih dahulu!")
            Return

        End If

        Dim jumlah As Integer
        Dim harga As Decimal

        If Not Integer.TryParse(txtJumlah.Text, jumlah) _
            OrElse jumlah <= 0 Then

            MessageBox.Show("Jumlah harus lebih besar dari 0!")
            Return

        End If

        If Not Decimal.TryParse(txtHarga.Text, harga) _
            OrElse harga < 0 Then

            MessageBox.Show("Harga tidak valid!")
            Return

        End If

        Dim barang As DataRowView =
            DirectCast(cmbBarang.SelectedItem, DataRowView)

        Dim idBarang As Integer =
            Convert.ToInt32(barang("IdBarang"))

        Dim kodeBarang As String =
            barang("KodeBarang").ToString()

        Dim namaBarang As String =
            barang("NamaBarang").ToString()

        Dim subtotal As Decimal = jumlah * harga

        dtDetail.Rows.Add(
            idBarang,
            kodeBarang,
            namaBarang,
            jumlah,
            harga,
            subtotal
        )

        dgvDetail.DataSource = dtDetail

        HitungTotal()

        txtJumlah.Clear()
        txtHarga.Clear()

        cmbBarang.SelectedIndex = -1

    End Sub

    Private Sub btnHapusDetail_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnHapusDetail.Click

        If dgvDetail.CurrentCell Is Nothing Then

            MessageBox.Show("Pilih baris detail yang ingin dihapus!")
            Return

        End If

        If dgvDetail.CurrentRow.IsNewRow Then Return

        Dim index As Integer =
            dgvDetail.CurrentRow.Index

        dtDetail.Rows.RemoveAt(index)

        HitungTotal()

    End Sub

    ' =========================================
    ' 8. MENYIMPAN TRANSAKSI PEMBELIAN
    ' =========================================
    Private Sub btnSimpan_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnSimpan.Click

        If cmbSupplier.SelectedIndex < 0 Then

            MessageBox.Show("Pilih Supplier terlebih dahulu!")
            Return

        End If

        If dtDetail.Rows.Count = 0 Then

            MessageBox.Show("Tambahkan minimal satu barang!")
            Return

        End If

        Dim idSupplier As Integer =
            Convert.ToInt32(cmbSupplier.SelectedValue)

        Dim tanggal As String =
            dtpTanggal.Value.ToString("yyyy-MM-dd")

        Dim total As Decimal = 0

        For Each row As DataRow In dtDetail.Rows

            total += Convert.ToDecimal(row("Subtotal"))

        Next

        Using conn = GetConnection()

            conn.Open()

            Using transaction = conn.BeginTransaction()

                Try

                    ' SIMPAN HEADER PEMBELIAN

                    Dim sqlHeader As String =
                        "INSERT INTO Pembelian " &
                        "(TanggalPembelian, IdSupplier, Total) " &
                        "VALUES ($tanggal, $supplier, $total)"

                    Using cmd As New SqliteCommand(
                        sqlHeader, conn, transaction
                    )

                        cmd.Parameters.AddWithValue(
                            "$tanggal", tanggal
                        )

                        cmd.Parameters.AddWithValue(
                            "$supplier", idSupplier
                        )

                        cmd.Parameters.AddWithValue(
                            "$total", CDbl(total)
                        )

                        cmd.ExecuteNonQuery()

                    End Using


                    ' MENGAMBIL ID PEMBELIAN

                    Dim idPembelian As Integer

                    Using cmdId As New SqliteCommand(
                        "SELECT last_insert_rowid()",
                        conn,
                        transaction
                    )

                        idPembelian =
                            Convert.ToInt32(cmdId.ExecuteScalar())

                    End Using


                    ' SIMPAN DETAIL DAN UPDATE STOK

                    For Each row As DataRow In dtDetail.Rows

                        Dim idBarang As Integer =
                            Convert.ToInt32(row("IdBarang"))

                        Dim jumlah As Integer =
                            Convert.ToInt32(row("Jumlah"))

                        Dim harga As Decimal =
                            Convert.ToDecimal(row("Harga"))

                        Dim subtotal As Decimal =
                            Convert.ToDecimal(row("Subtotal"))


                        ' INSERT DETAIL PEMBELIAN

                        Dim sqlDetail As String =
                            "INSERT INTO DetailPembelian " &
                            "(IdPembelian, IdBarang, Jumlah, Harga, Subtotal) " &
                            "VALUES ($idPembelian, $idBarang, " &
                            "$jumlah, $harga, $subtotal)"

                        Using cmdDetail As New SqliteCommand(
                            sqlDetail, conn, transaction
                        )

                            cmdDetail.Parameters.AddWithValue(
                                "$idPembelian", idPembelian
                            )

                            cmdDetail.Parameters.AddWithValue(
                                "$idBarang", idBarang
                            )

                            cmdDetail.Parameters.AddWithValue(
                                "$jumlah", jumlah
                            )

                            cmdDetail.Parameters.AddWithValue(
                                "$harga", CDbl(harga)
                            )

                            cmdDetail.Parameters.AddWithValue(
                                "$subtotal", CDbl(subtotal)
                            )

                            cmdDetail.ExecuteNonQuery()

                        End Using


                        ' UPDATE STOK BARANG

                        Dim sqlStok As String =
                            "UPDATE Barang SET Stok = Stok + $jumlah " &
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
                                    idBarang.ToString() &
                                    " tidak ditemukan."
                                )

                            End If

                        End Using

                    Next


                    ' COMMIT TRANSAKSI

                    transaction.Commit()

                    MessageBox.Show(
                        "Transaksi pembelian berhasil disimpan!" &
                        Environment.NewLine &
                        "Nomor Transaksi: " & idPembelian &
                        Environment.NewLine &
                        "Total: " & total.ToString("C0", rupiahCulture),
                        "Berhasil",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    )

                    ResetForm()

                Catch ex As Exception

                    Try
                        transaction.Rollback()
                    Catch
                        ' Koneksi atau transaksi mungkin sudah tidak aktif.
                    End Try

                    MessageBox.Show(
                        "Transaksi gagal disimpan: " & ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    )

                End Try

            End Using

        End Using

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

        lblTotal.Text = "Total: " &
                        total.ToString("C0", rupiahCulture)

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
        AturFormatGrid()
        HitungTotal()

    End Sub

    Private Sub btnReset_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnReset.Click

        ResetForm()

    End Sub

    Private Sub txtJumlah_TextChanged(sender As Object, e As EventArgs) Handles txtJumlah.TextChanged

    End Sub

    Private Sub lblTotal_Click(sender As Object, e As EventArgs) Handles lblTotal.Click

    End Sub
End Class