using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BookStore.Data.Models
{
    /// <summary>
    /// Производитель (издательство).
    /// </summary>
    public class Manufacturer
    {
        [Key]
        public int ManufacturerId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
