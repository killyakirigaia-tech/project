using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BookStore.Web.Pages
{
    /// <summary>
    /// Страница подтверждения добавления товара в заказ.
    /// </summary>
    public class OrderAddedModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string Title { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public string Price { get; set; } = string.Empty;

        public void OnGet() { }
    }
}
