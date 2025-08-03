using BookStore.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Controllers
{
    public class GroupStoreController : Controller
    {
        private readonly BookStoreContext _context;

        public GroupStoreController(BookStoreContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index(string searchString, string minPrice, string maxPrice, int? categoryId)
        {
            var books = _context.Books.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                books = books.Where(b => b.Title.Contains(searchString) || b.Author.Contains(searchString));
            }

            if (!string.IsNullOrEmpty(minPrice) && int.TryParse(minPrice, out int min))
            {
                books = books.Where(b => b.Price >= min);
            }

            if (!string.IsNullOrEmpty(maxPrice) && int.TryParse(maxPrice, out int max))
            {
                books = books.Where(b => b.Price <= max);
            }

            if (categoryId.HasValue)
            {
                books = books.Where(b => b.CategoryId == categoryId.Value);
            }

            return View(await books.ToListAsync());
        }
    }
}
