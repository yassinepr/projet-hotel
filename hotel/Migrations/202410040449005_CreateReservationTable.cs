namespace hotel.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class CreateReservationTable : DbMigration
    {
        public override void Up()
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
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Chambres", t => t.ChambreId, cascadeDelete: true)
                .ForeignKey("dbo.Users", t => t.UserId, cascadeDelete: true)
                .Index(t => t.ChambreId)
                .Index(t => t.UserId);
        }

        public override void Down()
        {
            DropForeignKey("dbo.Reservations", "UserId", "dbo.Users");
            DropForeignKey("dbo.Reservations", "ChambreId", "dbo.Chambres");
            DropIndex("dbo.Reservations", new[] { "UserId" });
            DropIndex("dbo.Reservations", new[] { "ChambreId" });
            DropTable("dbo.Reservations");
        }
    }
}
