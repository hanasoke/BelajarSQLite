<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormPembelian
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
        cmbSupplier = New ComboBox()
        cmbBarang = New ComboBox()
        dtpTanggal = New DateTimePicker()
        txtJumlah = New TextBox()
        txtHarga = New TextBox()
        btnTambah = New Button()
        btnHapusDetail = New Button()
        lblTotal = New Label()
        btnSimpan = New Button()
        btnReset = New Button()
        DataGridView1 = New DataGridView()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' cmbSupplier
        ' 
        cmbSupplier.FormattingEnabled = True
        cmbSupplier.Location = New Point(22, 19)
        cmbSupplier.Name = "cmbSupplier"
        cmbSupplier.Size = New Size(175, 21)
        cmbSupplier.TabIndex = 0
        ' 
        ' cmbBarang
        ' 
        cmbBarang.FormattingEnabled = True
        cmbBarang.Location = New Point(22, 97)
        cmbBarang.Name = "cmbBarang"
        cmbBarang.Size = New Size(175, 21)
        cmbBarang.TabIndex = 1
        ' 
        ' dtpTanggal
        ' 
        dtpTanggal.Location = New Point(22, 58)
        dtpTanggal.Name = "dtpTanggal"
        dtpTanggal.Size = New Size(175, 20)
        dtpTanggal.TabIndex = 2
        ' 
        ' txtJumlah
        ' 
        txtJumlah.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtJumlah.Location = New Point(22, 131)
        txtJumlah.Multiline = True
        txtJumlah.Name = "txtJumlah"
        txtJumlah.Size = New Size(175, 23)
        txtJumlah.TabIndex = 3
        ' 
        ' txtHarga
        ' 
        txtHarga.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtHarga.Location = New Point(22, 170)
        txtHarga.Multiline = True
        txtHarga.Name = "txtHarga"
        txtHarga.Size = New Size(175, 23)
        txtHarga.TabIndex = 4
        ' 
        ' btnTambah
        ' 
        btnTambah.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnTambah.Location = New Point(229, 19)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(161, 34)
        btnTambah.TabIndex = 5
        btnTambah.Text = "Tambah Barang"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' btnHapusDetail
        ' 
        btnHapusDetail.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnHapusDetail.Location = New Point(229, 59)
        btnHapusDetail.Name = "btnHapusDetail"
        btnHapusDetail.Size = New Size(112, 34)
        btnHapusDetail.TabIndex = 6
        btnHapusDetail.Text = "Hapus Detail"
        btnHapusDetail.UseVisualStyleBackColor = True
        ' 
        ' lblTotal
        ' 
        lblTotal.AutoSize = True
        lblTotal.Font = New Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblTotal.Location = New Point(229, 171)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(51, 23)
        lblTotal.TabIndex = 7
        lblTotal.Text = "Total"
        ' 
        ' btnSimpan
        ' 
        btnSimpan.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSimpan.Location = New Point(229, 131)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(161, 34)
        btnSimpan.TabIndex = 8
        btnSimpan.Text = "Simpan Pembelian"
        btnSimpan.UseVisualStyleBackColor = True
        ' 
        ' btnReset
        ' 
        btnReset.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnReset.Location = New Point(396, 52)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(63, 34)
        btnReset.TabIndex = 9
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(12, 212)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.Size = New Size(662, 309)
        DataGridView1.TabIndex = 10
        ' 
        ' FormPembelian
        ' 
        AutoScaleDimensions = New SizeF(6F, 13F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(686, 533)
        Controls.Add(DataGridView1)
        Controls.Add(btnReset)
        Controls.Add(btnSimpan)
        Controls.Add(lblTotal)
        Controls.Add(btnHapusDetail)
        Controls.Add(btnTambah)
        Controls.Add(txtHarga)
        Controls.Add(txtJumlah)
        Controls.Add(dtpTanggal)
        Controls.Add(cmbBarang)
        Controls.Add(cmbSupplier)
        Font = New Font("Microsoft Sans Serif", 8.25F)
        Name = "FormPembelian"
        Text = "FormPembelian"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents cmbSupplier As ComboBox
    Friend WithEvents cmbBarang As ComboBox
    Friend WithEvents dtpTanggal As DateTimePicker
    Friend WithEvents txtJumlah As TextBox
    Friend WithEvents txtHarga As TextBox
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnHapusDetail As Button
    Friend WithEvents lblTotal As Label
    Friend WithEvents btnSimpan As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents DataGridView1 As DataGridView
End Class
