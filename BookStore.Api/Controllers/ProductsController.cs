using BookStore.Data;
using BookStore.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Controllers
{
    /// <summary>
    /// Контроллер для получения каталога товаров и справочника производителей.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context) => _context = context;

        /// <summary>
        /// Возвращает список всех товаров с производителями и категориями.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            return await _context.Products
                .Include(p => p.Manufacturer)
                .Include(p => p.Category)
                .Include(p => p.Unit)
                .ToListAsync();
        }

        /// <summary>
        /// Возвращает список производителей для фильтрации.
        /// </summary>
        [HttpGet("manufacturers")]
        public async Task<ActionResult<IEnumerable<Manufacturer>>> GetManufacturers()
        {
            return await _context.Manufacturers.OrderBy(m => m.Name).ToListAsync();
        }
    }
}
