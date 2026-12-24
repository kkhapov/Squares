using System;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SquaresBackend.Migrations;

/// <inheritdoc />
public partial class _20261224121938_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "app_user",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                display_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                is_guest = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_app_user", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "game_meta_info",
            columns: table => new
            {
                id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                min_players = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)2),
                max_players = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)2),
                is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_game_meta_info", x => x.id);
                table.CheckConstraint("ck_game_players", "min_players > 0 AND max_players >= min_players");
            });

        migrationBuilder.CreateTable(
            name: "session",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                game_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "waiting"),
                game_state = table.Column<JsonDocument>(type: "jsonb", nullable: false, defaultValueSql: "'{}'::jsonb")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_session", x => x.id);
                table.CheckConstraint("ck_session_status", "status IN ('waiting', 'in_progress', 'finished')");
                table.ForeignKey(
                    name: "FK_session_game_meta_info_game_id",
                    column: x => x.game_id,
                    principalTable: "game_meta_info",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "session_player",
            columns: table => new
            {
                session_id = table.Column<Guid>(type: "uuid", nullable: false),
                seat = table.Column<short>(type: "smallint", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_session_player", x => new { x.session_id, x.seat });
                table.ForeignKey(
                    name: "FK_session_player_app_user_user_id",
                    column: x => x.user_id,
                    principalTable: "app_user",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_session_player_session_session_id",
                    column: x => x.session_id,
                    principalTable: "session",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "game_meta_info",
            columns: new[] { "id", "description", "is_active", "max_players", "min_players", "title" },
            values: new object[] { "squares", null, true, (short)2, (short)2, "Squares" });

        migrationBuilder.CreateIndex(
            name: "IX_game_meta_info_is_active",
            table: "game_meta_info",
            column: "is_active");

        migrationBuilder.CreateIndex(
            name: "IX_session_game_id_status",
            table: "session",
            columns: new[] { "game_id", "status" });

        migrationBuilder.CreateIndex(
            name: "IX_session_player_session_id_user_id",
            table: "session_player",
            columns: new[] { "session_id", "user_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_session_player_user_id",
            table: "session_player",
            column: "user_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "session_player");

        migrationBuilder.DropTable(
            name: "app_user");

        migrationBuilder.DropTable(
            name: "session");

        migrationBuilder.DropTable(
            name: "game_meta_info");
    }
}
