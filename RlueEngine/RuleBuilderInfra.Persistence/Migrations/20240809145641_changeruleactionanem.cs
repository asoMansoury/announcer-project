using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RuleBuilderInfra.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class changeruleactionanem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ActionRulePropertiesEntity_RuleEng_ActionProperties_Entity_ActionPropertyEntityId",
                schema: "dbo",
                table: "ActionRulePropertiesEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_ActionRulePropertiesEntity_RuleEng_ActionRule_Entity_ActionRuleEntityId",
                schema: "dbo",
                table: "ActionRulePropertiesEntity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ActionRulePropertiesEntity",
                schema: "dbo",
                table: "ActionRulePropertiesEntity");

            migrationBuilder.RenameTable(
                name: "ActionRulePropertiesEntity",
                schema: "dbo",
                newName: "RuleEng_ActionRuleProperties_Entity",
                newSchema: "dbo");

            migrationBuilder.RenameIndex(
                name: "IX_ActionRulePropertiesEntity_ActionRuleEntityId",
                schema: "dbo",
                table: "RuleEng_ActionRuleProperties_Entity",
                newName: "IX_RuleEng_ActionRuleProperties_Entity_ActionRuleEntityId");

            migrationBuilder.RenameIndex(
                name: "IX_ActionRulePropertiesEntity_ActionPropertyEntityId",
                schema: "dbo",
                table: "RuleEng_ActionRuleProperties_Entity",
                newName: "IX_RuleEng_ActionRuleProperties_Entity_ActionPropertyEntityId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RuleEng_ActionRuleProperties_Entity",
                schema: "dbo",
                table: "RuleEng_ActionRuleProperties_Entity",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RuleEng_ActionRuleProperties_Entity_RuleEng_ActionProperties_Entity_ActionPropertyEntityId",
                schema: "dbo",
                table: "RuleEng_ActionRuleProperties_Entity",
                column: "ActionPropertyEntityId",
                principalSchema: "dbo",
                principalTable: "RuleEng_ActionProperties_Entity",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RuleEng_ActionRuleProperties_Entity_RuleEng_ActionRule_Entity_ActionRuleEntityId",
                schema: "dbo",
                table: "RuleEng_ActionRuleProperties_Entity",
                column: "ActionRuleEntityId",
                principalSchema: "dbo",
                principalTable: "RuleEng_ActionRule_Entity",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RuleEng_ActionRuleProperties_Entity_RuleEng_ActionProperties_Entity_ActionPropertyEntityId",
                schema: "dbo",
                table: "RuleEng_ActionRuleProperties_Entity");

            migrationBuilder.DropForeignKey(
                name: "FK_RuleEng_ActionRuleProperties_Entity_RuleEng_ActionRule_Entity_ActionRuleEntityId",
                schema: "dbo",
                table: "RuleEng_ActionRuleProperties_Entity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RuleEng_ActionRuleProperties_Entity",
                schema: "dbo",
                table: "RuleEng_ActionRuleProperties_Entity");

            migrationBuilder.RenameTable(
                name: "RuleEng_ActionRuleProperties_Entity",
                schema: "dbo",
                newName: "ActionRulePropertiesEntity",
                newSchema: "dbo");

            migrationBuilder.RenameIndex(
                name: "IX_RuleEng_ActionRuleProperties_Entity_ActionRuleEntityId",
                schema: "dbo",
                table: "ActionRulePropertiesEntity",
                newName: "IX_ActionRulePropertiesEntity_ActionRuleEntityId");

            migrationBuilder.RenameIndex(
                name: "IX_RuleEng_ActionRuleProperties_Entity_ActionPropertyEntityId",
                schema: "dbo",
                table: "ActionRulePropertiesEntity",
                newName: "IX_ActionRulePropertiesEntity_ActionPropertyEntityId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ActionRulePropertiesEntity",
                schema: "dbo",
                table: "ActionRulePropertiesEntity",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ActionRulePropertiesEntity_RuleEng_ActionProperties_Entity_ActionPropertyEntityId",
                schema: "dbo",
                table: "ActionRulePropertiesEntity",
                column: "ActionPropertyEntityId",
                principalSchema: "dbo",
                principalTable: "RuleEng_ActionProperties_Entity",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ActionRulePropertiesEntity_RuleEng_ActionRule_Entity_ActionRuleEntityId",
                schema: "dbo",
                table: "ActionRulePropertiesEntity",
                column: "ActionRuleEntityId",
                principalSchema: "dbo",
                principalTable: "RuleEng_ActionRule_Entity",
                principalColumn: "Id");
        }
    }
}
