using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FurShield.Migrations
{
    /// <inheritdoc />
    public partial class addingnewtabletodatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AdoptablePets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ShelterId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Species = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Breed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HealthStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsAdopted = table.Column<bool>(type: "bit", nullable: false),
                    ListedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AdoptedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AdopterEmail = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdoptablePets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdoptablePets_AspNetUsers_ShelterId",
                        column: x => x.ShelterId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CareArticles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VideoUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Summary = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Tags = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AuthorId = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CareArticles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CareArticles_AspNetUsers_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AdoptionInterests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdoptablePetId = table.Column<int>(type: "int", nullable: false),
                    AdopterEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdopterName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdopterPhone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ShelterResponse = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SubmittedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ResponseDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdoptionInterests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdoptionInterests_AdoptablePets_AdoptablePetId",
                        column: x => x.AdoptablePetId,
                        principalTable: "AdoptablePets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PetCareLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdoptablePetId = table.Column<int>(type: "int", nullable: false),
                    CareType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CareDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CaregiverName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PetCareLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PetCareLogs_AdoptablePets_AdoptablePetId",
                        column: x => x.AdoptablePetId,
                        principalTable: "AdoptablePets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdoptablePets_ShelterId",
                table: "AdoptablePets",
                column: "ShelterId");

            migrationBuilder.CreateIndex(
                name: "IX_AdoptionInterests_AdoptablePetId",
                table: "AdoptionInterests",
                column: "AdoptablePetId");

            migrationBuilder.CreateIndex(
                name: "IX_CareArticles_AuthorId",
                table: "CareArticles",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_PetCareLogs_AdoptablePetId",
                table: "PetCareLogs",
                column: "AdoptablePetId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdoptionInterests");

            migrationBuilder.DropTable(
                name: "CareArticles");

            migrationBuilder.DropTable(
                name: "PetCareLogs");

            migrationBuilder.DropTable(
                name: "AdoptablePets");
        }
    }
}
