namespace GestionInventaire.Models
{
    public class Etudiant
    {
        public int IdEtudiant { get; set; }
        public string Nom { get; set; }

        public Etudiant(int idEtudiant, string nom)
        {
            IdEtudiant = idEtudiant;
            Nom = nom;
        }
    }
}