using System.ComponentModel.DataAnnotations;

namespace Benabo.Web.Models;

public class ConnexionViewModel
{
    [Required(ErrorMessage = "E-mail obligatoire")]
    [EmailAddress(ErrorMessage = "Adresse e-mail invalide")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Mot de passe obligatoire")]
    [DataType(DataType.Password)]
    [Display(Name = "Mot de passe")]
    public string MotDePasse { get; set; } = "";

    public string? ReturnUrl { get; set; }
}

public class InscriptionCompteViewModel
{
    [Required(ErrorMessage = "Nom obligatoire"), StringLength(100)]
    public string Nom { get; set; } = "";

    [Required(ErrorMessage = "Prénom obligatoire"), StringLength(100)]
    [Display(Name = "Prénom")]
    public string Prenom { get; set; } = "";

    [Required(ErrorMessage = "E-mail obligatoire")]
    [EmailAddress(ErrorMessage = "Adresse e-mail invalide")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Mot de passe obligatoire")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Le mot de passe doit contenir au moins 8 caractères")]
    [DataType(DataType.Password)]
    [Display(Name = "Mot de passe")]
    public string MotDePasse { get; set; } = "";

    [Required(ErrorMessage = "Confirmation obligatoire")]
    [Compare(nameof(MotDePasse), ErrorMessage = "Les mots de passe ne correspondent pas")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirmer le mot de passe")]
    public string ConfirmationMotDePasse { get; set; } = "";

    [Display(Name = "J'accepte le traitement de mes données personnelles")]
    public bool Consentement { get; set; }
}
