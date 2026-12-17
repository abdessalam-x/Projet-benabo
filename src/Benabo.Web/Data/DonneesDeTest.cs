using Benabo.Web.Models;

namespace Benabo.Web.Data;

/// <summary>
/// Jeu de données de démonstration (environnement de développement uniquement).
/// Les comptes et mots de passe de test sont listés dans le README du dépôt.
/// </summary>
public static class DonneesDeTest
{
    public const string MotDePasseDemo = "Demo2027!";

    public static void Initialiser(BenaboDbContext db)
    {
        if (db.Utilisateurs.Any()) return;

        string hash = BCrypt.Net.BCrypt.HashPassword(MotDePasseDemo);
        var maintenant = DateTime.UtcNow;

        var responsable = new Utilisateur
        {
            Nom = "Alaoui", Prenom = "Samira", Email = "resp@centre.ma",
            MotDePasseHache = hash, Role = Role.Responsable
        };
        var formateur = new Utilisateur
        {
            Nom = "Bennani", Prenom = "Karim", Email = "formateur@centre.ma",
            MotDePasseHache = hash, Role = Role.Formateur, Specialite = "Java / Spring"
        };
        var candidat = new Utilisateur
        {
            Nom = "Idrissi", Prenom = "Yassine", Email = "cand@mail.com",
            MotDePasseHache = hash, Role = Role.Candidat, DateConsentement = maintenant
        };
        db.Utilisateurs.AddRange(responsable, formateur, candidat);

        var java = new Formation
        {
            Code = "JAVA01", Intitule = "Java avancé",
            Description = "Programmation orientée objet avancée, collections, flux, tests unitaires.",
            DureeHeures = 40, Tarif = 3000
        };
        var python = new Formation
        {
            Code = "PY01", Intitule = "Python data",
            Description = "Analyse de données avec pandas, visualisation et premiers modèles.",
            DureeHeures = 30, Tarif = 2500
        };
        var web = new Formation
        {
            Code = "WEB01", Intitule = "Développement Web ASP.NET Core",
            Description = "Applications Web MVC, Entity Framework Core et sécurité.",
            DureeHeures = 35, Tarif = 2800
        };
        db.Formations.AddRange(java, python, web);

        db.Sessions.AddRange(
            new Session
            {
                Formation = java, Formateur = formateur, CapaciteMax = 3,
                DateDebut = maintenant.Date.AddDays(14), DateFin = maintenant.Date.AddDays(19)
            },
            new Session
            {
                Formation = python, Formateur = formateur, CapaciteMax = 12,
                DateDebut = maintenant.Date.AddDays(30), DateFin = maintenant.Date.AddDays(34)
            });

        db.SaveChanges();
    }
}
