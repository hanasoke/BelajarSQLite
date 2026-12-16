<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormBarang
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
        lblKode = New Label()
        txtKode = New TextBox()
        lblNama = New Label()
        txtNama = New TextBox()
        Label2 = New Label()
        txtKategori = New TextBox()
        txtSatuan = New TextBox()
        lblStok = New Label()
        txtStok = New TextBox()
        Label1 = New Label()
        lblHargaBeli = New TextBox()
        lblSatuan = New Label()
        lblCari = New Label()
        txtCari = New TextBox()
        dgvBarang = New DataGridView()
        CType(dgvBarang, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblKode
        ' 
        lblKode.AutoSize = True
        lblKode.Font = New Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblKode.Location = New Point(38, 43)
        lblKode.Name = "lblKode"
        lblKode.Size = New Size(132, 22)
        lblKode.TabIndex = 0
        lblKode.Text = "Kode Barang"
        ' 
        ' txtKode
        ' 
        txtKode.Location = New Point(179, 39)
        txtKode.Multiline = True
        txtKode.Name = "txtKode"
        txtKode.Size = New Size(219, 34)
        txtKode.TabIndex = 1
        ' 
        ' lblNama
        ' 
        lblNama.AutoSize = True
        lblNama.Font = New Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblNama.Location = New Point(36, 102)
        lblNama.Name = "lblNama"
        lblNama.Size = New Size(135, 22)
        lblNama.TabIndex = 2
        lblNama.Text = "Nama Barang"
        ' 
        ' txtNama
        ' 
        txtNama.Location = New Point(179, 96)
        txtNama.Multiline = True
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(219, 34)
        txtNama.TabIndex = 3
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(37, 155)
        Label2.Name = "Label2"
        Label2.Size = New Size(89, 22)
        Label2.TabIndex = 4
        Label2.Text = "Kategori"
        ' 
        ' txtKategori
        ' 
        txtKategori.Location = New Point(179, 152)
        txtKategori.Multiline = True
        txtKategori.Name = "txtKategori"
        txtKategori.Size = New Size(219, 34)
        txtKategori.TabIndex = 5
        ' 
        ' txtSatuan
        ' 
        txtSatuan.Location = New Point(179, 208)
        txtSatuan.Multiline = True
        txtSatuan.Name = "txtSatuan"
        txtSatuan.Size = New Size(219, 34)
        txtSatuan.TabIndex = 7
        ' 
        ' lblStok
        ' 
        lblStok.AutoSize = True
        lblStok.Font = New Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblStok.Location = New Point(38, 266)
        lblStok.Name = "lblStok"
        lblStok.Size = New Size(52, 22)
        lblStok.TabIndex = 8
        lblStok.Text = "Stok"
        ' 
        ' txtStok
        ' 
        txtStok.Location = New Point(180, 262)
        txtStok.Multiline = True
        txtStok.Name = "txtStok"
        txtStok.Size = New Size(219, 34)
        txtStok.TabIndex = 9
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(35, 320)
        Label1.Name = "Label1"
        Label1.Size = New Size(105, 22)
        Label1.TabIndex = 10
        Label1.Text = "Harga Beli"
        ' 
        ' lblHargaBeli
        ' 
        lblHargaBeli.Location = New Point(179, 314)
        lblHargaBeli.Multiline = True
        lblHargaBeli.Name = "lblHargaBeli"
        lblHargaBeli.Size = New Size(219, 34)
        lblHargaBeli.TabIndex = 11
        ' 
        ' lblSatuan
        ' 
        lblSatuan.AutoSize = True
        lblSatuan.Font = New Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblSatuan.Location = New Point(40, 216)
        lblSatuan.Name = "lblSatuan"
        lblSatuan.Size = New Size(75, 22)
        lblSatuan.TabIndex = 12
        lblSatuan.Text = "Satuan"
        ' 
        ' lblCari
        ' 
        lblCari.AutoSize = True
        lblCari.Font = New Font("Arial Narrow", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblCari.Location = New Point(476, 44)
        lblCari.Name = "lblCari"
        lblCari.Size = New Size(99, 23)
        lblCari.TabIndex = 13
        lblCari.Text = "Cari Barang"
        ' 
        ' txtCari
        ' 
        txtCari.Location = New Point(581, 39)
        txtCari.Multiline = True
        txtCari.Name = "txtCari"
        txtCari.Size = New Size(176, 34)
        txtCari.TabIndex = 14
        ' 
        ' dgvBarang
        ' 
        dgvBarang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvBarang.Location = New Point(476, 88)
        dgvBarang.Name = "dgvBarang"
        dgvBarang.Size = New Size(281, 260)
        dgvBarang.TabIndex = 15
        ' 
        ' FormBarang
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(822, 450)
        Controls.Add(dgvBarang)
        Controls.Add(txtCari)
        Controls.Add(lblCari)
        Controls.Add(lblSatuan)
        Controls.Add(lblHargaBeli)
        Controls.Add(Label1)
        Controls.Add(txtStok)
        Controls.Add(lblStok)
        Controls.Add(txtSatuan)
        Controls.Add(txtKategori)
        Controls.Add(Label2)
        Controls.Add(txtNama)
        Controls.Add(lblNama)
        Controls.Add(txtKode)
        Controls.Add(lblKode)
        Name = "FormBarang"
        Text = "FormBarang"
        CType(dgvBarang, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblKode As Label
    Friend WithEvents txtKode As TextBox
    Friend WithEvents lblNama As Label
    Friend WithEvents txtNama As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtKategori As TextBox
    Friend WithEvents txtSatuan As TextBox
    Friend WithEvents lblStok As Label
    Friend WithEvents txtStok As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents lblHargaBeli As TextBox
    Friend WithEvents lblSatuan As Label
    Friend WithEvents lblCari As Label
    Friend WithEvents txtCari As TextBox
    Friend WithEvents dgvBarang As DataGridView
End Class
