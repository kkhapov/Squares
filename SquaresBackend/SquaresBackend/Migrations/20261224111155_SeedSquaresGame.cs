using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SquaresBackend.Migrations;

/// <inheritdoc />
public partial class _20261224111155_SeedSquaresGame : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "game",
            columns: new[] { "id", "description", "is_active", "max_players", "min_players", "title" },
            values: new object[] { "squares", null, true, (short)2, (short)2, "Squares" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "game",
            keyColumn: "id",
            keyValue: "squares");
    }
}
