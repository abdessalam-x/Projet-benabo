using System.Globalization;

namespace Benabo.Web.Models;

/// <summary>Mise en forme française pour l'affichage (la saisie reste en culture invariante : point décimal).</summary>
public static class Affichage
{
    private static readonly CultureInfo Fr = CultureInfo.GetCultureInfo("fr-FR");

    public static string Tarif(decimal tarif) =>
        tarif.ToString(tarif % 1 == 0 ? "N0" : "N2", Fr) + " DH";

    public static string Date(DateTime d) => d.ToString("dd/MM/yyyy", Fr);

    public static string Places(int n) => n switch
    {
        <= 0 => "Complète",
        1 => "1 place restante",
        _ => $"{n} places restantes"
    };
}
