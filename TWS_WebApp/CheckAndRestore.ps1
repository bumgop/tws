$dbPath = "TWS.Web\stories.db"
$oldDbPath = "stories_old.db"

# Use System.Data.SQLite
$sqlScript = @"
ATTACH DATABASE '$oldDbPath' AS old;

INSERT OR IGNORE INTO Themes (ThemeId, Name, Type)
SELECT ThemeId, Name, Type FROM old.Themes;

INSERT OR IGNORE INTO Series (SeriesId, Name, Description)
SELECT SeriesId, Name, Description FROM old.Series;

INSERT OR IGNORE INTO Stories (Id, Title, PublishDate, Synopsis, ImageUrl, AudioUrl, FullText, SeriesOrder, IsSeriesFinale, SeriesId, IsPublished)
SELECT Id, Title, PublishDate, Synopsis, ImageUrl, AudioUrl, FullText, SeriesOrder, IsSeriesFinale, SeriesId, 1 FROM old.Stories;

INSERT OR IGNORE INTO Broadcasts (BroadcastId, BroadcastDate, IsRepeat, StoryId)
SELECT BroadcastId, BroadcastDate, IsRepeat, StoryId FROM old.Broadcasts;

INSERT OR IGNORE INTO ScheduledBroadcasts (Id, StoryId, ScheduledDate)
SELECT Id, StoryId, ScheduledDate FROM old.ScheduledBroadcasts;

INSERT OR IGNORE INTO StoryTheme (StoriesId, ThemesThemeId)
SELECT StoriesId, ThemesThemeId FROM old.StoryTheme;

DETACH DATABASE old;
"@

# Write SQL to temp file
$sqlScript | Out-File -FilePath "temp_restore.sql" -Encoding ASCII

# Execute using sqlite3.exe if available, otherwise use .NET
if (Get-Command sqlite3.exe -ErrorAction SilentlyContinue) {
    Write-Host "Using sqlite3.exe..."
    sqlite3.exe $dbPath ".read temp_restore.sql"
} else {
    Write-Host "sqlite3.exe not found. Please install SQLite or run the SQL script manually."
    Write-Host "SQL script saved to: temp_restore.sql"
    Write-Host "You can execute it with: sqlite3 $dbPath < temp_restore.sql"
}

Write-Host "Done!"
