<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormDetailPemakaian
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
        lblNomor = New Label()
        lblTanggal = New Label()
        lblKeterangan = New Label()
        lblTotalItem = New Label()
        dgvDetail = New DataGridView()
        btnTutup = New Button()
        CType(dgvDetail, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(24, 29)
        Label1.Name = "Label1"
        Label1.Size = New Size(396, 37)
        Label1.TabIndex = 0
        Label1.Text = "DETAIL PEMAKAIAN BARANG"
        ' 
        ' lblNomor
        ' 
        lblNomor.AutoSize = True
        lblNomor.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblNomor.Location = New Point(24, 81)
        lblNomor.Name = "lblNomor"
        lblNomor.Size = New Size(139, 21)
        lblNomor.TabIndex = 1
        lblNomor.Text = "Nomor Pemakaian"
        ' 
        ' lblTanggal
        ' 
        lblTanggal.AutoSize = True
        lblTanggal.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblTanggal.Location = New Point(24, 119)
        lblTanggal.Name = "lblTanggal"
        lblTanggal.Size = New Size(63, 21)
        lblTanggal.TabIndex = 2
        lblTanggal.Text = "Tanggal"
        ' 
        ' lblKeterangan
        ' 
        lblKeterangan.AutoSize = True
        lblKeterangan.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblKeterangan.Location = New Point(24, 155)
        lblKeterangan.Name = "lblKeterangan"
        lblKeterangan.Size = New Size(89, 21)
        lblKeterangan.TabIndex = 3
        lblKeterangan.Text = "Keterangan"
        ' 
        ' lblTotalItem
        ' 
        lblTotalItem.AutoSize = True
        lblTotalItem.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTotalItem.Location = New Point(24, 356)
        lblTotalItem.Name = "lblTotalItem"
        lblTotalItem.Size = New Size(169, 21)
        lblTotalItem.TabIndex = 4
        lblTotalItem.Text = "Total Barang Dipakai"
        ' 
        ' dgvDetail
        ' 
        dgvDetail.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvDetail.Location = New Point(24, 188)
        dgvDetail.Name = "dgvDetail"
        dgvDetail.Size = New Size(521, 150)
        dgvDetail.TabIndex = 5
        ' 
        ' btnTutup
        ' 
        btnTutup.Location = New Point(470, 415)
        btnTutup.Name = "btnTutup"
        btnTutup.Size = New Size(75, 23)
        btnTutup.TabIndex = 6
        btnTutup.Text = "Close"
        btnTutup.UseVisualStyleBackColor = True
        ' 
        ' FormDetailPemakaian
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(557, 450)
        Controls.Add(btnTutup)
        Controls.Add(dgvDetail)
        Controls.Add(lblTotalItem)
        Controls.Add(lblKeterangan)
        Controls.Add(lblTanggal)
        Controls.Add(lblNomor)
        Controls.Add(Label1)
        Name = "FormDetailPemakaian"
        Text = "FormDetailPemakaian"
        CType(dgvDetail, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents lblNomor As Label
    Friend WithEvents lblTanggal As Label
    Friend WithEvents lblKeterangan As Label
    Friend WithEvents lblTotalItem As Label
    Friend WithEvents dgvDetail As DataGridView
    Friend WithEvents btnTutup As Button
End Class
