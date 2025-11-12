using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraphQLDemo.Domain
{
    public class Order : AggregateRoot
    {
        public DateTime OrderDate { get; set; }

        public Guid CustomerId { get; set; }
        public Customer? Customer { get; set; }

        private readonly List<OrderItem> orderItems = [];
        public IReadOnlyCollection<OrderItem> OrderItems => orderItems.AsReadOnly();

        public void AddItem(Product product, Currency currency, int quantity)
        {
            var newItem = new OrderItem(this.Id, product.Id, product.GetPrice(currency), quantity);

            orderItems.Add(newItem);
        }
    }
}
