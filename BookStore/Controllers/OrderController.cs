using BookStore.Data;
using BookStore.Migrations;
using BookStore.Models;
using BookStore.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using System;

namespace BookStore.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly UserManager<DefaultUser> _userManager;
        private readonly BookStoreContext _context;
        private readonly Cart _cart;
        private readonly ICustomEmailSender _emailSender;

        public OrderController(BookStoreContext context, Cart cart, UserManager<DefaultUser> userManager, ICustomEmailSender emailSender)
        {
            _context = context;
            _cart = cart;
            _userManager = userManager;
            _emailSender = emailSender;
        }

        public IActionResult Checkout()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Checkout(Order order)
        {
            var user = await _userManager.GetUserAsync(User);
            var cartItems = _cart.GetAllCartItems();
            _cart.CartItems = cartItems;

            if (_cart.CartItems.Count == 0)
            {
                ModelState.AddModelError("", "Cart is empty, please add a book first.");
            }

            if (ModelState.IsValid)
            {
                List<string> pdfPaths = new List<string>();
                foreach (var item in cartItems)
                {
                    if (!string.IsNullOrEmpty(item.Book.PdfUrl))
                    {
                        pdfPaths.Add(item.Book.PdfUrl);
                    }
                }
                CreateOrder(order);
                var email = await _userManager.GetEmailAsync(user);
                await _emailSender.SendPdfAsync(email, "Book Pdfs", pdfPaths);
                _cart.ClearCart();
                return View("CheckoutComplete", order);
            }

            return View(order);
        }

        public IActionResult CheckoutComplete(Order order)
        {
            return View(order);
        }

        public void CreateOrder(Order order)
        {
            order.OrderPlaced = DateTime.Now;

            var cartItems = _cart.CartItems;

            foreach (var item in cartItems)
            {
                var orderItem = new OrderItem()
                {
                    Quantity = item.Quantity,
                    BookId = item.Book.Id,
                    OrderId = order.Id,
                    Price = item.Book.Price * item.Quantity
                };
                order.OrderItems.Add(orderItem);
                order.OrderTotal += orderItem.Price;
            }
            _context.Orders.Add(order);
            _context.SaveChanges();
        }
    }
}
