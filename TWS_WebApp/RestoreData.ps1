$oldDb = "stories_old.db"
$newDb = "TWS.Web\stories.db"

# Attach old database and copy data
$sql = @"
ATTACH DATABASE '$oldDb' AS old;

-- Copy Themes
INSERT OR IGNORE INTO Themes (ThemeId, Name, Type)
SELECT ThemeId, Name, Type FROM old.Themes;

-- Copy Series
INSERT OR IGNORE INTO Series (SeriesId, Name, Description)
SELECT SeriesId, Name, Description FROM old.Series;

-- Copy Stories
INSERT OR IGNORE INTO Stories (Id, Title, PublishDate, Synopsis, ImageUrl, AudioUrl, FullText, SeriesOrder, IsSeriesFinale, SeriesId, IsPublished)
SELECT Id, Title, PublishDate, Synopsis, ImageUrl, AudioUrl, FullText, SeriesOrder, IsSeriesFinale, SeriesId, 1 FROM old.Stories;

-- Copy Broadcasts
INSERT OR IGNORE INTO Broadcasts (BroadcastId, BroadcastDate, IsRepeat, StoryId)
SELECT BroadcastId, BroadcastDate, IsRepeat, StoryId FROM old.Broadcasts;

-- Copy ScheduledBroadcasts
INSERT OR IGNORE INTO ScheduledBroadcasts (Id, StoryId, ScheduledDate)
SELECT Id, StoryId, ScheduledDate FROM old.ScheduledBroadcasts;

-- Copy StoryTheme
INSERT OR IGNORE INTO StoryTheme (StoriesId, ThemesThemeId)
SELECT StoriesId, ThemesThemeId FROM old.StoryTheme;

DETACH DATABASE old;
"@

# Execute using .NET SQLite
Add-Type -Path "TWS.Web\bin\Debug\net8.0\Microsoft.Data.Sqlite.dll"
$conn = New-Object Microsoft.Data.Sqlite.SqliteConnection("Data Source=$newDb")
$conn.Open()
$cmd = $conn.CreateCommand()
$cmd.CommandText = $sql
$cmd.ExecuteNonQuery()
$conn.Close()

Write-Host "Data restored successfully!"
