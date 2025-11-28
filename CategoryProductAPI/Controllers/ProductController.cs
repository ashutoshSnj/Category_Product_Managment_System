using CategoryProductAPI.Data;
using CategoryProductAPI.DTOs;
using CategoryProductAPI.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CategoryProductAPI.Controllers
{
    [Route("api/products")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            return await _context.Products.Include(p => p.Category).ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _context.Products.Include(p => p.Category)
                                                 .FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
                return NotFound();
            return product;
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(Product product)
        {
            var category = await _context.Categories.FindAsync(product.CategoryId);
            if (category == null)
                return BadRequest("Category not found");

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return Ok("Product added successfully!");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, ProductUpdate update)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            if (update.Price.HasValue)
                product.Price = update.Price.Value;
            if (!string.IsNullOrEmpty(update.Description))
                product.Description = update.Description;

            await _context.SaveChangesAsync();
            return Ok("Product updated successfully!");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return Ok("Product deleted successfully!");
        }

        [HttpGet("bycategory")]
        public async Task<ActionResult<IEnumerable<Product>>> GetProductsByCategory([FromQuery] string categoryName)
        {
            var products = await _context.Products
                                         .Include(p => p.Category)
                                         .Where(p => p.Category.Name == categoryName)
                                         .ToListAsync();
            return products;
        }
    }
}
