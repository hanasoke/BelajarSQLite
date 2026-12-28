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

    ' =====================================
    ' HITUNG TOTAL ITEM
    ' =====================================
    Private Sub HitungTotal()
        Dim total As Integer = 0

        For Each row As DataRow In dtDetail.Rows

            total += Convert.ToInt32(row("Jumlah"))

        Next

        lblTotalItem.Text =
            "Total Barang Dipakai: " & total.ToString()

    End Sub

    ' =====================================
    ' RESET FORM
    ' =====================================
    Private Sub ResetForm()

        dtDetail.Clear()

        txtKeterangan.Clear()
        txtJumlah.Clear()
        txtStok.Clear()

        dtpTanggal.Value = DateTime.Now

        LoadBarang()

        HitungTotal()

    End Sub

    ' =====================================
    ' FORM LOAD
    ' =====================================
    Private Sub FormPemakaianBarang_Load(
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

    Private Sub txtStok_TextChanged(sender As Object, e As EventArgs) Handles txtStok.TextChanged

    End Sub

    ' =====================================
    ' MENAMPILKAN STOK BARANG
    ' =====================================
    Private Sub cmbBarang_SelectedIndexChanged(
        sender As Object,
        e As EventArgs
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

    ' =====================================
    ' TAMBAH BARANG KE KERANJANG
    ' =====================================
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

            Return

        End If

        Dim barang As DataRowView =
            DirectCast(cmbBarang.SelectedItem, DataRowView)

        Dim idBarang As Integer =
            Convert.ToInt32(barang("IdBarang"))

        Dim stok As Integer =
            Convert.ToInt32(barang("Stok"))

        Dim kode As String =
            barang("KodeBarang").ToString()

        Dim nama As String =
            barang("NamaBarang").ToString()

        If stok <= 0 Then

            MessageBox.Show(
                "Stok barang sudah habis!" &
                Environment.NewLine &
                "Barang tidak bisa dipakai.",
                "Stok Habis",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            Return

        End If

        ' Menghitung jumlah barang yang sudah
        ' dimasukkan ke keranjang untuk ID yang sama.

        Dim jumlahDiKeranjang As Integer = 0

        For Each row As DataRow In dtDetail.Rows

            If Convert.ToInt32(row("IdBarang")) = idBarang Then

                jumlahDiKeranjang +=
                    Convert.ToInt32(row("Jumlah"))

            End If

        Next

        If jumlah + jumlahDiKeranjang > stok Then

            MessageBox.Show(
                "Jumlah pemakaian melebihi stok tersedia!" &
                Environment.NewLine &
                "Stok tersedia: " & stok &
                Environment.NewLine &
                "Sudah dimasukkan: " & jumlahDiKeranjang &
                Environment.NewLine &
                "Jumlah yang diminta: " & jumlah,
                "Stok Tidak Mencukupi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            Return

        End If

        dtDetail.Rows.Add(
            idBarang,
            kode,
            nama,
            stok,
            jumlah
        )

        HitungTotal()

        txtJumlah.Clear()

        cmbBarang.SelectedIndex = -1

    End Sub

    Private Sub dgvDetail_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDetail.CellContentClick

    End Sub

    ' =====================================
    ' SIMPAN PEMAKAIAN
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

        Dim keterangan As String =
            txtKeterangan.Text.Trim()

        Dim totalItem As Integer = 0

        For Each row As DataRow In dtDetail.Rows

            totalItem += Convert.ToInt32(row("Jumlah"))

        Next

        Using conn = GetConnection()

            conn.Open()

            Using transaction = conn.BeginTransaction()

                Try
                    ' SIMPAN HEADER PEMAKAIAN 

                    Dim sqlHeader As String =
                         "INSERT INTO Pemakaian " &
                        "(TanggalPemakaian, Keterangan, TotalItem) " &
                        "VALUES ($tanggal, $keterangan, $total)"

                    Using cmd As New SqliteCommand(
                        sqlHeader, conn, transaction
                    )

                        cmd.Parameters.AddWithValue(
                            "$tanggal", tanggal
                        )

                        cmd.Parameters.AddWithValue(
                            "$keterangan", keterangan
                        )

                        cmd.Parameters.AddWithValue(
                            "$total", totalItem
                        )

                        cmd.ExecuteNonQuery()

                    End Using

                    ' AMBIL ID PEMAKAIAN 

                    Dim idPemakaian As Integer

                    Using cmd As New SqliteCommand(
                        "SELECT last_insert_rowid()",
                        conn,
                        transaction
                    )

                        idPemakaian =
                            Convert.ToInt32(cmd.ExecuteScalar())

                    End Using

                    ' SIMPAN DETAIL DAN KURANGI STOK

                    For Each row As DataRow In dtDetail.Rows

                        Dim idBarang As Integer =
                            Convert.ToInt32(row("IdBarang"))

                        Dim jumlah As Integer =
                            Convert.ToInt32(row("Jumlah"))

                        ' UPDATE STOK DENGAN VALIDASI DATABASES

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
                                "$idBarang", jumlah
                            )

                            Dim affected As Integer =
                                cmdStok.ExecuteNonQuery()

                            If affected <> 1 Then

                                Throw New Exception(
                                   "Stok barang tidak mencukupi " &
                                   "atau barang sudah tidak tersedia. " &
                                   "ID Barang: " & idBarang
                               )

                            End If

                        End Using

                        ' INSERT DETAIL PEMAKAIAN

                        Dim sqlDetail As String =
                            "INSERT INTO DetailPemakaian " &
                            "(IdPemakaian, IdBarang, Jumlah) " &
                            "VALUES ($idPemakaian, $idBarang, $jumlah)"

                        Using cmdDetail As New SqliteCommand(
                            sqlDetail, conn, transaction
                        )

                            cmdDetail.Parameters.AddWithValue(
                                "$idPemakaian", idPemakaian
                            )

                            cmdDetail.Parameters.AddWithValue(
                                "$idBarang", idBarang
                            )

                            cmdDetail.Parameters.AddWithValue(
                                "$jumlah", jumlah
                            )

                            cmdDetail.ExecuteNonQuery()

                        End Using

                    Next

                    ' COMMIT 

                    transaction.Commit()

                    MessageBox.Show(
                        "Pemakaian barang berhasil disimpan!" &
                        Environment.NewLine &
                        "Nomor Pemakaian: " & idPemakaian &
                        Environment.NewLine &
                        "Total Barang: " & totalItem,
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
                        "Pemakaian gagal disimpan: " &
                        ex.Message,
                        "Peringatan",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    )

                End Try

            End Using

        End Using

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

    ' =====================================
    ' HAPUS BARANG DARI KERANJANG
    ' =====================================
    Private Sub btnHapus_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnHapus.Click

        If dgvDetail.CurrentRow Is Nothing Then

            MessageBox.Show("Pilih barang yang ingin dihapus!")
            Return

        End If

        Dim index As Integer =
            dgvDetail.CurrentRow.Index

        If index >= 0 AndAlso index < dtDetail.Rows.Count Then

            dtDetail.Rows.RemoveAt(index)

        End If

        HitungTotal()

    End Sub
End Class