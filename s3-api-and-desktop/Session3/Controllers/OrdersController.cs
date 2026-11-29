using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Session3.Model;

namespace Session3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly BelleCroissantLyonnaisDbContext db;
        public OrdersController(BelleCroissantLyonnaisDbContext _context)
        {
            db = _context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrders(int page = 1, int pagesize = 500)
        {
            var orders = await db.Orders.Include(x => x.Customer).Skip((page - 1) * pagesize).Take(pagesize).ToListAsync();
            return Ok(orders);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOneOrderByID(int id)
        {
            var order = await db.Orders.Include(x => x.Customer).FirstOrDefaultAsync(x => x.TransactionId == id);
            if (order == null)
            {
                return NotFound();
            }

            return Ok(order);
        }

        [HttpPost]
        public async Task<IActionResult> AddNewOrder([FromBody]Order addOrder)
        {
            if (addOrder.TransactionId != 0)
            {
                return BadRequest("TransactionId is get generated auto.");
            }

            var CustomerIdExist = await db.Customers.FindAsync(addOrder.CustomerId);
            if (CustomerIdExist == null)
            {
                return NotFound();
            }

            addOrder.Customer = CustomerIdExist;

            db.Orders.Add(addOrder);
            await db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetOneOrderByID), new { id = addOrder.TransactionId }, addOrder);
        }

        [HttpPut("{id}/complete")]
        public async Task<IActionResult> FinishOrderByID(int id)
        {
            var order = await db.Orders.FindAsync(id);
            if (order == null) 
            {
                return NotFound();
            }

            if (order.Status == "Completed") return BadRequest("Status is already Completed.");
            if (order.Status == "Cancelled") return BadRequest("Status can not Completed.");

            order.Status = "Completed";
            await db.SaveChangesAsync();
            return Ok(order);
        }
        
        [HttpPut("{id}/cancel")]
        public async Task<IActionResult> CancelOrderByID(int id)
        {
            var order = await db.Orders.FindAsync(id);
            if (order == null) 
            {
                return NotFound();
            }

            if (order.Status == "Cancelled") return BadRequest("Status is already Cancelled.");
            if (order.Status == "Completed") return BadRequest("Status can not Cancelled.");

            order.Status = "Cancelled";
            await db.SaveChangesAsync();
            return Ok(order);
        }
    }
}
