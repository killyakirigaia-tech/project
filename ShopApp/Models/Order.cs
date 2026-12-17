using System;
using System.Collections.Generic;

namespace ShopApp.Models
{
    /// <summary>
    /// Модель заказа клиента.
    /// </summary>
    public class Order
    {
        /// <summary>Уникальный идентификатор заказа.</summary>
        public int Id { get; set; }

        /// <summary>Порядковый номер заказа.</summary>
        public int OrderNumber { get; set; }

        /// <summary>Дата оформления заказа.</summary>
        public DateTime OrderDate { get; set; }

        /// <summary>Планируемая или фактическая дата доставки.</summary>
        public DateTime? DeliveryDate { get; set; }

        /// <summary>Идентификатор клиента или null для гостя.</summary>
        public int? UserId { get; set; }

        /// <summary>ФИО клиента или «Гость».</summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>Трехзначный код получения заказа.</summary>
        public string PickupCode { get; set; } = string.Empty;

        /// <summary>Текущий статус заказа.</summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>Итоговая стоимость заказа.</summary>
        public decimal TotalAmount { get; set; }

        /// <summary>Список товарных позиций в заказе.</summary>
        public List<OrderItem> OrderItems { get; set; } = new();
    }
}
