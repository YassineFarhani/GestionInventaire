using Microsoft.Data.Sqlite;

namespace GestionInventaire.Data
{
    public class Database
    {
        // Configure le fichier SQLite et active les contraintes de cles etrangeres.
        private static string connectionString =
            "Data Source=GestionInventaire.db;Foreign Keys=True";

        // Cree et retourne une connexion SQLite qui sera ouverte par l'appelant.
        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(connectionString);
        }

        // Initialise la base de donnees et cree les tables manquantes.
        public static void Initialiser()
        {
            using SqliteConnection connexion = GetConnection();

            connexion.Open();

            // Definit les sept tables, leurs cles et leurs contraintes d'integrite.
            string sql = @"

                CREATE TABLE IF NOT EXISTS Utilisateurs (
                    IdUtilisateur INTEGER PRIMARY KEY,
                    Nom TEXT NOT NULL,
                    Role TEXT NOT NULL
                        CHECK(Role IN ('Technicien', 'Professeur'))
                );

                CREATE TABLE IF NOT EXISTS Categories (
                    IdCategorie INTEGER PRIMARY KEY,
                    Nom TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Etudiants (
                    IdEtudiant INTEGER PRIMARY KEY,
                    Nom TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Equipements (
                    IdEquipement TEXT PRIMARY KEY NOT NULL,
                    Nom TEXT NOT NULL,
                    Modele TEXT NOT NULL,
                    Etat TEXT NOT NULL,
                    Disponibilite INTEGER NOT NULL
                        CHECK(Disponibilite IN (0, 1)),
                    IdCategorie INTEGER NOT NULL,
                    FOREIGN KEY (IdCategorie)
                        REFERENCES Categories(IdCategorie)
                );

                CREATE TABLE IF NOT EXISTS Prets (
                    IdPret INTEGER PRIMARY KEY AUTOINCREMENT,
                    DatePret TEXT NOT NULL,
                    DateRetourPrevue TEXT NOT NULL,
                    DateRetourReelle TEXT,
                    IdEtudiant INTEGER NOT NULL,
                    IdEquipement TEXT NOT NULL,
                    IdUtilisateur INTEGER NOT NULL,
                    FOREIGN KEY (IdEtudiant)
                        REFERENCES Etudiants(IdEtudiant),
                    FOREIGN KEY (IdEquipement)
                        REFERENCES Equipements(IdEquipement),
                    FOREIGN KEY (IdUtilisateur)
                        REFERENCES Utilisateurs(IdUtilisateur)
                );

                CREATE TABLE IF NOT EXISTS Signalements (
                    IdSignalement INTEGER PRIMARY KEY AUTOINCREMENT,
                    Description TEXT NOT NULL,
                    DateSignalement TEXT NOT NULL,
                    IdEquipement TEXT NOT NULL,
                    IdUtilisateur INTEGER NOT NULL,
                    FOREIGN KEY (IdEquipement)
                        REFERENCES Equipements(IdEquipement),
                    FOREIGN KEY (IdUtilisateur)
                        REFERENCES Utilisateurs(IdUtilisateur)
                );

                CREATE TABLE IF NOT EXISTS ChangementsEtat (
                    IdChangement INTEGER PRIMARY KEY AUTOINCREMENT,
                    AncienEtat TEXT NOT NULL,
                    NouvelEtat TEXT NOT NULL,
                    DateChangement TEXT NOT NULL,
                    IdEquipement TEXT NOT NULL,
                    FOREIGN KEY (IdEquipement)
                        REFERENCES Equipements(IdEquipement)
                );
            ";

            // Execute les instructions de creation des tables.
            using SqliteCommand commande = connexion.CreateCommand();

            commande.CommandText = sql;
            commande.ExecuteNonQuery();

            Console.WriteLine("Base de donnees initialisee.");
        }
    }
}