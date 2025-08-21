namespace hotel.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddNameFieldsToUser : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Users", "Nom", c => c.String());
            AddColumn("dbo.Users", "Prenom", c => c.String());
            AddColumn("dbo.Users", "MotDePasse", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Users", "MotDePasse");
            DropColumn("dbo.Users", "Prenom");
            DropColumn("dbo.Users", "Nom");
        }
    }
}
