using System.Globalization;

public class CaisseEnregistreuse // Classe principale orchestrant l'authentification, les menus et la facturation
{
    private readonly List<Employe> _employes; // Liste des employés autorisés à utiliser la caisse
    private readonly List<Article> _catalogue; // Catalogue des articles disponibles à l'achat
    private readonly Panier _panier; // Instance du panier d'achats en cours
    private Employe? _employeConnecte; // Mémorise l'employé authentifié (null tant que non connecté)

    public CaisseEnregistreuse() // Constructeur de la caisse enregistreuse
    {
        _employes = InitialiserEmployes(); // Charge la liste initiale des employés
        _catalogue = InitialiserCatalogue(); // Charge la liste initiale des articles
        _panier = new Panier(); // Crée un nouveau panier vide
    }

    private List<Employe> InitialiserEmployes() // Crée et retourne la liste des employés de l'énoncé
    {
        return new List<Employe> // Initialise une nouvelle liste d'employés
            {
                new Employe("001", "Samir"), // Employé 001
                new Employe("002", "Mohamed"), // Employé 002
                new Employe("003", "Afef"), // Employé 003
                new Employe("004", "Jean-Gabriel"), // Employé 004
                new Employe("005", "Eve") // Employé 005
            };
    }

    private List<Article> InitialiserCatalogue() // Crée et retourne le catalogue d'articles de l'énoncé
    {
        return new List<Article> // Initialise une nouvelle liste d'articles
            {
                new Article("A1", "Crayons", 3.99m), // Article A1
                new Article("A2", "Cahier Canada", 1.59m), // Article A2
                new Article("B1", "Table pliante", 66.99m), // Article B1
                new Article("B2", "Fauteuil en cuir", 199.99m), // Article B2
                new Article("B3", "Bureau d'étudiant", 118.99m), // Article B3
                new Article("L1", "Laptop ASUS", 600.89m), // Article L1
                new Article("L2", "Laptop HP", 700.89m), // Article L2
                new Article("L3", "Laptop Acer", 250.99m) // Article L3
            };
    }

    public void Demarrer() // Lance le déroulement complet de l'application
    {
        AuthentifierEmploye(); // Étape 1 : demande et valide le code employé
        ExecuterMenuPrincipal(); // Étape 2 : affiche et gère le menu principal
    }

    private void AuthentifierEmploye() // Méthode dédiée à l'identification de l'employé
    {
        while (_employeConnecte == null) // Répète tant qu'aucun employé valide n'a été trouvé
        {
            Console.Write("Veuillez vous identifier: "); // Invite l'employé à saisir son numéro
            string saisie = Console.ReadLine()?.Trim() ?? ""; // Lit la saisie et retire les espaces superflus

            // Vérifie une correspondance exacte ou numérique (ex. "005" ou "0005") si uniquement des chiffres
            _employeConnecte = _employes.FirstOrDefault(e =>
                e.Numero == saisie ||
                (int.TryParse(saisie, out int numSaisi) && int.Parse(e.Numero) == numSaisi && saisie.All(char.IsDigit)));

            if (_employeConnecte == null) // Si le numéro saisi n'existe pas dans la liste
            {
                Console.WriteLine("\nERREUR: Numéro d'employé invalide\n"); // Affiche le message d'erreur demandé
            }
        }

        Console.WriteLine($"\nBonjour, {_employeConnecte.Nom}"); // Salue l'employé connecté
    }

