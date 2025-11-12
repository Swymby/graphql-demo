using GraphQLDemo.Domain;
using System.Linq.Expressions;

namespace GraphQLDemo.Features.Product
{
    public static class ProductMapping
    {
        public static Expression<Func<GraphQLDemo.Domain.Product, ProductDTO>> ToDtoExpression { get; } = item => new ProductDTO
        {
            Id = item.Id,
            Name = item.Name,
            Prices = item.Prices.AsQueryable().Select(ProductPriceMapping.ToDtoExpression).ToList()
        };
    }

    public static class ProductPriceMapping
    {
        public static Expression<Func<ProductPrice, ProductPriceDTO>> ToDtoExpression { get; } = item => new ProductPriceDTO
        {
            Amount = item.Amount,
            Currency = item.Currency
        };
    }
}
