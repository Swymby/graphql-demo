using GraphQLDemo.Features.Customer;
using GraphQLDemo.Infrastructure;

namespace GraphQLDemo.GraphQL
{
    public class Mutation
    {
        [Error(typeof(CustomerNameTooShortException))]
        public async Task<CustomerDTO?> CreateCustomerAsync(string customerName, [Service] AppDbContext dbContext)
        {
            if (customerName.Length < 4)
            {
                throw new CustomerNameTooShortException();
            }

            var customer = await dbContext.Customers.AddAsync(new Domain.Customer
            {
                Name = customerName
            });

            await dbContext.SaveChangesAsync();

            return CustomerMapping.ToDtoExpression.Compile().Invoke(customer.Entity);
        }
    }
}
