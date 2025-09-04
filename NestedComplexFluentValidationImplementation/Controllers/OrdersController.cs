using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using NestedComplexFluentValidationImplementation.Data;
using NestedComplexFluentValidationImplementation.DTOs;
using NestedComplexFluentValidationImplementation.Models;
using NestedComplexFluentValidationImplementation.Validators;

namespace NestedComplexFluentValidationImplementation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly NestedComplexFluentValidationDbContext _context;

        public OrdersController(NestedComplexFluentValidationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] OrderDTO orderDto)
        {

            // Create an instance of the OrderDTOValidator and pass the DbContext.
            var validator = new OrderDTOValidator(_context);

            // Asynchronously validate the incoming OrderDTO.
            var validatorResult = await validator.ValidateAsync(orderDto);

            // Check if the validation failed.
            if (!validatorResult.IsValid)
            {
                var errorResponse = validatorResult.Errors.Select(e => new
                {
                    Field = e.PropertyName,
                    Error = e.ErrorMessage
                });

                return BadRequest(errorResponse);
            }

            int shippingAddressId;  // Variable to hold the resolved ShippingAddressId.

            // Check if a valid ShippingAddressId is provided in the OrderDTO.
            if(orderDto.ShippingAddressId.HasValue && orderDto.ShippingAddressId.Value > 0)
            {
                // If provided and valid, use the ShippingAddressId from the DTO.
                shippingAddressId = orderDto.ShippingAddressId.Value;
            }
            else
            {
                // If ShippingAddressId is not provided or is 0, ensure that NewAddress details are provided.
                if (orderDto.NewAddress == null)
                {
                    // Return 400 Bad Request if NewAddress is missing.
                    return BadRequest("New address details are required when ShippingAddressId is not provided or is 0.");
                }

                // Create a new Address entity using the details from the NewAddress DTO.
                var newAddress = new Address
                {
                    City = orderDto.NewAddress.City,
                    State = orderDto.NewAddress.State,
                    ZipCode = orderDto.NewAddress.ZipCode,
                    CustomerId = orderDto.CustomerId
                };

                await _context.Addresses.AddAsync(newAddress);

                await _context.SaveChangesAsync();

                // Assign the newly generated Address Id to shippingAddressId.
                shippingAddressId = newAddress.Id;
            }

            // Create a new Order entity using details from the OrderDTO and the determined ShippingAddressId.
            var order = new Order
            {
                CustomerId = orderDto.CustomerId,            // Set the CustomerId.
                ShippingAddressId = shippingAddressId,       // Set the ShippingAddressId determined above.
                OrderDate = DateTime.UtcNow,                 // Set the OrderDate to the current UTC time.
                OrderItems = new List<OrderItem>()           // Initialize the OrderItems collection.
            };

            decimal orderAmount = 0M;  // Initialize a variable to accumulate the total order amount.

            foreach(var itemDTO in orderDto.OrderItems)
            {

                var product = await _context.Products.FindAsync(itemDTO.ProductId);

                if(product == null)
                {
                    // Return 400 Bad Request if the product doesn't exist.
                    return BadRequest($"Product with ID {itemDTO.ProductId} does not exist.");
                }

                // Check if the product has enough stock for the quantity requested.
                if(product.Quantity < itemDTO.Quantity)
                {
                    // Return 400 Bad Request if there is insufficient stock.
                    return BadRequest($"Insufficient stock for product '{product.Name}'. Available quantity: {product.Quantity}.");
                }

                product.Quantity -= itemDTO.Quantity; // Deduct the ordered quantity from the product's stock.

                // Create a new OrderItem entity using the product details.
                var orderItem = new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = itemDTO.Quantity,
                    ProductPrice = product.Price
                };

                // Add the new OrderItem to the Order's collection of items.
                order.OrderItems.Add(orderItem);

                // Accumulate the total order amount (price multiplied by quantity).
                orderAmount += product.Price * itemDTO.Quantity;
            }

            // Set the total calculated order amount on the Order entity.
            order.OrderAmount = orderAmount;

            await _context.Orders.AddAsync(order); // Add the Order entity to the DbContext.

            // Save changes to the database to persist the new order and its order items.
            await _context.SaveChangesAsync();

            // Return a 200 OK response with the OrderId and a success message.
            return Ok(new { OrderId = order.Id, Message = "Order created successfully." });
        }
    }
}
