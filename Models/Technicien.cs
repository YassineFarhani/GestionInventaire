namespace GestionInventaire.Models
{
    public class Technicien : Utilisateur
    {
        public Technicien(int idUtilisateur, string nom)
            : base(idUtilisateur, nom)
        {
        }
    }
}