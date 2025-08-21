namespace hotel.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddCommentairesTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Commentaires",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserEmail = c.String(nullable: false),
                        Contenu = c.String(nullable: false, maxLength: 500),
                        Note = c.Int(nullable: false),
                        Date = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Commentaires");
        }
    }
}
