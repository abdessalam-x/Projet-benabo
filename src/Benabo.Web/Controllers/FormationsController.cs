using Benabo.Web.Models;
using Benabo.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Benabo.Web.Controllers;

/// <summary>Catalogue des formations : consultation publique (US06, US07), gestion par le responsable (US04, US05).</summary>
public class FormationsController(FormationService formations) : Controller
{
    [AllowAnonymous]
    public async Task<IActionResult> Index(string? recherche)
    {
        ViewData["Recherche"] = recherche;
        return View(await formations.RechercherAsync(recherche));
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var f = await formations.DetailAsync(id);
        return f is null ? NotFound() : View(f);
    }

    [HttpGet, Authorize(Roles = nameof(Role.Responsable))]
    public IActionResult Creer() => View(new Formation());

    [HttpPost, Authorize(Roles = nameof(Role.Responsable)), ValidateAntiForgeryToken]
    public async Task<IActionResult> Creer(
        [Bind(nameof(Formation.Code), nameof(Formation.Intitule), nameof(Formation.Description),
              nameof(Formation.DureeHeures), nameof(Formation.Tarif))] Formation f)
    {
        if (!ModelState.IsValid) return View(f);

        var r = await formations.AjouterAsync(f);
        if (!r.Succes)
        {
            foreach (var (champ, message) in r.Erreurs) ModelState.AddModelError(champ, message);
            return View(f);
        }

        TempData["Message"] = $"La formation « {r.Valeur!.Intitule} » a été ajoutée au catalogue.";
        return RedirectToAction(nameof(Details), new { id = r.Valeur.Id });
    }

    [HttpGet, Authorize(Roles = nameof(Role.Responsable))]
    public async Task<IActionResult> Modifier(int id)
    {
        var f = await formations.TrouverAsync(id);
        return f is null ? NotFound() : View(f);
    }

    [HttpPost, Authorize(Roles = nameof(Role.Responsable)), ValidateAntiForgeryToken]
    public async Task<IActionResult> Modifier(int id,
        [Bind(nameof(Formation.Id), nameof(Formation.Code), nameof(Formation.Intitule), nameof(Formation.Description),
              nameof(Formation.DureeHeures), nameof(Formation.Tarif))] Formation f)
    {
        if (id != f.Id) return BadRequest();
        if (!ModelState.IsValid) return View(f);

        var r = await formations.ModifierAsync(f);
        if (!r.Succes)
        {
            if (r.Erreurs.ContainsKey("")) return NotFound();
            foreach (var (champ, message) in r.Erreurs) ModelState.AddModelError(champ, message);
            return View(f);
        }

        TempData["Message"] = "Les modifications ont été enregistrées.";
        return RedirectToAction(nameof(Details), new { id });
    }
}
