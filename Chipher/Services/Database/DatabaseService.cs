using System.IO;
using Microsoft.Data.Sqlite;

namespace Chipher.Services.Database;

public static class DatabaseService
{
    private static string _connectionString = "";

    public static void Initialize()
    {
        string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string folder = Path.Combine(appDataPath, "Chipher");
        Directory.CreateDirectory(folder);
        
        string dbPath = Path.Combine(folder, "ChipherDB.db");
        _connectionString = $"Data Source={dbPath}";
        
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        
        using var  command = connection.CreateCommand();
        command.CommandText = """
                                CREATE TABLE IF NOT EXISTS Users (
                                    Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Email           TEXT NOT NULL UNIQUE,
                                    PasswordHash    TEXT NOT NULL,
                                    KeySalt         TEXT NOT NULL,
                                    CreatedAt       TEXT NOT NULL
                                );

                                CREATE TABLE IF NOT EXISTS VaultItems (
                                  Id                INTEGER PRIMARY KEY AUTOINCREMENT,
                                  UserId            INTEGER NOT NULL,
                                  SiteName          TEXT NOT NULL,
                                  Url               TEXT NOT NULL,
                                  Login             TEXT NOT NULL,
                                  PasswordEncrypted TEXT NOT NULL,
                                  Icon              BLOB,    
                                  IsFavorite        INTEGER NOT NULL DEFAULT 0,
                                  CreatedAt         TEXT NOT NULL,
                                  UpdatedAt         TEXT NOT NULL,
                                  FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
                              );

                                CREATE INDEX IF NOT EXISTS IX_VaultItems_UserId ON VaultItems(UserId);
                              """;
        command.ExecuteNonQuery();
    }

    public static SqliteConnection GetConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }
}