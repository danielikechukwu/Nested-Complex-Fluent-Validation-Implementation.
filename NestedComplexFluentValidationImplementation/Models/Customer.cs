namespace NestedComplexFluentValidationImplementation.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } // Required, max length 50
        public string Email { get; set; } // Required, valid email format
        public string? Phone { get; set; } // Optional, valid phone number
        public ICollection<Order> Orders { get; set; }
        public ICollection<Address> Addresses { get; set; }
    }
}
