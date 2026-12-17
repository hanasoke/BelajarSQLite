Imports Microsoft.Data.Sqlite
Imports System.Data

Public Class FormSupplier

    Private selectedId As Integer = 0

    ' ==================================
    ' 1. MENAMPILKAN DATA SUPPLIER
    ' ==================================
    Private Sub TampilSupplier()

        Try
            Using conn = GetConnection()

                conn.Open()

                Dim sql As String =
                    "SELECT IdSupplier, NamaSupplier, Alamat, Telepon " &
                    "FROM Supplier ORDER BY IdSupplier DESC"

                Using cmd As New SqliteCommand(sql, conn)
                    Using reader = cmd.ExecuteReader()

                        Dim dt As New DataTable()
                        dt.Load(reader)

                        dgvSupplier.DataSource = dt

                    End Using

                End Using

            End Using
        Catch ex As Exception

            MessageBox.Show("Gagal menampilkan supplier: " & ex.Message)

        End Try

    End Sub


    Private Sub txtNamaSupplier_TextChanged(sender As Object, e As EventArgs) Handles txtNamaSupplier.TextChanged

    End Sub

    Private Sub txtAlamat_TextChanged(sender As Object, e As EventArgs) Handles txtAlamat.TextChanged

    End Sub

    Private Sub dgvSupplier_CellContentClick(
        sender As Object,
        e As DataGridViewCellEventArgs
    ) Handles dgvSupplier.CellContentClick

        If e.RowIndex < 0 Then Return

        Dim row As DataGridViewRow =
            dgvSupplier.Rows(e.RowIndex)

        selectedId =
            Convert.ToInt32(row.Cells("IdSupplier").Value)

        txtNamaSupplier.Text =
            row.Cells("NamaSupplier").Value.ToString()

        txtAlamat.Text =
            If(
                IsDBNull(row.Cells("Alamat").Value),
                "",
                row.Cells("Alamat").Value.ToString()
            )

        txtTelepon.Text =
            If(
                IsDBNull(row.Cells("Telepon").Value),
                "",
                row.Cells("Telepon").Value.ToString()
            )

    End Sub

    Private Sub txtTelepon_TextChanged(sender As Object, e As EventArgs) Handles txtTelepon.TextChanged

    End Sub

    ' ==================================
    ' 4. MENGEDIT SUPPLIER
    ' ==================================
    Private Sub btnEdit_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnEdit.Click

        If selectedId = 0 Then

            MessageBox.Show("Pilih supplier yang ingin diedit!")
            Return

        End If

        If txtNamaSupplier.Text.Trim() = "" Then

            MessageBox.Show("Nama supplier wajib diisi!")
            Return

        End If

        Try
            Using conn = GetConnection()

                conn.Open()

                Dim sql As String =
                    "UPDATE Supplier SET " &
                    "NamaSupplier = $nama, " &
                    "Alamat = $alamat, " &
                    "Telepon = $telepon " &
                    "WHERE IdSupplier = $id"

                Using cmd As New SqliteCommand(sql, conn)

                    cmd.Parameters.AddWithValue(
                        "$nama", txtNamaSupplier.Text.Trim()
                    )

                    cmd.Parameters.AddWithValue(
                        "$alamat", txtAlamat.Text.Trim()
                    )

                    cmd.Parameters.AddWithValue(
                        "$telepon", txtTelepon.Text.Trim()
                    )

                    cmd.Parameters.AddWithValue(
                        "$id",
                        selectedId
                    )

                    cmd.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show("Supplier berhasil diperbarui!")

            TampilSupplier()
            ResetForm()

        Catch ex As Exception

            MessageBox.Show("Gagal memperbarui supplier: " & ex.Message)

        End Try

    End Sub

    ' ==================================
    ' 2. MENAMBAHKAN SUPPLIER
    ' ==================================
    Private Sub btnSimpan_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnSimpan.Click

        If txtNamaSupplier.Text.Trim() = "" Then

            MessageBox.Show("Nama supplier wajib diisi!")
            txtNamaSupplier.Focus()

            Return

        End If

        Try

            Using conn = GetConnection()

                conn.Open()

                Dim sql As String =
                    "INSERT INTO Supplier " &
                    "(NamaSupplier, Alamat, Telepon)" &
                    "VALUES ($nama, $alamat, $telepon)"

                Using cmd As New SqliteCommand(sql, conn)

                    cmd.Parameters.AddWithValue(
                        "$nama", txtNamaSupplier.Text.Trim()
                    )

                    cmd.Parameters.AddWithValue(
                        "$alamat", txtAlamat.Text.Trim()
                    )

                    cmd.Parameters.AddWithValue(
                        "$telepon", txtTelepon.Text.Trim()
                    )

                    cmd.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show("Supplier berhasil ditambahkan!")

            TampilSupplier()
            ResetForm()

        Catch ex As Exception

            MessageBox.Show("Gagal menyimpan supplier: " & ex.Message)

        End Try

    End Sub

    ' ==================================
    ' 5. MENGHAPUS SUPPLIER
    ' ==================================
    Private Sub btnHapus_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnHapus.Click

        If selectedId = 0 Then

            MessageBox.Show("Pilih supplier yang ingin dihapus!")
            Return

        End If

        Dim konfirmasi As DialogResult =
            MessageBox.Show(
                "Apakah kamu yakin ingin menghapus supplier ini?",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

        If konfirmasi <> DialogResult.Yes Then Return

        Try

            Using conn = GetConnection()

                conn.Open()

                Dim sql As String =
                    "DELETE FROM Supplier WHERE IdSupplier = $id"

                Using cmd As New SqliteCommand(sql, conn)

                    cmd.Parameters.AddWithValue("$id", selectedId)

                    cmd.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show("Supplier berhasil dihapus!")

            TampilSupplier()
            ResetForm()

        Catch ex As SqliteException When ex.SqliteErrorCode = 19

            MessageBox.Show(
                "Supplier tidak dapat dihapus karena sudah digunakan dalam transaksi pembelian."
            )

        Catch ex As Exception

            MessageBox.Show("Gagal menghapus supplier: " & ex.Message)

        End Try

    End Sub

    Private Sub btnReset_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnReset.Click

        ResetForm()

    End Sub

    ' ==================================
    ' 7. PENCARIAN SUPPLIER
    ' ==================================

    Private Sub txtCari_TextChanged(
        sender As Object,
        e As EventArgs
    ) Handles txtCari.TextChanged

        Try

            Using conn = GetConnection()

                conn.Open()

                Dim sql As String =
                    "SELECT IdSupplier, NamaSupplier, Alamat, Telepon " &
                    "FROM Supplier " &
                    "WHERE NamaSupplier LIKE $cari " &
                    "OR Alamat LIKE $cari " &
                    "OR Telepon LIKE $cari " &
                    "ORDER BY IdSupplier DESC"

                Using cmd As New SqliteCommand(sql, conn)

                    cmd.Parameters.AddWithValue(
                        "$cari",
                        "%" & txtCari.Text.Trim() & "%"
                    )

                    Using reader = cmd.ExecuteReader()

                        Dim dt As New DataTable()
                        dt.Load(reader)

                        dgvSupplier.DataSource = dt

                    End Using

                End Using

            End Using

        Catch ex As Exception

            MessageBox.Show("Pencarian gagal: " & ex.Message)

        End Try

    End Sub

    ' ==================================
    ' 6. RESET FORM
    ' ==================================
    Private Sub ResetForm()
        selectedId = 0

        txtNamaSupplier.Clear()
        txtAlamat.Clear()
        txtTelepon.Clear()

        txtNamaSupplier.Focus()

    End Sub

    ' ==================================
    ' 8. LOAD FORM
    ' ==================================

    Private Sub FormSupplier_Load(
        sender As Object,
        e As EventArgs
     ) Handles MyBase.Load

        dgvSupplier.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect

        dgvSupplier.MultiSelect = False
        dgvSupplier.ReadOnly = True
        dgvSupplier.AllowUserToAddRows = False

        dgvSupplier.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill

        TampilSupplier()

    End Sub

End Class