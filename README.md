# ?? Online PDF Bookstore Web Application

This is a full-featured **PDF Bookstore Web Application** that allows users to browse, purchase, and read books online. The application includes a secure login/register system, an interactive shopping cart, book/category filtering, admin management panels, and email-based PDF delivery.

---

## ?? Features

### ?? User Roles
- **User**: Can browse, purchase, and manage their profile
- **Admin**: Can manage all books and categories

---

## ? Additional Features

- ?? Pagination support across all views (categories, books, admin panels)

---

## ????? User Features

### ?? Home Page (First Tab)
- View **book categories** with image and name
- Filter categories by name
- Click a category to view associated books

### ?? Books in Category
- Display books with **title**, **cover image**, and **price**
- Filter books by:
  - Title
  - Price range
- Add books to cart via **"Add to Cart"** button
  - If not logged in, redirected to **login screen**
- Click a book to view **detailed information** (title, author, description, price, etc.)
  - Can also add to cart from this page

### ??? All Books (Second Tab)
- View all available books
- Filter by:
  - Title
  - Author
  - Price range
- Add to cart (login required)

---

## ??? Admin Features

> Accessible only if the logged-in user has the **Admin role**

### ?? Book Management (Third Tab)
- View, add, update, and delete books
- Upload PDF files for each book
- Filter all books by title or author

### ??? Category Management (Fourth Tab)
- View, add, update, and delete categories
- Filter categories by name

---

## ????? Profile Section (Fifth Tab)
- View and update:
  - Full name
  - Email
  - Password
- Option to **delete the account**

---

## ?? Shopping Cart & Orders

- Users can add books to their cart
- On checkout (**Complete Order**):
  - All purchased book PDFs are **emailed to the user**
  - A confirmation message "**Your order was successful**" is shown

---

## ?? Authentication & Security

- **Login / Register** system
- **Change Password** with email verification
- Password reset emails include secure reset links
- Authorization required for cart, profile, and admin operations

---

## ?? Email System

- Upon purchase, selected PDFs are sent to the user's email address
- Password reset emails are also supported

---

## ??? Technologies Used

- ASP.NET Core (.NET 8.0)
- MVC / ViewModels
- Local SQL Server
- Entity Framework Core
- SMTP (Email sending via Gmail or other providers)
- HTML, CSS, Bootstrap for frontend UI