    private void ExecuterMenuPrincipal() // Méthode dédiée à la boucle du menu principal
    {
        bool continuer = true; // Contrôle si la boucle du menu principal doit continuer

        while (continuer) // Boucle principale tant que l'utilisateur n'a pas choisi "0. Payer"
        {
            AfficherEntete("MENU PRINCIPAL"); // Affiche l'en-tête du menu principal
            Console.WriteLine("1. Ajouter un article\n"); // Option 1
            Console.WriteLine("2. Supprimer un article\n"); // Option 2
            Console.WriteLine("3. Afficher le panier\n"); // Option 3
            Console.WriteLine("0. Payer\n"); // Option 0

            string choix = LireChoixMenuPrincipal(); // Lit et valide le choix de l'utilisateur

            switch (choix) // Oriente l'exécution selon l'option choisie
            {
                case "1": // Ajout d'article
                    AjouterArticleMenu(); // Appelle la méthode d'ajout d'article
                    break; // Sort du switch
                case "2": // Suppression d'article
                    RetirerArticleMenu(); // Appelle la méthode de retrait d'article
                    break; // Sort du switch
                case "3": // Affichage du panier
                    AfficherPanierMenu(); // Appelle la méthode d'affichage du panier
                    break; // Sort du switch
                case "0": // Paiement et génération de la facture
                    AfficherFacture(); // Calcule et affiche la facture finale
                    continuer = false; // Termine la boucle du menu principal
                    break; // Sort du switch
            }
        }
    }

    private string LireChoixMenuPrincipal() // Valide la saisie de l'utilisateur pour le menu principal
    {
        string[] choixValides = { "1", "2", "3", "0" }; // Liste des choix autorisés
        Console.Write("Votre choix: "); // Demande le choix à l'utilisateur
        string saisie = Console.ReadLine()?.Trim() ?? ""; // Récupère la saisie nettoyée

        while (!choixValides.Contains(saisie)) // Redemande tant que la saisie n'est pas valide
        {
            Console.Write("Choix invalide... Votre choix: "); // Message d'erreur sur la même ligne
            saisie = Console.ReadLine()?.Trim() ?? ""; // Nouvelle lecture de la saisie
        }

        return saisie; // Retourne le choix valide
    }

    private void AjouterArticleMenu() // Méthode dédiée à l'ajout d'un article au panier
    {
        AfficherEntete("AJOUT ARTICLE"); // Affiche l'en-tête de la section ajout

        foreach (var article in _catalogue) // Parcourt tous les articles du catalogue
        {
            Console.WriteLine($"{article}\n"); // Affiche chaque article formaté (Code: Nom - Prix$)
        }

        Console.Write("Votre choix: "); // Demande le code de l'article à ajouter
        string codeSaisi = Console.ReadLine()?.Trim() ?? ""; // Lit le code saisi

        // Cherche l'article correspondant dans le catalogue (insensible à la casse)
        Article? articleTrouve = _catalogue.FirstOrDefault(a =>
            a.Code.Equals(codeSaisi, StringComparison.OrdinalIgnoreCase));

        while (articleTrouve == null) // Redemande tant que le code d'article n'existe pas au catalogue
        {
            Console.Write("Choix invalide... Votre choix: "); // Indique que le code est invalide
            codeSaisi = Console.ReadLine()?.Trim() ?? ""; // Lit une nouvelle saisie
            articleTrouve = _catalogue.FirstOrDefault(a =>
                a.Code.Equals(codeSaisi, StringComparison.OrdinalIgnoreCase)); // Réessaie la recherche
        }

        _panier.AjouterArticle(articleTrouve); // Ajoute l'article trouvé au panier
    }

    private void RetirerArticleMenu() // Méthode dédiée au retrait d'un article du panier
    {
        AfficherEntete("RETIRER ARTICLE"); // Affiche l'en-tête de la section retrait

        if (_panier.EstVide()) // Vérifie si le panier ne contient aucun article
        {
            Console.WriteLine("Le panier est vide.\n"); // Informe l'utilisateur qu'il n'y a rien à retirer
            return; // Retourne immédiatement au menu principal
        }

        foreach (var article in _panier.Articles) // Parcourt les articles actuellement dans le panier
        {
            Console.WriteLine($"{article}\n"); // Affiche chaque article du panier
        }

        Console.Write("Votre choix: "); // Demande le code de l'article à supprimer
        string codeSaisi = Console.ReadLine()?.Trim() ?? ""; // Lit le code saisi

        while (!_panier.RetirerArticle(codeSaisi)) // Tente de retirer l'article ; redemande si introuvable
        {
            Console.Write("Choix invalide... Votre choix: "); // Message si le code n'est pas dans le panier
            codeSaisi = Console.ReadLine()?.Trim() ?? ""; // Lit une nouvelle tentative
        }
    }

