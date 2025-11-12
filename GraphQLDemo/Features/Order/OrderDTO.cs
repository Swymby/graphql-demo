using GraphQLDemo.Domain;
using GraphQLDemo.Features.Customer;

namespace GraphQLDemo.Features.Order
{
    public class OrderDTO
    {
        public Guid Id { get; set; }
        public DateTime OrderDate { get; set; }

        public Guid CustomerId { get; set; }
        public CustomerDTO? Customer { get; set; }

        [UseSorting]
        public List<OrderItemDTO> OrderItems { get; set; } = [];
    }
}
