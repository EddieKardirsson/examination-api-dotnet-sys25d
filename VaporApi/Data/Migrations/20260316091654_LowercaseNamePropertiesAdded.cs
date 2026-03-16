using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VaporApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class LowercaseNamePropertiesAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "name_lower_case",
                table: "publishers",
                type: "character varying(128)",
                maxLength: 128,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "genres",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(64)",
                oldMaxLength: 64);

            migrationBuilder.AddColumn<string>(
                name: "name_lower_case",
                table: "genres",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "title_lower_case",
                table: "games",
                type: "character varying(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "name_lower_case",
                table: "developers",
                type: "character varying(128)",
                maxLength: 128,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "ix_publishers_name_lower_case",
                table: "publishers",
                column: "name_lower_case",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_genres_name_lower_case",
                table: "genres",
                column: "name_lower_case",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_developers_name_lower_case",
                table: "developers",
                column: "name_lower_case",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_publishers_name_lower_case",
                table: "publishers");

            migrationBuilder.DropIndex(
                name: "ix_genres_name_lower_case",
                table: "genres");

            migrationBuilder.DropIndex(
                name: "ix_developers_name_lower_case",
                table: "developers");

            migrationBuilder.DropColumn(
                name: "name_lower_case",
                table: "publishers");

            migrationBuilder.DropColumn(
                name: "name_lower_case",
                table: "genres");

            migrationBuilder.DropColumn(
                name: "title_lower_case",
                table: "games");

            migrationBuilder.DropColumn(
                name: "name_lower_case",
                table: "developers");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "genres",
                type: "character varying(64)",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(32)",
                oldMaxLength: 32);
        }
    }
}
