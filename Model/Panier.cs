public class Panier // Déclare la classe gérant les articles sélectionnés et les calculs financiers
{
    private readonly List<Article> _articles = new List<Article>(); // Liste privée contenant les articles du panier
    private const decimal TauxTps = 0.05m; // Constante représentant le taux de la TPS (5 %)
    private const decimal TauxTvq = 0.09975m; // Constante représentant le taux de la TVQ (9,975 %)
    private const decimal TauxRabais = 0.25m; // Constante représentant le pourcentage du rabais mystère (25 %)

    public IReadOnlyList<Article> Articles => _articles.AsReadOnly(); // Expose le panier en lecture seule vers l'extérieur

    public void AjouterArticle(Article article) // Ajoute un article à la liste du panier
    {
        _articles.Add(article); // Insère l'objet Article dans la liste interne
    }

    public bool RetirerArticle(string code) // Retire le premier article correspondant au code donné
    {
        // Recherche l'article sans tenir compte de la casse (ex. "a1" correspond à "A1")
        var article = _articles.FirstOrDefault(a => a.Code.Equals(code, StringComparison.OrdinalIgnoreCase));
        if (article != null) // Vérifie si un article correspondant a été trouvé
        {
            _articles.Remove(article); // Supprime l'article du panier
            return true; // Indique que la suppression a réussi
        }
        return false; // Indique qu'aucun article avec ce code n'a été trouvé dans le panier
    }

    public bool EstVide() => _articles.Count == 0; // Retourne true si le panier ne contient aucun article

    public decimal CalculerTotalBrut() // Calcule la somme des prix de tous les articles avant rabais et taxes
    {
        return _articles.Sum(a => a.Prix); // Additionne la propriété Prix de chaque article
    }

    public decimal CalculerRabaisMystere(decimal totalBrut) // Calcule le rabais mystère selon les règles de l'énoncé
    {
        Random random = new Random(); // Instancie un générateur de nombres pseudo-aléatoires
        bool aGagneRabais = random.Next(0, 2) == 1; // Tire 0 ou 1 (50 % de chances d'obtenir 1)

        if (aGagneRabais) // Si le tirage est favorable (50 % des cas)
        {
            // Calcule 25 % du total brut et arrondit à 2 décimales en s'éloignant de zéro
            return Math.Round(totalBrut * TauxRabais, 2, MidpointRounding.AwayFromZero);
        }
        return 0m; // Aucun rabais accordé dans les autres 50 % des cas
    }

    public decimal CalculerTps(decimal sousTotal) // Calcule le montant de la TPS sur le sous-total
    {
        return Math.Round(sousTotal * TauxTps, 2, MidpointRounding.AwayFromZero); // Arrondit la TPS au cent près
    }

    public decimal CalculerTvq(decimal sousTotal) // Calcule le montant de la TVQ sur le sous-total
    {
        return Math.Round(sousTotal * TauxTvq, 2, MidpointRounding.AwayFromZero); // Arrondit la TVQ au cent près
    }
} // Fin de la classe Panier