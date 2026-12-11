namespace GestionInventaire.Models
{
    public class Utilisateur
    {
        public int IdUtilisateur { get; set; }
        public string Nom { get; set; }

        public Utilisateur(int idUtilisateur, string nom)
        {
            IdUtilisateur = idUtilisateur;
            Nom = nom;
        }
    }
}