using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;

namespace BookStore.Controllers
{
    public class CategoryController : Controller
    {
        private readonly BookStoreContext _context;

        public CategoryController(BookStoreContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index(string searchString, int page = 1, int pageSize = 4)
        {
            IQueryable<Category> query = _context.Categories;

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(c => c.Name.Contains(searchString));
            }

            int totalCount = await query.CountAsync();

            var pagedItems = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var paginationResult = new PaginationResult<Category>
            {
                Items = pagedItems,
                TotalCount = totalCount,
                PageSize = pageSize,
                CurrentPage = page
            };

            return View(paginationResult);
        }

    }
}
