<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormPemakaianBarang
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
        dtpTanggal = New DateTimePicker()
        txtKeterangan = New TextBox()
        cmbBarang = New ComboBox()
        txtStok = New TextBox()
        txtJumlah = New TextBox()
        lblTotalItem = New Label()
        btnTambah = New Button()
        btnHapus = New Button()
        btnSimpan = New Button()
        btnReset = New Button()
        dgvDetail = New DataGridView()
        lblTanggal = New Label()
        lblKeterangan = New Label()
        lblBarang = New Label()
        lblStock = New Label()
        lblJumlah = New Label()
        CType(dgvDetail, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dtpTanggal
        ' 
        dtpTanggal.Location = New Point(12, 54)
        dtpTanggal.Name = "dtpTanggal"
        dtpTanggal.Size = New Size(282, 23)
        dtpTanggal.TabIndex = 0
        ' 
        ' txtKeterangan
        ' 
        txtKeterangan.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtKeterangan.Location = New Point(12, 115)
        txtKeterangan.Multiline = True
        txtKeterangan.Name = "txtKeterangan"
        txtKeterangan.Size = New Size(282, 102)
        txtKeterangan.TabIndex = 1
        ' 
        ' cmbBarang
        ' 
        cmbBarang.AllowDrop = True
        cmbBarang.FormattingEnabled = True
        cmbBarang.Location = New Point(330, 54)
        cmbBarang.Name = "cmbBarang"
        cmbBarang.Size = New Size(282, 23)
        cmbBarang.TabIndex = 2
        ' 
        ' txtStok
        ' 
        txtStok.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtStok.Location = New Point(331, 110)
        txtStok.Multiline = True
        txtStok.Name = "txtStok"
        txtStok.Size = New Size(121, 30)
        txtStok.TabIndex = 3
        ' 
        ' txtJumlah
        ' 
        txtJumlah.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtJumlah.Location = New Point(458, 110)
        txtJumlah.Multiline = True
        txtJumlah.Name = "txtJumlah"
        txtJumlah.Size = New Size(153, 30)
        txtJumlah.TabIndex = 4
        ' 
        ' lblTotalItem
        ' 
        lblTotalItem.AutoSize = True
        lblTotalItem.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblTotalItem.Location = New Point(382, 237)
        lblTotalItem.Name = "lblTotalItem"
        lblTotalItem.Size = New Size(229, 25)
        lblTotalItem.TabIndex = 5
        lblTotalItem.Text = "Total Barang yang dipakai"
        ' 
        ' btnTambah
        ' 
        btnTambah.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnTambah.Location = New Point(331, 194)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(280, 36)
        btnTambah.TabIndex = 6
        btnTambah.Text = "Tambah barang"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' btnHapus
        ' 
        btnHapus.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnHapus.Location = New Point(470, 152)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(141, 36)
        btnHapus.TabIndex = 7
        btnHapus.Text = "Hapus barang"
        btnHapus.UseVisualStyleBackColor = True
        ' 
        ' btnSimpan
        ' 
        btnSimpan.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnSimpan.Location = New Point(12, 223)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(282, 36)
        btnSimpan.TabIndex = 8
        btnSimpan.Text = "Simpan Barang"
        btnSimpan.UseVisualStyleBackColor = True
        ' 
        ' btnReset
        ' 
        btnReset.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnReset.Location = New Point(331, 152)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(133, 36)
        btnReset.TabIndex = 9
        btnReset.Text = "Reset Form"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' dgvDetail
        ' 
        dgvDetail.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvDetail.Location = New Point(12, 271)
        dgvDetail.Name = "dgvDetail"
        dgvDetail.Size = New Size(600, 170)
        dgvDetail.TabIndex = 10
        ' 
        ' lblTanggal
        ' 
        lblTanggal.AutoSize = True
        lblTanggal.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblTanggal.Location = New Point(12, 30)
        lblTanggal.Name = "lblTanggal"
        lblTanggal.Size = New Size(142, 21)
        lblTanggal.TabIndex = 11
        lblTanggal.Text = "Tanggal Pemakaian"
        ' 
        ' lblKeterangan
        ' 
        lblKeterangan.AutoSize = True
        lblKeterangan.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblKeterangan.Location = New Point(12, 86)
        lblKeterangan.Name = "lblKeterangan"
        lblKeterangan.Size = New Size(159, 21)
        lblKeterangan.TabIndex = 12
        lblKeterangan.Text = "Keperluan Pemakaian"
        ' 
        ' lblBarang
        ' 
        lblBarang.AutoSize = True
        lblBarang.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblBarang.Location = New Point(330, 30)
        lblBarang.Name = "lblBarang"
        lblBarang.Size = New Size(110, 21)
        lblBarang.TabIndex = 13
        lblBarang.Text = "Pilihan Barang"
        ' 
        ' lblStock
        ' 
        lblStock.AutoSize = True
        lblStock.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblStock.Location = New Point(331, 86)
        lblStock.Name = "lblStock"
        lblStock.Size = New Size(99, 21)
        lblStock.TabIndex = 14
        lblStock.Text = "Stok tersedia"
        ' 
        ' lblJumlah
        ' 
        lblJumlah.AutoSize = True
        lblJumlah.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblJumlah.Location = New Point(460, 86)
        lblJumlah.Name = "lblJumlah"
        lblJumlah.Size = New Size(152, 21)
        lblJumlah.TabIndex = 15
        lblJumlah.Text = "Jumlah yang dipakai"
        ' 
        ' FormPemakaianBarang
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(627, 681)
        Controls.Add(lblJumlah)
        Controls.Add(lblStock)
        Controls.Add(lblBarang)
        Controls.Add(lblKeterangan)
        Controls.Add(lblTanggal)
        Controls.Add(dgvDetail)
        Controls.Add(btnReset)
        Controls.Add(btnSimpan)
        Controls.Add(btnHapus)
        Controls.Add(btnTambah)
        Controls.Add(lblTotalItem)
        Controls.Add(txtJumlah)
        Controls.Add(txtStok)
        Controls.Add(cmbBarang)
        Controls.Add(txtKeterangan)
        Controls.Add(dtpTanggal)
        Name = "FormPemakaianBarang"
        Text = "Form Pemakaian Barang"
        CType(dgvDetail, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dtpTanggal As DateTimePicker
    Friend WithEvents txtKeterangan As TextBox
    Friend WithEvents cmbBarang As ComboBox
    Friend WithEvents txtStok As TextBox
    Friend WithEvents txtJumlah As TextBox
    Friend WithEvents lblTotalItem As Label
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnSimpan As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents dgvDetail As DataGridView
    Friend WithEvents lblTanggal As Label
    Friend WithEvents lblKeterangan As Label
    Friend WithEvents lblBarang As Label
    Friend WithEvents lblStock As Label
    Friend WithEvents lblJumlah As Label
End Class