    private void AfficherPanierMenu() // Méthode dédiée à l'affichage du contenu du panier
    {
        AfficherEntete("AFFICHER PANIER"); // Affiche l'en-tête de la section panier

        if (_panier.EstVide()) // Vérifie si le panier est vide
        {
            Console.WriteLine("Le panier est vide.\n"); // Affiche un message si le panier est vide
            return; // Retourne au menu principal
        }

        foreach (var article in _panier.Articles) // Parcourt chaque article présent dans le panier
        {
            Console.WriteLine($"{article}\n"); // Affiche les détails de l'article
        }
    }

    private void AfficherFacture() // Méthode dédiée au calcul et à l'affichage de la facture finale
    {
        Console.WriteLine("\n*******************************\n"); // Bordure supérieure de la facture
        Console.WriteLine("**          FACTURE          **\n"); // Titre FACTURE
        Console.WriteLine("*******************************\n"); // Bordure sous le titre

        foreach (var article in _panier.Articles) // Parcourt chaque article acheté pour l'imprimer sur la facture
        {
            string prixFormate = article.Prix.ToString("0.00", CultureInfo.InvariantCulture) + "$"; // Formate le prix
            Console.WriteLine($"- {article.Code}: {article.Nom,-16} {prixFormate,8}\n"); // Aligne la ligne d'article
        }

        decimal totalBrut = _panier.CalculerTotalBrut(); // Calcule le total avant rabais mystère
        decimal rabais = _panier.CalculerRabaisMystere(totalBrut); // Calcule le rabais mystère (0 ou 25 %)
        decimal sousTotal = totalBrut - rabais; // Calcule le sous-total après rabais
        decimal tps = _panier.CalculerTps(sousTotal); // Calcule la TPS (5 %)
        decimal tvq = _panier.CalculerTvq(sousTotal); // Calcule la TVQ (9,975 %)
        decimal totalFinal = sousTotal + tps + tvq; // Calcule le montant total à payer taxes incluses

        if (rabais > 0) // Affiche la ligne du rabais mystère uniquement si un rabais a été obtenu
        {
            string rabaisStr = rabais.ToString("0.00", CultureInfo.InvariantCulture) + "$"; // Formate le rabais
            Console.WriteLine($"      Rabais mystère: {rabaisStr,9}\n"); // Affiche la ligne du rabais mystère
        }

        Console.WriteLine("--------------------------------\n"); // Ligne séparatrice avant les totaux

        Console.WriteLine($"          Sous-total: {FormatMontant(sousTotal),9}\n"); // Affiche le sous-total
        Console.WriteLine($"                 TPS: {FormatMontant(tps),9}\n"); // Affiche la TPS
        Console.WriteLine($"                 TVQ: {FormatMontant(tvq),9}\n"); // Affiche la TVQ
        Console.WriteLine($"               Total: {FormatMontant(totalFinal),9}\n"); // Affiche le total final

        Console.WriteLine("*******************************\n"); // Bordure séparatrice des informations de service
        Console.WriteLine($"Vous avez été servi par {_employeConnecte?.Nom}\n"); // Affiche le nom de l'employé
        Console.WriteLine($"Date: {DateTime.Now:yyyy-MM-dd}\n"); // Affiche la date courante (AAAA-MM-JJ)
        Console.WriteLine($"Heure: {DateTime.Now:HH:mm:ss}\n"); // Affiche l'heure courante (HH:MM:SS)
        Console.WriteLine("*******************************"); // Bordure finale de la facture
    }

    private void AfficherEntete(string titre) // Méthode utilitaire pour afficher un encadré de titre uniforme
    {
        Console.WriteLine("\n*********************\n"); // Ligne d'étoiles supérieure
        Console.WriteLine($"    {titre}\n"); // Titre centré approximativement
        Console.WriteLine("*********************\n"); // Ligne d'étoiles inférieure
    }

    private string FormatMontant(decimal montant) // Méthode utilitaire pour formater un montant en dollars
    {
        return montant.ToString("0.00", CultureInfo.InvariantCulture) + "$"; // Retourne ex. "450.67$"
    }
} // Fin de la classe CaisseEnregistreuse