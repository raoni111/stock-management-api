namespace stock_management.Domain.Entities
{
    public class Product
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }

        public int Amount { get; set; }

        public decimal Price { get; set; }

        public DateTime Created_at { get; set; } = DateTime.UtcNow;
        public DateTime Updated_at { get; set; } = DateTime.UtcNow;

        public ICollection<ProductSale> Sales { get; set; }

        public Product(string name, int amount, decimal price, DateTime updated_at)
        {
            Name = name; 
            Amount = amount; 
            Price = price;
            Updated_at = updated_at;
        }
        
        public Product() { }
    }
}
