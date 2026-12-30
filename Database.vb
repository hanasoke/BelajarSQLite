Imports Microsoft.Data.Sqlite
Imports System.IO

Module Database
    Public Function GetConnection() As SqliteConnection

        Dim dbPath As String =
            Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "InventoryStainless.db"
            )

        Return New SqliteConnection(
            "Data Source=" & dbPath
        )

    End Function

    Public Sub InitializeDatabase()

        Using conn As SqliteConnection = GetConnection()

            conn.Open()

            Dim sql As String = "
                PRAGMA foreign_keys = ON;

                CREATE TABLE IF NOT EXISTS Barang (
                    IdBarang INTEGER PRIMARY KEY AUTOINCREMENT,
                    KodeBarang TEXT NOT NULL UNIQUE,
                    NamaBarang TEXT NOT NULL,
                    Kategori TEXT,
                    Satuan TEXT,
                    Stok INTEGER NOT NULL DEFAULT 0,
                    HargaBeli REAL NOT NULL DEFAULT 0,
                    HargaJual REAL NOT NULL DEFAULT 0
                );

                CREATE TABLE IF NOT EXISTS Supplier (
                    IdSupplier INTEGER PRIMARY KEY AUTOINCREMENT,
                    NamaSupplier TEXT NOT NULL,
                    Alamat TEXT,
                    Telepon TEXT
                );

                CREATE TABLE IF NOT EXISTS Pembelian (
                    IdPembelian INTEGER PRIMARY KEY AUTOINCREMENT,
                    TanggalPembelian TEXT NOT NULL,
                    IdSupplier INTEGER NOT NULL,
                    Total REAL NOT NULL DEFAULT 0,
                    FOREIGN KEY (IdSupplier)
                        REFERENCES Supplier(IdSupplier)
                );

                CREATE TABLE IF NOT EXISTS DetailPembelian (
                    IdDetail INTEGER PRIMARY KEY AUTOINCREMENT,
                    IdPembelian INTEGER NOT NULL,
                    IdBarang INTEGER NOT NULL,
                    Jumlah INTEGER NOT NULL,
                    Harga REAL NOT NULL,
                    Subtotal REAL NOT NULL,
                    FOREIGN KEY (IdPembelian)
                        REFERENCES Pembelian(IdPembelian),
                    FOREIGN KEY (IdBarang)
                        REFERENCES Barang(IdBarang)
                );

                CREATE TABLE IF NOT EXISTS Pemakaian (
                    IdPemakaian INTEGER PRIMARY KEY AUTOINCREMENT,
                    TanggalPemakaian TEXT NOT NULL,
                    Keterangan TEXT,
                    TotalItem INTEGER NOT NULL DEFAULT 0
                );

                CREATE TABLE IF NOT EXISTS DetailPemakaian (
                    IdDetail INTEGER PRIMARY KEY AUTOINCREMENT,
                    IdPemakaian INTEGER NOT NULL,
                    IdBarang INTEGER NOT NULL,
                    Jumlah INTEGER NOT NULL,
                    FOREIGN KEY (IdPemakaian)
                        REFERENCES Pemakaian(IdPemakaian),
                    FOREIGN KEY (IdBarang)
                        REFERENCES Barang(IdBarang)
                );

                CREATE TABLE IF NOT EXISTS Penjualan (
                    IdPenjualan INTEGER PRIMARY KEY AUTOINCREMENT,
                    TanggalPenjualan TEXT NOT NULL,
                    NamaPelanggan TEXT,
                    Total REAL NOT NULL DEFAULT 0
                );

                CREATE TABLE IF NOT EXISTS DetailPenjualan (
                    IdDetail INTEGER PRIMARY KEY AUTOINCREMENT,
                    IdPenjualan INTEGER NOT NULL,
                    IdBarang INTEGER NOT NULL,
                    Jumlah INTEGER NOT NULL,
                    Harga REAL NOT NULL,
                    Subtotal REAL NOT NULL,
                    FOREIGN KEY (IdPenjualan)
                        REFERENCES Penjualan(IdPenjualan),
                    FOREIGN KEY (IdBarang)
                        REFERENCES Barang(IdBarang)
                );
            "

            Using cmd As New SqliteCommand(sql, conn)
                cmd.ExecuteNonQuery()
            End Using

        End Using

    End Sub
End Module
