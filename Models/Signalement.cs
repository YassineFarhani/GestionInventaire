namespace GestionInventaire.Models
{
    public class Signalement
    {
        public int IdSignalement { get; set; }
        public string Description { get; set; }
        public DateTime DateSignalement { get; set; }

        public Equipement Equipement { get; set; }
        public Utilisateur Utilisateur { get; set; }

        public Signalement(int idSignalement,
                           string description,
                           DateTime dateSignalement,
                           Equipement equipement,
                           Utilisateur utilisateur)
        {
            IdSignalement = idSignalement;
            Description = description;
            DateSignalement = dateSignalement;
            Equipement = equipement;
            Utilisateur = utilisateur;
        }
    }
}