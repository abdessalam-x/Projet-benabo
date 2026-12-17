using Benabo.Web.Data;
using Benabo.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace Benabo.Web.Services;

/// <summary>Gestion du catalogue (US04, US05, US06, US07) et règle RG1.</summary>
public class FormationService(BenaboDbContext db)
{
    public const string MessageCodeExistant = "Ce code existe déjà";

    /// <summary>US06 : liste du catalogue, avec recherche insensible à la casse sur le code, l'intitulé et la description.</summary>
    public async Task<List<Formation>> RechercherAsync(string? recherche)
    {
        var requete = db.Formations.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(recherche))
        {
            var r = $"%{recherche.Trim()}%";
            requete = requete.Where(f =>
                EF.Functions.Like(f.Intitule, r) ||
                EF.Functions.Like(f.Code, r) ||
                EF.Functions.Like(f.Description ?? "", r));
        }
        return await requete.OrderBy(f => f.Intitule).ToListAsync();
    }

    public Task<Formation?> TrouverAsync(int id) =>
        db.Formations.AsNoTracking().FirstOrDefaultAsync(f => f.Id == id);

    /// <summary>US07 : détail d'une formation avec ses sessions planifiées à venir.</summary>
    public async Task<Formation?> DetailAsync(int id)
    {
        var f = await db.Formations.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (f is null) return null;

        var aujourdhui = DateTime.UtcNow.Date;
        f.Sessions = await db.Sessions.AsNoTracking()
            .Where(s => s.FormationId == id
                        && s.Etat != EtatSession.Terminee
                        && s.DateDebut >= aujourdhui)
            .Include(s => s.Inscriptions)
            .Include(s => s.Formateur)
            .OrderBy(s => s.DateDebut)
            .ToListAsync();
        return f;
    }

    /// <summary>US04 : ajout d'une formation (RG1 : code unique, durée > 0, tarif ≥ 0).</summary>
    public async Task<Resultat<Formation>> AjouterAsync(Formation f)
    {
        var erreur = Controler(f);
        if (erreur is not null) return erreur;

        f.Code = f.Code.Trim().ToUpperInvariant();
        if (await db.Formations.AnyAsync(x => x.Code == f.Code))
            return Resultat<Formation>.Erreur(nameof(Formation.Code), MessageCodeExistant);

        f.Id = 0;
        db.Formations.Add(f);
        await db.SaveChangesAsync();
        return Resultat<Formation>.Ok(f);
    }

    /// <summary>US05 : modification d'une formation, avec les mêmes règles de saisie.</summary>
    public async Task<Resultat<Formation>> ModifierAsync(Formation saisie)
    {
        var erreur = Controler(saisie);
        if (erreur is not null) return erreur;

        var f = await db.Formations.FindAsync(saisie.Id);
        if (f is null) return Resultat<Formation>.Erreur("", "Formation introuvable");

        var code = saisie.Code.Trim().ToUpperInvariant();
        if (await db.Formations.AnyAsync(x => x.Code == code && x.Id != saisie.Id))
            return Resultat<Formation>.Erreur(nameof(Formation.Code), MessageCodeExistant);

        f.Code = code;
        f.Intitule = saisie.Intitule.Trim();
        f.Description = saisie.Description?.Trim();
        f.DureeHeures = saisie.DureeHeures;
        f.Tarif = saisie.Tarif;
        await db.SaveChangesAsync();
        return Resultat<Formation>.Ok(f);
    }

    /// <summary>A1 — Contrôler les données d'une formation (RG1), indépendamment de l'interface.</summary>
    private static Resultat<Formation>? Controler(Formation f)
    {
        if (string.IsNullOrWhiteSpace(f.Code))
            return Resultat<Formation>.Erreur(nameof(Formation.Code), "Code obligatoire");
        if (string.IsNullOrWhiteSpace(f.Intitule))
            return Resultat<Formation>.Erreur(nameof(Formation.Intitule), "Intitulé obligatoire");
        if (f.DureeHeures <= 0)
            return Resultat<Formation>.Erreur(nameof(Formation.DureeHeures), "La durée doit être strictement positive");
        if (f.Tarif < 0)
            return Resultat<Formation>.Erreur(nameof(Formation.Tarif), "Le tarif doit être positif ou nul");
        return null;
    }
}
