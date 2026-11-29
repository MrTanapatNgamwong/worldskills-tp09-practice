using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Session3.Model;

namespace Session3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly BelleCroissantLyonnaisDbContext db;
        public ProductsController(BelleCroissantLyonnaisDbContext _context)
        {
            db = _context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await db.Products.ToListAsync();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOneProductByID(int id)
        {
            var product = await db.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> AddNewProduct([FromBody]Product addProduct)
        {
            if (addProduct.ProductId != 0)
            {
                return BadRequest("ProductId is get generated auto.");
            }

            db.Products.Add(addProduct);
            await db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetOneProductByID), new { id = addProduct.ProductId }, addProduct);
        }

        [HttpPut]
        public async Task<IActionResult> ChangeProductByID([FromBody]Product editProduct)
        {
            if (editProduct.ProductId == 0)
            {
                return BadRequest("Please enter ProductId.");
            }

            var product = await db.Products.FindAsync(editProduct.ProductId);
            if (product == null)
            {
                return NotFound();
            }

            db.Products.Entry(product).CurrentValues.SetValues(editProduct);
            await db.SaveChangesAsync();
            return Ok(product);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveProductByID(int id)
        {
            var product = await db.Products.Include(x => x.OrderItems).FirstOrDefaultAsync(x => x.ProductId == id);   
            if (product == null)
            {
                return NotFound();
            }

            if (db.OrderItems.Any())
            {
                db.OrderItems.RemoveRange(product.OrderItems);
            }

            db.Products.Remove(product);
            await db.SaveChangesAsync();
            return NoContent();
        }
    }
}
