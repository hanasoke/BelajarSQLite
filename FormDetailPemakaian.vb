Imports Microsoft.Data.Sqlite
Imports System.Data
Public Class FormDetailPemakaian

    Private ReadOnly idPemakaian As Integer

    ' =====================================
    ' CONSTRUCTOR
    ' =====================================
    Public Sub New()

        InitializeComponent()

    End Sub

    Public Sub New(id As Integer)

        Me.New()

        idPemakaian = id

    End Sub

    Private Sub FormDetailPemakaian_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class