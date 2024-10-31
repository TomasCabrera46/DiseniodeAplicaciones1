using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Repository.Migrations
{
    public partial class panelandtasks : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_PanelTask_PanelTaskId",
                table: "Comments");

            migrationBuilder.DropForeignKey(
                name: "FK_Panel_Teams_PanelTeamId",
                table: "Panel");

            migrationBuilder.DropForeignKey(
                name: "FK_Panel_Users_CreatorUserId",
                table: "Panel");

            migrationBuilder.DropForeignKey(
                name: "FK_PanelTask_Bin_BinId",
                table: "PanelTask");

            migrationBuilder.DropForeignKey(
                name: "FK_PanelTask_Panel_PanelId",
                table: "PanelTask");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PanelTask",
                table: "PanelTask");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Panel",
                table: "Panel");

            migrationBuilder.RenameTable(
                name: "PanelTask",
                newName: "PanelTasks");

            migrationBuilder.RenameTable(
                name: "Panel",
                newName: "Panels");

            migrationBuilder.RenameIndex(
                name: "IX_PanelTask_PanelId",
                table: "PanelTasks",
                newName: "IX_PanelTasks_PanelId");

            migrationBuilder.RenameIndex(
                name: "IX_PanelTask_BinId",
                table: "PanelTasks",
                newName: "IX_PanelTasks_BinId");

            migrationBuilder.RenameIndex(
                name: "IX_Panel_PanelTeamId",
                table: "Panels",
                newName: "IX_Panels_PanelTeamId");

            migrationBuilder.RenameIndex(
                name: "IX_Panel_CreatorUserId",
                table: "Panels",
                newName: "IX_Panels_CreatorUserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PanelTasks",
                table: "PanelTasks",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Panels",
                table: "Panels",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_PanelTasks_PanelTaskId",
                table: "Comments",
                column: "PanelTaskId",
                principalTable: "PanelTasks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Panels_Teams_PanelTeamId",
                table: "Panels",
                column: "PanelTeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Panels_Users_CreatorUserId",
                table: "Panels",
                column: "CreatorUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PanelTasks_Bin_BinId",
                table: "PanelTasks",
                column: "BinId",
                principalTable: "Bin",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PanelTasks_Panels_PanelId",
                table: "PanelTasks",
                column: "PanelId",
                principalTable: "Panels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_PanelTasks_PanelTaskId",
                table: "Comments");

            migrationBuilder.DropForeignKey(
                name: "FK_Panels_Teams_PanelTeamId",
                table: "Panels");

            migrationBuilder.DropForeignKey(
                name: "FK_Panels_Users_CreatorUserId",
                table: "Panels");

            migrationBuilder.DropForeignKey(
                name: "FK_PanelTasks_Bin_BinId",
                table: "PanelTasks");

            migrationBuilder.DropForeignKey(
                name: "FK_PanelTasks_Panels_PanelId",
                table: "PanelTasks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PanelTasks",
                table: "PanelTasks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Panels",
                table: "Panels");

            migrationBuilder.RenameTable(
                name: "PanelTasks",
                newName: "PanelTask");

            migrationBuilder.RenameTable(
                name: "Panels",
                newName: "Panel");

            migrationBuilder.RenameIndex(
                name: "IX_PanelTasks_PanelId",
                table: "PanelTask",
                newName: "IX_PanelTask_PanelId");

            migrationBuilder.RenameIndex(
                name: "IX_PanelTasks_BinId",
                table: "PanelTask",
                newName: "IX_PanelTask_BinId");

            migrationBuilder.RenameIndex(
                name: "IX_Panels_PanelTeamId",
                table: "Panel",
                newName: "IX_Panel_PanelTeamId");

            migrationBuilder.RenameIndex(
                name: "IX_Panels_CreatorUserId",
                table: "Panel",
                newName: "IX_Panel_CreatorUserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PanelTask",
                table: "PanelTask",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Panel",
                table: "Panel",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_PanelTask_PanelTaskId",
                table: "Comments",
                column: "PanelTaskId",
                principalTable: "PanelTask",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Panel_Teams_PanelTeamId",
                table: "Panel",
                column: "PanelTeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Panel_Users_CreatorUserId",
                table: "Panel",
                column: "CreatorUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PanelTask_Bin_BinId",
                table: "PanelTask",
                column: "BinId",
                principalTable: "Bin",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PanelTask_Panel_PanelId",
                table: "PanelTask",
                column: "PanelId",
                principalTable: "Panel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
