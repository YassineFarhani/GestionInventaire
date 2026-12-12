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
            PretService pretService = new PretService();

            string choix;

            do
            {
                Console.WriteLine();
                Console.WriteLine("========== MENU PRINCIPAL ==========");
                Console.WriteLine("1. Rechercher un equipement");
                Console.WriteLine("2. Consulter la fiche d'un equipement");
                Console.WriteLine("3. Filtrer les equipements");
                Console.WriteLine("4. Enregistrer un pret");
                Console.WriteLine("5. Consulter les prets en cours");
                Console.WriteLine("6. Enregistrer un retour");
                Console.WriteLine("7. Modifier l'etat d'un equipement");
                Console.WriteLine("8. Signaler un equipement defectueux");
                Console.WriteLine("9. Consulter l'historique d'un equipement");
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

                    case "4":
                        EnregistrerPret(pretService);
                        break;

                    case "5":
                        ConsulterPretsEnCours(pretService);
                        break;

                    case "6":
                        EnregistrerRetour(pretService);
                        break;

                    case "7":
                        ModifierEtatEquipement(service);
                        break;

                    case "8":
                        SignalerEquipement(service);
                        break;

                    case "9":
                        ConsulterHistorique(service);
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

        // US04 - Enregistrer un pret
        static void EnregistrerPret(PretService service)
        {
            Console.WriteLine();
            Console.WriteLine("ENREGISTREMENT D'UN PRET");
            Console.WriteLine("-------------------------------");

            Console.Write("Identifiant de l'equipement : ");
            string idEquipement = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(idEquipement))
            {
                Console.WriteLine("Identifiant obligatoire.");
                return;
            }

            Console.Write("Identifiant de l'etudiant : ");

            if (!int.TryParse(
                Console.ReadLine(), out int idEtudiant))
            {
                Console.WriteLine("Identifiant etudiant invalide.");
                return;
            }

            Console.Write("Identifiant de l'utilisateur : ");

            if (!int.TryParse(
                Console.ReadLine(), out int idUtilisateur))
            {
                Console.WriteLine("Identifiant utilisateur invalide.");
                return;
            }

            Console.Write("Date de retour prevue (AAAA-MM-JJ) : ");

            if (!DateTime.TryParseExact(
                Console.ReadLine(),
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out DateTime dateRetourPrevue))
            {
                Console.WriteLine("Date invalide.");
                return;
            }

            try
            {
                string resultat = service.EnregistrerPret(
                    idEquipement.Trim(),
                    idEtudiant,
                    idUtilisateur,
                    dateRetourPrevue
                );

                Console.WriteLine(resultat);
            }
            catch (Microsoft.Data.Sqlite.SqliteException)
            {
                Console.WriteLine(
                    "Erreur lors de l'enregistrement du pret.");
            }
        }

        // US05 - Consulter les prets en cours
        static void ConsulterPretsEnCours(PretService service)
        {
            Console.WriteLine();
            Console.WriteLine("CONSULTATION DES PRETS EN COURS");
            Console.WriteLine("--------------------------------");

            try
            {
                var prets = service.ConsulterPretsEnCours();

                if (prets.Count == 0)
                {
                    Console.WriteLine("Aucun pret en cours.");
                    return;
                }

                Console.WriteLine(
                    "Nombre de prets en cours : " + prets.Count);

                foreach (var pret in prets)
                {
                    Console.WriteLine("--------------------------------");

                    Console.WriteLine(
                        "Identifiant du pret : " + pret.IdPret);

                    Console.WriteLine(
                        "Identifiant etudiant : " + pret.IdEtudiant);

                    Console.WriteLine(
                        "Nom etudiant : " + pret.NomEtudiant);

                    Console.WriteLine(
                        "Identifiant equipement : " + pret.IdEquipement);

                    Console.WriteLine(
                        "Nom equipement : " + pret.NomEquipement);

                    Console.WriteLine(
                        "Date du pret : " + pret.DatePret);

                    Console.WriteLine(
                        "Date de retour prevue : " + pret.DateRetourPrevue);

                    Console.WriteLine(
                        "Utilisateur : " + pret.NomUtilisateur);
                }
            }
            catch (Microsoft.Data.Sqlite.SqliteException)
            {
                Console.WriteLine(
                    "Erreur lors de la consultation des prets.");
            }
        }

        // US06 - Enregistrer un retour
        static void EnregistrerRetour(PretService service)
        {
            Console.WriteLine();
            Console.WriteLine("ENREGISTREMENT D'UN RETOUR");
            Console.WriteLine("--------------------------------");

            Console.Write("Identifiant du pret : ");

            if (!int.TryParse(
                Console.ReadLine(), out int idPret) || idPret <= 0)
            {
                Console.WriteLine("Identifiant du pret invalide.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Etat de l'equipement retourne :");
            Console.WriteLine("1. Disponible");
            Console.WriteLine("2. En maintenance");
            Console.WriteLine("3. Hors service");

            Console.Write("Votre choix : ");

            string choixEtat = Console.ReadLine() ?? "";
            string nouvelEtat;

            switch (choixEtat)
            {
                case "1":
                    nouvelEtat = "Disponible";
                    break;

                case "2":
                    nouvelEtat = "En maintenance";
                    break;

                case "3":
                    nouvelEtat = "Hors service";
                    break;

                default:
                    Console.WriteLine("Choix invalide.");
                    return;
            }

            try
            {
                string resultat = service.EnregistrerRetour(
                    idPret,
                    nouvelEtat
                );

                Console.WriteLine(resultat);
            }
            catch (Microsoft.Data.Sqlite.SqliteException)
            {
                Console.WriteLine(
                    "Erreur lors de l'enregistrement du retour.");
            }
        }

        // US07 - Modifier l'etat d'un equipement
        static void ModifierEtatEquipement(EquipementService service)
        {
            Console.WriteLine();
            Console.WriteLine("MODIFICATION DE L'ETAT D'UN EQUIPEMENT");
            Console.WriteLine("--------------------------------");

            Console.Write("Identifiant de l'equipement : ");
            string idEquipement = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(idEquipement))
            {
                Console.WriteLine("Identifiant obligatoire.");
                return;
            }

            Console.Write("Identifiant du technicien : ");
            if (!int.TryParse(Console.ReadLine(), out int idUtilisateur))
            {
                Console.WriteLine("Identifiant utilisateur invalide.");
                return;
            }

            Console.WriteLine("Nouvel etat :");
            Console.WriteLine("1. Disponible");
            Console.WriteLine("2. En maintenance");
            Console.WriteLine("3. Hors service");
            Console.Write("Votre choix : ");

            string nouvelEtat;
            switch (Console.ReadLine())
            {
                case "1":
                    nouvelEtat = "Disponible";
                    break;
                case "2":
                    nouvelEtat = "En maintenance";
                    break;
                case "3":
                    nouvelEtat = "Hors service";
                    break;
                default:
                    Console.WriteLine("Choix invalide.");
                    return;
            }

            try
            {
                string resultat = service.ModifierEtatEquipement(
                    idEquipement.Trim(), idUtilisateur, nouvelEtat);
                Console.WriteLine(resultat);
            }
            catch (Microsoft.Data.Sqlite.SqliteException)
            {
                Console.WriteLine("Erreur lors de la modification de l'etat.");
            }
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
        // US08 - Signaler un equipement defectueux
        static void SignalerEquipement(EquipementService service)
        {
            Console.WriteLine();
            Console.WriteLine("SIGNALEMENT D'UN EQUIPEMENT DEFECTUEUX");
            Console.WriteLine("-------------------------------");

            Console.Write("Identifiant de l'equipement : ");
            string idEquipement = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(idEquipement))
            {
                Console.WriteLine("Identifiant obligatoire.");
                return;
            }

            Console.Write("Identifiant de l'utilisateur : ");
            if (!int.TryParse(Console.ReadLine(), out int idUtilisateur))
            {
                Console.WriteLine("Identifiant utilisateur invalide.");
                return;
            }

            Console.Write("Description du defaut : ");
            string description = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(description))
            {
                Console.WriteLine("Description obligatoire.");
                return;
            }

            try
            {
                Console.WriteLine(service.SignalerEquipement(
                    idEquipement.Trim(), idUtilisateur, description.Trim()));
            }
            catch (Microsoft.Data.Sqlite.SqliteException)
            {
                Console.WriteLine("Erreur lors de l'enregistrement du signalement.");
            }
        }

        // US09 - Consulter l'historique d'un equipement
        static void ConsulterHistorique(EquipementService service)
        {
            Console.WriteLine();
            Console.WriteLine("CONSULTATION DE L'HISTORIQUE");
            Console.WriteLine("--------------------------------");
            Console.Write("Identifiant de l'equipement : ");
            string idEquipement = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(idEquipement))
            {
                Console.WriteLine("Identifiant obligatoire.");
                return;
            }

            try
            {
                Equipement? equipement =
                    service.ConsulterFicheEquipement(idEquipement.Trim());

                if (equipement == null)
                {
                    Console.WriteLine("Equipement introuvable.");
                    return;
                }

                AfficherEquipement(equipement);
                var historique = service.ConsulterHistorique(equipement.IdEquipement);

                if (historique.Count == 0)
                {
                    Console.WriteLine("Aucun historique disponible.");
                    return;
                }

                foreach (var evenement in historique)
                {
                    Console.WriteLine("--------------------------------");
                    Console.WriteLine("Date : " + evenement.Date);
                    Console.WriteLine("Type : " + evenement.Type);
                    Console.WriteLine("Details : " + evenement.Details);
                    Console.WriteLine("Utilisateur : " + evenement.Utilisateur);
                }
            }
            catch (Microsoft.Data.Sqlite.SqliteException)
            {
                Console.WriteLine("Erreur lors de la consultation de l'historique.");
            }
        }

    }
}