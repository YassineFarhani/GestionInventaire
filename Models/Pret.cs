namespace GestionInventaire.Models
{
    public class Pret
    {
        public int IdPret { get; set; }
        public DateTime DatePret { get; set; }
        public DateTime DateRetourPrevue { get; set; }
        public DateTime? DateRetourReelle { get; set; }

        public Etudiant Etudiant { get; set; }
        public Equipement Equipement { get; set; }
        public Utilisateur Utilisateur { get; set; }

        public Pret(int idPret,
                    DateTime datePret,
                    DateTime dateRetourPrevue,
                    Etudiant etudiant,
                    Equipement equipement,
                    Utilisateur utilisateur)
        {
            IdPret = idPret;
            DatePret = datePret;
            DateRetourPrevue = dateRetourPrevue;
            DateRetourReelle = null;

            Etudiant = etudiant;
            Equipement = equipement;
            Utilisateur = utilisateur;
        }
    }
}