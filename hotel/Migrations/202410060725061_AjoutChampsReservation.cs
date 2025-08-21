namespace hotel.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AjoutChampsReservation : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Reservations", "PrenomClient", c => c.String(nullable: false));
            AddColumn("dbo.Reservations", "DateNaissance", c => c.DateTime(nullable: false));
            AddColumn("dbo.Reservations", "Adresse", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Reservations", "Adresse");
            DropColumn("dbo.Reservations", "DateNaissance");
            DropColumn("dbo.Reservations", "PrenomClient");
        }
    }
}
