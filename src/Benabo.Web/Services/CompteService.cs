using Benabo.Web.Data;
using Benabo.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace Benabo.Web.Services;

/// <summary>Comptes et authentification (US01, US02, US20).</summary>
public class CompteService(BenaboDbContext db)
{
    public const int LongueurMinMotDePasse = 8;
    public const string MessageIdentifiantsIncorrects = "E-mail ou mot de passe incorrect";
    public const string MessageEmailUtilise = "Cet e-mail est déjà utilisé";

    private static string Normaliser(string email) => email.Trim().ToLowerInvariant();

    /// <summary>Vérifie les identifiants ; renvoie l'utilisateur actif ou null.</summary>
    public async Task<Utilisateur?> AuthentifierAsync(string email, string motDePasse)
    {
        var e = Normaliser(email);
        var u = await db.Utilisateurs.SingleOrDefaultAsync(x => x.Email == e);
        if (u is null || !u.Actif) return null;
        return BCrypt.Net.BCrypt.Verify(motDePasse, u.MotDePasseHache) ? u : null;
    }

    /// <summary>Crée un compte candidat (US02) ; le mot de passe est haché avec bcrypt (US20).</summary>
    public async Task<Resultat<Utilisateur>> CreerCandidatAsync(
        string nom, string prenom, string email, string motDePasse, bool consentement)
    {
        if (!consentement)
            return Resultat<Utilisateur>.Erreur("Consentement",
                "Vous devez accepter le traitement de vos données personnelles");
        if (string.IsNullOrEmpty(motDePasse) || motDePasse.Length < LongueurMinMotDePasse)
            return Resultat<Utilisateur>.Erreur("MotDePasse",
                $"Le mot de passe doit contenir au moins {LongueurMinMotDePasse} caractères");

        var e = Normaliser(email);
        if (await db.Utilisateurs.AnyAsync(u => u.Email == e))
            return Resultat<Utilisateur>.Erreur("Email", MessageEmailUtilise);

        var u = new Utilisateur
        {
            Nom = nom.Trim(),
            Prenom = prenom.Trim(),
            Email = e,
            MotDePasseHache = BCrypt.Net.BCrypt.HashPassword(motDePasse),
            Role = Role.Candidat,
            DateConsentement = DateTime.UtcNow
        };
        db.Utilisateurs.Add(u);
        await db.SaveChangesAsync();
        return Resultat<Utilisateur>.Ok(u);
    }
}
