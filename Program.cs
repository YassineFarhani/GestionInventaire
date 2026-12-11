using GestionInventaire.Data;
using GestionInventaire.Models;
using GestionInventaire.Services;

namespace GestionInventaire
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("================================");
            Console.WriteLine("      GESTION D'INVENTAIRE");
            Console.WriteLine("================================");

            Database.Initialiser();
            DatabaseSeeder.InsererDonnees();

            EquipementService service = new EquipementService();

            // US01 - Rechercher un equipement

            Console.WriteLine();
            Console.WriteLine("RECHERCHE D'UN EQUIPEMENT");
            Console.WriteLine("-------------------------------");

            Console.Write("Entrer un identifiant ou un nom : ");

            string recherche = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(recherche))
            {
                Console.WriteLine("Veuillez saisir un mot-cle.");
                return;
            }

            List<Equipement> resultats =
                service.RechercherEquipement(recherche.Trim());

            if (resultats.Count == 0)
            {
                Console.WriteLine("Aucun equipement trouve.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine(
                "Nombre de resultats : " + resultats.Count);

            foreach (Equipement equipement in resultats)
            {
                Console.WriteLine("-------------------------------");
                Console.WriteLine("Identifiant : " + equipement.IdEquipement);
                Console.WriteLine("Nom : " + equipement.Nom);
                Console.WriteLine("Modele : " + equipement.Modele);
                Console.WriteLine("Categorie : " + equipement.Categorie.Nom);
                Console.WriteLine("Etat : " + equipement.Etat);
                Console.WriteLine("Disponible : " +
                    (equipement.Disponibilite ? "Oui" : "Non"));
            }

            // US02 - Consulter la fiche d'un equipement

            Console.WriteLine();
            Console.WriteLine("CONSULTATION D'UNE FICHE");
            Console.WriteLine("-------------------------------");

            Console.Write("Entrer l'identifiant de l'equipement : ");

            string idEquipement = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(idEquipement))
            {
                Console.WriteLine("Veuillez saisir un identifiant.");
                return;
            }

            Equipement? fiche =
                service.ConsulterFicheEquipement(idEquipement.Trim());

            if (fiche == null)
            {
                Console.WriteLine("Equipement introuvable.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("================================");
            Console.WriteLine("     FICHE DE L'EQUIPEMENT");
            Console.WriteLine("================================");

            Console.WriteLine("Identifiant : " + fiche.IdEquipement);
            Console.WriteLine("Nom : " + fiche.Nom);
            Console.WriteLine("Modele : " + fiche.Modele);
            Console.WriteLine("Categorie : " + fiche.Categorie.Nom);
            Console.WriteLine("Etat : " + fiche.Etat);
            Console.WriteLine("Disponible : " +
                (fiche.Disponibilite ? "Oui" : "Non"));

            Console.WriteLine("================================");
        }
    }
}