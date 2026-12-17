using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Benabo.Web.Models;

/// <summary>Rôles de l'application (RG7).</summary>
public enum Role
{
    Candidat,
    Responsable,
    Formateur
}

public enum EtatSession
{
    Planifiee,
    Complete,
    Terminee
}

public enum EtatDemande
{
    EnAttente,
    Validee,
    Refusee
}

/// <summary>Utilisateur de l'application : candidat, responsable ou formateur.</summary>
public class Utilisateur
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Nom { get; set; } = "";

    [Required, StringLength(100)]
    public string Prenom { get; set; } = "";

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; set; } = "";

    /// <summary>Hachage bcrypt du mot de passe (US20) : jamais le mot de passe en clair.</summary>
    [Required]
    public string MotDePasseHache { get; set; } = "";

    public Role Role { get; set; }

    /// <summary>Spécialité (formateurs uniquement).</summary>
    [StringLength(100)]
    public string? Specialite { get; set; }

    public bool Actif { get; set; } = true;

    /// <summary>Date du consentement au traitement des données personnelles (loi 09-08).</summary>
    public DateTime? DateConsentement { get; set; }

    public string NomComplet => $"{Prenom} {Nom}";

    public List<Session> SessionsAnimees { get; set; } = new();
    public List<DemandeInscription> Demandes { get; set; } = new();
}

/// <summary>Formation du catalogue (RG1).</summary>
public class Formation
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Code obligatoire")]
    [StringLength(20)]
    [Display(Name = "Code")]
    public string Code { get; set; } = "";

    [Required(ErrorMessage = "Intitulé obligatoire")]
    [StringLength(150)]
    [Display(Name = "Intitulé")]
    public string Intitule { get; set; } = "";

    [StringLength(2000)]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Range(1, 10000, ErrorMessage = "La durée doit être strictement positive")]
    [Display(Name = "Durée (heures)")]
    public int DureeHeures { get; set; }

    [Range(0, 1_000_000, ErrorMessage = "Le tarif doit être positif ou nul")]
    [Column(TypeName = "decimal(10,2)")]
    [Display(Name = "Tarif (DH)")]
    public decimal Tarif { get; set; }

    public List<Session> Sessions { get; set; } = new();
}

/// <summary>Session planifiée d'une formation (RG6).</summary>
public class Session
{
    public int Id { get; set; }

    public int FormationId { get; set; }
    public Formation? Formation { get; set; }

    public DateTime DateDebut { get; set; }
    public DateTime DateFin { get; set; }

    public int CapaciteMax { get; set; }

    public EtatSession Etat { get; set; } = EtatSession.Planifiee;

    public int? FormateurId { get; set; }
    public Utilisateur? Formateur { get; set; }

    public List<DemandeInscription> Inscriptions { get; set; } = new();

    /// <summary>RG3 : places disponibles = capacité max − inscriptions validées.</summary>
    public int PlacesDisponibles =>
        CapaciteMax - Inscriptions.Count(i => i.Etat == EtatDemande.Validee);
}

/// <summary>Demande d'inscription ; une fois validée, elle est l'inscription rattachée à une session.</summary>
public class DemandeInscription
{
    public int Id { get; set; }

    public int CandidatId { get; set; }
    public Utilisateur? Candidat { get; set; }

    public int FormationId { get; set; }
    public Formation? Formation { get; set; }

    public int? SessionId { get; set; }
    public Session? Session { get; set; }

    public DateTime DateDepot { get; set; } = DateTime.UtcNow;
    public EtatDemande Etat { get; set; } = EtatDemande.EnAttente;

    [StringLength(500)]
    public string? MotifRefus { get; set; }

    public DateTime? DateDecision { get; set; }
}

public class Notification
{
    public int Id { get; set; }

    public int DestinataireId { get; set; }
    public Utilisateur? Destinataire { get; set; }

    [Required, StringLength(200)]
    public string Objet { get; set; } = "";

    [Required, StringLength(2000)]
    public string Message { get; set; } = "";

    public DateTime DateEnvoi { get; set; } = DateTime.UtcNow;
    public bool Lue { get; set; }
}
