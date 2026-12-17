using Benabo.Web.Models;
using Benabo.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace Benabo.Tests;

/// <summary>US04, US05, US06, US07 et règle RG1.</summary>
public class FormationServiceTests : BaseDeTest
{
    private FormationService Service => new(Db);

    private static Formation Java() => new()
    {
        Code = "JAVA01", Intitule = "Java avancé", Description = "POO avancée", DureeHeures = 40, Tarif = 3000
    };

    [Fact]
    public async Task AjoutValide_EnregistreLaFormation()
    {
        var r = await Service.AjouterAsync(Java());

        Assert.True(r.Succes);
        Assert.Single(await Service.RechercherAsync(null));
    }

    [Fact]
    public async Task CodeDejaExistant_EstRefuse()
    {
        await Service.AjouterAsync(Java());

        var doublon = Java();
        doublon.Code = "java01"; // la casse ne contourne pas l'unicité
        var r = await Service.AjouterAsync(doublon);

        Assert.False(r.Succes);
        Assert.Equal(FormationService.MessageCodeExistant, r.Erreurs[nameof(Formation.Code)]);
        Assert.Equal(1, await Db.Formations.CountAsync());
    }

    [Theory]
    [InlineData(0, 3000, nameof(Formation.DureeHeures))]
    [InlineData(40, -1, nameof(Formation.Tarif))]
    public async Task DonneesInvalides_BloquentLEnregistrement(int duree, decimal tarif, string champ)
    {
        var f = Java();
        f.DureeHeures = duree;
        f.Tarif = tarif;

        var r = await Service.AjouterAsync(f);

        Assert.False(r.Succes);
        Assert.True(r.Erreurs.ContainsKey(champ));
        Assert.Equal(0, await Db.Formations.CountAsync());
    }

    [Fact]
    public async Task ModificationDuTarif_EstEnregistree()
    {
        var id = (await Service.AjouterAsync(Java())).Valeur!.Id;
        Db.ChangeTracker.Clear();

        var saisie = Java();
        saisie.Id = id;
        saisie.Tarif = 3500;
        var r = await Service.ModifierAsync(saisie);

        Assert.True(r.Succes);
        Assert.Equal(3500, (await Service.TrouverAsync(id))!.Tarif);
    }

    [Fact]
    public async Task Modification_IntituleVide_EstRefusee()
    {
        var id = (await Service.AjouterAsync(Java())).Valeur!.Id;
        var saisie = Java();
        saisie.Id = id;
        saisie.Intitule = " ";

        var r = await Service.ModifierAsync(saisie);

        Assert.False(r.Succes);
        Assert.Equal("Intitulé obligatoire", r.Erreurs[nameof(Formation.Intitule)]);
    }

    [Fact]
    public async Task Recherche_FiltreParIntitule_SansTenirCompteDeLaCasse()
    {
        await Service.AjouterAsync(Java());
        await Service.AjouterAsync(new Formation { Code = "PY01", Intitule = "Python data", DureeHeures = 30, Tarif = 2500 });

        var resultat = await Service.RechercherAsync("java");

        Assert.Equal("Java avancé", Assert.Single(resultat).Intitule);
    }

    [Fact]
    public async Task Detail_AfficheLesPlacesRestantesDesSessionsAVenir()
    {
        var java = (await Service.AjouterAsync(Java())).Valeur!;
        var candidat = new Utilisateur { Nom = "A", Prenom = "B", Email = "a@b.ma", MotDePasseHache = "x", Role = Role.Candidat };
        var aVenir = new Session
        {
            FormationId = java.Id, CapaciteMax = 4,
            DateDebut = DateTime.UtcNow.Date.AddDays(10), DateFin = DateTime.UtcNow.Date.AddDays(12)
        };
        var passee = new Session
        {
            FormationId = java.Id, CapaciteMax = 4,
            DateDebut = DateTime.UtcNow.Date.AddDays(-10), DateFin = DateTime.UtcNow.Date.AddDays(-8)
        };
        Db.AddRange(candidat, aVenir, passee);
        Db.Add(new DemandeInscription { Candidat = candidat, FormationId = java.Id, Session = aVenir, Etat = EtatDemande.Validee });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();

        var detail = await Service.DetailAsync(java.Id);

        var session = Assert.Single(detail!.Sessions);
        Assert.Equal(3, session.PlacesDisponibles);
        Assert.Equal("3 places restantes", Affichage.Places(session.PlacesDisponibles));
    }
}
