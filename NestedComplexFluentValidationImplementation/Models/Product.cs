using System.ComponentModel.DataAnnotations.Schema;

namespace NestedComplexFluentValidationImplementation.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } // Required, max length 100
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Price { get; set; } // Must be greater than 0
        public int Quantity { get; set; } // Stock quantity, must be >= 0
        public ICollection<OrderItem> OrderItems { get; set; }
    }
}
