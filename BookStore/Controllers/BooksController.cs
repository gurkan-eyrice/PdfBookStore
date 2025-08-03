using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Authorization;
using System.Diagnostics;

namespace BookStore.Controllers
{
    [Authorize(Roles = "Admin")]
    public class BooksController : Controller
    {
        private readonly BookStoreContext _context;

        public BooksController(BookStoreContext context)
        {
            _context = context;
        }
        // GET: Books
        public async Task<IActionResult> Index(string searchString, int page = 1, int pageSize = 4)
        {
            var books = _context.Books
                                .Include(b => b.Category) // Kategori bilgilerini de getir
                                .AsQueryable(); // Dinamik sorgu için AsQueryable kullan

            // **Arama filtresi** (Kitap adı veya yazara göre arama)
            if (!string.IsNullOrEmpty(searchString))
            {
                books = books.Where(b => b.Title.Contains(searchString) || b.Author.Contains(searchString));
            }

            // **Toplam kitap sayısını al** (Filtre uygulanmış haliyle)
            int totalBooks = await books.CountAsync();

            // **Sayfalama işlemi**
            var paginatedBooks = await books
                .OrderBy(b => b.Title) // Kitapları ada göre sırala
                .Skip((page - 1) * pageSize) // Sayfa atlama işlemi
                .Take(pageSize) // Sayfadaki kitap sayısı
                .ToListAsync();

            // **ViewBag ile filtreleri koruyoruz**
            ViewBag.SearchString = searchString;

            var paginationResult = new PaginationResult<Book>
            {
                Items = paginatedBooks,
                TotalCount = totalBooks,
                PageSize = pageSize,
                CurrentPage = page
            };

            return View(paginationResult);
        }

        // GET: Books/Details/5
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

        // GET: Books/Create
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        // POST: Books/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Description,Language,ISBN,DatePublished,Price,Author,ImageUrl,CategoryId,ImageFile,PdfUrl,PdfFile")] Book book)
        {
            if (ModelState.IsValid)
            {
                if (book.ImageFile != null)
                {
                    // Dosya uzantısını al
                    var fileExtension = Path.GetExtension(book.ImageFile.FileName);

                    // Yeni dosya ismi oluştur
                    string newName = Guid.NewGuid().ToString() + fileExtension;

                    // Dosya yolu belirle
                    string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", newName);

                    // Dosya kaydetme işlemi
                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await book.ImageFile.CopyToAsync(stream);
                    }

                    // Yüklenen resmin URL'sini DTO'ya ekleyin
                    book.ImageUrl = "/images/" + newName;
                }
                if (book.PdfFile != null)
                {
                    // Dosya uzantısını al
                    var fileExtension = Path.GetExtension(book.PdfFile.FileName);

                    // Yeni dosya ismi oluştur
                    string newName = Guid.NewGuid().ToString() + fileExtension;

                    // Dosya yolu belirle
                    string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "pdfs", newName);

                    // Dosya kaydetme işlemi
                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await book.PdfFile.CopyToAsync(stream);
                    }

                    // Yüklenen resmin URL'sini DTO'ya ekleyin
                    book.PdfUrl = "/pdfs/" + newName;
                }
                _context.Add(book);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            // Eğer CategoryId seçilmediyse, Categories listesine tekrar bakılır
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");
            return View(book);
        }
        // GET: Books/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            // Kategori listesini ViewBag'e ekleyin
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", book.CategoryId);
            return View(book);
        }

        // POST: Books/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,Language,ISBN,DatePublished,Price,Author,ImageUrl,CategoryId,ImageFile,PdfUrl,PdfFile")] Book book)
        {
            if (id != book.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (book.ImageFile != null)
                    {

                        if (!string.IsNullOrEmpty(book.ImageUrl))
                        {
                            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", book.ImageUrl.TrimStart('/'));
                            if (System.IO.File.Exists(oldFilePath))
                            {
                                System.IO.File.Delete(oldFilePath); // Eski resmi sil
                            }
                        }

                        // Dosya uzantısını al
                        var fileExtension = Path.GetExtension(book.ImageFile.FileName);

                        // Yeni dosya ismi oluştur
                        string newName = Guid.NewGuid().ToString() + fileExtension;

                        // Dosya yolu
                        string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", newName);

                        // Dosya kaydetme işlemi
                        using (var stream = new FileStream(path, FileMode.Create))
                        {
                            // Asenkron kopyalama işlemi için await kullanmalısınız
                            await book.ImageFile.CopyToAsync(stream);
                        }

                        // Yüklenen resmin URL'sini DTO'ya ekleyin
                        book.ImageUrl = "/images/" + newName;  // URL formatı
                    }
                    if (book.PdfFile != null)
                    {

                        if (!string.IsNullOrEmpty(book.PdfUrl))
                        {
                            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", book.PdfUrl.TrimStart('/'));
                            if (System.IO.File.Exists(oldFilePath))
                            {
                                System.IO.File.Delete(oldFilePath); // Eski resmi sil
                            }
                        }

                        // Dosya uzantısını al
                        var fileExtension = Path.GetExtension(book.PdfFile.FileName);

                        // Yeni dosya ismi oluştur
                        string newName = Guid.NewGuid().ToString() + fileExtension;

                        // Dosya yolu
                        string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "pdfs", newName);

                        // Dosya kaydetme işlemi
                        using (var stream = new FileStream(path, FileMode.Create))
                        {
                            // Asenkron kopyalama işlemi için await kullanmalısınız
                            await book.PdfFile.CopyToAsync(stream);
                        }

                        // Yüklenen resmin URL'sini DTO'ya ekleyin
                        book.PdfUrl = "/pdfs/" + newName;  // URL formatı
                    }
                    _context.Update(book);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Books.Any(e => e.Id == book.Id))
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
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", book.CategoryId);
            return View(book);
        }

        // GET: Books/Delete/5
        public async Task<IActionResult> Delete(int? id)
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

        // POST: Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (!string.IsNullOrEmpty(book.ImageUrl))
            {
                var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", book.ImageUrl.TrimStart('/'));
                if (System.IO.File.Exists(oldFilePath))
                {
                    System.IO.File.Delete(oldFilePath); // Eski resmi sil
                }
            }
            if (!string.IsNullOrEmpty(book.PdfUrl))
            {
                var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", book.PdfUrl.TrimStart('/'));
                if (System.IO.File.Exists(oldFilePath))
                {
                    System.IO.File.Delete(oldFilePath); // Eski resmi sil
                }
            }
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BookExists(int id)
        {
            return _context.Books.Any(e => e.Id == id);
        }
    }
}