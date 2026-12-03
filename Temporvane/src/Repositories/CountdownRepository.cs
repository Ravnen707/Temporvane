using Microsoft.Data.Sqlite;
using Temporvane.Models;

namespace Temporvane.Repositories;

public class CountdownRepository
{
    private readonly string _connectionString;

    /// <summary>
    /// Reads the configured SQLite connection string for countdown storage.
    /// </summary>
    /// <param name="configuration">Application configuration.</param>
    public CountdownRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? 
                            throw new InvalidOperationException("The DefaultConnection connection string is missing.");
    }

    /// <summary>
    /// Inserts a countdown and its display preferences in one statement.
    /// </summary>
    /// <param name="countdown">The countdown to insert.</param>
    /// <returns>Whether a row was inserted.</returns>
    public async Task<bool> CreateAsync(Countdown countdown)
    {
        const string sql = """
                           INSERT INTO Countdowns (Title, Description, TargetDate, DisplayUnits)
                           VALUES ($title, $description, $target, $units);
                           """;
        return await WriteAsync(sql, countdown, existingId: null);
    }

    /// <summary>
    /// Retrieves countdowns ordered by target date and ID.
    /// </summary>
    /// <returns>The stored countdowns.</returns>
    public async Task<IReadOnlyList<Countdown>> GetAllAsync()
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        using var command = connection.CreateCommand();
        
        command.CommandText =
            "SELECT Id, Title, Description, TargetDate, DisplayUnits FROM Countdowns ORDER BY TargetDate, Id;";
        
        using var reader = await command.ExecuteReaderAsync();
        var countdowns = new List<Countdown>();
        
        while (await reader.ReadAsync())
        {
            countdowns.Add(ReadCountdown(reader));
        }

        return countdowns;
    }

    /// <summary>
    /// Retrieves a countdown using its primary key.
    /// </summary>
    /// <param name="id">The countdown ID.</param>
    /// <returns>The stored countdown, or null if it is missing.</returns>
    public async Task<Countdown?> GetByIdAsync(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        using var command = connection.CreateCommand();
        
        command.CommandText = "SELECT Id, Title, Description, TargetDate, DisplayUnits FROM Countdowns WHERE Id = $id;";
        
        command.Parameters.AddWithValue("$id", id);
        using var reader = await command.ExecuteReaderAsync();
        
        return await reader.ReadAsync() ? ReadCountdown(reader) : null;
    }

    /// <summary>
    /// Replaces the editable fields and display preferences of a countdown.
    /// </summary>
    /// <param name="countdown">The updated countdown.</param>
    /// <returns>Whether the countdown existed and was updated.</returns>
    public async Task<bool> UpdateAsync(Countdown countdown)
    {
        const string sql = """
                           UPDATE Countdowns
                           SET Title = $title, Description = $description, TargetDate = $target, DisplayUnits = $units
                           WHERE Id = $id;
                           """;
        
        return await WriteAsync(sql, countdown, existingId: countdown.Id);
    }

    /// <summary>
    /// Deletes the countdown with the given ID.
    /// </summary>
    /// <param name="id">The countdown ID.</param>
    /// <returns>Whether a row was deleted.</returns>
    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        using var command = connection.CreateCommand();
        
        command.CommandText = "DELETE FROM Countdowns WHERE Id = $id;";
        
        command.Parameters.AddWithValue("$id", id);
        
        return await command.ExecuteNonQueryAsync() == 1;
    }

    /// <summary>
    /// Binds the countdown fields and executes an insert or update.
    /// </summary>
    /// <param name="sql">The parameterized insert or update statement.</param>
    /// <param name="countdown">The values to write.</param>
    /// <param name="existingId">The ID to bind for an update, or null for an insert.</param>
    /// <returns>Whether exactly one row changed.</returns>
    private async Task<bool> WriteAsync(string sql, Countdown countdown, int? existingId)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        using var command = connection.CreateCommand();
        
        command.CommandText = sql;
        command.Parameters.AddWithValue("$title", countdown.Title);
        command.Parameters.AddWithValue("$description", (object?)countdown.Description ?? DBNull.Value);
        command.Parameters.AddWithValue("$target", countdown.TargetDate);
        command.Parameters.AddWithValue("$units", string.Join(',', countdown.Units));
        
        if (existingId.HasValue)
        {
            command.Parameters.AddWithValue("$id", existingId.Value);
        }

        return await command.ExecuteNonQueryAsync() == 1;
    }

    /// <summary>
    /// Maps the selected SQLite columns to a countdown.
    /// </summary>
    /// <param name="reader">The reader positioned on a countdown row.</param>
    /// <returns>The countdown and its saved unit choices.</returns>
    private static Countdown ReadCountdown(SqliteDataReader reader)
    {
        return new Countdown(reader.GetInt32(0), reader.GetString(1),
            reader.IsDBNull(2) ? null : reader.GetString(2), reader.GetDateTime(3))
        {
            Units = reader.GetString(4).Split(',', StringSplitOptions.RemoveEmptyEntries)
        };
    }
}