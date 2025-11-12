using GraphQLDemo.Domain;

namespace GraphQLDemo.Features.Product
{
    public class ProductPriceDTO
    {
        public decimal Amount { get; set; }
        public Currency Currency { get; set; }
    }
}
