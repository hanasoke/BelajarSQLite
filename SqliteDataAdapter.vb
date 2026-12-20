Imports Microsoft.Data.Sqlite

Friend Class SqliteDataAdapter
    Private cmd As SqliteCommand

    Public Sub New(cmd As SqliteCommand)
        Me.cmd = cmd
    End Sub

    Friend Sub Fill(dt As DataTable)
        Throw New NotImplementedException()
    End Sub
End Class
