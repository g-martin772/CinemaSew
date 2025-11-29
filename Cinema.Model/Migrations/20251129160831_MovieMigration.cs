using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cinema.Model.Migrations
{
    /// <inheritdoc />
    public partial class MovieMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MOVIES",
                columns: table => new
                {
                    MOVIE_ID = table.Column<Guid>(type: "TEXT", nullable: false),
                    MOVIE_TITLE = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    MOVIE_DIRECTOR = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    MOVIE_LENGTH = table.Column<int>(type: "INTEGER", nullable: false),
                    MOVIE_DESCRIPTION = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MOVIES", x => x.MOVIE_ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MOVIES");
        }
    }
}
