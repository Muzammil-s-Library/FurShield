using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FurShield.Migrations
{
    /// <inheritdoc />
    public partial class addingfieldindb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TreatmentHistories_Pets_PetId",
                table: "TreatmentHistories");

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "TreatmentHistories",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "TreatmentHistories",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Diagnosis",
                table: "TreatmentHistories",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FollowUpActions",
                table: "TreatmentHistories",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LabResults",
                table: "TreatmentHistories",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PetId1",
                table: "TreatmentHistories",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrescribedMedication",
                table: "TreatmentHistories",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Symptoms",
                table: "TreatmentHistories",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "TreatmentDate",
                table: "TreatmentHistories",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "VeterinarianId",
                table: "TreatmentHistories",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Gender",
                table: "Pets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "VaccinationDate",
                table: "PetHealthRecords",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "Vaccination",
                table: "PetHealthRecords",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "TreatmentDate",
                table: "PetHealthRecords",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "Treatment",
                table: "PetHealthRecords",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Illness",
                table: "PetHealthRecords",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Allergy",
                table: "PetHealthRecords",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "PetHealthRecords",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "PetHealthRecords",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DocumentUrl",
                table: "PetHealthRecords",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RecordDate",
                table: "PetHealthRecords",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "RecordType",
                table: "PetHealthRecords",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "VeterinarianName",
                table: "PetHealthRecords",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TreatmentHistories_PetId1",
                table: "TreatmentHistories",
                column: "PetId1");

            migrationBuilder.CreateIndex(
                name: "IX_TreatmentHistories_VeterinarianId",
                table: "TreatmentHistories",
                column: "VeterinarianId");

            migrationBuilder.AddForeignKey(
                name: "FK_TreatmentHistories_AspNetUsers_VeterinarianId",
                table: "TreatmentHistories",
                column: "VeterinarianId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TreatmentHistories_Pets_PetId",
                table: "TreatmentHistories",
                column: "PetId",
                principalTable: "Pets",
                principalColumn: "PetId");

            migrationBuilder.AddForeignKey(
                name: "FK_TreatmentHistories_Pets_PetId1",
                table: "TreatmentHistories",
                column: "PetId1",
                principalTable: "Pets",
                principalColumn: "PetId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TreatmentHistories_AspNetUsers_VeterinarianId",
                table: "TreatmentHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_TreatmentHistories_Pets_PetId",
                table: "TreatmentHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_TreatmentHistories_Pets_PetId1",
                table: "TreatmentHistories");

            migrationBuilder.DropIndex(
                name: "IX_TreatmentHistories_PetId1",
                table: "TreatmentHistories");

            migrationBuilder.DropIndex(
                name: "IX_TreatmentHistories_VeterinarianId",
                table: "TreatmentHistories");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "TreatmentHistories");

            migrationBuilder.DropColumn(
                name: "Diagnosis",
                table: "TreatmentHistories");

            migrationBuilder.DropColumn(
                name: "FollowUpActions",
                table: "TreatmentHistories");

            migrationBuilder.DropColumn(
                name: "LabResults",
                table: "TreatmentHistories");

            migrationBuilder.DropColumn(
                name: "PetId1",
                table: "TreatmentHistories");

            migrationBuilder.DropColumn(
                name: "PrescribedMedication",
                table: "TreatmentHistories");

            migrationBuilder.DropColumn(
                name: "Symptoms",
                table: "TreatmentHistories");

            migrationBuilder.DropColumn(
                name: "TreatmentDate",
                table: "TreatmentHistories");

            migrationBuilder.DropColumn(
                name: "VeterinarianId",
                table: "TreatmentHistories");

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "Pets");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "PetHealthRecords");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "PetHealthRecords");

            migrationBuilder.DropColumn(
                name: "DocumentUrl",
                table: "PetHealthRecords");

            migrationBuilder.DropColumn(
                name: "RecordDate",
                table: "PetHealthRecords");

            migrationBuilder.DropColumn(
                name: "RecordType",
                table: "PetHealthRecords");

            migrationBuilder.DropColumn(
                name: "VeterinarianName",
                table: "PetHealthRecords");

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "TreatmentHistories",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "VaccinationDate",
                table: "PetHealthRecords",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Vaccination",
                table: "PetHealthRecords",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "TreatmentDate",
                table: "PetHealthRecords",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Treatment",
                table: "PetHealthRecords",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Illness",
                table: "PetHealthRecords",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Allergy",
                table: "PetHealthRecords",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_TreatmentHistories_Pets_PetId",
                table: "TreatmentHistories",
                column: "PetId",
                principalTable: "Pets",
                principalColumn: "PetId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
