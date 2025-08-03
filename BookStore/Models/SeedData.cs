using BookStore.Data;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Models
{
    public class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = serviceProvider.GetRequiredService<BookStoreContext>())
            {
                if (context.Books.Any()) // Eğer zaten veri varsa ekleme
                {
                    return;
                }

                context.Books.AddRange(
                    new Book
                    {
                        Title = "Bröderna Lejonhjärta",
                        Language = "Swedish",
                        ISBN = "9789129688313",
                        DatePublished = DateTime.Parse("2013-09-26"),
                        Price = 139,
                        Author = "Astrid Lindgren",
                        Description = "No description available.",
                        ImageUrl = "/images/lejonhjarta.jpg",
                        CategoryId = 1
                    },

                    new Book
                    {
                        Title = "The Fellowship of the Ring",
                        Language = "English",
                        ISBN = "9780261102354",
                        DatePublished = DateTime.Parse("1991-07-04"),
                        Price = 100,
                        Author = "J. R. R. Tolkien",
                        Description = "No description available.",
                        ImageUrl = "/images/lotr.jpg",
                        CategoryId = 1
                    },

                    new Book
                    {
                        Title = "Mystic River",
                        Language = "English",
                        ISBN = "9780061120060", // Güncellenmiş ISBN
                        DatePublished = DateTime.Parse("2011-06-01"),
                        Price = 91,
                        Author = "Dennis Lehane",
                        Description = "No description available.",
                        ImageUrl = "/images/mystic-river.jpg",
                        CategoryId = 1
                    },

                    new Book
                    {
                        Title = "Of Mice and Men",
                        Language = "English",
                        ISBN = "9780140177398", // Güncellenmiş ISBN
                        DatePublished = DateTime.Parse("1994-01-02"),
                        Price = 166,
                        Author = "John Steinbeck",
                        Description = "No description available.",
                        ImageUrl = "/images/of-mice-and-men.jpg",
                        CategoryId = 1
                    },

                    new Book
                    {
                        Title = "The Old Man and the Sea",
                        Language = "English",
                        ISBN = "9780684801223", // Güncellenmiş ISBN
                        DatePublished = DateTime.Parse("1994-08-18"),
                        Price = 84,
                        Author = "Ernest Hemingway",
                        Description = "No description available.",
                        ImageUrl = "/images/old-man-and-the-sea.jpg",
                        CategoryId = 1
                    },

                    new Book
                    {
                        Title = "The Road",
                        Language = "English",
                        ISBN = "9780307386458",
                        DatePublished = DateTime.Parse("2007-05-01"),
                        Price = 95,
                        Author = "Cormac McCarthy",
                        Description = "No description available.",
                        ImageUrl = "/images/the-road.jpg",
                        CategoryId = 1
                    }
                );

                context.SaveChanges();
            }
        }
    }
}