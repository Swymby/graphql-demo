using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraphQLDemo.Domain
{
    public class OrderItem : Entity
    {
        public Guid OrderId { get; set; }

        public Guid ProductId { get; set; }
        public Product? Product { get; set; }

        public ProductPrice UnitPrice { get; set; }
        public int Quantity { get; set; }

        private OrderItem() { }

        public OrderItem(Guid orderId, Guid productId, ProductPrice unitPrice, int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "Order item quantity must be positive.");
            }

            OrderId = orderId;
            ProductId = productId;
            UnitPrice = unitPrice;
            Quantity = quantity;
        }
    }
}
