namespace hotel.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<hotel.Models.HotelDbContext>
    {
        public Configuration()
        {
            // Activer les migrations automatiques
            AutomaticMigrationsEnabled = true;

            // Permettre les migrations avec perte de données
            AutomaticMigrationDataLossAllowed = true;  // Définir sur true pour autoriser la perte de données

            ContextKey = "hotel.Models.HotelDbContext";
        }

        protected override void Seed(hotel.Models.HotelDbContext context)
        {
            // Cette méthode sera appelée après la migration vers la dernière version.

            // Vous pouvez utiliser l'extension DbSet<T>.AddOrUpdate() 
            // pour éviter de créer des doublons de données de seed.
        }
    }
}
