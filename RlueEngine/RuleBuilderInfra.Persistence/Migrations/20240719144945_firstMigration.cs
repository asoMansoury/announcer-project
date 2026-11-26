using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RuleBuilderInfra.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class firstMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.CreateTable(
                name: "RuleEng_Action_Entity",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceAssembly = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ServiceName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryService = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RuleEng_Action_Entity", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RuleEng_Condition_Entity",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RuleEng_Condition_Entity", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RuleEng_FieldTypes_Entity",
                schema: "dbo",
                columns: table => new
                {
                    FieldTypeCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FieldType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssemblyName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RuleEng_FieldTypes_Entity", x => x.FieldTypeCode);
                });

            migrationBuilder.CreateTable(
                name: "RuleEng_OperatorTypes_Entity",
                schema: "dbo",
                columns: table => new
                {
                    OperatorTypeCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RuleEng_OperatorTypes_Entity", x => x.OperatorTypeCode);
                });

            migrationBuilder.CreateTable(
                name: "RuleEng_RuleEntity_Entity",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EntityCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EntityCategoryCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RuleName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    QueryExpression = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RuleEng_RuleEntity_Entity", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RuleEng_ActionProperties_Entity",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PropertyType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ActionEntityID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RuleEng_ActionProperties_Entity", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RuleEng_ActionProperties_Entity_RuleEng_Action_Entity_ActionEntityID",
                        column: x => x.ActionEntityID,
                        principalSchema: "dbo",
                        principalTable: "RuleEng_Action_Entity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RuleEng_FiledOperatorJoining_Entity",
                schema: "dbo",
                columns: table => new
                {
                    OperatorTypeCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FieldTypeCode = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RuleEng_FiledOperatorJoining_Entity", x => new { x.OperatorTypeCode, x.FieldTypeCode });
                    table.ForeignKey(
                        name: "FK_RuleEng_FiledOperatorJoining_Entity_RuleEng_FieldTypes_Entity_FieldTypeCode",
                        column: x => x.FieldTypeCode,
                        principalSchema: "dbo",
                        principalTable: "RuleEng_FieldTypes_Entity",
                        principalColumn: "FieldTypeCode",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RuleEng_FiledOperatorJoining_Entity_RuleEng_OperatorTypes_Entity_OperatorTypeCode",
                        column: x => x.OperatorTypeCode,
                        principalSchema: "dbo",
                        principalTable: "RuleEng_OperatorTypes_Entity",
                        principalColumn: "OperatorTypeCode",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RuleEng_ActionRule_Entity",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RuleEntityID = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ActionEntityID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RuleEng_ActionRule_Entity", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RuleEng_ActionRule_Entity_RuleEng_Action_Entity_ActionEntityID",
                        column: x => x.ActionEntityID,
                        principalSchema: "dbo",
                        principalTable: "RuleEng_Action_Entity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RuleEng_ActionRule_Entity_RuleEng_RuleEntity_Entity_RuleEntityID",
                        column: x => x.RuleEntityID,
                        principalSchema: "dbo",
                        principalTable: "RuleEng_RuleEntity_Entity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RuleEng_ConditionRule_Entity",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ParentId = table.Column<int>(type: "int", nullable: true),
                    RuleEntityId = table.Column<long>(type: "bigint", nullable: true),
                    OperatorTypeCode = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ConditionCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConditionEntityId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RuleEng_ConditionRule_Entity", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RuleEng_ConditionRule_Entity_RuleEng_ConditionRule_Entity_ParentId",
                        column: x => x.ParentId,
                        principalSchema: "dbo",
                        principalTable: "RuleEng_ConditionRule_Entity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RuleEng_ConditionRule_Entity_RuleEng_Condition_Entity_ConditionEntityId",
                        column: x => x.ConditionEntityId,
                        principalSchema: "dbo",
                        principalTable: "RuleEng_Condition_Entity",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RuleEng_ConditionRule_Entity_RuleEng_OperatorTypes_Entity_OperatorTypeCode",
                        column: x => x.OperatorTypeCode,
                        principalSchema: "dbo",
                        principalTable: "RuleEng_OperatorTypes_Entity",
                        principalColumn: "OperatorTypeCode");
                    table.ForeignKey(
                        name: "FK_RuleEng_ConditionRule_Entity_RuleEng_RuleEntity_Entity_RuleEntityId",
                        column: x => x.RuleEntityId,
                        principalSchema: "dbo",
                        principalTable: "RuleEng_RuleEntity_Entity",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ActionRulePropertiesEntity",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ActionRuleEntityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ActionPropertyEntityId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActionRulePropertiesEntity", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ActionRulePropertiesEntity_RuleEng_ActionProperties_Entity_ActionPropertyEntityId",
                        column: x => x.ActionPropertyEntityId,
                        principalSchema: "dbo",
                        principalTable: "RuleEng_ActionProperties_Entity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ActionRulePropertiesEntity_RuleEng_ActionRule_Entity_ActionRuleEntityId",
                        column: x => x.ActionRuleEntityId,
                        principalSchema: "dbo",
                        principalTable: "RuleEng_ActionRule_Entity",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "RuleEng_Condition_Entity",
                columns: new[] { "Id", "Code", "Name" },
                values: new object[,]
                {
                    { 1, "AND", "And" },
                    { 2, "OR", "Or" }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "RuleEng_FieldTypes_Entity",
                columns: new[] { "FieldTypeCode", "AssemblyName", "FieldType" },
                values: new object[,]
                {
                    { "DT", "System.DateTime", "DateTime" },
                    { "Int32", "System.Int32", "Int32" },
                    { "Int64", "System.Int64", "Int64" },
                    { "ST", "System.String", "String" }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "RuleEng_OperatorTypes_Entity",
                columns: new[] { "OperatorTypeCode", "Name" },
                values: new object[,]
                {
                    { "Cte", "Contains" },
                    { "Eq", "Equal" },
                    { "Gt", "GreaterThan" },
                    { "Gte", "GreaterThanOrEqual" },
                    { "Lt", "LessThan" },
                    { "Lte", "LessThanOrEqual" },
                    { "NEq", "NotEqual" },
                    { "Stw", "StartsWith" }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "RuleEng_FiledOperatorJoining_Entity",
                columns: new[] { "FieldTypeCode", "OperatorTypeCode" },
                values: new object[,]
                {
                    { "DT", "Eq" },
                    { "Int32", "Eq" },
                    { "ST", "Eq" },
                    { "Int32", "Gt" },
                    { "Int32", "Gte" },
                    { "Int32", "Lt" },
                    { "Int32", "Lte" },
                    { "Int32", "NEq" },
                    { "ST", "NEq" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ActionRulePropertiesEntity_ActionPropertyEntityId",
                schema: "dbo",
                table: "ActionRulePropertiesEntity",
                column: "ActionPropertyEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_ActionRulePropertiesEntity_ActionRuleEntityId",
                schema: "dbo",
                table: "ActionRulePropertiesEntity",
                column: "ActionRuleEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_RuleEng_ActionProperties_Entity_ActionEntityID",
                schema: "dbo",
                table: "RuleEng_ActionProperties_Entity",
                column: "ActionEntityID");

            migrationBuilder.CreateIndex(
                name: "IX_RuleEng_ActionRule_Entity_ActionEntityID",
                schema: "dbo",
                table: "RuleEng_ActionRule_Entity",
                column: "ActionEntityID");

            migrationBuilder.CreateIndex(
                name: "IX_RuleEng_ActionRule_Entity_RuleEntityID",
                schema: "dbo",
                table: "RuleEng_ActionRule_Entity",
                column: "RuleEntityID");

            migrationBuilder.CreateIndex(
                name: "IX_RuleEng_ConditionRule_Entity_ConditionEntityId",
                schema: "dbo",
                table: "RuleEng_ConditionRule_Entity",
                column: "ConditionEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_RuleEng_ConditionRule_Entity_OperatorTypeCode",
                schema: "dbo",
                table: "RuleEng_ConditionRule_Entity",
                column: "OperatorTypeCode");

            migrationBuilder.CreateIndex(
                name: "IX_RuleEng_ConditionRule_Entity_ParentId",
                schema: "dbo",
                table: "RuleEng_ConditionRule_Entity",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_RuleEng_ConditionRule_Entity_RuleEntityId",
                schema: "dbo",
                table: "RuleEng_ConditionRule_Entity",
                column: "RuleEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_RuleEng_FieldTypes_Entity_FieldTypeCode",
                schema: "dbo",
                table: "RuleEng_FieldTypes_Entity",
                column: "FieldTypeCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RuleEng_FiledOperatorJoining_Entity_FieldTypeCode",
                schema: "dbo",
                table: "RuleEng_FiledOperatorJoining_Entity",
                column: "FieldTypeCode");

            migrationBuilder.CreateIndex(
                name: "IX_RuleEng_RuleEntity_Entity_QueryExpression",
                schema: "dbo",
                table: "RuleEng_RuleEntity_Entity",
                column: "QueryExpression",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActionRulePropertiesEntity",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "RuleEng_ConditionRule_Entity",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "RuleEng_FiledOperatorJoining_Entity",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "RuleEng_ActionProperties_Entity",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "RuleEng_ActionRule_Entity",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "RuleEng_Condition_Entity",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "RuleEng_FieldTypes_Entity",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "RuleEng_OperatorTypes_Entity",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "RuleEng_Action_Entity",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "RuleEng_RuleEntity_Entity",
                schema: "dbo");
        }
    }
}
