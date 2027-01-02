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
        btnTambah = New Button()
        btnHapusDetail = New Button()
        btnSimpan = New Button()
        btnReset = New Button()
        dgvDetail = New DataGridView()
        txtJumlah = New TextBox()
        txtStok = New TextBox()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        txtHarga = New TextBox()
        lblTotal = New Label()
        Label9 = New Label()
        Label10 = New Label()
        cmbBarang = New ComboBox()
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
        dtpTanggal.Size = New Size(298, 23)
        dtpTanggal.TabIndex = 1
        ' 
        ' txtPelanggan
        ' 
        txtPelanggan.Location = New Point(174, 92)
        txtPelanggan.Multiline = True
        txtPelanggan.Name = "txtPelanggan"
        txtPelanggan.Size = New Size(298, 23)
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
        Label4.Location = New Point(21, 275)
        Label4.Name = "Label4"
        Label4.Size = New Size(181, 25)
        Label4.TabIndex = 5
        Label4.Text = "Barang yang Dijual"
        ' 
        ' btnTambah
        ' 
        btnTambah.Location = New Point(21, 192)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(451, 32)
        btnTambah.TabIndex = 6
        btnTambah.Text = "Tambah Barang"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' btnHapusDetail
        ' 
        btnHapusDetail.Location = New Point(356, 275)
        btnHapusDetail.Name = "btnHapusDetail"
        btnHapusDetail.Size = New Size(116, 32)
        btnHapusDetail.TabIndex = 7
        btnHapusDetail.Text = "Hapus Barang"
        btnHapusDetail.UseVisualStyleBackColor = True
        ' 
        ' btnSimpan
        ' 
        btnSimpan.Location = New Point(256, 230)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(216, 32)
        btnSimpan.TabIndex = 8
        btnSimpan.Text = "Simpan Penjualan"
        btnSimpan.UseVisualStyleBackColor = True
        ' 
        ' btnReset
        ' 
        btnReset.Location = New Point(21, 230)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(209, 32)
        btnReset.TabIndex = 9
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' dgvDetail
        ' 
        dgvDetail.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvDetail.Location = New Point(21, 311)
        dgvDetail.Name = "dgvDetail"
        dgvDetail.Size = New Size(451, 203)
        dgvDetail.TabIndex = 10
        ' 
        ' txtJumlah
        ' 
        txtJumlah.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtJumlah.Location = New Point(87, 162)
        txtJumlah.Multiline = True
        txtJumlah.Name = "txtJumlah"
        txtJumlah.Size = New Size(92, 25)
        txtJumlah.TabIndex = 11
        ' 
        ' txtStok
        ' 
        txtStok.Font = New Font("Microsoft Sans Serif", 8.25F)
        txtStok.Location = New Point(231, 161)
        txtStok.Multiline = True
        txtStok.Name = "txtStok"
        txtStok.Size = New Size(61, 25)
        txtStok.TabIndex = 12
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(21, 162)
        Label5.Name = "Label5"
        Label5.Size = New Size(60, 21)
        Label5.TabIndex = 13
        Label5.Text = "Jumlah"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(185, 165)
        Label6.Name = "Label6"
        Label6.Size = New Size(40, 21)
        Label6.TabIndex = 14
        Label6.Text = "Stok"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(298, 164)
        Label7.Name = "Label7"
        Label7.Size = New Size(52, 21)
        Label7.TabIndex = 15
        Label7.Text = "Harga"
        ' 
        ' txtHarga
        ' 
        txtHarga.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtHarga.Location = New Point(356, 162)
        txtHarga.Multiline = True
        txtHarga.Name = "txtHarga"
        txtHarga.Size = New Size(116, 25)
        txtHarga.TabIndex = 16
        ' 
        ' lblTotal
        ' 
        lblTotal.AutoSize = True
        lblTotal.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblTotal.Location = New Point(356, 532)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(59, 21)
        lblTotal.TabIndex = 17
        lblTotal.Text = "lblTotal"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(21, 532)
        Label9.Name = "Label9"
        Label9.Size = New Size(117, 21)
        Label9.TabIndex = 18
        Label9.Text = "Total Penjualan"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(21, 125)
        Label10.Name = "Label10"
        Label10.Size = New Size(93, 21)
        Label10.TabIndex = 19
        Label10.Text = "Pilih Barang"
        ' 
        ' cmbBarang
        ' 
        cmbBarang.FormattingEnabled = True
        cmbBarang.Location = New Point(174, 125)
        cmbBarang.Name = "cmbBarang"
        cmbBarang.Size = New Size(298, 23)
        cmbBarang.TabIndex = 20
        ' 
        ' FormPenjualan
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(497, 569)
        Controls.Add(cmbBarang)
        Controls.Add(Label10)
        Controls.Add(Label9)
        Controls.Add(lblTotal)
        Controls.Add(txtHarga)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(txtStok)
        Controls.Add(txtJumlah)
        Controls.Add(dgvDetail)
        Controls.Add(btnReset)
        Controls.Add(btnSimpan)
        Controls.Add(btnHapusDetail)
        Controls.Add(btnTambah)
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
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnHapusDetail As Button
    Friend WithEvents btnSimpan As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents dgvDetail As DataGridView
    Friend WithEvents txtJumlah As TextBox
    Friend WithEvents txtStok As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents txtHarga As TextBox
    Friend WithEvents lblTotal As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents cmbBarang As ComboBox
End Class
