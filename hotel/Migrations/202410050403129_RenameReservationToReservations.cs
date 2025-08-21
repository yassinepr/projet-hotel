namespace hotel.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RenameReservationToReservations : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Reservations",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ChambreId = c.Int(nullable: false),
                        NomClient = c.String(),
                        DateDebut = c.DateTime(nullable: false),
                        DateFin = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Chambres", t => t.ChambreId, cascadeDelete: true)
                .Index(t => t.ChambreId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Reservations", "ChambreId", "dbo.Chambres");
            DropIndex("dbo.Reservations", new[] { "ChambreId" });
            DropTable("dbo.Reservations");
        }
    }
}
