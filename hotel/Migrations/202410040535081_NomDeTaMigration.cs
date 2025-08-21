namespace hotel.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class NomDeTaMigration : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Reservations", "ChambreId", "dbo.Chambres");
            DropForeignKey("dbo.Reservations", "UserId", "dbo.Users");
            DropIndex("dbo.Reservations", new[] { "ChambreId" });
            DropIndex("dbo.Reservations", new[] { "UserId" });
            DropTable("dbo.Reservations");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.Reservations",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ChambreId = c.Int(nullable: false),
                        UserId = c.Int(nullable: false),
                        DateReservation = c.DateTime(nullable: false),
                        NombreDeJours = c.Int(nullable: false),
                        Etat = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateIndex("dbo.Reservations", "UserId");
            CreateIndex("dbo.Reservations", "ChambreId");
            AddForeignKey("dbo.Reservations", "UserId", "dbo.Users", "Id", cascadeDelete: true);
            AddForeignKey("dbo.Reservations", "ChambreId", "dbo.Chambres", "Id", cascadeDelete: true);
        }
    }
}
