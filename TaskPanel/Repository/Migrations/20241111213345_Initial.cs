using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Repository.Migrations
{
    public partial class Initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            /*migrationBuilder.DropForeignKey(
                name: "FK_PanelTasks_Bin_BinId",
                table: "PanelTasks");
                */

            migrationBuilder.AddForeignKey(
                name: "FK_PanelTasks_Bin_BinId",
                table: "PanelTasks",
                column: "BinId",
                principalTable: "Bin",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PanelTasks_Bin_BinId",
                table: "PanelTasks");

            /*migrationBuilder.AddForeignKey(
                name: "FK_PanelTasks_Bin_BinId",
                table: "PanelTasks",
                column: "BinId",
                principalTable: "Bin",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);*/
        }
    }
}
