namespace Benabo.Web.Services;

/// <summary>Résultat d'une opération métier : succès, ou liste d'erreurs (champ → message).</summary>
public class Resultat<T>
{
    public T? Valeur { get; private init; }
    public Dictionary<string, string> Erreurs { get; } = new();
    public bool Succes => Erreurs.Count == 0;

    public static Resultat<T> Ok(T valeur) => new() { Valeur = valeur };

    public static Resultat<T> Erreur(string champ, string message)
    {
        var r = new Resultat<T>();
        r.Erreurs[champ] = message;
        return r;
    }
}
