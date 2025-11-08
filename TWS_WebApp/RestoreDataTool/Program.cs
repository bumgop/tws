using Microsoft.Data.Sqlite;

var oldDbPath = Path.GetFullPath("../stories_old.db");
var newDbPath = Path.GetFullPath("../TWS.Web/stories.db");

Console.WriteLine($"Old DB: {oldDbPath}");
Console.WriteLine($"New DB: {newDbPath}");
Console.WriteLine($"Old DB exists: {File.Exists(oldDbPath)}");
Console.WriteLine($"New DB exists: {File.Exists(newDbPath)}");

using var connection = new SqliteConnection($"Data Source={newDbPath}");
connection.Open();

var attachSql = $"ATTACH DATABASE '{oldDbPath.Replace("\\", "/")}' AS old;";
Console.WriteLine($"Attach SQL: {attachSql}");
using (var attachCmd = connection.CreateCommand())
{
    attachCmd.CommandText = attachSql;
    try
    {
        attachCmd.ExecuteNonQuery();
        Console.WriteLine("Database attached successfully");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Attach failed: {ex.Message}");
        throw;
    }
}

// Verify tables exist
using (var checkCmd = connection.CreateCommand())
{
    checkCmd.CommandText = "SELECT name FROM old.sqlite_master WHERE type='table';";
    using var reader = checkCmd.ExecuteReader();
    Console.WriteLine("Tables in old database:");
    while (reader.Read())
    {
        Console.WriteLine($"  - {reader.GetString(0)}");
    }
}

// Check StoryTheme columns
using (var checkCmd = connection.CreateCommand())
{
    checkCmd.CommandText = "PRAGMA old.table_info(StoryTheme);";
    using var reader = checkCmd.ExecuteReader();
    Console.WriteLine("\nStoryTheme columns:");
    while (reader.Read())
    {
        Console.WriteLine($"  - {reader.GetString(1)}");
    }
}

// Check new DB StoryTheme columns
using (var checkCmd = connection.CreateCommand())
{
    checkCmd.CommandText = "PRAGMA table_info(StoryTheme);";
    using var reader = checkCmd.ExecuteReader();
    Console.WriteLine("\nNew DB StoryTheme columns:");
    while (reader.Read())
    {
        Console.WriteLine($"  - {reader.GetString(1)}");
    }
}

var sqls = new[]
{
    "INSERT OR IGNORE INTO Themes (ThemeId, Name, Type) SELECT ThemeId, Name, Type FROM old.Themes;",
    "INSERT OR IGNORE INTO Series (SeriesId, Name, Description) SELECT SeriesId, Name, Description FROM old.Series;",
    "INSERT OR IGNORE INTO Stories (Id, Title, PublishDate, Synopsis, ImageUrl, AudioUrl, FullText, SeriesOrder, IsSeriesFinale, SeriesId) SELECT Id, Title, PublishDate, Synopsis, ImageUrl, AudioUrl, FullText, SeriesOrder, IsSeriesFinale, SeriesId FROM old.Stories;",
    "INSERT OR IGNORE INTO Broadcasts (BroadcastId, BroadcastDate, IsRepeat, StoryId) SELECT BroadcastId, BroadcastDate, IsRepeat, StoryId FROM old.Broadcasts;",
    "INSERT OR IGNORE INTO StoryTheme (StoryId, ThemeId) SELECT StoryId, ThemeId FROM old.StoryTheme;"
};

foreach (var sql in sqls)
{
    using var command = connection.CreateCommand();
    command.CommandText = sql;
    command.ExecuteNonQuery();
}

using (var detachCmd = connection.CreateCommand())
{
    detachCmd.CommandText = "DETACH DATABASE old;";
    detachCmd.ExecuteNonQuery();
}

Console.WriteLine("✅ Data restored successfully!");
