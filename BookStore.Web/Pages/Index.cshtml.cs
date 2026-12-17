using BookStore.Data;
using BookStore.Data.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Web.Pages
{
    /// <summary>
    /// Модель главной страницы веб-витрины товаров.
    /// </summary>
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context) => _context = context;

        /// <summary>
        /// Список товаров из базы данных.
        /// </summary>
        public List<Product> Products { get; set; } = new();

        /// <summary>
        /// Загружает список товаров при открытии страницы.
        /// </summary>
        public async Task OnGetAsync()
        {
            Products = await _context.Products
                .Include(p => p.Manufacturer)
                .Include(p => p.Category)
                .OrderBy(p => p.Title)
                .ToListAsync();
        }
    }
}
