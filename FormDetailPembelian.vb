Imports Microsoft.Data.Sqlite
Imports System.Data
Imports System.Globalization

Public Class FormDetailPembelian

    Private ReadOnly idPembelian As Integer

    Private ReadOnly rupiahCulture As CultureInfo =
        CultureInfo.GetCultureInfo("id-ID")

    ' =====================================
    ' CONSTRUCTOR
    ' =====================================
    Public Sub New(id As Integer)

        InitializeComponent()

        idPembelian = id

    End Sub

    ' =====================================
    ' FORM LOAD
    ' =====================================
    Private Sub FormDetailPembelian_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        TampilHeader()
        TampilDetail()

    End Sub

    ' =====================================
    ' MENAMPILKAN HEADER TRANSAKSI
    ' =====================================
    Private Sub TampilHeader()

        Try

            Using conn = GetConnection()

                conn.Open()

                Dim sql As String =
                    "SELECT p.IdPembelian," &
                    "p.TanggalPembelian, " &
                    "s.NamaSupplier, " &
                    "p.Total " &
                    "FROM Pembelian p " &
                    "INNER JOIN Supplier s " &
                    "ON p.IdSupplier = s.IdSupplier " &
                    "WHERE p.IdPembelian = $id"

                Using cmd As New SqliteCommand(sql, conn)

                    cmd.Parameters.AddWithValue(
                        "$id", idPembelian
                    )

                    Dim dt As New DataTable()

                    Using reader = cmd.ExecuteReader()

                        If reader.Read() Then

                            lblNomor.Text =
                                "Nomor Transaksi: " &
                                reader("idPembelian").ToString()

                            lblTanggal.Text =
                                "Tanggal: " &
                                reader("TanggalPembelian").ToString()

                            lblSupplier.Text =
                                "Supplier: " &
                                reader("NamaSupplier").ToString()

                            Dim total As Decimal =
                                Convert.ToDecimal(reader("Total"))

                            lblTotal.Text =
                                "Total: " &
                                total.ToString("C0", rupiahCulture)

                        Else

                            MessageBox.Show(
                                "Transaksi tidak ditemukan!"
                            )

                        End If

                    End Using

                    dgvDetail.DataSource = dt

                End Using

            End Using

            AturGrid()

        Catch ex As Exception

            MessageBox.Show(
                "Gagal menampilkan detail pembelian: " &
                ex.Message
            )

        End Try

    End Sub

    ' =====================================
    ' MENAMPILKAN DETAIL BARANG
    ' =====================================
    Private Sub TampilDetail()
        Try
            Using conn = GetConnection()

                conn.Open()

                Dim sql As String =
                    "SELECT b.KodeBarang, " &
                    "b.NamaBarang, " &
                    "d.Jumlah, " &
                    "d.Harga, " &
                    "d.Subtotal " &
                    "FROM DetailPembelian d " &
                    "INNER JOIN Barang b " &
                    "ON d.IdBarang = b.IdBarang " &
                    "WHERE d.IdPembelian = $id " &
                    "ORDER BY d.IdDetail"

                Using cmd As New SqliteCommand(sql, conn)

                    cmd.Parameters.AddWithValue(
                        "$id", idPembelian
                    )

                    Dim dt As New DataTable()

                    Using reader = cmd.ExecuteReader()

                        dt.Load(reader)

                    End Using

                    dgvDetail.DataSource = dt

                End Using

            End Using

            AturGrid()

        Catch ex As Exception

            MessageBox.Show(
                "Gagal menampilkan detail pembelian: " &
                ex.Message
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
            .SelectionMode =
                DataGridViewSelectionMode.FullRowSelect

            .MultiSelect = False

            .AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill

            .RowHeadersVisible = False

        End With

        If dgvDetail.Columns.Count > 0 Then

            dgvDetail.Columns("KodeBarang").HeaderText =
                "Kode Barang"

            dgvDetail.Columns("NamaBarang").HeaderText =
                "Nama Barang"

            dgvDetail.Columns("Jumlah").HeaderText =
                "Jumlah"

            dgvDetail.Columns("Harga").HeaderText =
                "Harga"

            dgvDetail.Columns("Subtotal").HeaderText =
                "Subtotal"

            For Each namaKolom As String In
                    {"Harga", "Subtotal"}
                dgvDetail.Columns(namaKolom).DefaultCellStyle.Format =
                    "C0"

                dgvDetail.Columns(namaKolom).DefaultCellStyle.FormatProvider =
                    rupiahCulture

                dgvDetail.Columns(namaKolom).DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight

            Next

        End If

    End Sub

    Private Sub btnTutup_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnTutup.Click
        Me.Close()
    End Sub

    Private Sub dgvDetail_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDetail.CellContentClick

    End Sub
End Class