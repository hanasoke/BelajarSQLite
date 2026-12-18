Imports Microsoft.Data.Sqlite
Imports System.Data
Imports System.Linq.Expressions

Public Class FormBarang

    Private selectedId As Integer = 0

    ' ==================================
    ' 1. MENAMPILKAN DATA BARANG
    ' ==================================

    Private Sub TampilBarang()

        Try

            Using conn = GetConnection()

                conn.Open()

                Dim sql As String =
                    "SELECT IdBarang, KodeBarang, NamaBarang, " &
                    "Kategori, Satuan, Stok, HargaBeli, HargaJual " &
                    "FROM Barang ORDER BY IdBarang DESC"

                Using cmd As New SqliteCommand(sql, conn)

                    Using reader = cmd.ExecuteReader()

                        Dim dt As New DataTable()
                        dt.Load(reader)

                        dgvBarang.DataSource = dt

                    End Using

                End Using

            End Using

        Catch ex As Exception

            MessageBox.Show("Gagal menampilkan data: " & ex.Message)

        End Try

    End Sub

    Private Sub lblKode_Click(sender As Object, e As EventArgs) Handles lblKode.Click

    End Sub

    Private Sub FormBarang_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        dgvBarang.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        dgvBarang.MultiSelect = False

        dgvBarang.ReadOnly = True

        dgvBarang.AllowUserToAddRows = False

        dgvBarang.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill

        TampilBarang()

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblNama.Click

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles lblSatuan.Click

    End Sub

    Private Sub Label3_Click_1(sender As Object, e As EventArgs) Handles lblCari.Click

    End Sub

    ' ==================================
    ' 4. EDIT BARANG
    ' ==================================

    Private Sub btnEdit_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnEdit.Click

        If selectedId = 0 Then

            MessageBox.Show("Pilih barang yang ingin diedit!")
            Return

        End If

        Dim stok As Integer
        Dim hargaBeli As Decimal
        Dim hargaJual As Decimal

        If txtKode.Text.Trim() = "" OrElse
           txtNama.Text.Trim() = "" Then

            MessageBox.Show("Kode dan nama barang wajib diisi!")
            Return

        End If

        If Not Integer.TryParse(txtStok.Text, stok) OrElse stok < 0 OrElse
           Not Decimal.TryParse(txtHargaBeli.Text, hargaBeli) OrElse hargaBeli < 0 OrElse
           Not Decimal.TryParse(txtHargaJual.Text, hargaJual) OrElse hargaJual < 0 Then

            MessageBox.Show("Periksa kembali stok dan harga barang!")
            Return

        End If

        Try

            Using conn = GetConnection()

                conn.Open()

                Dim sql As String =
                    "UPDATE Barang SET " &
                    "KodeBarang=$kode, NamaBarang=$nama, " &
                    "Kategori=$kategori, Satuan=$satuan, " &
                    "Stok=$stok, HargaBeli=$beli, HargaJual=$jual " &
                    "WHERE IdBarang=$id"

                Using cmd As New SqliteCommand(sql, conn)

                    cmd.Parameters.AddWithValue("$kode", txtKode.Text.Trim())
                    cmd.Parameters.AddWithValue("$nama", txtNama.Text.Trim())
                    cmd.Parameters.AddWithValue("$kategori", txtKategori.Text.Trim())
                    cmd.Parameters.AddWithValue("$satuan", txtSatuan.Text.Trim())
                    cmd.Parameters.AddWithValue("$stok", stok)
                    cmd.Parameters.AddWithValue("$beli", hargaBeli)
                    cmd.Parameters.AddWithValue("$jual", hargaJual)
                    cmd.Parameters.AddWithValue("$id", selectedId)

                    cmd.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show("Data barang berhasil diperbarui!")

            TampilBarang()
            ResetForm()

        Catch ex As SqliteException When ex.SqliteErrorCode = 19

            MessageBox.Show("Kode barang sudah digunakan!")

        Catch ex As Exception

            MessageBox.Show("Gagal mengedit: " & ex.Message)

        End Try


    End Sub


    ' ==================================
    ' 2. SIMPAN BARANG
    ' ==================================

    Private Sub btnSimpan_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnSimpan.Click

        Dim stok As Integer
        Dim hargaBeli As Decimal
        Dim hargaJual As Decimal

        If txtKode.Text.Trim() = "" OrElse
           txtNama.Text.Trim() = "" Then

            MessageBox.Show("Kode dan nama barang wajib diisi!")
            Return

        End If

        If Not Integer.TryParse(txtStok.Text, stok) OrElse stok < 0 Then
            MessageBox.Show("Stok harus berupa angka nol atau lebih.")
            Return
        End If

        If Not Decimal.TryParse(txtHargaBeli.Text, hargaBeli) OrElse
           hargaBeli < 0 Then

            MessageBox.Show("Harga beli tidak valid.")
            Return

        End If

        If Not Decimal.TryParse(txtHargaJual.Text, hargaJual) OrElse
           hargaJual < 0 Then

            MessageBox.Show("Harga jual tidak valid.")
            Return

        End If

        Try

            Using conn = GetConnection()

                conn.Open()

                Dim sql As String =
                    "INSERT INTO Barang " &
                    "(KodeBarang, NamaBarang, Kategori, Satuan, " &
                    "Stok, HargaBeli, HargaJual) " &
                    "VALUES " &
                    "($kode, $nama, $kategori, $satuan, " &
                    "$stok, $beli, $jual)"

                Using cmd As New SqliteCommand(sql, conn)

                    cmd.Parameters.AddWithValue("$kode", txtKode.Text.Trim())
                    cmd.Parameters.AddWithValue("$nama", txtNama.Text.Trim())
                    cmd.Parameters.AddWithValue("$kategori", txtKategori.Text.Trim())
                    cmd.Parameters.AddWithValue("$satuan", txtSatuan.Text.Trim())
                    cmd.Parameters.AddWithValue("$stok", stok)
                    cmd.Parameters.AddWithValue("$beli", hargaBeli)
                    cmd.Parameters.AddWithValue("$jual", hargaJual)

                    cmd.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show("Barang berhasil disimpan!")

            TampilBarang()
            ResetForm()

        Catch ex As SqliteException When ex.SqliteErrorCode = 19

            MessageBox.Show("Kode barang sudah digunakan!")

        Catch ex As Exception

            MessageBox.Show("Gagal menyimpan: " & ex.Message)

        End Try

    End Sub

    Private Sub dgvBarang_CellContentClick(
        sender As Object,
        e As DataGridViewCellEventArgs
    ) Handles dgvBarang.CellContentClick

        If e.RowIndex < 0 Then Return

        Dim row As DataGridViewRow =
            dgvBarang.Rows(e.RowIndex)

        selectedId = Convert.ToInt32(row.Cells("IdBarang").Value)

        txtKode.Text = row.Cells("KodeBarang").Value.ToString()
        txtNama.Text = row.Cells("NamaBarang").Value.ToString()
        txtKategori.Text = row.Cells("Kategori").Value.ToString()
        txtSatuan.Text = row.Cells("Satuan").Value.ToString()
        txtStok.Text = row.Cells("Stok").Value.ToString()
        txtHargaBeli.Text = row.Cells("HargaBeli").Value.ToString()
        txtHargaJual.Text = row.Cells("HargaJual").Value.ToString()


    End Sub

    ' ==================================
    ' 5. HAPUS BARANG
    ' ==================================

    Private Sub btnHapus_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnHapus.Click

        If selectedId = 0 Then

            MessageBox.Show("Pilih barang yang ingin dihapus!")
            Return

        End If

        Dim konfirmasi As DialogResult =
            MessageBox.Show(
                "Apakah kamu yakin ingin menghapus barang ini?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

        If konfirmasi = DialogResult.No Then Return

        Try

            Using conn = GetConnection()

                conn.Open()

                Dim sql As String =
                    "DELETE FROM Barang WHERE IdBarang=$id"

                Using cmd As New SqliteCommand(sql, conn)

                    cmd.Parameters.AddWithValue("$id", selectedId)
                    cmd.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show("Barang berhasil dihapus!")

            TampilBarang()
            ResetForm()

        Catch ex As SqliteException When ex.SqliteErrorCode = 19

            MessageBox.Show(
                "Barang tidak dapat dihapus karena sudah digunakan dalam transaksi."
            )

        Catch ex As Exception

            MessageBox.Show("Gagal menghapus: " & ex.Message)

        End Try

    End Sub

    ' ==================================
    ' 6. RESET FORM
    ' ==================================

    Private Sub ResetForm()

        selectedId = 0

        txtKode.Clear()
        txtNama.Clear()
        txtKategori.Clear()
        txtSatuan.Clear()
        txtStok.Clear()
        txtHargaBeli.Clear()
        txtHargaJual.Clear()

        txtCari.Focus()
    End Sub

    Private Sub btnReset_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnReset.Click

        ResetForm()

    End Sub

    Private Sub txtCari_TextChanged(
        sender As Object,
        e As EventArgs
    ) Handles txtCari.TextChanged

        Try

            Using conn = GetConnection()

                conn.Open()

                Dim sql As String =
                 "SELECT * FROM Barang " &
                    "WHERE KodeBarang LIKE $cari " &
                    "OR NamaBarang LIKE $cari " &
                    "OR Kategori LIKE $cari " &
                    "ORDER BY IdBarang DESC"

                Using cmd As New SqliteCommand(sql, conn)

                    cmd.Parameters.AddWithValue(
                        "$cari",
                        "%" & txtCari.Text.Trim() & "%"
                    )

                    Using reader = cmd.ExecuteReader()

                        Dim dt As New DataTable()
                        dt.Load(reader)

                        dgvBarang.DataSource = dt

                    End Using

                End Using

            End Using

        Catch ex As Exception

            MessageBox.Show("Pencarian gagal: " & ex.Message)

        End Try

    End Sub

End Class