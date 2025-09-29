using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TWS.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddStoriesFTS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Check if we're using SQLite or SQL Server
            var isSqlite = migrationBuilder.ActiveProvider == "Microsoft.EntityFrameworkCore.Sqlite";
            
            if (isSqlite)
            {
                // SQLite FTS5 implementation
                migrationBuilder.Sql(@"
            CREATE VIRTUAL TABLE IF NOT EXISTS StoriesFTS
            USING fts5(
                Title,
                Synopsis,
                FullText,
                content='Stories',
                content_rowid='Id',
                tokenize='porter'
            );
        ");

                migrationBuilder.Sql(@"
            INSERT INTO StoriesFTS(rowid, Title, Synopsis, FullText)
            SELECT Id, Title, Synopsis, FullText
            FROM Stories
            WHERE Id IS NOT NULL;
        ");

                migrationBuilder.Sql(@"
            CREATE TRIGGER IF NOT EXISTS stories_ai AFTER INSERT ON Stories BEGIN
                INSERT INTO StoriesFTS(rowid, Title, Synopsis, FullText)
                VALUES (new.Id, new.Title, new.Synopsis, new.FullText);
            END;
        ");

                migrationBuilder.Sql(@"
            CREATE TRIGGER IF NOT EXISTS stories_ad AFTER DELETE ON Stories BEGIN
                DELETE FROM StoriesFTS WHERE rowid = old.Id;
            END;
        ");

                migrationBuilder.Sql(@"
            CREATE TRIGGER IF NOT EXISTS stories_au AFTER UPDATE ON Stories BEGIN
                DELETE FROM StoriesFTS WHERE rowid = old.Id;
                INSERT INTO StoriesFTS(rowid, Title, Synopsis, FullText)
                VALUES (new.Id, new.Title, new.Synopsis, new.FullText);
            END;
        ");
            }
            else
            {
                // SQL Server Full-Text Search implementation
                // Create full-text catalog if it doesn't exist
                migrationBuilder.Sql(@"
            IF NOT EXISTS (SELECT * FROM sys.fulltext_catalogs WHERE name = 'StoriesFTCatalog')
            BEGIN
                CREATE FULLTEXT CATALOG StoriesFTCatalog AS DEFAULT;
            END
        ");

                // Create full-text index on Stories table
                migrationBuilder.Sql(@"
            IF NOT EXISTS (SELECT * FROM sys.fulltext_indexes WHERE object_id = OBJECT_ID('Stories'))
            BEGIN
                CREATE FULLTEXT INDEX ON Stories(Title, Synopsis, FullText)
                KEY INDEX PK_Stories
                ON StoriesFTCatalog;
            END
        ");
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            var isSqlite = migrationBuilder.ActiveProvider == "Microsoft.EntityFrameworkCore.Sqlite";
            
            if (isSqlite)
            {
                migrationBuilder.Sql("DROP TRIGGER IF EXISTS stories_ai;");
                migrationBuilder.Sql("DROP TRIGGER IF EXISTS stories_ad;");
                migrationBuilder.Sql("DROP TRIGGER IF EXISTS stories_au;");
                migrationBuilder.Sql("DROP TABLE IF EXISTS StoriesFTS;");
            }
            else
            {
                migrationBuilder.Sql(@"
            IF EXISTS (SELECT * FROM sys.fulltext_indexes WHERE object_id = OBJECT_ID('Stories'))
            BEGIN
                DROP FULLTEXT INDEX ON Stories;
            END
        ");
                
                migrationBuilder.Sql(@"
            IF EXISTS (SELECT * FROM sys.fulltext_catalogs WHERE name = 'StoriesFTCatalog')
            BEGIN
                DROP FULLTEXT CATALOG StoriesFTCatalog;
            END
        ");
            }
        }
    }
}
