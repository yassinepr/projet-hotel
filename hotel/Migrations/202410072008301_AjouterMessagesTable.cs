namespace hotel.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AjouterMessagesTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Messages",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserEmail = c.String(),
                        Subject = c.String(),
                        Body = c.String(),
                        DateSent = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.Reservations", "Status", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Reservations", "Status");
            DropTable("dbo.Messages");
        }
    }
}
