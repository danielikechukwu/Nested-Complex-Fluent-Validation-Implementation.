namespace NestedComplexFluentValidationImplementation.DTOs
{
    public class OrderItemDTO
    {
        public int ProductId { get; set; } // Required
        public int Quantity { get; set; } // Must be greater than 0
    }
}
