using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RuleBuilderInfra.Persistence.Migrations.MainDatabaseMigrations
{
    /// <inheritdoc />
    public partial class addDateTimetoFakeEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "PlayWeek",
                table: "fakeDataEntities",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "fakeDataEntities",
                keyColumn: "Id",
                keyValue: 1,
                column: "PlayWeek",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "fakeDataEntities",
                keyColumn: "Id",
                keyValue: 2,
                column: "PlayWeek",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "fakeDataEntities",
                keyColumn: "Id",
                keyValue: 3,
                column: "PlayWeek",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "fakeDataEntities",
                keyColumn: "Id",
                keyValue: 4,
                column: "PlayWeek",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "fakeDataEntities",
                keyColumn: "Id",
                keyValue: 5,
                column: "PlayWeek",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "fakeDataEntities",
                keyColumn: "Id",
                keyValue: 6,
                column: "PlayWeek",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "fakeDataEntities",
                keyColumn: "Id",
                keyValue: 7,
                column: "PlayWeek",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PlayWeek",
                table: "fakeDataEntities");
        }
    }
}
