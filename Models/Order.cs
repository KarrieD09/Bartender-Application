using System;
using System.ComponentModel.DataAnnotations;

namespace Bar.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int OrderId { get; set; }

        [Required]
        public string DrinkName { get; set; }

        [Required]
        public string CustomerName { get; set; }

        public DateTime OrderTime { get; set; } = DateTime.Now;

        public string OrderStatus { get; set; } = "Pending"; // Pending or Ready
    }
}