using GraphQLDemo.Features.Order;
using GraphQLDemo.Features.Product;
using System.Linq.Expressions;

namespace GraphQLDemo.Features.Customer
{
    public static class CustomerMapping
    {
        public static Expression<Func<GraphQLDemo.Domain.Customer, CustomerDTO>> ToDtoExpression { get; } = item => new CustomerDTO
        {
            Id = item.Id,
            Name = item.Name,
            Orders = item.Orders.AsQueryable().Select(OrderMapping.ToDtoExpression).ToList()
        };
    }
}
