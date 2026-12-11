namespace GestionInventaire.Models
{
    public class Equipement
    {
        public string IdEquipement { get; set; }
        public string Nom { get; set; }
        public string Modele { get; set; }
        public string Etat { get; set; }
        public bool Disponibilite { get; set; }
        public Categorie Categorie { get; set; }

        public Equipement(string idEquipement,
                          string nom,
                          string modele,
                          string etat,
                          bool disponibilite,
                          Categorie categorie)
        {
            IdEquipement = idEquipement;
            Nom = nom;
            Modele = modele;
            Etat = etat;
            Disponibilite = disponibilite;
            Categorie = categorie;
        }
    }
}