using Microsoft.Data.Sqlite;

namespace GestionInventaire.Data
{
    public class DatabaseSeeder
    {
        public static void InsererDonnees()
        {
            using SqliteConnection connexion =
                Database.GetConnection();

            connexion.Open();

            using SqliteTransaction transaction =
                connexion.BeginTransaction();

            string sql = @"

                INSERT OR IGNORE INTO Utilisateurs
                    (IdUtilisateur, Nom, Role)
                VALUES
                    (1, 'Technicien 1', 'Technicien'),
                    (2, 'Technicien 2', 'Technicien'),
                    (3, 'Professeur 1', 'Professeur');

                INSERT OR IGNORE INTO Categories
                    (IdCategorie, Nom)
                VALUES
                    (1, 'Ordinateurs'),
                    (2, 'Cartes graphiques'),
                    (3, 'Realite virtuelle'),
                    (4, 'Equipements reseau'),
                    (5, 'Serveurs');

                INSERT OR IGNORE INTO Etudiants
                    (IdEtudiant, Nom)
                VALUES
                    (1001, 'Etudiant 1'),
                    (1002, 'Etudiant 2'),
                    (1003, 'Etudiant 3');

                INSERT OR IGNORE INTO Equipements
                    (IdEquipement, Nom, Modele, Etat,
                     Disponibilite, IdCategorie)
                VALUES
                    ('EQ001', 'Ordinateur portable',
                     'ThinkPad T14', 'Disponible', 1, 1),

                    ('EQ002', 'Carte graphique',
                     'RTX 4070', 'Disponible', 1, 2),

                    ('EQ003', 'Casque VR',
                     'Meta Quest 3', 'Disponible', 1, 3),

                    ('EQ004', 'Commutateur',
                     'Cisco 2960', 'En maintenance', 0, 4),

                    ('EQ005', 'Serveur',
                     'Dell PowerEdge', 'Hors service', 0, 5),

                    ('EQ006', 'Ordinateur portable',
                     'Dell Latitude', 'Disponible', 1, 1);
            ";

            using SqliteCommand commande =
                connexion.CreateCommand();

            commande.Transaction = transaction;
            commande.CommandText = sql;
            commande.ExecuteNonQuery();

            transaction.Commit();

            Console.WriteLine(
                "Donnees de demonstration initialisees.");
        }
    }
}
