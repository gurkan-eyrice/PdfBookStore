using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CategoryListController : Controller
    {
        private readonly BookStoreContext _context;

        public CategoryListController(BookStoreContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index(int page = 1, int pageSize = 4)
        {
            var totalItems = await _context.Categories.CountAsync();

            var categories = await _context.Categories
                              .OrderBy(c => c.Name) // Kategorileri isme göre sırala
                              .Skip((page - 1) * pageSize)
                              .Take(pageSize)
                              .ToListAsync();

            var result = new PaginationResult<Category>
            {
                Items = categories,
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

            var category = await _context.Categories
        .FirstOrDefaultAsync(c => c.Id == id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,ImgUrl,ImageFile")] Category category)
        {
            if (ModelState.IsValid)
            {
                if (category.ImageFile != null)
                {
                    // Dosya uzantısını al
                    var fileExtension = Path.GetExtension(category.ImageFile.FileName);

                    // Yeni dosya ismi oluştur
                    string newName = Guid.NewGuid().ToString() + fileExtension;

                    // Dosya yolu belirle
                    string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", newName);

                    // Dosya kaydetme işlemi
                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await category.ImageFile.CopyToAsync(stream);
                    }

                    // Yüklenen resmin URL'sini DTO'ya ekleyin
                    category.ImgUrl = "/images/" + newName;
                }
                _context.Add(category);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,ImgUrl,ImageFile")] Category category)
        {
            if (id != category.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (category.ImageFile != null)
                    {

                        if (!string.IsNullOrEmpty(category.ImgUrl))
                        {
                            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", category.ImgUrl.TrimStart('/'));
                            if (System.IO.File.Exists(oldFilePath))
                            {
                                System.IO.File.Delete(oldFilePath); // Eski resmi sil
                            }
                        }

                        // Dosya uzantısını al
                        var fileExtension = Path.GetExtension(category.ImageFile.FileName);

                        // Yeni dosya ismi oluştur
                        string newName = Guid.NewGuid().ToString() + fileExtension;

                        // Dosya yolu
                        string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", newName);

                        // Dosya kaydetme işlemi
                        using (var stream = new FileStream(path, FileMode.Create))
                        {
                            // Asenkron kopyalama işlemi için await kullanmalısınız
                            await category.ImageFile.CopyToAsync(stream);
                        }

                        // Yüklenen resmin URL'sini DTO'ya ekleyin
                        category.ImgUrl = "/images/" + newName;  // URL formatı
                    }
                    _context.Update(category);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Books.Any(e => e.Id == category.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories
        .FirstOrDefaultAsync(m => m.Id == id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            var books = _context.Books.Where(b => b.CategoryId == id);
            await books.ForEachAsync(b => b.CategoryId = null);
            await _context.SaveChangesAsync();
            if (!string.IsNullOrEmpty(category.ImgUrl))
            {
                var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", category.ImgUrl.TrimStart('/'));
                if (System.IO.File.Exists(oldFilePath))
                {
                    System.IO.File.Delete(oldFilePath); // Eski resmi sil
                }
            }
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BookExists(int id)
        {
            return _context.Categories.Any(e => e.Id == id);
        }
    }
}
