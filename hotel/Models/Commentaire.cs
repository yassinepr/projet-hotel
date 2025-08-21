using System;
using System.ComponentModel.DataAnnotations;

namespace hotel.Models
{
    public class Commentaire
    {
        public int Id { get; set; }  

        [Required]
        [EmailAddress]
        public string UserEmail { get; set; }  

        [Required]
        [StringLength(500, ErrorMessage = "Le commentaire ne peut pas dépasser 500 caractères.")]
        public string Contenu { get; set; } 

        [Required]
        [Range(1, 5, ErrorMessage = "La note doit être entre 1 et 5.")]
        public int Note { get; set; } 

        public DateTime Date { get; set; }
    }
}
