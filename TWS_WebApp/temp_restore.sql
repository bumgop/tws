ATTACH DATABASE 'stories_old.db' AS old;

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
