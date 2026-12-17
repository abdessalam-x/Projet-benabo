using Benabo.Web.Models;
using Benabo.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace Benabo.Tests;

/// <summary>US01, US02, US20.</summary>
public class CompteServiceTests : BaseDeTest
{
    private CompteService Service => new(Db);

    [Fact]
    public async Task CreationDeCompte_CreeUnCandidat()
    {
        var r = await Service.CreerCandidatAsync("Idrissi", "Yassine", "Cand@Mail.com", "motdepasse1", true);

        Assert.True(r.Succes);
        Assert.Equal(Role.Candidat, r.Valeur!.Role);
        Assert.Equal("cand@mail.com", r.Valeur.Email);
        Assert.NotNull(r.Valeur.DateConsentement);
    }

    [Fact]
    public async Task MotDePasse_JamaisStockeEnClair()
    {
        await Service.CreerCandidatAsync("A", "B", "a@b.ma", "motdepasse1", true);

        var u = await Db.Utilisateurs.SingleAsync();
        Assert.NotEqual("motdepasse1", u.MotDePasseHache);
        Assert.StartsWith("$2", u.MotDePasseHache); // préfixe bcrypt
        Assert.True(BCrypt.Net.BCrypt.Verify("motdepasse1", u.MotDePasseHache));
    }

    [Fact]
    public async Task EmailDejaUtilise_EstRefuse()
    {
        await Service.CreerCandidatAsync("A", "B", "cand@mail.com", "motdepasse1", true);

        var r = await Service.CreerCandidatAsync("C", "D", "CAND@mail.com", "motdepasse2", true);

        Assert.False(r.Succes);
        Assert.Equal(CompteService.MessageEmailUtilise, r.Erreurs["Email"]);
        Assert.Equal(1, await Db.Utilisateurs.CountAsync());
    }

    [Theory]
    [InlineData("court", true)]
    [InlineData("motdepasse1", false)]
    public async Task CreationRefusee_SiMotDePasseCourtOuSansConsentement(string motDePasse, bool consentement)
    {
        var r = await Service.CreerCandidatAsync("A", "B", "a@b.ma", motDePasse, consentement);

        Assert.False(r.Succes);
        Assert.Equal(0, await Db.Utilisateurs.CountAsync());
    }

    [Fact]
    public async Task Authentification_ReussitAvecLeBonMotDePasse()
    {
        await Service.CreerCandidatAsync("A", "B", "a@b.ma", "motdepasse1", true);

        Assert.NotNull(await Service.AuthentifierAsync(" A@B.ma ", "motdepasse1"));
        Assert.Null(await Service.AuthentifierAsync("a@b.ma", "mauvais"));
        Assert.Null(await Service.AuthentifierAsync("inconnu@b.ma", "motdepasse1"));
    }

    [Fact]
    public async Task CompteDesactive_NePeutPasSeConnecter()
    {
        var r = await Service.CreerCandidatAsync("A", "B", "a@b.ma", "motdepasse1", true);
        r.Valeur!.Actif = false;
        await Db.SaveChangesAsync();

        Assert.Null(await Service.AuthentifierAsync("a@b.ma", "motdepasse1"));
    }
}
