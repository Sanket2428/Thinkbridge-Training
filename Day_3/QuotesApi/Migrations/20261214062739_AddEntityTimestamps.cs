
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuotesApi.Migrations
{
    /// <inheritdoc />
    public partial class AddEntityTimestamps : Migration
    {
        private static readonly DateTimeOffset ExistingRecordsTimestamp =
            new(2026, 12, 14, 0, 0, 0, TimeSpan.Zero);

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // USERS: Add nullable first so existing records can be backfilled.
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CreatedAt",
                table: "Users",
                type: "TEXT",
                nullable: true);

            migrationBuilder.Sql(
                "UPDATE Users SET CreatedAt = '2026-12-14 00:00:00+00:00' " +
                "WHERE CreatedAt IS NULL;");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "CreatedAt",
                table: "Users",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(DateTimeOffset),
                oldType: "TEXT",
                oldNullable: true);

            // QUOTES: CreatedAt
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CreatedAt",
                table: "Quotes",
                type: "TEXT",
                nullable: false,
                defaultValue: ExistingRecordsTimestamp);

            // QUOTES: DeletedAt and UpdatedAt
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "DeletedAt",
                table: "Quotes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "UpdatedAt",
                table: "Quotes",
                type: "TEXT",
                nullable: true);

            // COLLECTIONS: CreatedAt
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CreatedAt",
                table: "Collections",
                type: "TEXT",
                nullable: false,
                defaultValue: ExistingRecordsTimestamp);

            // COLLECTIONS: UpdatedAt
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "UpdatedAt",
                table: "Collections",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Quotes");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Quotes");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Quotes");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Collections");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Collections");
        }
    }
}
