using ASP__Hw_10._0.Data;
using ASP__Hw_10._0.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASP__Hw_10._0.Controllers
{
    [ApiController]
    [Route("api/photos")]
    public class ProductPhotosController : ControllerBase
    {

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(AppDbContext.Photos);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var photo = AppDbContext.Photos.FirstOrDefault(x => x.Id == id);

            if (photo == null)
                return NotFound();

            return Ok(photo);
        }

        [HttpPost]
        public IActionResult Create(ProductPhoto photo)
        {
            var orderItem = AppDbContext.OrderItems.FirstOrDefault(x => x.Id == photo.OrderItemId);

            if (orderItem == null)
                return BadRequest("OrderItem не найден");

            photo.Id = AppDbContext.Photos.Count == 0 ? 1 : AppDbContext.Photos.Max(x => x.Id) + 1;

            AppDbContext.Photos.Add(photo);

            orderItem.Photos.Add(photo);

            return Ok(photo);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, ProductPhoto updated)
        {
            var photo = AppDbContext.Photos.FirstOrDefault(x => x.Id == id);

            if (photo == null)
                return NotFound();

            photo.Url = updated.Url;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var photo = AppDbContext.Photos.FirstOrDefault(x => x.Id == id);

            if (photo == null)
                return NotFound();

            AppDbContext.Photos.Remove(photo);

            var orderItem = AppDbContext.OrderItems.FirstOrDefault(x => x.Id == photo.OrderItemId);
            orderItem?.Photos.RemoveAll(p => p.Id == id);

            return NoContent();
        }
    }
}
