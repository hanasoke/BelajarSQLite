<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormPenjualan
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Label1 = New Label()
        dtpTanggal = New DateTimePicker()
        txtPelanggan = New TextBox()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        c = New Button()
        btnHapusDetail = New Button()
        btnSimpan = New Button()
        btnReser = New Button()
        dgvDetail = New DataGridView()
        txtJumlah = New TextBox()
        txtStok = New TextBox()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        TextBox1 = New TextBox()
        Label8 = New Label()
        Label9 = New Label()
        CType(dgvDetail, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(12, 21)
        Label1.Name = "Label1"
        Label1.Size = New Size(178, 25)
        Label1.TabIndex = 0
        Label1.Text = "FORM PENJUALAN"
        ' 
        ' dtpTanggal
        ' 
        dtpTanggal.Location = New Point(174, 63)
        dtpTanggal.Name = "dtpTanggal"
        dtpTanggal.Size = New Size(212, 23)
        dtpTanggal.TabIndex = 1
        ' 
        ' txtPelanggan
        ' 
        txtPelanggan.Location = New Point(174, 92)
        txtPelanggan.Multiline = True
        txtPelanggan.Name = "txtPelanggan"
        txtPelanggan.Size = New Size(212, 23)
        txtPelanggan.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(21, 63)
        Label2.Name = "Label2"
        Label2.Size = New Size(134, 21)
        Label2.TabIndex = 3
        Label2.Text = "Tanggal Penjualan"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(21, 94)
        Label3.Name = "Label3"
        Label3.Size = New Size(128, 21)
        Label3.TabIndex = 4
        Label3.Text = "Nama Pelanggan"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(21, 244)
        Label4.Name = "Label4"
        Label4.Size = New Size(181, 25)
        Label4.TabIndex = 5
        Label4.Text = "Barang yang Dijual"
        ' 
        ' c
        ' 
        c.Location = New Point(21, 161)
        c.Name = "c"
        c.Size = New Size(365, 32)
        c.TabIndex = 6
        c.Text = "Tambah Barang"
        c.UseVisualStyleBackColor = True
        ' 
        ' btnHapusDetail
        ' 
        btnHapusDetail.Location = New Point(286, 237)
        btnHapusDetail.Name = "btnHapusDetail"
        btnHapusDetail.Size = New Size(98, 32)
        btnHapusDetail.TabIndex = 7
        btnHapusDetail.Text = "Hapus Barang"
        btnHapusDetail.UseVisualStyleBackColor = True
        ' 
        ' btnSimpan
        ' 
        btnSimpan.Location = New Point(236, 199)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(148, 32)
        btnSimpan.TabIndex = 8
        btnSimpan.Text = "Simpan Penjualan"
        btnSimpan.UseVisualStyleBackColor = True
        ' 
        ' btnReser
        ' 
        btnReser.Location = New Point(21, 199)
        btnReser.Name = "btnReser"
        btnReser.Size = New Size(209, 32)
        btnReser.TabIndex = 9
        btnReser.Text = "Reset"
        btnReser.UseVisualStyleBackColor = True
        ' 
        ' dgvDetail
        ' 
        dgvDetail.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvDetail.Location = New Point(21, 280)
        dgvDetail.Name = "dgvDetail"
        dgvDetail.Size = New Size(365, 203)
        dgvDetail.TabIndex = 10
        ' 
        ' txtJumlah
        ' 
        txtJumlah.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtJumlah.Location = New Point(84, 130)
        txtJumlah.Multiline = True
        txtJumlah.Name = "txtJumlah"
        txtJumlah.Size = New Size(47, 25)
        txtJumlah.TabIndex = 11
        ' 
        ' txtStok
        ' 
        txtStok.Font = New Font("Microsoft Sans Serif", 8.25F)
        txtStok.Location = New Point(183, 130)
        txtStok.Multiline = True
        txtStok.Name = "txtStok"
        txtStok.Size = New Size(47, 25)
        txtStok.TabIndex = 12
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(21, 131)
        Label5.Name = "Label5"
        Label5.Size = New Size(60, 21)
        Label5.TabIndex = 13
        Label5.Text = "Jumlah"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(140, 131)
        Label6.Name = "Label6"
        Label6.Size = New Size(40, 21)
        Label6.TabIndex = 14
        Label6.Text = "Stok"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(235, 133)
        Label7.Name = "Label7"
        Label7.Size = New Size(52, 21)
        Label7.TabIndex = 15
        Label7.Text = "Harga"
        ' 
        ' TextBox1
        ' 
        TextBox1.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TextBox1.Location = New Point(286, 130)
        TextBox1.Multiline = True
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(100, 25)
        TextBox1.TabIndex = 16
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(325, 501)
        Label8.Name = "Label8"
        Label8.Size = New Size(59, 21)
        Label8.TabIndex = 17
        Label8.Text = "lblTotal"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(21, 501)
        Label9.Name = "Label9"
        Label9.Size = New Size(117, 21)
        Label9.TabIndex = 18
        Label9.Text = "Total Penjualan"
        ' 
        ' FormPenjualan
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(416, 558)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(TextBox1)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(txtStok)
        Controls.Add(txtJumlah)
        Controls.Add(dgvDetail)
        Controls.Add(btnReser)
        Controls.Add(btnSimpan)
        Controls.Add(btnHapusDetail)
        Controls.Add(c)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(txtPelanggan)
        Controls.Add(dtpTanggal)
        Controls.Add(Label1)
        Name = "FormPenjualan"
        Text = "FormPenjualan"
        CType(dgvDetail, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents dtpTanggal As DateTimePicker
    Friend WithEvents txtPelanggan As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents c As Button
    Friend WithEvents btnHapusDetail As Button
    Friend WithEvents btnSimpan As Button
    Friend WithEvents btnReser As Button
    Friend WithEvents dgvDetail As DataGridView
    Friend WithEvents txtJumlah As TextBox
    Friend WithEvents txtStok As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
End Class
