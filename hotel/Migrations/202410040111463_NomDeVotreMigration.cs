namespace hotel.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class NomDeVotreMigration : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Users",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),  // Identifiant auto-incrémenté
                    Email = c.String(nullable: false, maxLength: 255),  // Email obligatoire, max 255 caractères
                    PasswordHash = c.String(nullable: false, maxLength: 255),  // Mot de passe haché obligatoire
                    DateInscription = c.DateTime(nullable: false, defaultValueSql: "GETDATE()"),  // Date d'inscription avec valeur par défaut
                    Role = c.String(nullable: false, maxLength: 50),  // Rôle obligatoire, max 50 caractères
                })
                .PrimaryKey(t => t.Id);  // Déclaration de la clé primaire

        }

        public override void Down()
        {
            DropTable("dbo.Users");  // Suppression de la table si on fait un rollback
        }
    }
}
