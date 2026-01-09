using System.ComponentModel.DataAnnotations;

namespace Careers_wab_site.Models
{
    public class Card:BaseModel
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public string Country { get; set; }
        [Required]
        public string City { get; set; }
        [Required]
        public  decimal Price { get; set; }
    }
}
