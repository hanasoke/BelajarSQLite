<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormDetailPembelian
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
        lblSupplier = New Label()
        lblTotal = New Label()
        dgvDetail = New DataGridView()
        btnTutup = New Button()
        CType(dgvDetail, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Tahoma", 20.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(22, 26)
        Label1.Name = "Label1"
        Label1.Size = New Size(332, 33)
        Label1.TabIndex = 0
        Label1.Text = "Detail Transaksi Pembelian"
        ' 
        ' lblNomor
        ' 
        lblNomor.AutoSize = True
        lblNomor.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblNomor.Location = New Point(31, 73)
        lblNomor.Name = "lblNomor"
        lblNomor.Size = New Size(43, 21)
        lblNomor.TabIndex = 1
        lblNomor.Text = "..........."
        ' 
        ' lblTanggal
        ' 
        lblTanggal.AutoSize = True
        lblTanggal.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblTanggal.Location = New Point(31, 103)
        lblTanggal.Name = "lblTanggal"
        lblTanggal.Size = New Size(43, 21)
        lblTanggal.TabIndex = 2
        lblTanggal.Text = "..........."
        ' 
        ' lblSupplier
        ' 
        lblSupplier.AutoSize = True
        lblSupplier.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblSupplier.Location = New Point(31, 137)
        lblSupplier.Name = "lblSupplier"
        lblSupplier.Size = New Size(43, 21)
        lblSupplier.TabIndex = 3
        lblSupplier.Text = "..........."
        ' 
        ' lblTotal
        ' 
        lblTotal.AutoSize = True
        lblTotal.Font = New Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblTotal.Location = New Point(31, 296)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(69, 32)
        lblTotal.TabIndex = 4
        lblTotal.Text = "..........."
        ' 
        ' dgvDetail
        ' 
        dgvDetail.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvDetail.Location = New Point(31, 171)
        dgvDetail.Name = "dgvDetail"
        dgvDetail.Size = New Size(736, 100)
        dgvDetail.TabIndex = 5
        ' 
        ' btnTutup
        ' 
        btnTutup.Location = New Point(713, 26)
        btnTutup.Name = "btnTutup"
        btnTutup.Size = New Size(75, 33)
        btnTutup.TabIndex = 6
        btnTutup.Text = "Close"
        btnTutup.UseVisualStyleBackColor = True
        ' 
        ' FormDetailPembelian
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnTutup)
        Controls.Add(dgvDetail)
        Controls.Add(lblTotal)
        Controls.Add(lblSupplier)
        Controls.Add(lblTanggal)
        Controls.Add(lblNomor)
        Controls.Add(Label1)
        Name = "FormDetailPembelian"
        Text = "s"
        CType(dgvDetail, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents lblNomor As Label
    Friend WithEvents lblTanggal As Label
    Friend WithEvents lblSupplier As Label
    Friend WithEvents lblTotal As Label
    Friend WithEvents dgvDetail As DataGridView
    Friend WithEvents btnTutup As Button
End Class
