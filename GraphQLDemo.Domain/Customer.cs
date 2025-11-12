using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraphQLDemo.Domain
{
    public class Customer : AggregateRoot
    {
        public required string Name { get; set; }

        private readonly List<Order> orders = [];
        public IReadOnlyCollection<Order> Orders => orders.AsReadOnly();
    }
}
