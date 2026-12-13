using Microsoft.Data.Sqlite;
using GestionInventaire.Data;
using GestionInventaire.Models;

namespace GestionInventaire.Services
{
    public class EquipementService
    {
        // US01 - Rechercher un equipement
        // Recherche par identifiant ou nom, avec correspondance partielle.
        public List<Equipement> RechercherEquipement(string recherche)
        {
            List<Equipement> equipements = new List<Equipement>();

            using SqliteConnection connexion = Database.GetConnection();

            connexion.Open();

            string sql = @"
                SELECT E.IdEquipement,
                       E.Nom,
                       E.Modele,
                       E.Etat,
                       E.Disponibilite,
                       C.IdCategorie,
                       C.Nom AS NomCategorie
                FROM Equipements E
                INNER JOIN Categories C
                    ON E.IdCategorie = C.IdCategorie
                WHERE E.IdEquipement LIKE @recherche
                   OR E.Nom LIKE @recherche
                ORDER BY E.Nom;
            ";

            using SqliteCommand commande = connexion.CreateCommand();

            commande.CommandText = sql;

            commande.Parameters.AddWithValue(
                "@recherche", "%" + recherche + "%");

            using SqliteDataReader lecteur = commande.ExecuteReader();

            while (lecteur.Read())
            {
                Categorie categorie = new Categorie(
                    lecteur.GetInt32(5),
                    lecteur.GetString(6)
                );

                Equipement equipement = new Equipement(
                    lecteur.GetString(0),
                    lecteur.GetString(1),
                    lecteur.GetString(2),
                    lecteur.GetString(3),
                    lecteur.GetBoolean(4),
                    categorie
                );

                equipements.Add(equipement);
            }

            return equipements;
        }
        // US02 - Consulter la fiche d'un equipement
        // Retourne les informations de l'equipement ou null s'il est introuvable.
        public Equipement? ConsulterFicheEquipement(string idEquipement)
        {
            using SqliteConnection connexion = Database.GetConnection();

            connexion.Open();

            string sql = @"
        SELECT E.IdEquipement,
               E.Nom,
               E.Modele,
               E.Etat,
               E.Disponibilite,
               C.IdCategorie,
               C.Nom AS NomCategorie
        FROM Equipements E
        INNER JOIN Categories C
            ON E.IdCategorie = C.IdCategorie
        WHERE E.IdEquipement = @idEquipement;
    ";

            using SqliteCommand commande = connexion.CreateCommand();

            commande.CommandText = sql;

            commande.Parameters.AddWithValue(
                "@idEquipement", idEquipement);

            using SqliteDataReader lecteur = commande.ExecuteReader();

            if (lecteur.Read())
            {
                Categorie categorie = new Categorie(
                    lecteur.GetInt32(5),
                    lecteur.GetString(6)
                );

                Equipement equipement = new Equipement(
                    lecteur.GetString(0),
                    lecteur.GetString(1),
                    lecteur.GetString(2),
                    lecteur.GetString(3),
                    lecteur.GetBoolean(4),
                    categorie
                );

                return equipement;
            }

            return null;
        }
        // US03 - Filtrer les equipements
        // Filtre par categorie et par etat. Un critere vide est ignore.
        public List<Equipement> FiltrerEquipements(
    string categorie, string etat)
        {
            List<Equipement> equipements = new List<Equipement>();

            using SqliteConnection connexion = Database.GetConnection();

            connexion.Open();

            string sql = @"
        SELECT E.IdEquipement,
               E.Nom,
               E.Modele,
               E.Etat,
               E.Disponibilite,
               C.IdCategorie,
               C.Nom AS NomCategorie
        FROM Equipements E
        INNER JOIN Categories C
            ON E.IdCategorie = C.IdCategorie
        WHERE (@categorie = '' OR C.Nom = @categorie)
          AND (@etat = '' OR E.Etat = @etat)
        ORDER BY E.Nom;
    ";

            using SqliteCommand commande = connexion.CreateCommand();

            commande.CommandText = sql;

            commande.Parameters.AddWithValue(
                "@categorie", categorie);

            commande.Parameters.AddWithValue(
                "@etat", etat);

            using SqliteDataReader lecteur = commande.ExecuteReader();

            while (lecteur.Read())
            {
                Categorie categorieEquipement = new Categorie(
                    lecteur.GetInt32(5),
                    lecteur.GetString(6)
                );

                Equipement equipement = new Equipement(
                    lecteur.GetString(0),
                    lecteur.GetString(1),
                    lecteur.GetString(2),
                    lecteur.GetString(3),
                    lecteur.GetBoolean(4),
                    categorieEquipement
                );

                equipements.Add(equipement);
            }

            return equipements;
        }

