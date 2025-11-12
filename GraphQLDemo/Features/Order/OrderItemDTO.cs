using GraphQLDemo.Domain;
using GraphQLDemo.Features.Product;

namespace GraphQLDemo.Features.Order
{
    public class OrderItemDTO
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }

        public Guid ProductId { get; set; }
        public ProductDTO? Product { get; set; }

        public ProductPriceDTO UnitPrice { get; set; }
        public int Quantity { get; set; }
    }
}
