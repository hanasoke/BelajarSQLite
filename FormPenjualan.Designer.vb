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
        txtPelanggan.Location = New Point(415, 92)
        txtPelanggan.Multiline = True
        txtPelanggan.Name = "txtPelanggan"
        txtPelanggan.Size = New Size(89, 23)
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
        ' FormPenjualan
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(520, 450)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(txtPelanggan)
        Controls.Add(dtpTanggal)
        Controls.Add(Label1)
        Name = "FormPenjualan"
        Text = "FormPenjualan"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents dtpTanggal As DateTimePicker
    Friend WithEvents txtPelanggan As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
End Class
