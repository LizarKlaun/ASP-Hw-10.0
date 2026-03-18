namespace ASP__Hw_10._0.Controllers
{
    using ASP__Hw_10._0.Data;
    using ASP__Hw_10._0.Models;
    using Microsoft.AspNetCore.Mvc;

    namespace YourProject.Controllers
    {
        [ApiController]
        [Route("api/order-items")]
        public class OrderItemsController : ControllerBase
        {
            [HttpGet]
            public IActionResult GetAll(int page = 1, int pageSize = 10)
            {
                var total = AppDbContext.OrderItems.Count;

                var items = AppDbContext.OrderItems
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return Ok(new
                {
                    Items = items,
                    TotalCount = total,
                    Page = page,
                    PageSize = pageSize
                });
            }

            [HttpGet("{id}")]
            public IActionResult GetById(int id)
            {
                var item = AppDbContext.OrderItems.FirstOrDefault(x => x.Id == id);

                if (item == null)
                    return NotFound();

                return Ok(item);
            }

            [HttpPost]
            public IActionResult Create(OrderItem item)
            {
                item.Id = AppDbContext.OrderItems.Count == 0 ? 1 : AppDbContext.OrderItems.Max(x => x.Id) + 1;

                AppDbContext.OrderItems.Add(item);

                return Ok(item);
            }

            [HttpPut("{id}")]
            public IActionResult Update(int id, OrderItem updated)
            {
                var item = AppDbContext.OrderItems.FirstOrDefault(x => x.Id == id);

                if (item == null)
                    return NotFound();

                item.ProductName = updated.ProductName;
                item.Quantity = updated.Quantity;
                item.Price = updated.Price;

                return NoContent();
            }

            [HttpDelete("{id}")]
            public IActionResult Delete(int id)
            {
                var item = AppDbContext.OrderItems.FirstOrDefault(x => x.Id == id);

                if (item == null)
                    return NotFound();

                AppDbContext.OrderItems.Remove(item);

                return NoContent();
            }
        }
    }
}
