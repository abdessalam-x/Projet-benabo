using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.Extensions.WebEncoders;
using Benabo.Web.Data;
using Benabo.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

// Saisie des nombres avec un point décimal, quelle que soit la langue de Windows.
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Garde les caractères accentués lisibles dans le HTML produit (« é » au lieu de « &#xE9; »).
builder.Services.Configure<WebEncoderOptions>(o =>
    o.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

builder.Services.AddDbContext<BenaboDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Benabo")));

builder.Services.AddScoped<CompteService>();
builder.Services.AddScoped<FormationService>();

// US01 : authentification par cookie, rôles portés par les claims.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Compte/Connexion";
        o.LogoutPath = "/Compte/Deconnexion";
        o.AccessDeniedPath = "/Compte/AccesRefuse";
        o.Cookie.HttpOnly = true;
        o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        o.Cookie.SameSite = SameSiteMode.Lax;
        o.ExpireTimeSpan = TimeSpan.FromHours(8);
        o.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// Création de la base et données de démonstration en développement.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BenaboDbContext>();
    db.Database.EnsureCreated();
    if (app.Environment.IsDevelopment())
        DonneesDeTest.Initialiser(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// US20 : HTTPS obligatoire.
app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

/// <summary>Exposé pour les tests d'intégration (WebApplicationFactory).</summary>
public partial class Program;
