using Microsoft.Data.Sqlite;
using GestionInventaire.Data;
using GestionInventaire.Models;

namespace GestionInventaire.Services
{
    public class EquipementService
    {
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
    }
}