using System.Net;
using System.Text.RegularExpressions;
using Benabo.Web.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Benabo.Tests;

/// <summary>Tests d'intégration : l'application complète avec une base SQLite temporaire (US01, US06, US20).</summary>
public class ControleAccesTests : IClassFixture<ControleAccesTests.Application>
{
    public class Application : WebApplicationFactory<Program>
    {
        private readonly string _fichier = Path.Combine(Path.GetTempPath(), $"benabo-test-{Guid.NewGuid():N}.db");

        protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development"); // charge les données de démonstration
            builder.UseSetting("ConnectionStrings:Benabo", $"Data Source={_fichier};Pooling=False");
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            File.Delete(_fichier);
        }
    }

    private readonly Application _app;

    public ControleAccesTests(Application app) => _app = app;

    private HttpClient Client() => _app.CreateClient(new WebApplicationFactoryClientOptions
    {
        AllowAutoRedirect = false,
        BaseAddress = new Uri("https://localhost")
    });

    private static async Task<string> JetonAntiFalsificationAsync(HttpClient client, string url)
    {
        var html = await client.GetStringAsync(url);
        return Regex.Match(html, "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"").Groups[1].Value;
    }

    private static async Task<HttpResponseMessage> ConnecterAsync(HttpClient client, string email, string motDePasse)
    {
        var jeton = await JetonAntiFalsificationAsync(client, "/Compte/Connexion");
        return await client.PostAsync("/Compte/Connexion", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Email"] = email,
            ["MotDePasse"] = motDePasse,
            ["__RequestVerificationToken"] = jeton
        }));
    }

    [Fact]
    public async Task Catalogue_EstAccessibleSansConnexion()
    {
        var html = await Client().GetStringAsync("/Formations");

        Assert.Contains("Java avancé", html);
        Assert.Contains("Python data", html);
    }

    [Fact]
    public async Task Visiteur_EstRedirigeVersLaConnexion()
    {
        var r = await Client().GetAsync("/Formations/Creer");

        Assert.Equal(HttpStatusCode.Redirect, r.StatusCode);
        Assert.Contains("/Compte/Connexion", r.Headers.Location!.ToString());
    }

    [Fact]
    public async Task Connexion_IdentifiantsIncorrects_AfficheLeMessage()
    {
        var r = await ConnecterAsync(Client(), "cand@mail.com", "mauvais-mot-de-passe");

        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        Assert.Contains("E-mail ou mot de passe incorrect", await r.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Candidat_RecoitAccesRefuse_SurLaCreationDeFormation()
    {
        var client = Client();
        var connexion = await ConnecterAsync(client, "cand@mail.com", DonneesDeTest.MotDePasseDemo);
        Assert.Equal(HttpStatusCode.Redirect, connexion.StatusCode);

        var r = await client.GetAsync("/Formations/Creer");

        Assert.Equal(HttpStatusCode.Redirect, r.StatusCode);
        Assert.Contains("/Compte/AccesRefuse", r.Headers.Location!.ToString());
        var page = await client.GetAsync(r.Headers.Location);
        Assert.Equal(HttpStatusCode.Forbidden, page.StatusCode);
    }

    [Fact]
    public async Task Responsable_PeutOuvrirLeFormulaireDAjout()
    {
        var client = Client();
        await ConnecterAsync(client, "resp@centre.ma", DonneesDeTest.MotDePasseDemo);

        var r = await client.GetAsync("/Formations/Creer");

        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
    }
}
