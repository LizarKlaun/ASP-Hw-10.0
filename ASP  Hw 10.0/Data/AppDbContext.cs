using ASP__Hw_10._0.Models;

namespace ASP__Hw_10._0.Data
{
    public class AppDbContext
    {
        public static List<OrderItem> OrderItems { get; set; } = new();
        public static List<ProductPhoto> Photos { get; set; } = new();
    }
}
