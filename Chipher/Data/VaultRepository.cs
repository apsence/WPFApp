using Chipher.Models;

namespace Chipher.Data;

public class VaultRepository
{
    /// <summary>Возвращает все записи пользователя из БД (пароль — в зашифрованном виде).</summary>
    public List<VaultItem> GetByUser(int userId)
    {
        using var connection = DatabaseService.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = """
                              SELECT Id, UserId, SiteName, Url, Login, PasswordEncrypted, Icon, IsFavorite, CreatedAt, UpdatedAt
                              FROM VaultItems
                              WHERE UserId = @userId
                              ORDER BY IsFavorite DESC, SiteName ASC;
                              """;
        command.Parameters.AddWithValue("@userId", userId);

        using var reader = command.ExecuteReader();
        var items = new List<VaultItem>();

        while (reader.Read())
        {
            items.Add(new VaultItem
            {
                Id                = reader.GetInt32(0),
                UserId            = reader.GetInt32(1),
                SiteName          = reader.GetString(2),
                Url               = reader.GetString(3),
                Login             = reader.GetString(4),
                PasswordEncrypted = reader.GetString(5),
                IconBytes         = reader.IsDBNull(6) ? null : (byte[])reader["Icon"],
                IsFavorite        = reader.GetInt32(7) == 1,
                CreatedAt         = DateTime.Parse(reader.GetString(8)),
                UpdatedAt         = DateTime.Parse(reader.GetString(9)),
            });
        }

        return items;
    }
    
    public void UpdateFavorite(int itemId, bool isFavorite)
    {
        using var connection = DatabaseService.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE VaultItems SET IsFavorite = @fav, UpdatedAt = @now WHERE Id = @id;";
        command.Parameters.AddWithValue("@fav", isFavorite ? 1 : 0);
        command.Parameters.AddWithValue("@now", DateTime.UtcNow.ToString("O"));
        command.Parameters.AddWithValue("@id", itemId);
        command.ExecuteNonQuery();
    }

    public List<VaultItem> FindByHost(int userId, string host)
    {
        var all = GetByUser(userId);
        host = NormalizeHost(host);
        
        return all
            .Where(i => NormalizeHost(i.Url) is { } h &&
                        (h == host || host.EndsWith("." + h)))
            .OrderByDescending(i => i.IsFavorite)
            .ThenByDescending(i => i.UpdatedAt)
            .ToList();
        
    }

    private static string? NormalizeHost(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return null;
        if(!input.Contains("://")) input = "http://" + input;
        return Uri.TryCreate(input, UriKind.Absolute, out Uri? uri)
            ? uri.Host.ToLowerInvariant().TrimStart('w', 'w', 'w', '.')
            : null;
    }
}