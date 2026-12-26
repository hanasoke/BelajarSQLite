<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormRiwayatPembelian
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
        btnRefresh = New Button()
        btnDetail = New Button()
        dgvPembelian = New DataGridView()
        lblSearch = New Label()
        lblPemakaianBarang = New Label()
        CType(dgvPembelian, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtCari
        ' 
        txtCari.Location = New Point(101, 64)
        txtCari.Multiline = True
        txtCari.Name = "txtCari"
        txtCari.Size = New Size(232, 33)
        txtCari.TabIndex = 0
        ' 
        ' btnCari
        ' 
        btnCari.Location = New Point(441, 63)
        btnCari.Name = "btnCari"
        btnCari.Size = New Size(93, 34)
        btnCari.TabIndex = 1
        btnCari.Text = "Search"
        btnCari.UseVisualStyleBackColor = True
        ' 
        ' btnRefresh
        ' 
        btnRefresh.Location = New Point(540, 64)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(93, 34)
        btnRefresh.TabIndex = 2
        btnRefresh.Text = "Refresh"
        btnRefresh.UseVisualStyleBackColor = True
        ' 
        ' btnDetail
        ' 
        btnDetail.Location = New Point(540, 430)
        btnDetail.Name = "btnDetail"
        btnDetail.Size = New Size(93, 34)
        btnDetail.TabIndex = 3
        btnDetail.Text = "Lihat Detail"
        btnDetail.UseVisualStyleBackColor = True
        ' 
        ' dgvPembelian
        ' 
        dgvPembelian.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvPembelian.Location = New Point(29, 108)
        dgvPembelian.Name = "dgvPembelian"
        dgvPembelian.Size = New Size(604, 316)
        dgvPembelian.TabIndex = 4
        ' 
        ' lblSearch
        ' 
        lblSearch.AutoSize = True
        lblSearch.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblSearch.Location = New Point(29, 66)
        lblSearch.Name = "lblSearch"
        lblSearch.Size = New Size(69, 25)
        lblSearch.TabIndex = 5
        lblSearch.Text = "Search"
        ' 
        ' lblPemakaianBarang
        ' 
        lblPemakaianBarang.AutoSize = True
        lblPemakaianBarang.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblPemakaianBarang.Location = New Point(29, 21)
        lblPemakaianBarang.Name = "lblPemakaianBarang"
        lblPemakaianBarang.Size = New Size(295, 25)
        lblPemakaianBarang.TabIndex = 6
        lblPemakaianBarang.Text = "RIWAYAT PEMAKAIAN BARANG"
        ' 
        ' FormRiwayatPembelian
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(671, 501)
        Controls.Add(lblPemakaianBarang)
        Controls.Add(lblSearch)
        Controls.Add(dgvPembelian)
        Controls.Add(btnDetail)
        Controls.Add(btnRefresh)
        Controls.Add(btnCari)
        Controls.Add(txtCari)
        Name = "FormRiwayatPembelian"
        Text = "FormRiwayatPembelian"
        CType(dgvPembelian, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtCari As TextBox
    Friend WithEvents btnCari As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents btnDetail As Button
    Friend WithEvents dgvPembelian As DataGridView
    Friend WithEvents lblSearch As Label
    Friend WithEvents lblPemakaianBarang As Label
End Class
