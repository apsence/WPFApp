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
    
    /// <summary>
    /// Сохраняет запись в БД: INSERT если <paramref name="editingItemId"/> = null,
    /// UPDATE если id передан.
    /// </summary>
    /// <param name="input">Данные из формы (открытый пароль ещё не шифруется здесь).</param>
    /// <param name="userId">Владелец записи (для INSERT и WHERE при UPDATE).</param>
    /// <param name="encryptedPassword">Уже зашифрованный пароль.</param>
    /// <param name="editingItemId">Id редактируемой записи или null для новой.</param>
    public void Save(VaultItemInput input, int userId,
                     string encryptedPassword, int? editingItemId = null)
    {
        using var connection = DatabaseService.GetConnection();
        using var command = connection.CreateCommand();

        if (editingItemId is null)
        {
            command.CommandText = """
                INSERT INTO VaultItems
                    (UserId, SiteName, Url, Login, PasswordEncrypted, Icon, IsFavorite, CreatedAt, UpdatedAt)
                VALUES
                    (@userId, @siteName, @url, @login, @pwd, @icon, @fav, @now, @now);
                """;
        }
        else
        {
            command.CommandText = """
                UPDATE VaultItems
                SET SiteName          = @siteName,
                    Url               = @url,
                    Login             = @login,
                    PasswordEncrypted = @pwd,
                    Icon              = @icon,
                    IsFavorite        = @fav,
                    UpdatedAt         = @now
                WHERE Id = @id AND UserId = @userId;
                """;
            command.Parameters.AddWithValue("@id", editingItemId.Value);
        }

        command.Parameters.AddWithValue("@userId",   userId);
        command.Parameters.AddWithValue("@siteName", input.SiteName);
        command.Parameters.AddWithValue("@url",      input.Url);
        command.Parameters.AddWithValue("@login",    input.Login);
        command.Parameters.AddWithValue("@pwd",      encryptedPassword);
        command.Parameters.AddWithValue("@icon",     (object?)input.IconBytes ?? DBNull.Value);
        command.Parameters.AddWithValue("@fav",      input.IsFavorite ? 1 : 0);
        command.Parameters.AddWithValue("@now",      DateTime.UtcNow.ToString("O"));

        command.ExecuteNonQuery();
    }
    
    public void UpdateFavorite(int itemId, int userId, bool isFavorite)
    {
        using var connection = DatabaseService.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
                              UPDATE VaultItems
                              SET IsFavorite = @fav, UpdatedAt = @now
                              WHERE Id = @id AND UserId = @userId;
                              """;
        command.Parameters.AddWithValue("@fav", isFavorite ? 1 : 0);
        command.Parameters.AddWithValue("@now", DateTime.UtcNow.ToString("O"));
        command.Parameters.AddWithValue("@id", itemId);
        command.Parameters.AddWithValue("@userId", userId);
        command.ExecuteNonQuery();
    }
    
    public void Delete(int itemId, int userId)
    {
        using var connection = DatabaseService.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM VaultItems WHERE Id = @id AND UserId = @userId;";
        command.Parameters.AddWithValue("@id", itemId);
        command.Parameters.AddWithValue("@userId", userId);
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
