using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace BookStore.Controllers
{
    [AllowAnonymous]
    public class StoreController : Controller
    {
        private readonly BookStoreContext _context;

        public StoreController(BookStoreContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString, string minPrice, string maxPrice, int? categoryId, int page = 1, int pageSize = 4)
        {
            var books = _context.Books.AsQueryable();

            // Arama filtresi
            if (!string.IsNullOrEmpty(searchString))
            {
                books = books.Where(b => b.Title.Contains(searchString) || b.Author.Contains(searchString));
            }

            // Fiyat filtreleri (string -> decimal çevirme)
            decimal? min = decimal.TryParse(minPrice, out decimal minVal) ? minVal : (decimal?)null;
            decimal? max = decimal.TryParse(maxPrice, out decimal maxVal) ? maxVal : (decimal?)null;

            if (min.HasValue)
            {
                books = books.Where(b => b.Price >= min.Value);
            }

            if (max.HasValue)
            {
                books = books.Where(b => b.Price <= max.Value);
            }

            // Kategori filtresi
            if (categoryId.HasValue)
            {
                books = books.Where(b => b.CategoryId == categoryId.Value);
            }

            // ViewBag değerlerini güncelle (Filtrelerin korunması için)
            ViewBag.CurrentCategoryId = categoryId;
            ViewBag.SearchString = searchString;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;

            // Toplam kayıt sayısını hesapla (OrderBy'den önce çağır)
            int totalItems = await books.CountAsync();

            // Sayfalama işlemi
            var paginatedBooks = await books
                .OrderBy(b => b.Title) // Sıralama eklendi
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Pagination result nesnesi oluşturuluyor
            var result = new PaginationResult<Book>
            {
                Items = paginatedBooks,
                CurrentPage = page,
                PageSize = pageSize,
                TotalCount = totalItems
            };

            return View(result);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Books
        .Include(b => b.Category)
        .FirstOrDefaultAsync(m => m.Id == id);
            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }
    }
}
