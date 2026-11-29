using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Session3.Model;

namespace Session3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderItemsController : ControllerBase
    {
        private BelleCroissantLyonnaisDbContext db;

        public OrderItemsController(BelleCroissantLyonnaisDbContext _context)
        {
            db = _context;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAllOrderItems(int id)
        {
            var orderitems = await db.OrderItems.Where(x => x.TransactionId == id).Select(x => new
            {
                x.OrderItemId,
                x.TransactionId,
                x.ProductId,
                x.Product.ProductName,
                x.Quantity,
                x.Price
            }).ToListAsync();

            return Ok(orderitems);
        }
    }
}
