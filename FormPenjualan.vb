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

        If dgvDetail.Columns.Count > 0 Then

            dgvDetail.Columns("IdBarang").Visible = False

            dgvDetail.Columns("KodeBarang").HeaderText =
                "Kode Barang"

            dgvDetail.Columns("NamaBarang").HeaderText =
                "Nama Barang"

            dgvDetail.Columns("Jumlah").HeaderText =
                "Jumlah"

            dgvDetail.Columns("Harga").HeaderText =
                "Harga Jual"

            dgvDetail.Columns("Subtotal").HeaderText =
                "Subtotal"

            For Each namaKolom As String In
                    {"Harga", "Subtotal"}

                dgvDetail.Columns(namaKolom).DefaultCellStyle.Format =
                    "C0"

                dgvDetail.Columns(namaKolom).DefaultCellStyle.FormatProvider =
                    rupiahCulture

            Next

        End If

    End Sub

    ' =====================================
    ' FORM LOAD
    ' =====================================
    Private Sub FormPenjualan_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        dtpTanggal.Format =
            DateTimePickerFormat.Custom

        dtpTanggal.CustomFormat = "dd-MM-yyyy"

        BuatKeranjang()

        LoadBarang()

        HitungTotal()

    End Sub

    ' =====================================
    ' KETIKA BARANG DIPILIH
    ' =====================================
    Private Sub cmbBarang_SelectedIndexChanged(
        sender As Object,
        e As EventArgs
    ) Handles cmbBarang.SelectedIndexChanged

        Dim barang As DataRowView =
            TryCast(cmbBarang.SelectedItem, DataRowView)

        If barang Is Nothing Then

            txtStok.Clear()
            txtHarga.Clear()


            Return

        End If

        txtStok.Text = barang("Stok").ToString()

        Dim harga As Decimal =
            Convert.ToDecimal(barang("HargaJual"))

        txtHarga.Text =
            harga.ToString("0", rupiahCulture)

    End Sub

    ' =====================================
    ' MENGHITUNG TOTAL
    ' =====================================
    Private Sub HitungTotal()

        Dim total As Decimal = 0

        For Each row As DataRow In dtDetail.Rows

            total += Convert.ToDecimal(row("Subtotal"))

        Next

        lblTotal.Text =
            "Total: " & total.ToString("C0", rupiahCulture)

    End Sub

    ' =====================================
    ' MENAMBAHKAN BARANG
    ' =====================================
    Private Sub btnTambah_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnTambah.Click

        If cmbBarang.SelectedIndex < 0 Then

            MessageBox.Show("Pilih barang terlebih dahulu")
            Return

        End If

        Dim jumlah As Integer

        If Not Integer.TryParse(txtJumlah.Text, jumlah) _
            OrElse jumlah <= 0 Then

            MessageBox.Show(
                "Jumlah penjualan harus lebih dari 0"
            )

            Return

        End If

        Dim barang As DataRowView =
            TryCast(cmbBarang.SelectedItem, DataRowView)

        Dim idBarang As Integer =
            Convert.ToInt32(barang("IdBarang"))

        Dim kode As String =
            barang("kodeBarang").ToString()

        Dim nama As String =
            barang("namaBarang").ToString()

        Dim stok As Integer =
            Convert.ToInt32(barang("Stok"))

        Dim harga As Decimal =
            Convert.ToDecimal(barang("HargaJual"))

        If stok <= 0 Then

            MessageBox.Show(
                "Stok barang sudah habis dan tidak bisa dijual!",
                "Stok Habis",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            Return

        End If

        ' Menghitung jumlah yang sudah ada di keranjang
        Dim jumlahKeranjang As Integer = 0

        For Each row As DataRow In dtDetail.Rows

            If Convert.ToInt32(row("IdBarang")) = idBarang Then

                jumlahKeranjang +=
                    Convert.ToInt32(row("Jumlah"))

            End If

        Next

        If jumlah + jumlahKeranjang > stok Then

            MessageBox.Show(
                "Jumlah penjualan melebihi stok!" &
                Environment.NewLine &
                "Stok tersedia: " & stok &
                Environment.NewLine &
                "Sudah di keranjang: " & jumlahKeranjang &
                Environment.NewLine &
                "Jumlah diminta: " & jumlah,
                "Stok Tidak Mencukupi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            Return

        End If

        Dim subtotal As Decimal = jumlah * harga

        dtDetail.Rows.Add(
            idBarang,
            kode,
            nama,
            jumlah,
            harga,
            subtotal
        )

        HitungTotal()

        txtJumlah.Clear()

        cmbBarang.SelectedIndex = -1

    End Sub

    ' =====================================
    ' MENGHAPUS BARANG DARI KERANJANG
    ' =====================================
    Private Sub btnHapusDetail_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnHapusDetail.Click

        If dgvDetail.CurrentRow Is Nothing Then

            MessageBox.Show("Pilih baris yang ingin dihapus")
            Return

        End If

        Dim index As Integer =
            dgvDetail.CurrentRow.Index

        If index >= 0 AndAlso index < dtDetail.Rows.Count Then

            dtDetail.Rows.RemoveAt(index)

        End If

        HitungTotal()

    End Sub

    ' =====================================
    ' MENYIMPAN PENJUALAN
    ' =====================================
    Private Sub btnSimpan_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnSimpan.Click

        If dtDetail.Rows.Count = 0 Then

            MessageBox.Show(
                "Tambahkan minimal satu barang!"
            )

            Return

        End If

        Dim tanggal As String =
            dtpTanggal.Value.ToString("yyyy-MM-dd")

        Dim pelanggan As String =
            txtPelanggan.Text.Trim()

        Dim total As Decimal = 0

        For Each row As DataRow In dtDetail.Rows

            total += Convert.ToDecimal(row("Subtotal"))

        Next

        Using conn = GetConnection()

            conn.Open()
            Using transaction = conn.BeginTransaction()

                Try

                    ' SIMPAN HEADER PENJUALAN 

                    Dim sqlHeader As String =
                        "INSERT INTO Penjualan " &
                        "(TanggalPenjualan, NamaPelanggan, Total) " &
                        "VALUES ($tanggal, $pelanggan, $total);"

                    Using cmd As New SqliteCommand(
                        sqlHeader, conn, transaction
                    )

                        cmd.Parameters.AddWithValue(
                            "$tanggal", tanggal
                        )

                        cmd.Parameters.AddWithValue(
                            "$pelanggan",
                            If(String.IsNullOrWhiteSpace(pelanggan),
                                "Pelanggan Umum",
                                pelanggan
                            )
                        )

                        cmd.Parameters.AddWithValue(
                            "$total", CDbl(total)
                        )
                        cmd.ExecuteNonQuery()

                    End Using

                    ' AMBIL ID PENJUALAN

                    Dim idPenjualan As Integer

                    Using cmdId As New SqliteCommand(
                        "SELECT last_insert_rowid()",
                        conn,
                        transaction
                    )

                        idPenjualan =
                            Convert.ToInt32(cmdId.ExecuteScalar())

                    End Using

                    ' SIMPAN DETAIL DAN KURANGI STOK 

                    For Each row As DataRow In dtDetail.Rows

                        Dim idBarang As Integer =
                            Convert.ToInt32(row("IdBarang"))

                        Dim jumlah As Integer =
                            Convert.ToInt32(row("Jumlah"))

                        Dim harga As Decimal =
                            Convert.ToDecimal(row("Harga"))

                        Dim subtotal As Decimal =
                            Convert.ToDecimal(row("Subtotal"))

                        ' KURANGI STOK DENGAN VALIDASI 

                        Dim sqlStok As String =
                            "UPDATE Barang " &
                            "SET Stok = Stok - $jumlah " &
                            "WHERE IdBarang = $idBarang " &
                            "AND Stok >= $jumlah " &
                            "AND Stok > 0"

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
                                    "Stok barang tidak mencukupi " &
                                    "atau barang tidak ditemukan: " &
                                    row("NamaBarang").ToString()
                                )

                            End If

                        End Using

                        ' SIMPAN DETAIL PENJUALAN 

                        Dim sqlDetail As String =
                            "INSERT INTO DetailPenjualan " &
                            "(IdPenjualan, IdBarang, Jumlah, Harga, Subtotal) " &
                            "VALUES ($idPenjualan, $idBarang, " &
                            "$jumlah, $harga, $subtotal)"
                        Using cmdDetail As New SqliteCommand(
                            sqlDetail, conn, transaction
                        )
                            cmdDetail.Parameters.AddWithValue(
                                "$idPenjualan", idPenjualan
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

                    Next

                    ' COMMIT TRANSAKSI 
                    transaction.Commit()

                    MessageBox.Show(
                        "Penjualan berhasil disimpan!" &
                        Environment.NewLine &
                        "Nomor Penjualan: " & idPenjualan &
                        Environment.NewLine &
                        "Total: " &
                        total.ToString("C0", rupiahCulture),
                        "Berhasil",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    )

                    ResetForm()

                Catch ex As Exception

                    Try
                        transaction.Rollback()

                    Catch
                    End Try

                    MessageBox.Show(
                        "Penjualan gagal disimpan: " &
                        ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    )

                End Try

            End Using

        End Using

    End Sub

    ' =====================================
    ' RESET FORM
    ' =====================================
    Private Sub ResetForm()

        dtDetail.Clear()

        txtPelanggan.Clear()
        txtJumlah.Clear()
        txtStok.Clear()
        txtHarga.Clear()

        dtpTanggal.Value = DateTime.Now

        LoadBarang()

        HitungTotal()

    End Sub

    ' =====================================
    ' TOMBOL RESET
    ' =====================================
    Private Sub btnReset_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnReset.Click

        ResetForm()

    End Sub
End Class