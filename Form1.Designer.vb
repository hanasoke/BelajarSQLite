<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Cek_Koneksi = New Button()
        Process1 = New Process()
        btnBarang = New Button()
        btnSupplier = New Button()
        btnPembelian = New Button()
        btnRiwayatPembelian = New Button()
        btnPakaiBarang = New Button()
        btnJualBarang = New Button()
        btnRiwayatPakaiBarang = New Button()
        btnRiwayatJualBarang = New Button()
        SuspendLayout()
        ' 
        ' Cek_Koneksi
        ' 
        Cek_Koneksi.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Cek_Koneksi.Location = New Point(149, 375)
        Cek_Koneksi.Name = "Cek_Koneksi"
        Cek_Koneksi.Size = New Size(167, 54)
        Cek_Koneksi.TabIndex = 0
        Cek_Koneksi.Text = "Cek Koneksi"
        Cek_Koneksi.UseVisualStyleBackColor = True
        ' 
        ' Process1
        ' 
        Process1.StartInfo.CreateNewProcessGroup = False
        Process1.StartInfo.Domain = ""
        Process1.StartInfo.LoadUserProfile = False
        Process1.StartInfo.Password = Nothing
        Process1.StartInfo.StandardErrorEncoding = Nothing
        Process1.StartInfo.StandardInputEncoding = Nothing
        Process1.StartInfo.StandardOutputEncoding = Nothing
        Process1.StartInfo.UseCredentialsForNetworkingOnly = False
        Process1.StartInfo.UserName = ""
        Process1.SynchronizingObject = Me
        ' 
        ' btnBarang
        ' 
        btnBarang.Font = New Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBarang.Location = New Point(50, 65)
        btnBarang.Name = "btnBarang"
        btnBarang.Size = New Size(167, 58)
        btnBarang.TabIndex = 1
        btnBarang.Text = "Data Barang"
        btnBarang.UseVisualStyleBackColor = True
        ' 
        ' btnSupplier
        ' 
        btnSupplier.Font = New Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSupplier.Location = New Point(50, 150)
        btnSupplier.Name = "btnSupplier"
        btnSupplier.Size = New Size(167, 65)
        btnSupplier.TabIndex = 2
        btnSupplier.Text = "Data Supplier"
        btnSupplier.UseVisualStyleBackColor = True
        ' 
        ' btnPembelian
        ' 
        btnPembelian.BackColor = SystemColors.Control
        btnPembelian.Font = New Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnPembelian.Location = New Point(50, 232)
        btnPembelian.Name = "btnPembelian"
        btnPembelian.Size = New Size(167, 54)
        btnPembelian.TabIndex = 3
        btnPembelian.Text = "Pembelian"
        btnPembelian.UseVisualStyleBackColor = False
        ' 
        ' btnRiwayatPembelian
        ' 
        btnRiwayatPembelian.Font = New Font("Yu Gothic UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnRiwayatPembelian.Location = New Point(50, 305)
        btnRiwayatPembelian.Name = "btnRiwayatPembelian"
        btnRiwayatPembelian.Size = New Size(169, 58)
        btnRiwayatPembelian.TabIndex = 4
        btnRiwayatPembelian.Text = "Riwayat Pembelian"
        btnRiwayatPembelian.UseVisualStyleBackColor = True
        ' 
        ' btnPakaiBarang
        ' 
        btnPakaiBarang.Font = New Font("Arial Narrow", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnPakaiBarang.Location = New Point(248, 65)
        btnPakaiBarang.Name = "btnPakaiBarang"
        btnPakaiBarang.Size = New Size(169, 58)
        btnPakaiBarang.TabIndex = 5
        btnPakaiBarang.Text = "Pakai Barang"
        btnPakaiBarang.UseVisualStyleBackColor = True
        ' 
        ' btnJualBarang
        ' 
        btnJualBarang.Font = New Font("Arial Narrow", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnJualBarang.Location = New Point(246, 232)
        btnJualBarang.Name = "btnJualBarang"
        btnJualBarang.Size = New Size(169, 54)
        btnJualBarang.TabIndex = 6
        btnJualBarang.Text = "Jual Barang"
        btnJualBarang.UseVisualStyleBackColor = True
        ' 
        ' btnRiwayatPakaiBarang
        ' 
        btnRiwayatPakaiBarang.Font = New Font("Arial Narrow", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnRiwayatPakaiBarang.Location = New Point(248, 150)
        btnRiwayatPakaiBarang.Name = "btnRiwayatPakaiBarang"
        btnRiwayatPakaiBarang.Size = New Size(169, 60)
        btnRiwayatPakaiBarang.TabIndex = 7
        btnRiwayatPakaiBarang.Text = "Riwayat Pakai Barang"
        btnRiwayatPakaiBarang.UseVisualStyleBackColor = True
        ' 
        ' btnRiwayatJualBarang
        ' 
        btnRiwayatJualBarang.Font = New Font("Arial Narrow", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnRiwayatJualBarang.Location = New Point(246, 305)
        btnRiwayatJualBarang.Name = "btnRiwayatJualBarang"
        btnRiwayatJualBarang.Size = New Size(167, 54)
        btnRiwayatJualBarang.TabIndex = 8
        btnRiwayatJualBarang.Text = "Riwayat Jual Barang"
        btnRiwayatJualBarang.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(440, 450)
        Controls.Add(btnRiwayatJualBarang)
        Controls.Add(btnRiwayatPakaiBarang)
        Controls.Add(btnJualBarang)
        Controls.Add(btnPakaiBarang)
        Controls.Add(btnRiwayatPembelian)
        Controls.Add(btnPembelian)
        Controls.Add(btnSupplier)
        Controls.Add(btnBarang)
        Controls.Add(Cek_Koneksi)
        Name = "Form1"
        Text = "Bajatama Apps"
        ResumeLayout(False)
    End Sub

    Friend WithEvents Cek_Koneksi As Button
    Friend WithEvents Process1 As Process
    Friend WithEvents btnBarang As Button
    Friend WithEvents btnSupplier As Button
    Friend WithEvents btnPembelian As Button
    Friend WithEvents btnRiwayatPembelian As Button
    Friend WithEvents btnJualBarang As Button
    Friend WithEvents btnPakaiBarang As Button
    Friend WithEvents btnRiwayatPakaiBarang As Button
    Friend WithEvents btnRiwayatJualBarang As Button

End Class
