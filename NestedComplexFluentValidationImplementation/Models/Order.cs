using System.ComponentModel.DataAnnotations.Schema;

namespace NestedComplexFluentValidationImplementation.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int CustomerId { get; set; } // Foreign key
        public Customer Customer { get; set; } // Navigation property
        public int ShippingAddressId { get; set; } // Foreign key
        public Address ShippingAddress { get; set; } // Navigation property
        public DateTime OrderDate { get; set; } // Required
        [Column(TypeName = "decimal(18, 2)")]
        public decimal OrderAmount { get; set; } // Calculated based on OrderItems
        public ICollection<OrderItem> OrderItems { get; set; } // Must contain at least one item
    }
}
