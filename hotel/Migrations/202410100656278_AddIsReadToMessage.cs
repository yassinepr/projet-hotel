using System;
using System.Data.Entity.Migrations;

namespace hotel.Migrations
{
    public partial class AddIsReadToMessage : DbMigration
    {
        public override void Up()
        {
            // Ajouter la colonne IsRead à la table Message
            AddColumn("dbo.Messages", "IsRead", c => c.Boolean(nullable: false, defaultValue: false));
        }

        public override void Down()
        {
            // Supprimer la colonne IsRead si la migration est annulée
            DropColumn("dbo.Messages", "IsRead");
        }
    }
}
