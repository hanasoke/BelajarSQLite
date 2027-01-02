Public Class Form1
    Private Sub Cek_Koneksi_Click(
        sender As Object,
        e As EventArgs
    ) Handles Cek_Koneksi.Click
        Try

            BukaKoneksi()

            MessageBox.Show(
                "Koneksi SQLite Berhasil!",
                "Informasi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )

            TutupKoneksi()

        Catch ex As Exception

            MessageBox.Show(
                "Koneksi Gagal: " & ex.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

        End Try

    End Sub

    Private Sub Form1_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        'Try

        '    Database.InitializeDatabase()

        '    MessageBox.Show(
        '        "Database dan tabel berhasil dibuat!",
        '        "Informasi",
        '        MessageBoxButtons.OK,
        '        MessageBoxIcon.Information
        '    )

        'Catch ex As Exception

        '    MessageBox.Show(
        '        ex.Message,
        '        "Database Error",
        '        MessageBoxButtons.OK,
        '        MessageBoxIcon.Error
        '    )

        'End Try

    End Sub

    Private Sub Button1_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnBarang.Click
        Dim form As New FormBarang()
        form.ShowDialog()
    End Sub

    Private Sub btnSupplier_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnSupplier.Click

        Dim form As New FormSupplier()
        form.ShowDialog()

    End Sub

    Private Sub btnPembelian_Click(
        sender As Object, e As EventArgs
    ) Handles btnPembelian.Click

        Dim form As New FormPembelian

        form.ShowDialog()

    End Sub

    Private Sub btnRiwayatPembelian_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnRiwayatPembelian.Click

        Dim form As New FormRiwayatPembelian()

        form.ShowDialog()

    End Sub

    Private Sub btnPakaiBarang_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnPakaiBarang.Click

        Dim form As New FormPemakaianBarang()

        form.ShowDialog()

    End Sub

    Private Sub btnRiwayatPakaiBarang_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnRiwayatPakaiBarang.Click

        Dim form As New FormRiwayatPemakaian()

        form.ShowDialog()

    End Sub

    Private Sub btnJualBarang_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnJualBarang.Click

        Dim form As New FormPenjualan()

        form.ShowDialog()

    End Sub

    Private Sub btnRiwayatJualBarang_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnRiwayatJualBarang.Click

        Using frm As New FormRiwayatPenjualan()
            frm.ShowDialog()
        End Using

    End Sub
End Class
