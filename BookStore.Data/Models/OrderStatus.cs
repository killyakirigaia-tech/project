using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BookStore.Data.Models
{
    /// <summary>
    /// Статус заказа.
    /// </summary>
    public class OrderStatus
    {
        [Key]
        public int StatusId { get; set; }

        [Required, MaxLength(50)]
        public string StatusName { get; set; } = string.Empty;

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
