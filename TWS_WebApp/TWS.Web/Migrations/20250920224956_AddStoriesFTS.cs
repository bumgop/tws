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
            // 1) Create FTS virtual table (uses tokenizer 'porter' for stemming)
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

            // 2) Populate initial index from existing Stories
            migrationBuilder.Sql(@"
        INSERT INTO StoriesFTS(rowid, Title, Synopsis, FullText)
        SELECT Id, Title, Synopsis, FullText
        FROM Stories
        WHERE Id IS NOT NULL;
    ");

            // 3) Triggers to keep FTS updated on insert / update / delete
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS stories_ai;");
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS stories_ad;");
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS stories_au;");
            migrationBuilder.Sql("DROP TABLE IF EXISTS StoriesFTS;");
        }
    }
}
