using GraphQLDemo.Domain;
using GraphQLDemo.Features.Order;

namespace GraphQLDemo.Features.Customer
{
    public class CustomerDTO
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }

        public List<OrderDTO> Orders { get; set; } = [];
    }

    public class CustomerInput
    {
        public required string Name { get; set; }
    }
}
