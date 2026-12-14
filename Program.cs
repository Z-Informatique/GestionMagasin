using System.Text;

namespace GestionMagasin
{
    internal class Program // Classe contenant le point d'entrée de l'application console
    {
        static void Main(string[] args) // Méthode principale exécutée au démarrage du programme
        {
            Console.OutputEncoding = Encoding.UTF8; // Configure la console en UTF-8 pour bien afficher les accents

            CaisseEnregistreuse caisse = new CaisseEnregistreuse(); // Instancie l'objet CaisseEnregistreuse
            caisse.Demarrer(); // Démarre l'exécution de l'application
        } // Fin de la méthode Main
    } // Fin de la classe Program
}
