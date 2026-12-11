namespace GestionInventaire.Models
{
    public class ChangementEtat
    {
        public int IdChangement { get; set; }
        public string AncienEtat { get; set; }
        public string NouvelEtat { get; set; }
        public DateTime DateChangement { get; set; }

        public Equipement Equipement { get; set; }

        public ChangementEtat(int idChangement,
                              string ancienEtat,
                              string nouvelEtat,
                              DateTime dateChangement,
                              Equipement equipement)
        {
            IdChangement = idChangement;
            AncienEtat = ancienEtat;
            NouvelEtat = nouvelEtat;
            DateChangement = dateChangement;
            Equipement = equipement;
        }
    }
}