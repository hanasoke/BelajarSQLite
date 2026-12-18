<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormSupplier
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
        lblName = New Label()
        txtNamaSupplier = New TextBox()
        lblAlamat = New Label()
        txtAlamat = New TextBox()
        txtTelepon = New TextBox()
        lblTelepon = New Label()
        txtCari = New TextBox()
        lblCari = New Label()
        dgvSupplier = New DataGridView()
        btnSimpan = New Button()
        btnEdit = New Button()
        btnHapus = New Button()
        btnReset = New Button()
        CType(dgvSupplier, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblName
        ' 
        lblName.AutoSize = True
        lblName.Font = New Font("Lucida Sans", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblName.Location = New Point(24, 29)
        lblName.Name = "lblName"
        lblName.Size = New Size(158, 22)
        lblName.TabIndex = 0
        lblName.Text = "Nama Supplier"
        ' 
        ' txtNamaSupplier
        ' 
        txtNamaSupplier.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtNamaSupplier.Location = New Point(180, 23)
        txtNamaSupplier.Multiline = True
        txtNamaSupplier.Name = "txtNamaSupplier"
        txtNamaSupplier.Size = New Size(215, 38)
        txtNamaSupplier.TabIndex = 1
        ' 
        ' lblAlamat
        ' 
        lblAlamat.AutoSize = True
        lblAlamat.Font = New Font("Lucida Sans", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblAlamat.Location = New Point(28, 83)
        lblAlamat.Name = "lblAlamat"
        lblAlamat.Size = New Size(81, 22)
        lblAlamat.TabIndex = 2
        lblAlamat.Text = "Alamat"
        ' 
        ' txtAlamat
        ' 
        txtAlamat.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtAlamat.Location = New Point(180, 77)
        txtAlamat.Multiline = True
        txtAlamat.Name = "txtAlamat"
        txtAlamat.Size = New Size(214, 38)
        txtAlamat.TabIndex = 4
        ' 
        ' txtTelepon
        ' 
        txtTelepon.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtTelepon.Location = New Point(180, 130)
        txtTelepon.Multiline = True
        txtTelepon.Name = "txtTelepon"
        txtTelepon.Size = New Size(214, 38)
        txtTelepon.TabIndex = 5
        ' 
        ' lblTelepon
        ' 
        lblTelepon.AutoSize = True
        lblTelepon.Font = New Font("Lucida Sans", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTelepon.Location = New Point(26, 136)
        lblTelepon.Name = "lblTelepon"
        lblTelepon.Size = New Size(91, 22)
        lblTelepon.TabIndex = 6
        lblTelepon.Text = "Telepon"
        ' 
        ' txtCari
        ' 
        txtCari.Location = New Point(571, 23)
        txtCari.Multiline = True
        txtCari.Name = "txtCari"
        txtCari.Size = New Size(201, 38)
        txtCari.TabIndex = 8
        ' 
        ' lblCari
        ' 
        lblCari.AutoSize = True
        lblCari.Font = New Font("Lucida Sans", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblCari.Location = New Point(429, 29)
        lblCari.Name = "lblCari"
        lblCari.Size = New Size(142, 22)
        lblCari.TabIndex = 9
        lblCari.Text = "Cari Supplier"
        ' 
        ' dgvSupplier
        ' 
        dgvSupplier.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvSupplier.Location = New Point(429, 77)
        dgvSupplier.Name = "dgvSupplier"
        dgvSupplier.Size = New Size(677, 245)
        dgvSupplier.TabIndex = 10
        ' 
        ' btnSimpan
        ' 
        btnSimpan.Font = New Font("Yu Gothic", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnSimpan.Location = New Point(290, 185)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(104, 35)
        btnSimpan.TabIndex = 11
        btnSimpan.Text = "Simpan"
        btnSimpan.UseVisualStyleBackColor = True
        ' 
        ' btnEdit
        ' 
        btnEdit.Font = New Font("Yu Gothic", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnEdit.Location = New Point(180, 185)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(104, 35)
        btnEdit.TabIndex = 12
        btnEdit.Text = "Edit"
        btnEdit.UseVisualStyleBackColor = True
        ' 
        ' btnHapus
        ' 
        btnHapus.Font = New Font("Yu Gothic", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnHapus.Location = New Point(180, 226)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(104, 35)
        btnHapus.TabIndex = 13
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = True
        ' 
        ' btnReset
        ' 
        btnReset.Font = New Font("Yu Gothic", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnReset.Location = New Point(291, 226)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(104, 35)
        btnReset.TabIndex = 14
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' FormSupplier
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1121, 450)
        Controls.Add(btnReset)
        Controls.Add(btnHapus)
        Controls.Add(btnEdit)
        Controls.Add(btnSimpan)
        Controls.Add(dgvSupplier)
        Controls.Add(lblCari)
        Controls.Add(txtCari)
        Controls.Add(lblTelepon)
        Controls.Add(txtTelepon)
        Controls.Add(txtAlamat)
        Controls.Add(lblAlamat)
        Controls.Add(txtNamaSupplier)
        Controls.Add(lblName)
        Name = "FormSupplier"
        Text = "Form Supplier"
        CType(dgvSupplier, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblName As Label
    Friend WithEvents txtNamaSupplier As TextBox
    Friend WithEvents lblAlamat As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtAlamat As TextBox
    Friend WithEvents txtTelepon As TextBox
    Friend WithEvents lblTelepon As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtCari As TextBox
    Friend WithEvents lblCari As Label
    Friend WithEvents dgvSupplier As DataGridView
    Friend WithEvents btnSimpan As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnReset As Button
End Class
