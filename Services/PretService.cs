using Microsoft.Data.Sqlite;
using GestionInventaire.Data;

namespace GestionInventaire.Services
{
    public class PretService
    {
        // US04 - Enregistrer un pret
        public string EnregistrerPret(
            string idEquipement,
            int idEtudiant,
            int idUtilisateur,
            DateTime dateRetourPrevue)
        {
            DateTime datePret = DateTime.Now;

            if (dateRetourPrevue.Date <= datePret.Date)
            {
                return "La date de retour doit etre posterieure a la date du pret.";
            }

            using SqliteConnection connexion =
                Database.GetConnection();

            connexion.Open();

            using SqliteTransaction transaction =
                connexion.BeginTransaction();

            // 1. Verifier l'existence de l'equipement
            using SqliteCommand commande =
                connexion.CreateCommand();

            commande.Transaction = transaction;

            commande.CommandText = @"
                SELECT COUNT(*)
                FROM Equipements
                WHERE IdEquipement = @idEquipement;
            ";

            commande.Parameters.AddWithValue(
                "@idEquipement", idEquipement);

            if (Convert.ToInt32(commande.ExecuteScalar()) == 0)
            {
                return "Equipement introuvable.";
            }

            // 2. Verifier la disponibilite
            commande.CommandText = @"
                SELECT COUNT(*)
                FROM Equipements
                WHERE IdEquipement = @idEquipement
                  AND Disponibilite = 1
                  AND Etat = 'Disponible'
                  AND NOT EXISTS (
                      SELECT 1
                      FROM Prets
                      WHERE IdEquipement = @idEquipement
                        AND DateRetourReelle IS NULL
                  );
            ";

            if (Convert.ToInt32(commande.ExecuteScalar()) == 0)
            {
                return "Cet equipement n'est pas disponible.";
            }

            // 3. Verifier l'existence de l'etudiant
            commande.Parameters.Clear();

            commande.CommandText = @"
                SELECT COUNT(*)
                FROM Etudiants
                WHERE IdEtudiant = @idEtudiant;
            ";

            commande.Parameters.AddWithValue(
                "@idEtudiant", idEtudiant);

            if (Convert.ToInt32(commande.ExecuteScalar()) == 0)
            {
                return "Etudiant introuvable.";
            }

            // 4. Verifier l'existence de l'utilisateur
            commande.Parameters.Clear();

            commande.CommandText = @"
                SELECT COUNT(*)
                FROM Utilisateurs
                WHERE IdUtilisateur = @idUtilisateur;
            ";

            commande.Parameters.AddWithValue(
                "@idUtilisateur", idUtilisateur);

            if (Convert.ToInt32(commande.ExecuteScalar()) == 0)
            {
                return "Utilisateur introuvable.";
            }

            // 5. Enregistrer le pret
            commande.Parameters.Clear();

            commande.CommandText = @"
                INSERT INTO Prets
                (
                    DatePret,
                    DateRetourPrevue,
                    DateRetourReelle,
                    IdEtudiant,
                    IdEquipement,
                    IdUtilisateur
                )
                VALUES
                (
                    @datePret,
                    @dateRetourPrevue,
                    NULL,
                    @idEtudiant,
                    @idEquipement,
                    @idUtilisateur
                );
            ";

            commande.Parameters.AddWithValue(
                "@datePret",
                datePret.ToString("yyyy-MM-dd HH:mm:ss"));

            commande.Parameters.AddWithValue(
                "@dateRetourPrevue",
                dateRetourPrevue.ToString("yyyy-MM-dd"));

            commande.Parameters.AddWithValue(
                "@idEtudiant", idEtudiant);

            commande.Parameters.AddWithValue(
                "@idEquipement", idEquipement);

            commande.Parameters.AddWithValue(
                "@idUtilisateur", idUtilisateur);

            commande.ExecuteNonQuery();

            // 6. Modifier l'etat de l'equipement
            commande.Parameters.Clear();

            commande.CommandText = @"
                UPDATE Equipements
                SET Etat = 'Prêté',
                    Disponibilite = 0
                WHERE IdEquipement = @idEquipement;
            ";

            commande.Parameters.AddWithValue(
                "@idEquipement", idEquipement);

            commande.ExecuteNonQuery();

            // 7. Valider la transaction
            transaction.Commit();

            return "Pret enregistre avec succes.";
        }

        // US05 - Consulter les prets en cours
        public List<(int IdPret,
                     int IdEtudiant,
                     string NomEtudiant,
                     string IdEquipement,
                     string NomEquipement,
                     string DatePret,
                     string DateRetourPrevue,
                     string NomUtilisateur)> ConsulterPretsEnCours()
        {
            var prets = new List<(int IdPret,
                                  int IdEtudiant,
                                  string NomEtudiant,
                                  string IdEquipement,
                                  string NomEquipement,
                                  string DatePret,
                                  string DateRetourPrevue,
                                  string NomUtilisateur)>();

            using SqliteConnection connexion =
                Database.GetConnection();

            connexion.Open();

            string sql = @"
                SELECT P.IdPret,
                       ET.IdEtudiant,
                       ET.Nom,
                       EQ.IdEquipement,
                       EQ.Nom,
                       P.DatePret,
                       P.DateRetourPrevue,
                       U.Nom
                FROM Prets P
                INNER JOIN Etudiants ET
                    ON P.IdEtudiant = ET.IdEtudiant
                INNER JOIN Equipements EQ
                    ON P.IdEquipement = EQ.IdEquipement
                INNER JOIN Utilisateurs U
                    ON P.IdUtilisateur = U.IdUtilisateur
                WHERE P.DateRetourReelle IS NULL
                ORDER BY P.DateRetourPrevue;
            ";

            using SqliteCommand commande =
                connexion.CreateCommand();

            commande.CommandText = sql;

            using SqliteDataReader lecteur =
                commande.ExecuteReader();

            while (lecteur.Read())
            {
                prets.Add((
                    lecteur.GetInt32(0),
                    lecteur.GetInt32(1),
                    lecteur.GetString(2),
                    lecteur.GetString(3),
                    lecteur.GetString(4),
                    lecteur.GetString(5),
                    lecteur.GetString(6),
                    lecteur.GetString(7)
                ));
            }

            return prets;
        }
    }
}