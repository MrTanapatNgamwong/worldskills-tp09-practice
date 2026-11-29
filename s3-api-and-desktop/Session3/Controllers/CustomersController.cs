using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Session3.Model;

namespace Session3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly BelleCroissantLyonnaisDbContext db;

        public CustomersController(BelleCroissantLyonnaisDbContext _context)
        {
            db = _context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCustomers()
        {
            var customers = await db.Customers.ToListAsync();
            return Ok(customers);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOneCustomersByID(int id)
        {
            var customer = await db.Customers.FindAsync(id);

            if (customer == null)
            {
                return NotFound();
            }

            return Ok(customer);
        }

        [HttpPost]
        public async Task<IActionResult> AddNewCustomer([FromBody]Customer addCustomer)
        {
            if (addCustomer.CustomerId != 0)
            {
                return BadRequest("CustomerId is get generated auto.");
            }

            bool EmailExist = await db.Customers.AnyAsync(x => x.Email == addCustomer.Email);
            if (EmailExist)
            {
                return BadRequest("Email is already use by another CustomerId.");
            }

            db.Customers.Add(addCustomer);
            await db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetOneCustomersByID), new { id = addCustomer.CustomerId }, addCustomer);
        }

        [HttpPut]
        public async Task<IActionResult> ChangeProductByID([FromBody]Customer editCustomer)
        {
            if (editCustomer.CustomerId == 0)
            {
                return BadRequest("Please enter CustomerId.");
            }

            bool EmailExist = await db.Customers.AnyAsync(x => x.Email == editCustomer.Email && x.CustomerId != editCustomer.CustomerId);
            if (EmailExist)
            {
                return BadRequest("Email is already use by another CustomerId.");
            }

            var customer = await db.Customers.FindAsync(editCustomer.CustomerId);

            if (customer == null)
            {
                return NotFound();
            }

            db.Customers.Entry(customer).CurrentValues.SetValues(editCustomer);
            await db.SaveChangesAsync();
            return Ok(customer);
        }
    }
}
