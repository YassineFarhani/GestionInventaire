namespace GestionInventaire.Models
{
    public class Categorie
    {
        public int IdCategorie { get; set; }
        public string Nom { get; set; }

        public Categorie(int idCategorie, string nom)
        {
            IdCategorie = idCategorie;
            Nom = nom;
        }
    }
}