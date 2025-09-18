using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FurShield.Migrations
{
    /// <inheritdoc />
    public partial class abcdefh1323 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ToTime",
                table: "AspNetUsers",
                newName: "ProfileImagePath");

            migrationBuilder.RenameColumn(
                name: "FromTime",
                table: "AspNetUsers",
                newName: "MorningTo");

            migrationBuilder.AddColumn<string>(
                name: "AfternoonFrom",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AfternoonTo",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EveningFrom",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EveningTo",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MorningFrom",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AfternoonFrom",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "AfternoonTo",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "EveningFrom",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "EveningTo",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "MorningFrom",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "ProfileImagePath",
                table: "AspNetUsers",
                newName: "ToTime");

            migrationBuilder.RenameColumn(
                name: "MorningTo",
                table: "AspNetUsers",
                newName: "FromTime");
        }
    }
}
