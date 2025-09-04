using System.ComponentModel.DataAnnotations.Schema;

namespace NestedComplexFluentValidationImplementation.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; } // Foreign key
        public Order Order { get; set; } // Navigation Property
        public int ProductId { get; set; } // Foreign key
        public Product Product { get; set; } // Navigation Property
        public int Quantity { get; set; } // Must be greater than 0
        [Column(TypeName = "decimal(18, 2)")]
        public decimal ProductPrice { get; set; } // Price at the time of order
    }
}
