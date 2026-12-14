public class Employe // Déclare la classe publique représentant un employé du magasin
{
    public string Numero { get; set; } // Propriété stockant le numéro d'identification de l'employé (ex. "001")
    public string Nom { get; set; } // Propriété stockant le prénom/nom de l'employé (ex. "Eve")

    public Employe(string numero, string nom) // Constructeur permettant d'initialiser un objet Employe
    {
        Numero = numero; // Assigne le numéro passé en paramètre à la propriété Numero
        Nom = nom; // Assigne le nom passé en paramètre à la propriété Nom
    }
} // Fin de la classe Employe