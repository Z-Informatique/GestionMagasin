using System.Globalization;

public class Article // Déclare la classe publique représentant un article vendu en magasin
{
    public string Code { get; set; } // Propriété stockant le code unique de l'article (ex. "A1", "L1")
    public string Nom { get; set; } // Propriété stockant la désignation de l'article (ex. "Crayons")
    public decimal Prix { get; set; } // Propriété stockant le prix unitaire en type decimal (précis pour l'argent)

    public Article(string code, string nom, decimal prix) // Constructeur initialisant un article complet
    {
        Code = code; // Assigne le code de l'article
        Nom = nom; // Assigne le nom de l'article
        Prix = prix; // Assigne le prix de l'article
    }

    public override string ToString() // Redéfinit ToString() pour formater l'affichage d'un article
    {
        // Formate le prix avec deux décimales et un point (InvariantCulture) suivi du symbole $
        return $"{Code}: {Nom} - {Prix.ToString("0.00", CultureInfo.InvariantCulture)}$";
    }
} // Fin de la classe Article