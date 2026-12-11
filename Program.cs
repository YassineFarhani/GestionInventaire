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

            string choix;

            do
            {
                Console.WriteLine();
                Console.WriteLine("========== MENU PRINCIPAL ==========");
                Console.WriteLine("1. Rechercher un equipement");
                Console.WriteLine("2. Consulter la fiche d'un equipement");
                Console.WriteLine("3. Filtrer les equipements");
                Console.WriteLine("0. Quitter");
                Console.WriteLine("====================================");

                Console.Write("Votre choix : ");
                choix = Console.ReadLine() ?? "";

                switch (choix)
                {
                    case "1":
                        RechercherEquipement(service);
                        break;

                    case "2":
                        ConsulterFicheEquipement(service);
                        break;

                    case "3":
                        FiltrerEquipements(service);
                        break;

                    case "0":
                        Console.WriteLine("Fin du programme.");
                        break;

                    default:
                        Console.WriteLine("Choix invalide.");
                        break;
                }

            } while (choix != "0");
        }

        // US01 - Rechercher un equipement
        static void RechercherEquipement(EquipementService service)
        {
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

            AfficherResultats(resultats);
        }

        // US02 - Consulter la fiche d'un equipement
        static void ConsulterFicheEquipement(EquipementService service)
        {
            Console.WriteLine();
            Console.WriteLine("CONSULTATION D'UNE FICHE");
            Console.WriteLine("-------------------------------");

            Console.Write("Entrer l'identifiant de l'equipement : ");

            string identifiant = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(identifiant))
            {
                Console.WriteLine("Veuillez saisir un identifiant.");
                return;
            }

            Equipement? equipement =
                service.ConsulterFicheEquipement(identifiant.Trim());

            if (equipement == null)
            {
                Console.WriteLine("Aucun equipement trouve.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("================================");
            Console.WriteLine("      FICHE DE L'EQUIPEMENT");
            Console.WriteLine("================================");

            AfficherEquipement(equipement);
        }

        // US03 - Filtrer les equipements
        static void FiltrerEquipements(EquipementService service)
        {
            Console.WriteLine();
            Console.WriteLine("FILTRAGE DES EQUIPEMENTS");
            Console.WriteLine("-------------------------------");

            Console.Write("Categorie (vide = toutes) : ");
            string categorie = Console.ReadLine() ?? "";

            Console.Write("Etat (vide = tous) : ");
            string etat = Console.ReadLine() ?? "";

            List<Equipement> resultats =
                service.FiltrerEquipements(
                    categorie.Trim(),
                    etat.Trim()
                );

            AfficherResultats(resultats);
        }

        // Affichage d'une liste d'equipements
        static void AfficherResultats(List<Equipement> equipements)
        {
            if (equipements.Count == 0)
            {
                Console.WriteLine("Aucun equipement trouve.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine(
                "Nombre de resultats : " + equipements.Count);

            foreach (Equipement equipement in equipements)
            {
                Console.WriteLine("-------------------------------");

                AfficherEquipement(equipement);
            }
        }

        // Affichage des informations d'un equipement
        static void AfficherEquipement(Equipement equipement)
        {
            Console.WriteLine("Identifiant : " + equipement.IdEquipement);
            Console.WriteLine("Nom : " + equipement.Nom);
            Console.WriteLine("Modele : " + equipement.Modele);
            Console.WriteLine("Categorie : " + equipement.Categorie.Nom);
            Console.WriteLine("Etat : " + equipement.Etat);
            Console.WriteLine("Disponible : " +
                (equipement.Disponibilite ? "Oui" : "Non"));
        }
    }
}