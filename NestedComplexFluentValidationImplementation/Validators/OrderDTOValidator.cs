using FluentValidation;
using Microsoft.EntityFrameworkCore;
using NestedComplexFluentValidationImplementation.Data;
using NestedComplexFluentValidationImplementation.DTOs;

namespace NestedComplexFluentValidationImplementation.Validators
{
    public class OrderDTOValidator : AbstractValidator<OrderDTO>
    {
        private readonly NestedComplexFluentValidationDbContext _context;

        public OrderDTOValidator(NestedComplexFluentValidationDbContext dbContext)
        {
            _context = dbContext;

            // -------------------------
            // Validate the CustomerId property:
            // -------------------------

            RuleFor(o => o.CustomerId)
                .GreaterThan(0) // Ensure that the CustomerId is greater than 0
                .WithMessage("CustomerId must be greater than 0.")
                .MustAsync(async (customerId, cancellationToken) =>
                {
                    // Check asynchronously if a customer with the given CustomerId exists in the database
                    return await _context.Customers.AnyAsync(u => u.Id == customerId, cancellationToken);
                })
                .WithMessage("Invalid Customer"); // Provide an error message if the customer does not exist
            // -------------------------
            // Validate the ShippingAddressId when it is provided (i.e., when it's greater than 0):
            // -------------------------
            RuleFor(o => o.ShippingAddressId)
                .MustAsync(async (dto, shippingAddressId, cancellationToken) =>
                {
                    // Check if ShippingAddressId is provided and valid (> 0)
                    if (shippingAddressId.HasValue && shippingAddressId.Value > 0)
                    {
                        // Validate that the address exists in the database and belongs to the customer specified by dto.CustomerId
                        return await _context.Addresses.AnyAsync(
                            a => a.Id == shippingAddressId.Value && a.CustomerId == dto.CustomerId, cancellationToken);
                    }
                    // If ShippingAddressId is null or 0, skip this check by returning true
                    return true;
                })
                .WithMessage("Invalid ShippingAddressId for the specified Customer.")
                .When(o => o.ShippingAddressId.HasValue && o.ShippingAddressId.Value > 0);

            // -------------------------
            // Validate the NewAddress property when ShippingAddressId is not provided or equals 0:
            // -------------------------
            RuleFor(o => o.NewAddress)
                .NotNull() // Ensure that NewAddress is not null in this case
                .WithMessage("New address details must be provided when ShippingAddressId is not provided or is 0.")
                .When(o => !o.ShippingAddressId.HasValue || o.ShippingAddressId.Value == 0)
                // After confirming NewAddress is not null, use DependentRules to validate its properties using its own validator
                .DependentRules(() =>
                {
                    RuleFor(o => o.NewAddress!)
                        // Use SetValidator to attach the AddressDTOValidator to the NewAddress property
                        .SetValidator(new AddressDTOValidator());
                });
            // -------------------------
            // Validate the OrderItems collection:
            // -------------------------
            RuleFor(o => o.OrderItems)
                .NotEmpty() // Ensure that the OrderItems collection is not empty
                .WithMessage("Order must have at least one order item.")
                // Use ForEach to apply a validator to each item in the collection
                .ForEach(oi => oi.SetValidator(new OrderItemDTOValidator()));
        }
    }
}
