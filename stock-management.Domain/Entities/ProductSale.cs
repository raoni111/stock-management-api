using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stock_management.Domain.Entities
{
    public class ProductSale
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ProductId { get; set; }
        public int Amount { get; set; }
        public DateTime Created_at { get; set; } = DateTime.UtcNow;
        public Product Product { get; set; }

        public ProductSale(Guid productId, int amount)
        {
            ProductId = productId;
            Amount = amount;
        }

        protected ProductSale() { }
    }
}
