Imports System.IO
Imports Microsoft.Data.Sqlite

Module Koneksi
    Public conn As SqliteConnection

    Public Sub BukaKoneksi()

        Dim connectionString As String =
            "Data Source=InventoryStainless.db"

        conn = New SqliteConnection(connectionString)

        conn.Open()

    End Sub

    Public Sub TutupKoneksi()

        If conn IsNot Nothing Then
            conn.Close()
        End If

    End Sub

End Module
