using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RuleBuilderInfra.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class addBooleanToFieldType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "dbo",
                table: "RuleEng_FieldTypes_Entity",
                columns: new[] { "FieldTypeCode", "AssemblyName", "FieldType" },
                values: new object[] { "BL", "System.Boolean", "Boolean" });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "RuleEng_FiledOperatorJoining_Entity",
                columns: new[] { "FieldTypeCode", "OperatorTypeCode" },
                values: new object[] { "BL", "Eq" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "RuleEng_FiledOperatorJoining_Entity",
                keyColumns: new[] { "FieldTypeCode", "OperatorTypeCode" },
                keyValues: new object[] { "BL", "Eq" });

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "RuleEng_FieldTypes_Entity",
                keyColumn: "FieldTypeCode",
                keyValue: "BL");
        }
    }
}
