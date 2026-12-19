using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AbdessattarBouchfira_MVC.Migrations
{
    /// <inheritdoc />
    public partial class RenommageTables2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Consultation_Patients_PatientId",
                table: "Consultation");

            migrationBuilder.DropForeignKey(
                name: "FK_Facture_Patients_PatientId",
                table: "Facture");

            migrationBuilder.DropForeignKey(
                name: "FK_RendezVous_Patients_PatientId",
                table: "RendezVous");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Patients",
                table: "Patients");

            migrationBuilder.RenameTable(
                name: "Patients",
                newName: "Patient");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Patient",
                table: "Patient",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Consultation_Patient_PatientId",
                table: "Consultation",
                column: "PatientId",
                principalTable: "Patient",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Facture_Patient_PatientId",
                table: "Facture",
                column: "PatientId",
                principalTable: "Patient",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RendezVous_Patient_PatientId",
                table: "RendezVous",
                column: "PatientId",
                principalTable: "Patient",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Consultation_Patient_PatientId",
                table: "Consultation");

            migrationBuilder.DropForeignKey(
                name: "FK_Facture_Patient_PatientId",
                table: "Facture");

            migrationBuilder.DropForeignKey(
                name: "FK_RendezVous_Patient_PatientId",
                table: "RendezVous");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Patient",
                table: "Patient");

            migrationBuilder.RenameTable(
                name: "Patient",
                newName: "Patients");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Patients",
                table: "Patients",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Consultation_Patients_PatientId",
                table: "Consultation",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Facture_Patients_PatientId",
                table: "Facture",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RendezVous_Patients_PatientId",
                table: "RendezVous",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
