using GraphQLDemo.Domain;
using GraphQLDemo.Features.Customer;
using GraphQLDemo.Features.Product;
using System.Linq.Expressions;

namespace GraphQLDemo.Features.Order
{
    public static class OrderMapping
    {
        public static Expression<Func<GraphQLDemo.Domain.Order, OrderDTO>> ToDtoExpression { get; } = order => new OrderDTO
        {
            Id = order.Id,
            OrderDate = order.OrderDate,
            CustomerId = order.CustomerId,
            Customer = new CustomerDTO
            {
                Name = order.Customer.Name,
                Id = order.Customer.Id
            },
            OrderItems = order.OrderItems.AsQueryable().Select(OrderItemMapping.ToDtoExpression).ToList()
        };
    }

    public static class OrderItemMapping
    {
        public static Expression<Func<GraphQLDemo.Domain.OrderItem, OrderItemDTO>> ToDtoExpression { get; } = item => new OrderItemDTO
        {
            Id = item.Id,
            OrderId = item.OrderId,
            ProductId = item.ProductId,
            UnitPrice = new ProductPriceDTO
            {
                Amount = item.UnitPrice.Amount,
                Currency = item.UnitPrice.Currency
            },
            Quantity = item.Quantity,
            Product = new ProductDTO
            {
                Id = item.Product.Id,
                Name = item.Product.Name,
                Prices = item.Product.Prices.AsQueryable().Select(ProductPriceMapping.ToDtoExpression).ToList()
            }
        };
    }
}