        // US07 - Modifier l'etat d'un equipement
        public string ModifierEtatEquipement(string idEquipement,
                                             int idUtilisateur,
                                             string nouvelEtat)
        {
            // Verifier que le nouvel etat est autorise pour une modification manuelle.
            if (nouvelEtat != "Disponible" &&
                nouvelEtat != "En maintenance" &&
                nouvelEtat != "Hors service")
            {
                return "Etat invalide.";
            }

            using SqliteConnection connexion = Database.GetConnection();
            connexion.Open();
            using SqliteTransaction transaction = connexion.BeginTransaction();
            using SqliteCommand commande = connexion.CreateCommand();
            commande.Transaction = transaction;

            // 1. Verifier le role de l'utilisateur
            commande.CommandText = @"
                SELECT COUNT(*) FROM Utilisateurs
                WHERE IdUtilisateur = @idUtilisateur
                  AND Role = 'Technicien';";
            commande.Parameters.AddWithValue("@idUtilisateur", idUtilisateur);

            if (Convert.ToInt32(commande.ExecuteScalar()) == 0)
            {
                return "Operation reservee aux techniciens.";
            }

            // 2. Recuperer l'ancien etat
            commande.Parameters.Clear();
            commande.CommandText = @"
                SELECT Etat FROM Equipements
                WHERE IdEquipement = @idEquipement;";
            commande.Parameters.AddWithValue("@idEquipement", idEquipement);
            string? ancienEtat = commande.ExecuteScalar() as string;

            if (ancienEtat == null)
            {
                return "Equipement introuvable.";
            }

            // 3. Verifier l'absence de pret actif
            commande.CommandText = @"
                SELECT COUNT(*) FROM Prets
                WHERE IdEquipement = @idEquipement
                  AND DateRetourReelle IS NULL;";

            if (Convert.ToInt32(commande.ExecuteScalar()) > 0 ||
                ancienEtat == "Prêté")
            {
                return "Impossible de modifier un equipement prete.";
            }

            if (ancienEtat == nouvelEtat)
            {
                return "L'equipement possede deja cet etat.";
            }

            // 4. Modifier l'etat et la disponibilite
            commande.CommandText = @"
                UPDATE Equipements
                SET Etat = @nouvelEtat,
                    Disponibilite = @disponibilite
                WHERE IdEquipement = @idEquipement;";
            commande.Parameters.AddWithValue("@nouvelEtat", nouvelEtat);
            commande.Parameters.AddWithValue("@disponibilite",
                nouvelEtat == "Disponible" ? 1 : 0);
            commande.ExecuteNonQuery();

            // 5. Enregistrer le changement dans l'historique
            commande.Parameters.Clear();
            commande.CommandText = @"
                INSERT INTO ChangementsEtat
                    (AncienEtat, NouvelEtat, DateChangement, IdEquipement)
                VALUES
                    (@ancienEtat, @nouvelEtat, @dateChangement, @idEquipement);";
            commande.Parameters.AddWithValue("@ancienEtat", ancienEtat);
            commande.Parameters.AddWithValue("@nouvelEtat", nouvelEtat);
            commande.Parameters.AddWithValue("@dateChangement",
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            commande.Parameters.AddWithValue("@idEquipement", idEquipement);
            commande.ExecuteNonQuery();

            transaction.Commit();
            return "Etat de l'equipement modifie avec succes.";
        }
        // US08 - Signaler un equipement defectueux
        public string SignalerEquipement(string idEquipement,
                                         int idUtilisateur,
                                         string description)
        {
            // Refuser un signalement sans description.
            if (string.IsNullOrWhiteSpace(description))
                return "Description obligatoire.";

            using SqliteConnection connexion = Database.GetConnection();
            connexion.Open();
            using SqliteTransaction transaction = connexion.BeginTransaction();
            using SqliteCommand commande = connexion.CreateCommand();
            commande.Transaction = transaction;

            // Recuperer l'ancien etat et verifier l'existence de l'equipement.
            commande.CommandText = @"
                SELECT Etat FROM Equipements
                WHERE IdEquipement = @idEquipement;";
            commande.Parameters.AddWithValue("@idEquipement", idEquipement);
            string? ancienEtat = commande.ExecuteScalar() as string;
            if (ancienEtat == null)
                return "Equipement introuvable.";

            commande.Parameters.Clear();
            commande.CommandText = @"
                SELECT COUNT(*) FROM Utilisateurs
                WHERE IdUtilisateur = @idUtilisateur
                  AND Role IN ('Technicien', 'Professeur');";
            commande.Parameters.AddWithValue("@idUtilisateur", idUtilisateur);
            if (Convert.ToInt32(commande.ExecuteScalar()) == 0)
                return "Utilisateur introuvable ou non autorise.";

            commande.Parameters.Clear();
            commande.CommandText = @"
                INSERT INTO Signalements
                    (Description, DateSignalement, IdEquipement, IdUtilisateur)
                VALUES
                    (@description, @dateSignalement, @idEquipement, @idUtilisateur);";
            // Enregistrer la description sans espaces superflus.
            commande.Parameters.AddWithValue("@description", description.Trim());
            string dateSignalement = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            commande.Parameters.AddWithValue("@dateSignalement", dateSignalement);
            commande.Parameters.AddWithValue("@idEquipement", idEquipement);
            commande.Parameters.AddWithValue("@idUtilisateur", idUtilisateur);
            commande.ExecuteNonQuery();
            // Passer automatiquement en maintenance et rendre indisponible.
            if (ancienEtat != "En maintenance")
            {
                commande.Parameters.Clear();
                commande.CommandText = @"
                    UPDATE Equipements
                    SET Etat = @nouvelEtat, Disponibilite = 0
                    WHERE IdEquipement = @idEquipement;";
                commande.Parameters.AddWithValue("@nouvelEtat", "En maintenance");
                commande.Parameters.AddWithValue("@idEquipement", idEquipement);
                commande.ExecuteNonQuery();

                // Tracer le changement d'etat dans la meme transaction.
                commande.Parameters.Clear();
                commande.CommandText = @"
                    INSERT INTO ChangementsEtat
                        (AncienEtat, NouvelEtat, DateChangement, IdEquipement)
                    VALUES
                        (@ancienEtat, @nouvelEtat, @dateChangement, @idEquipement);";
                commande.Parameters.AddWithValue("@ancienEtat", ancienEtat);
                commande.Parameters.AddWithValue("@nouvelEtat", "En maintenance");
                commande.Parameters.AddWithValue("@dateChangement", dateSignalement);
                commande.Parameters.AddWithValue("@idEquipement", idEquipement);
                commande.ExecuteNonQuery();
            }

            transaction.Commit();

            return "Signalement enregistre avec succes.";
        }

        // US09 - Consulter l'historique d'un equipement
        public List<(string Date, string Type, string Details,
                     string Utilisateur)> ConsulterHistorique(string idEquipement)
        {
            // Regrouper les prets, retours, signalements et changements d'etat.
            var historique = new List<(string Date, string Type,
                                      string Details, string Utilisateur)>();

            using SqliteConnection connexion = Database.GetConnection();
            connexion.Open();

            string sql = @"
                SELECT P.DatePret AS DateEvenement,
                       'Pret' AS TypeEvenement,
                       'Pret #' || P.IdPret || ' - Etudiant : ' || ET.Nom ||
                       ' - Retour prevu : ' || P.DateRetourPrevue AS Details,
                       U.Nom AS Utilisateur
                FROM Prets P
                INNER JOIN Etudiants ET ON P.IdEtudiant = ET.IdEtudiant
                INNER JOIN Utilisateurs U ON P.IdUtilisateur = U.IdUtilisateur
                WHERE P.IdEquipement = @idEquipement

                UNION ALL

                SELECT P.DateRetourReelle, 'Retour',
                       'Pret #' || P.IdPret || ' - Etudiant : ' || ET.Nom,
                       'Non enregistre'
                FROM Prets P
                INNER JOIN Etudiants ET ON P.IdEtudiant = ET.IdEtudiant
                WHERE P.IdEquipement = @idEquipement
                  AND P.DateRetourReelle IS NOT NULL

                UNION ALL

                SELECT S.DateSignalement, 'Signalement', S.Description, U.Nom
                FROM Signalements S
                INNER JOIN Utilisateurs U ON S.IdUtilisateur = U.IdUtilisateur
                WHERE S.IdEquipement = @idEquipement

                UNION ALL

                SELECT C.DateChangement, 'Changement d''etat',
                       C.AncienEtat || ' -> ' || C.NouvelEtat,
                       'Non enregistre'
                FROM ChangementsEtat C
                WHERE C.IdEquipement = @idEquipement

                ORDER BY DateEvenement DESC;
            ";

            using SqliteCommand commande = connexion.CreateCommand();
            commande.CommandText = sql;
            commande.Parameters.AddWithValue("@idEquipement", idEquipement);

            using SqliteDataReader lecteur = commande.ExecuteReader();
            while (lecteur.Read())
            {
                // Convertir chaque evenement SQL en element de l'historique.
                historique.Add((lecteur.GetString(0), lecteur.GetString(1),
                                lecteur.GetString(2), lecteur.GetString(3)));
            }

            return historique;
        }

    }
}