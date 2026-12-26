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
        Me.lblPencarian = New Label()
        Button1 = New Button()
        Button2 = New Button()
        DataGridView1 = New DataGridView()
        lblPemakaianBarang = New Label()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtCari
        ' 
        txtCari.Location = New Point(15, 75)
        txtCari.Multiline = True
        txtCari.Name = "txtCari"
        txtCari.Size = New Size(211, 35)
        txtCari.TabIndex = 0
        ' 
        ' lblPencarian
        ' 
        Me.lblPencarian.AutoSize = True
        Me.lblPencarian.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Me.lblPencarian.Location = New Point(12, 50)
        Me.lblPencarian.Name = "lblPencarian"
        Me.lblPencarian.Size = New Size(77, 21)
        Me.lblPencarian.TabIndex = 1
        Me.lblPencarian.Text = "Pencarian"
        ' 
        ' Button1
        ' 
        Button1.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(362, 75)
        Button1.Name = "Button1"
        Button1.Size = New Size(62, 35)
        Button1.TabIndex = 2
        Button1.Text = "Cari"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Button2.Location = New Point(430, 75)
        Button2.Name = "Button2"
        Button2.Size = New Size(95, 35)
        Button2.TabIndex = 3
        Button2.Text = "Refresh"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(12, 129)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.Size = New Size(510, 331)
        DataGridView1.TabIndex = 4
        ' 
        ' lblPemakaianBarang
        ' 
        lblPemakaianBarang.AutoSize = True
        lblPemakaianBarang.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblPemakaianBarang.Location = New Point(12, 17)
        lblPemakaianBarang.Name = "lblPemakaianBarang"
        lblPemakaianBarang.Size = New Size(252, 30)
        lblPemakaianBarang.TabIndex = 5
        lblPemakaianBarang.Text = "Label Pemakaian Barang"
        ' 
        ' FormRiwayatPemakaian
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(534, 481)
        Controls.Add(lblPemakaianBarang)
        Controls.Add(DataGridView1)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(Me.lblPencarian)
        Controls.Add(txtCari)
        Name = "FormRiwayatPemakaian"
        Text = "FormRiwayatPemakaian"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtCari As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents lblPemakaianBarang As Label
End Class
