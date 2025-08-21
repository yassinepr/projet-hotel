using System.Web;

namespace hotel.Models
{
    public class ChambreViewModel
    {
        public int Id { get; set; } 
        public string Nom { get; set; }
        public string Description { get; set; }
        public decimal Prix { get; set; }  
        public string ImageUrl { get; set; }

        public HttpPostedFileBase ImageFile { get; set; }
    }
}
