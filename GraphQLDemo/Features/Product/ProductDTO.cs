using GraphQLDemo.Domain;

namespace GraphQLDemo.Features.Product
{
    public class ProductDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        public List<ProductPriceDTO> Prices { get; set; } = [];
    }
}
