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
        dtpTanggal.Location = New Point(304, 63)
        dtpTanggal.Name = "dtpTanggal"
        dtpTanggal.Size = New Size(200, 23)
        dtpTanggal.TabIndex = 1
        ' 
        ' txtPelanggan
        ' 
        txtPelanggan.Location = New Point(304, 92)
        txtPelanggan.Multiline = True
        txtPelanggan.Name = "txtPelanggan"
        txtPelanggan.Size = New Size(200, 23)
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
        Label4.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(12, 135)
        Label4.Name = "Label4"
        Label4.Size = New Size(156, 21)
        Label4.TabIndex = 5
        Label4.Text = "Barang yang Dijual"
        ' 
        ' c
        ' 
        c.Location = New Point(394, 186)
        c.Name = "c"
        c.Size = New Size(110, 32)
        c.TabIndex = 6
        c.Text = "Tambah Barang"
        c.UseVisualStyleBackColor = True
        ' 
        ' btnHapusDetail
        ' 
        btnHapusDetail.Location = New Point(394, 135)
        btnHapusDetail.Name = "btnHapusDetail"
        btnHapusDetail.Size = New Size(110, 32)
        btnHapusDetail.TabIndex = 7
        btnHapusDetail.Text = "Hapus Barang"
        btnHapusDetail.UseVisualStyleBackColor = True
        ' 
        ' btnSimpan
        ' 
        btnSimpan.Location = New Point(394, 247)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(110, 32)
        btnSimpan.TabIndex = 8
        btnSimpan.Text = "Simpan Penjualan"
        btnSimpan.UseVisualStyleBackColor = True
        ' 
        ' btnReser
        ' 
        btnReser.Location = New Point(394, 303)
        btnReser.Name = "btnReser"
        btnReser.Size = New Size(110, 32)
        btnReser.TabIndex = 9
        btnReser.Text = "Reset"
        btnReser.UseVisualStyleBackColor = True
        ' 
        ' dgvDetail
        ' 
        dgvDetail.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvDetail.Location = New Point(12, 170)
        dgvDetail.Name = "dgvDetail"
        dgvDetail.Size = New Size(362, 268)
        dgvDetail.TabIndex = 10
        ' 
        ' FormPenjualan
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(520, 450)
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
End Class
