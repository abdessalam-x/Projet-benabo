using System.Security.Claims;
using Benabo.Web.Models;
using Benabo.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Benabo.Web.Controllers;

/// <summary>US01 (connexion / déconnexion), US02 (création de compte candidat).</summary>
public class CompteController(CompteService comptes) : Controller
{
    [HttpGet, AllowAnonymous]
    public IActionResult Connexion(string? returnUrl) =>
        View(new ConnexionViewModel { ReturnUrl = returnUrl });

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Connexion(ConnexionViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var u = await comptes.AuthentifierAsync(vm.Email, vm.MotDePasse);
        if (u is null)
        {
            ModelState.AddModelError("", CompteService.MessageIdentifiantsIncorrects);
            vm.MotDePasse = "";
            return View(vm);
        }

        await OuvrirSessionAsync(u);
        if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
            return LocalRedirect(vm.ReturnUrl);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet, AllowAnonymous]
    public IActionResult Creer() => View(new InscriptionCompteViewModel());

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Creer(InscriptionCompteViewModel vm)
    {
        if (!vm.Consentement)
            ModelState.AddModelError(nameof(vm.Consentement),
                "Vous devez accepter le traitement de vos données personnelles");
        if (!ModelState.IsValid) return View(vm);

        var r = await comptes.CreerCandidatAsync(vm.Nom, vm.Prenom, vm.Email, vm.MotDePasse, vm.Consentement);
        if (!r.Succes)
        {
            foreach (var (champ, message) in r.Erreurs) ModelState.AddModelError(champ, message);
            return View(vm);
        }

        await OuvrirSessionAsync(r.Valeur!);
        TempData["Message"] = "Votre compte candidat a été créé.";
        return RedirectToAction("Index", "Home");
    }

    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> Deconnexion()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    public IActionResult AccesRefuse()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View();
    }

    private Task OuvrirSessionAsync(Utilisateur u)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, u.Id.ToString()),
            new(ClaimTypes.Name, u.NomComplet),
            new(ClaimTypes.Email, u.Email),
            new(ClaimTypes.Role, u.Role.ToString())
        };
        var identite = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        return HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identite));
    }
}
