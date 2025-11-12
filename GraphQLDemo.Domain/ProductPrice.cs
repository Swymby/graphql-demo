using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraphQLDemo.Domain
{
    public class ProductPrice
    {
        public decimal Amount { get; set; }
        public Currency Currency { get; set; }

        private ProductPrice() { }

        public ProductPrice(decimal amount, Currency currency)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount cannot be negative.");
            }

            Amount = amount;
            Currency = currency;
        }

        public override string ToString()
        {
            return $"{Amount:0.00} {nameof(Currency)}";
        }
    }
}
