using Microsoft.Data.Sqlite;
using GestionInventaire.Data;

namespace GestionInventaire.Services
{
    public class PretService
    {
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
    }
}