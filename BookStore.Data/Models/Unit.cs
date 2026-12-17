using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BookStore.Data.Models
{
    /// <summary>
    /// Единица измерения товара.
    /// </summary>
    public class Unit
    {
        [Key]
        public int UnitId { get; set; }

        [Required, MaxLength(20)]
        public string Name { get; set; } = string.Empty;

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
