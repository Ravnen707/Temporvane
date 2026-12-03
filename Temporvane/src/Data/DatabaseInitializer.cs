using Microsoft.Data.Sqlite;

namespace Temporvane.Data;

public class DatabaseInitializer
{
    private readonly string _connectionString;

    /// <summary>
    /// Reads the SQLite connection string used to initialize the application database.
    /// </summary>
    /// <param name="configuration">The application configuration containing DefaultConnection.</param>
    public DatabaseInitializer(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
                            ?? throw new InvalidOperationException("The DefaultConnection connection string is missing.");
    }

    /// <summary>
    /// Opens or creates the SQLite database and creates or upgrades the Countdowns table.
    /// </summary>
    public void InitializeDatabase()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
                              CREATE TABLE IF NOT EXISTS Countdowns (
                                  Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                  Title TEXT NOT NULL,
                                  Description TEXT,
                                  TargetDate DATETIME NOT NULL,
                                  DisplayUnits TEXT NOT NULL DEFAULT 'days,hours,minutes,seconds'
                              );
                              """;
        command.ExecuteNonQuery();

        // Existing databases predate display preferences. The default keeps their countdowns readable.
        command.CommandText = "SELECT COUNT(*) FROM pragma_table_info('Countdowns') WHERE name = 'DisplayUnits';";
        if (Convert.ToInt64(command.ExecuteScalar()) == 0)
        {
            command.CommandText = """
                                  ALTER TABLE Countdowns ADD COLUMN DisplayUnits TEXT NOT NULL
                                  DEFAULT 'days,hours,minutes,seconds';
                                  """;
            command.ExecuteNonQuery();
        }

        transaction.Commit();
    }
}

