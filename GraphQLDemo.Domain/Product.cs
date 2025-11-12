using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraphQLDemo.Domain
{
    public class Product : AggregateRoot
    {
        public required string Name { get; set; }

        private readonly List<ProductPrice> prices = new();
        public IReadOnlyCollection<ProductPrice> Prices => prices.AsReadOnly();

        public void SetPrice(ProductPrice newPrice)
        {
            var existingPrice = prices.FirstOrDefault(p => p.Currency == newPrice.Currency);

            if (existingPrice != null)
            {
                existingPrice.Amount = newPrice.Amount;
            }
            else
            {
                prices.Add(newPrice);
            }
        }

        public ProductPrice GetPrice(Currency currency)
        {
            var price = prices.FirstOrDefault(p => p.Currency == currency);

            if (price == null)
            {
                throw new InvalidOperationException($"Product '{Name}' does not have a price in {currency}.");
            }

            return price;
        }
    }
}
