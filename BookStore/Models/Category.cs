using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string? ImgUrl { get; set; }

        // Navigation Property (Bir kategoride birden fazla kitap olabilir)
        public virtual ICollection<Book>? Books { get; set; }

        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}
