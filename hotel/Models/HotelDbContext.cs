using System;
using System.Data.Entity;

namespace hotel.Models
{
    public class HotelDbContext : DbContext
    {

        public HotelDbContext() : base("HotelDBConnection")
        {
        }

        public DbSet<Chambre> Chambres { get; set; } 

        public DbSet<User> Users { get; set; } 

        public DbSet<Reservations> Reservations { get; set; }  

        public DbSet<Commentaire> Commentaires { get; set; }

        public DbSet<Message> Messages { get; set; }  
    }

    public class Message
    {
        public int Id { get; set; } 
        public string UserEmail { get; set; } 
        public string Subject { get; set; }  
        public string Body { get; set; }  
        public DateTime DateSent { get; set; } 
    }

    public class Chambre
    {
        public int Id { get; set; }
        public string Nom { get; set; } 
        public string Description { get; set; }
        public double Prix { get; set; }
        public string ImageUrl { get; set; } 
    }
}
