using GestionInventaire.Data;

namespace GestionInventaire
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("================================");
            Console.WriteLine("     GESTION D'INVENTAIRE");
            Console.WriteLine("================================");

            Database.Initialiser();

            DatabaseSeeder.InsererDonnees();
        }
    }
}