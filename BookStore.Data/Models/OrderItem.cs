using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.Data.Models
{
    /// <summary>
    /// Позиция товара в составе заказа.
    /// </summary>
    public class OrderItem
    {
        [Key]
        public int OrderItemId { get; set; }

        public int OrderId { get; set; }

        [ForeignKey(nameof(OrderId))]
        public Order? Order { get; set; }

        [Required, MaxLength(20)]
        public string ProductArticle { get; set; } = string.Empty;

        [ForeignKey(nameof(ProductArticle))]
        public Product? Product { get; set; }

        public int Quantity { get; set; }
    }
}
