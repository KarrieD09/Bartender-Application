using System.ComponentModel.DataAnnotations;

namespace Bar.Models
{
    public class Drinks
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string DrinkName { get; set; }

        public string Details { get; set; }

        [Range(1.0, 100.0)]
        public decimal DrinkPrice { get; set; }
    }
}