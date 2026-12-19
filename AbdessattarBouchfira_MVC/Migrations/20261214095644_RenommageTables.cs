using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AbdessattarBouchfira_MVC.Migrations
{
    /// <inheritdoc />
    public partial class RenommageTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Consultations_Patients_PatientId",
                table: "Consultations");

            migrationBuilder.DropForeignKey(
                name: "FK_Consultations_RendezVous_RendezVousId",
                table: "Consultations");

            migrationBuilder.DropForeignKey(
                name: "FK_Factures_Consultations_ConsultationId",
                table: "Factures");

            migrationBuilder.DropForeignKey(
                name: "FK_Factures_Patients_PatientId",
                table: "Factures");

            migrationBuilder.DropForeignKey(
                name: "FK_Medecins_Specialites_SpecialiteId",
                table: "Medecins");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdonnanceMedicaments_Medicaments_MedicamentId",
                table: "OrdonnanceMedicaments");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdonnanceMedicaments_Ordonnances_OrdonnanceId",
                table: "OrdonnanceMedicaments");

            migrationBuilder.DropForeignKey(
                name: "FK_Ordonnances_Consultations_ConsultationId",
                table: "Ordonnances");

            migrationBuilder.DropForeignKey(
                name: "FK_RendezVous_Medecins_MedecinId",
                table: "RendezVous");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Specialites",
                table: "Specialites");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Ordonnances",
                table: "Ordonnances");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrdonnanceMedicaments",
                table: "OrdonnanceMedicaments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Medicaments",
                table: "Medicaments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Medecins",
                table: "Medecins");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Factures",
                table: "Factures");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Consultations",
                table: "Consultations");

            migrationBuilder.RenameTable(
                name: "Specialites",
                newName: "Specialite");

            migrationBuilder.RenameTable(
                name: "Ordonnances",
                newName: "Ordonnance");

            migrationBuilder.RenameTable(
                name: "OrdonnanceMedicaments",
                newName: "OrdonnanceMedicament");

            migrationBuilder.RenameTable(
                name: "Medicaments",
                newName: "Medicament");

            migrationBuilder.RenameTable(
                name: "Medecins",
                newName: "Medecin");

            migrationBuilder.RenameTable(
                name: "Factures",
                newName: "Facture");

            migrationBuilder.RenameTable(
                name: "Consultations",
                newName: "Consultation");

            migrationBuilder.RenameIndex(
                name: "IX_Ordonnances_ConsultationId",
                table: "Ordonnance",
                newName: "IX_Ordonnance_ConsultationId");

            migrationBuilder.RenameIndex(
                name: "IX_OrdonnanceMedicaments_MedicamentId",
                table: "OrdonnanceMedicament",
                newName: "IX_OrdonnanceMedicament_MedicamentId");

            migrationBuilder.RenameIndex(
                name: "IX_Medecins_SpecialiteId",
                table: "Medecin",
                newName: "IX_Medecin_SpecialiteId");

            migrationBuilder.RenameIndex(
                name: "IX_Factures_PatientId",
                table: "Facture",
                newName: "IX_Facture_PatientId");

            migrationBuilder.RenameIndex(
                name: "IX_Factures_ConsultationId",
                table: "Facture",
                newName: "IX_Facture_ConsultationId");

            migrationBuilder.RenameIndex(
                name: "IX_Consultations_RendezVousId",
                table: "Consultation",
                newName: "IX_Consultation_RendezVousId");

            migrationBuilder.RenameIndex(
                name: "IX_Consultations_PatientId",
                table: "Consultation",
                newName: "IX_Consultation_PatientId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Specialite",
                table: "Specialite",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Ordonnance",
                table: "Ordonnance",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrdonnanceMedicament",
                table: "OrdonnanceMedicament",
                columns: new[] { "OrdonnanceId", "MedicamentId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Medicament",
                table: "Medicament",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Medecin",
                table: "Medecin",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Facture",
                table: "Facture",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Consultation",
                table: "Consultation",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Consultation_Patients_PatientId",
                table: "Consultation",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Consultation_RendezVous_RendezVousId",
                table: "Consultation",
                column: "RendezVousId",
                principalTable: "RendezVous",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Facture_Consultation_ConsultationId",
                table: "Facture",
                column: "ConsultationId",
                principalTable: "Consultation",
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
                name: "FK_Medecin_Specialite_SpecialiteId",
                table: "Medecin",
                column: "SpecialiteId",
                principalTable: "Specialite",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Ordonnance_Consultation_ConsultationId",
                table: "Ordonnance",
                column: "ConsultationId",
                principalTable: "Consultation",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrdonnanceMedicament_Medicament_MedicamentId",
                table: "OrdonnanceMedicament",
                column: "MedicamentId",
                principalTable: "Medicament",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrdonnanceMedicament_Ordonnance_OrdonnanceId",
                table: "OrdonnanceMedicament",
                column: "OrdonnanceId",
                principalTable: "Ordonnance",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RendezVous_Medecin_MedecinId",
                table: "RendezVous",
                column: "MedecinId",
                principalTable: "Medecin",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Consultation_Patients_PatientId",
                table: "Consultation");

            migrationBuilder.DropForeignKey(
                name: "FK_Consultation_RendezVous_RendezVousId",
                table: "Consultation");

            migrationBuilder.DropForeignKey(
                name: "FK_Facture_Consultation_ConsultationId",
                table: "Facture");

            migrationBuilder.DropForeignKey(
                name: "FK_Facture_Patients_PatientId",
                table: "Facture");

            migrationBuilder.DropForeignKey(
                name: "FK_Medecin_Specialite_SpecialiteId",
                table: "Medecin");

            migrationBuilder.DropForeignKey(
                name: "FK_Ordonnance_Consultation_ConsultationId",
                table: "Ordonnance");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdonnanceMedicament_Medicament_MedicamentId",
                table: "OrdonnanceMedicament");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdonnanceMedicament_Ordonnance_OrdonnanceId",
                table: "OrdonnanceMedicament");

            migrationBuilder.DropForeignKey(
                name: "FK_RendezVous_Medecin_MedecinId",
                table: "RendezVous");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Specialite",
                table: "Specialite");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrdonnanceMedicament",
                table: "OrdonnanceMedicament");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Ordonnance",
                table: "Ordonnance");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Medicament",
                table: "Medicament");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Medecin",
                table: "Medecin");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Facture",
                table: "Facture");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Consultation",
                table: "Consultation");

            migrationBuilder.RenameTable(
                name: "Specialite",
                newName: "Specialites");

            migrationBuilder.RenameTable(
                name: "OrdonnanceMedicament",
                newName: "OrdonnanceMedicaments");

            migrationBuilder.RenameTable(
                name: "Ordonnance",
                newName: "Ordonnances");

            migrationBuilder.RenameTable(
                name: "Medicament",
                newName: "Medicaments");

            migrationBuilder.RenameTable(
                name: "Medecin",
                newName: "Medecins");

            migrationBuilder.RenameTable(
                name: "Facture",
                newName: "Factures");

            migrationBuilder.RenameTable(
                name: "Consultation",
                newName: "Consultations");

            migrationBuilder.RenameIndex(
                name: "IX_OrdonnanceMedicament_MedicamentId",
                table: "OrdonnanceMedicaments",
                newName: "IX_OrdonnanceMedicaments_MedicamentId");

            migrationBuilder.RenameIndex(
                name: "IX_Ordonnance_ConsultationId",
                table: "Ordonnances",
                newName: "IX_Ordonnances_ConsultationId");

            migrationBuilder.RenameIndex(
                name: "IX_Medecin_SpecialiteId",
                table: "Medecins",
                newName: "IX_Medecins_SpecialiteId");

            migrationBuilder.RenameIndex(
                name: "IX_Facture_PatientId",
                table: "Factures",
                newName: "IX_Factures_PatientId");

            migrationBuilder.RenameIndex(
                name: "IX_Facture_ConsultationId",
                table: "Factures",
                newName: "IX_Factures_ConsultationId");

            migrationBuilder.RenameIndex(
                name: "IX_Consultation_RendezVousId",
                table: "Consultations",
                newName: "IX_Consultations_RendezVousId");

            migrationBuilder.RenameIndex(
                name: "IX_Consultation_PatientId",
                table: "Consultations",
                newName: "IX_Consultations_PatientId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Specialites",
                table: "Specialites",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrdonnanceMedicaments",
                table: "OrdonnanceMedicaments",
                columns: new[] { "OrdonnanceId", "MedicamentId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Ordonnances",
                table: "Ordonnances",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Medicaments",
                table: "Medicaments",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Medecins",
                table: "Medecins",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Factures",
                table: "Factures",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Consultations",
                table: "Consultations",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Consultations_Patients_PatientId",
                table: "Consultations",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Consultations_RendezVous_RendezVousId",
                table: "Consultations",
                column: "RendezVousId",
                principalTable: "RendezVous",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Factures_Consultations_ConsultationId",
                table: "Factures",
                column: "ConsultationId",
                principalTable: "Consultations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Factures_Patients_PatientId",
                table: "Factures",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Medecins_Specialites_SpecialiteId",
                table: "Medecins",
                column: "SpecialiteId",
                principalTable: "Specialites",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrdonnanceMedicaments_Medicaments_MedicamentId",
                table: "OrdonnanceMedicaments",
                column: "MedicamentId",
                principalTable: "Medicaments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrdonnanceMedicaments_Ordonnances_OrdonnanceId",
                table: "OrdonnanceMedicaments",
                column: "OrdonnanceId",
                principalTable: "Ordonnances",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Ordonnances_Consultations_ConsultationId",
                table: "Ordonnances",
                column: "ConsultationId",
                principalTable: "Consultations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RendezVous_Medecins_MedecinId",
                table: "RendezVous",
                column: "MedecinId",
                principalTable: "Medecins",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
