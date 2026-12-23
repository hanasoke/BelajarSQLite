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
        DateTimePicker1 = New DateTimePicker()
        txtKeterangan = New TextBox()
        ComboBox1 = New ComboBox()
        txtStok = New TextBox()
        txtJumlah = New TextBox()
        Label1 = New Label()
        btnTambah = New Button()
        btnHapus = New Button()
        btnSimpan = New Button()
        btnReset = New Button()
        dgvDetail = New DataGridView()
        CType(dgvDetail, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.Location = New Point(80, 27)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(222, 23)
        DateTimePicker1.TabIndex = 0
        ' 
        ' txtKeterangan
        ' 
        txtKeterangan.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtKeterangan.Location = New Point(35, 74)
        txtKeterangan.Multiline = True
        txtKeterangan.Name = "txtKeterangan"
        txtKeterangan.Size = New Size(339, 73)
        txtKeterangan.TabIndex = 1
        ' 
        ' ComboBox1
        ' 
        ComboBox1.AllowDrop = True
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(35, 167)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(222, 23)
        ComboBox1.TabIndex = 2
        ' 
        ' txtStok
        ' 
        txtStok.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtStok.Location = New Point(308, 25)
        txtStok.Multiline = True
        txtStok.Name = "txtStok"
        txtStok.Size = New Size(100, 30)
        txtStok.TabIndex = 3
        ' 
        ' txtJumlah
        ' 
        txtJumlah.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtJumlah.Location = New Point(308, 160)
        txtJumlah.Multiline = True
        txtJumlah.Name = "txtJumlah"
        txtJumlah.Size = New Size(100, 30)
        txtJumlah.TabIndex = 4
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(57, 215)
        Label1.Name = "Label1"
        Label1.Size = New Size(187, 21)
        Label1.TabIndex = 5
        Label1.Text = "Total Barang yang dipakai"
        ' 
        ' btnTambah
        ' 
        btnTambah.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnTambah.Location = New Point(421, 68)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(154, 36)
        btnTambah.TabIndex = 6
        btnTambah.Text = "Tambah barang"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' btnHapus
        ' 
        btnHapus.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnHapus.Location = New Point(421, 110)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(154, 36)
        btnHapus.TabIndex = 7
        btnHapus.Text = "Hapus barang"
        btnHapus.UseVisualStyleBackColor = True
        ' 
        ' btnSimpan
        ' 
        btnSimpan.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnSimpan.Location = New Point(261, 206)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(154, 36)
        btnSimpan.TabIndex = 8
        btnSimpan.Text = "Simpan Barang"
        btnSimpan.UseVisualStyleBackColor = True
        ' 
        ' btnReset
        ' 
        btnReset.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnReset.Location = New Point(421, 194)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(154, 36)
        btnReset.TabIndex = 9
        btnReset.Text = "Reset Form"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' dgvDetail
        ' 
        dgvDetail.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvDetail.Location = New Point(12, 268)
        dgvDetail.Name = "dgvDetail"
        dgvDetail.Size = New Size(597, 170)
        dgvDetail.TabIndex = 10
        ' 
        ' FormPemakaianBarang
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(621, 450)
        Controls.Add(dgvDetail)
        Controls.Add(btnReset)
        Controls.Add(btnSimpan)
        Controls.Add(btnHapus)
        Controls.Add(btnTambah)
        Controls.Add(Label1)
        Controls.Add(txtJumlah)
        Controls.Add(txtStok)
        Controls.Add(ComboBox1)
        Controls.Add(txtKeterangan)
        Controls.Add(DateTimePicker1)
        Name = "FormPemakaianBarang"
        Text = "Form Pemakaian Barang"
        CType(dgvDetail, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents txtKeterangan As TextBox
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents txtStok As TextBox
    Friend WithEvents txtJumlah As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnSimpan As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents dgvDetail As DataGridView
End Class
