namespace GestionInventaire.Models
{
    public class Professeur : Utilisateur
    {
        public Professeur(int idUtilisateur, string nom)
            : base(idUtilisateur, nom)
        {
        }
    }
}
