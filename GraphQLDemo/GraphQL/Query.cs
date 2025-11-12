using GraphQLDemo.Domain;
using GraphQLDemo.Features.Customer;
using GraphQLDemo.Features.Order;
using GraphQLDemo.Features.Product;
using GraphQLDemo.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace GraphQLDemo.GraphQL
{
    public class Query
    {
        [UsePaging]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<CustomerDTO> GetCustomers([Service] AppDbContext dbContext)
        {
            return dbContext.Customers.Select(CustomerMapping.ToDtoExpression);
        }

        [UseFirstOrDefault]
        [UseProjection]
        [UseFiltering]
        public IQueryable<CustomerDTO> GetCustomer([Service] AppDbContext dbContext)
        {
            return dbContext.Customers.Select(CustomerMapping.ToDtoExpression);
        }

        [UseFirstOrDefault]
        [UseProjection]
        public IQueryable<CustomerDTO> GetCustomerById(Guid id, [Service] AppDbContext dbContext)
        {
            return dbContext.Customers.Where(c => c.Id == id).Select(CustomerMapping.ToDtoExpression);
        }

        [UsePaging]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<OrderDTO> GetOrders([Service] AppDbContext dbContext)
        {
            return dbContext.Orders.Select(OrderMapping.ToDtoExpression);
        }

        [UsePaging]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<ProductDTO> GetProducts([Service] AppDbContext dbContext)
        {
            return dbContext.Products.Select(ProductMapping.ToDtoExpression);
        }
    }
}
