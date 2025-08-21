using System;
using System.ComponentModel.DataAnnotations;

namespace hotel.Models
{
    public class Reservations
    {
        public int Id { get; set; }

        [Required]
        public int ChambreId { get; set; }

        [Required]
        public string NomClient { get; set; }

        [Required]
        public string PrenomClient { get; set; } 

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateNaissance { get; set; }  

        [Required]
        public string Adresse { get; set; }  

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateDebut { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateFin { get; set; }

        public string UserEmail { get; set; }

        public virtual Chambre Chambre { get; set; }

        public string Status { get; set; }

        [DataType(DataType.Currency)]
        public decimal PrixTotal { get; set; } 
    }
}
