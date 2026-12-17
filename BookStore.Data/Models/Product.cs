using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.Data.Models
{
    /// <summary>
    /// Товар (книга) в каталоге.
    /// </summary>
    public class Product
    {
        [Key, MaxLength(20)]
        public string Article { get; set; } = string.Empty;

        [Required, MaxLength(255)]
        public string Title { get; set; } = string.Empty;

        public int UnitId { get; set; }

        [ForeignKey(nameof(UnitId))]
        public Unit? Unit { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal Price { get; set; }

        [Required, MaxLength(200)]
        public string Author { get; set; } = string.Empty;

        public int ManufacturerId { get; set; }

        [ForeignKey(nameof(ManufacturerId))]
        public Manufacturer? Manufacturer { get; set; }

        public int CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public Category? Category { get; set; }

        public int Discount { get; set; }

        public int StockQuantity { get; set; }

        public string? Description { get; set; }

        [MaxLength(255)]
        public string? Photo { get; set; }

        /// <summary>
        /// Итоговая цена товара с учетом скидки.
        /// </summary>
        [NotMapped]
        public decimal FinalPrice => Discount > 0
            ? Price * (100 - Discount) / 100m
            : Price;

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
