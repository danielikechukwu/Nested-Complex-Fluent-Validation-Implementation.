namespace NestedComplexFluentValidationImplementation.DTOs
{
    public class OrderDTO
    {
        public int CustomerId { get; set; } // Required
        // If provided (> 0), this must reference an existing address for the customer.
        // If null or 0, then the NewAddress property will be used.
        public int? ShippingAddressId { get; set; }
        // NewAddress details are required if ShippingAddressId is null or 0.
        public AddressDTO? NewAddress { get; set; }
        public List<OrderItemDTO> OrderItems { get; set; } // Must contain at least one
    }
}
