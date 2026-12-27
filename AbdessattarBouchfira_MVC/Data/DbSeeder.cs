using AbdessattarBouchfira_MVC.Entity;
using Microsoft.EntityFrameworkCore;

namespace AbdessattarBouchfira_MVC.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        if (await context.Patients.AnyAsync() ||
            await context.Medecins.AnyAsync() ||
            await context.Specialites.AnyAsync() ||
            await context.RendezVous.AnyAsync() ||
            await context.Consultations.AnyAsync() ||
            await context.Ordonnances.AnyAsync() ||
            await context.Medicaments.AnyAsync() ||
            await context.OrdonnanceMedicaments.AnyAsync() ||
            await context.Factures.AnyAsync())
        {
            return;
        }

        var specialites = new[]
        {
            new Specialite { Libelle = "Médecine générale" },
            new Specialite { Libelle = "Cardiologie" },
            new Specialite { Libelle = "Pédiatrie" },
            new Specialite { Libelle = "Dermatologie" },
            new Specialite { Libelle = "Ophtalmologie" }
        };
        context.Specialites.AddRange(specialites);

        var medecins = new[]
        {
            new Medecin { Nom = "El Amrani", Prenom = "Yassine", Telephone = "0612345601", Specialite = specialites[0] },
            new Medecin { Nom = "Bennani", Prenom = "Salma", Telephone = "0612345602", Specialite = specialites[1] },
            new Medecin { Nom = "Alaoui", Prenom = "Karim", Telephone = "0612345603", Specialite = specialites[2] },
            new Medecin { Nom = "Idrissi", Prenom = "Nadia", Telephone = "0612345604", Specialite = specialites[3] },
            new Medecin { Nom = "Tazi", Prenom = "Omar", Telephone = "0612345605", Specialite = specialites[4] }
        };
        context.Medecins.AddRange(medecins);

        var noms = new[] { "Amrani", "Berrada", "Chraibi", "Daoudi", "El Fassi", "Fikri", "Ghazali", "Haddad", "Jabri", "Kabbaj", "Lahlou", "Mansouri", "Naciri", "Ouazzani", "Rami" };
        var prenoms = new[] { "Aya", "Bilal", "Chaimae", "Driss", "Imane", "Hamza", "Khadija", "Mehdi", "Nour", "Othmane", "Rania", "Said", "Salma", "Younes", "Zineb" };
        var patients = Enumerable.Range(0, 15).Select(i => new Patient
        {
            Nom = noms[i],
            Prenom = prenoms[i],
            DateNaissance = new DateTime(1980 + i, 1 + i % 12, 1 + i % 27),
            CIN = $"AB{100000 + i}",
            Telephone = $"0612345{i:000}",
            Email = $"patient{i + 1:00}@example.ma",
            Adresse = $"Quartier fictif {i + 1}, Casablanca"
        }).ToArray();
        context.Patients.AddRange(patients);

        var medicaments = new[]
        {
            new Medicament { Nom = "Paracétamol", Dosage = "500 mg", Forme = "Comprimé" },
            new Medicament { Nom = "Ibuprofène", Dosage = "200 mg", Forme = "Comprimé" },
            new Medicament { Nom = "Amoxicilline", Dosage = "500 mg", Forme = "Gélule" },
            new Medicament { Nom = "Vitamine C", Dosage = "1 g", Forme = "Comprimé effervescent" },
            new Medicament { Nom = "Loratadine", Dosage = "10 mg", Forme = "Comprimé" },
            new Medicament { Nom = "Oméprazole", Dosage = "20 mg", Forme = "Gélule" },
            new Medicament { Nom = "Cétirizine", Dosage = "10 mg", Forme = "Comprimé" },
            new Medicament { Nom = "Magnésium", Dosage = "300 mg", Forme = "Comprimé" },
            new Medicament { Nom = "Sirop apaisant", Dosage = "100 ml", Forme = "Sirop" },
            new Medicament { Nom = "Solution saline", Dosage = "5 ml", Forme = "Solution" },
            new Medicament { Nom = "Calcium", Dosage = "500 mg", Forme = "Comprimé" },
            new Medicament { Nom = "Crème hydratante", Dosage = "50 ml", Forme = "Crème" },
            new Medicament { Nom = "Collyre lubrifiant", Dosage = "10 ml", Forme = "Collyre" },
            new Medicament { Nom = "Antiseptique local", Dosage = "100 ml", Forme = "Solution" },
            new Medicament { Nom = "Pastilles adoucissantes", Dosage = "24 unités", Forme = "Pastille" }
        };
        context.Medicaments.AddRange(medicaments);
        await context.SaveChangesAsync();

        var maintenant = DateTime.Now;
        var rendezVous = Enumerable.Range(0, 20).Select(i =>
        {
            var passe = i < 10;
            return new RendezVous
            {
                DateHeure = passe
                    ? maintenant.Date.AddDays(-(i + 1)).AddHours(9 + i % 7)
                    : maintenant.Date.AddDays(i - 9).AddHours(9 + i % 7),
                Statut = !passe ? "Planifié" : i < 6 ? "Terminé" : "Annulé",
                Motif = i % 2 == 0 ? "Consultation de suivi" : "Consultation générale",
                Patient = patients[i % patients.Length],
                Medecin = medecins[i % medecins.Length]
            };
        }).ToArray();
        context.RendezVous.AddRange(rendezVous);
        await context.SaveChangesAsync();

        var consultations = Enumerable.Range(0, 6).Select(i => new Consultation
        {
            Date = rendezVous[i].DateHeure.AddMinutes(30),
            Diagnostic = i % 2 == 0 ? "Bilan de santé de routine" : "Suivi clinique fictif",
            Notes = "Données de démonstration sans information médicale réelle.",
            RendezVous = rendezVous[i],
            Patient = patients[i % patients.Length]
        }).ToArray();
        context.Consultations.AddRange(consultations);

        for (var i = 0; i < consultations.Length; i++)
        {
            if (i < 4)
            {
                var ordonnance = new Ordonnance
                {
                    Date = consultations[i].Date,
                    Consultation = consultations[i],
                    Medicaments = new List<OrdonnanceMedicament>
                    {
                        new() { Medicament = medicaments[i], Posologie = "Un comprimé selon les indications du médecin.", DureeJours = 5 + i },
                        new() { Medicament = medicaments[(i + 1) % medicaments.Length], Posologie = "Une prise quotidienne selon les indications du médecin.", DureeJours = 3 + i }
                    }
                };
                consultations[i].Ordonnances.Add(ordonnance);
            }

            var payee = i % 2 == 0;
            consultations[i].Factures.Add(new Facture
            {
                Date = consultations[i].Date,
                Montant = 250m + i * 50m,
                ModePaiement = payee ? "Carte" : "Espèces",
                Statut = payee ? "Payée" : "Non payée",
                Patient = patients[i % patients.Length]
            });
        }

        await context.SaveChangesAsync();
    }
}
