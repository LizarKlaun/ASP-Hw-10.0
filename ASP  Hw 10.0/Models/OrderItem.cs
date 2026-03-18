namespace ASP__Hw_10._0.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public string ProductName { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public List<ProductPhoto> Photos { get; set; } = new();
    }
}
