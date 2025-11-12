using GraphQLDemo.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GraphQLDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController(AppDbContext dbContext) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            await dbContext.Customers.AddAsync(new Domain.Customer
            {
                Name = "Demo Customer"
            });

            await dbContext.SaveChangesAsync();

            return Ok("GraphQL Demo API is running.");
        }
    }
}
