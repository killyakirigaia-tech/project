namespace ShopApp.Models
{
    /// <summary>
    /// Позиция товара в составе заказа.
    /// </summary>
    public class OrderItem
    {
        /// <summary>Идентификатор позиции заказа.</summary>
        public int Id { get; set; }

        /// <summary>Идентификатор заказа.</summary>
        public int OrderId { get; set; }

        /// <summary>Идентификатор товара.</summary>
        public int ProductId { get; set; }

        /// <summary>Артикул товара.</summary>
        public string Article { get; set; } = string.Empty;

        /// <summary>Наименование товара.</summary>
        public string ProductName { get; set; } = string.Empty;

        /// <summary>Автор книги.</summary>
        public string Author { get; set; } = string.Empty;

        /// <summary>Наименование категории товара.</summary>
        public string CategoryName { get; set; } = string.Empty;

        /// <summary>Наименование производителя (издательства).</summary>
        public string ManufacturerName { get; set; } = string.Empty;

        /// <summary>Описание товара.</summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>Количество единиц товара в позиции.</summary>
        public int Quantity { get; set; } = 1;

        /// <summary>Цена за единицу товара с учетом скидки.</summary>
        public decimal Price { get; set; }

        /// <summary>Общая стоимость позиции.</summary>
        public decimal Total => Quantity * Price;
    }
}
