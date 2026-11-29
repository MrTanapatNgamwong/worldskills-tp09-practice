using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Session3.Model;

namespace Session3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly BelleCroissantLyonnaisDbContext db;
        public ProductsController(BelleCroissantLyonnaisDbContext _context) 
        {
            db = _context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProduct()
        {
            var products = await db.Products.ToListAsync();
            return Ok(products);
        }
    }
}
