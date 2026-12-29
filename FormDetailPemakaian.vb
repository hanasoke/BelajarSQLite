Imports Microsoft.Data.Sqlite
Imports System.Data
Public Class FormDetailPemakaian

    Private ReadOnly idPemakaian As Integer

    ' =====================================
    ' CONSTRUCTOR
    ' =====================================
    Public Sub New()

        InitializeComponent()

    End Sub

    Public Sub New(id As Integer)

        Me.New()

        idPemakaian = id

    End Sub

    ' =====================================
    ' FORM LOAD
    ' =====================================
    Private Sub FormDetailPemakaian_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        TampilHeader()


    End Sub

    ' =====================================
    ' MENAMPILKAN HEADER
    ' =====================================
    Private Sub TampilHeader()

        Try

            Using conn = GetConnection()

                conn.Open()

                Dim sql As String =
                    "SELECT IdPemakaian, " &
                    "TanggalPemakaian, " &
                    "Keterangan, " &
                    "TotalItem " &
                    "FROM Pemakaian " &
                    "WHERE IdPemakaian = $id"

                Using cmd As New SqliteCommand(sql, conn)

                    cmd.Parameters.AddWithValue(
                        "$id", idPemakaian
                    )

                    Using reader = cmd.ExecuteReader()

                        If reader.Read() Then

                            lblNomor.Text =
                                "Nomor Pemakaian: " &
                                reader("IdPemakaian").ToString()

                            lblTanggal.Text =
                                "Tanggal: " &
                                reader("TanggalPemakaian").ToString()

                            lblKeterangan.Text =
                                "Keterangan: " &
                                If(
                                    IsDBNull(reader("keterangan")),
                                    "-",
                                    reader("Keterangan").ToString()
                                )

                            lblTotalItem.Text =
                                "Total Barang Dipakai: " &
                                reader("TotalItem").ToString()

                        Else

                            MessageBox.Show(
                                "Data pemakaian tidak ditemukan!"
                            )

                            Me.Close()

                        End If

                    End Using

                End Using

            End Using

        Catch ex As Exception

            MessageBox.Show(
                "Gagal mengambil data pemakaian: " &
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
                    "d.Jumlah " &
                    "FROM DetailPemakaian d " &
                    "INNER JOIN Barang b " &
                    "ON d.IdBarang = b.IdBarang " &
                    "WHERE d.IdPemakaian = $id " &
                    "ORDER BY d.IdDetail"

                Using cmd As New SqliteCommand(sql, conn)

                    cmd.Parameters.AddWithValue(
                        "$id", idPemakaian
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

        End Try


    End Sub

    Private Sub dgvDetail_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDetail.CellContentClick

    End Sub
End Class