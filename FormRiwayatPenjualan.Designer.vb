<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormRiwayatPenjualan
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
        DataGridView1 = New DataGridView()
        txtCari = New TextBox()
        btnCari = New Button()
        btnRefresh = New Button()
        btnCetakNota = New Button()
        Label1 = New Label()
        Label2 = New Label()
        btnDetail = New Button()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(12, 81)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.Size = New Size(620, 255)
        DataGridView1.TabIndex = 0
        ' 
        ' txtCari
        ' 
        txtCari.Location = New Point(94, 46)
        txtCari.Multiline = True
        txtCari.Name = "txtCari"
        txtCari.Size = New Size(224, 29)
        txtCari.TabIndex = 1
        ' 
        ' btnCari
        ' 
        btnCari.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnCari.Location = New Point(324, 46)
        btnCari.Name = "btnCari"
        btnCari.Size = New Size(68, 29)
        btnCari.TabIndex = 2
        btnCari.Text = "Search"
        btnCari.UseVisualStyleBackColor = True
        ' 
        ' btnRefresh
        ' 
        btnRefresh.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnRefresh.Location = New Point(442, 46)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(79, 29)
        btnRefresh.TabIndex = 3
        btnRefresh.Text = "Refresh"
        btnRefresh.UseVisualStyleBackColor = True
        ' 
        ' btnCetakNota
        ' 
        btnCetakNota.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnCetakNota.Location = New Point(527, 46)
        btnCetakNota.Name = "btnCetakNota"
        btnCetakNota.Size = New Size(105, 29)
        btnCetakNota.TabIndex = 5
        btnCetakNota.Text = "Cetak Nota"
        btnCetakNota.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(12, 49)
        Label1.Name = "Label1"
        Label1.Size = New Size(76, 22)
        Label1.TabIndex = 6
        Label1.Text = "Search"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(12, 9)
        Label2.Name = "Label2"
        Label2.Size = New Size(233, 22)
        Label2.TabIndex = 7
        Label2.Text = "Form Riwayat Penjualan"
        ' 
        ' btnDetail
        ' 
        btnDetail.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnDetail.Location = New Point(527, 342)
        btnDetail.Name = "btnDetail"
        btnDetail.Size = New Size(105, 29)
        btnDetail.TabIndex = 8
        btnDetail.Text = "Detail"
        btnDetail.UseVisualStyleBackColor = True
        ' 
        ' FormRiwayatPenjualan
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(644, 383)
        Controls.Add(btnDetail)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(btnCetakNota)
        Controls.Add(btnRefresh)
        Controls.Add(btnCari)
        Controls.Add(txtCari)
        Controls.Add(DataGridView1)
        Name = "FormRiwayatPenjualan"
        Text = "FormRiwayatPenjualan"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents txtCari As TextBox
    Friend WithEvents btnCari As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents btnCetakNota As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnDetail As Button
End Class
