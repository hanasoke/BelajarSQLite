<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormRiwayatPemakaian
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
        txtCari = New TextBox()
        btnCari = New Button()
        dgvPemakaian = New DataGridView()
        lblPemakaianBarang = New Label()
        Label1 = New Label()
        btnLihatDetail = New Button()
        Button2 = New Button()
        btnHapus = New Button()
        CType(dgvPemakaian, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtCari
        ' 
        txtCari.Location = New Point(12, 84)
        txtCari.Multiline = True
        txtCari.Name = "txtCari"
        txtCari.Size = New Size(278, 35)
        txtCari.TabIndex = 0
        ' 
        ' btnCari
        ' 
        btnCari.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnCari.Location = New Point(296, 84)
        btnCari.Name = "btnCari"
        btnCari.Size = New Size(62, 35)
        btnCari.TabIndex = 2
        btnCari.Text = "Cari"
        btnCari.UseVisualStyleBackColor = True
        ' 
        ' dgvPemakaian
        ' 
        dgvPemakaian.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvPemakaian.Location = New Point(12, 129)
        dgvPemakaian.Name = "dgvPemakaian"
        dgvPemakaian.Size = New Size(539, 331)
        dgvPemakaian.TabIndex = 4
        ' 
        ' lblPemakaianBarang
        ' 
        lblPemakaianBarang.AutoSize = True
        lblPemakaianBarang.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblPemakaianBarang.Location = New Point(12, 19)
        lblPemakaianBarang.Name = "lblPemakaianBarang"
        lblPemakaianBarang.Size = New Size(278, 30)
        lblPemakaianBarang.TabIndex = 5
        lblPemakaianBarang.Text = "Riwayat Pemakaian Barang"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(12, 60)
        Label1.Name = "Label1"
        Label1.Size = New Size(77, 21)
        Label1.TabIndex = 6
        Label1.Text = "Pencarian"
        ' 
        ' btnLihatDetail
        ' 
        btnLihatDetail.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnLihatDetail.Location = New Point(445, 468)
        btnLihatDetail.Name = "btnLihatDetail"
        btnLihatDetail.Size = New Size(106, 35)
        btnLihatDetail.TabIndex = 7
        btnLihatDetail.Text = "Lihat Detail"
        btnLihatDetail.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Button2.Location = New Point(473, 84)
        Button2.Name = "Button2"
        Button2.Size = New Size(78, 35)
        Button2.TabIndex = 9
        Button2.Text = "Refresh"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' btnHapus
        ' 
        btnHapus.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnHapus.Location = New Point(364, 84)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(103, 36)
        btnHapus.TabIndex = 10
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = True
        ' 
        ' FormRiwayatPemakaian
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(559, 515)
        Controls.Add(btnHapus)
        Controls.Add(Button2)
        Controls.Add(btnLihatDetail)
        Controls.Add(Label1)
        Controls.Add(lblPemakaianBarang)
        Controls.Add(dgvPemakaian)
        Controls.Add(btnCari)
        Controls.Add(txtCari)
        Name = "FormRiwayatPemakaian"
        Text = "FormRiwayatPemakaian"
        CType(dgvPemakaian, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtCari As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnCari As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents dgvPemakaian As DataGridView
    Friend WithEvents lblPemakaianBarang As Label
    Friend WithEvents btnLihatDetail As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents btnHapus As Button
End Class
