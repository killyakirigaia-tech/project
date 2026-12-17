namespace ShopApp.Models
{
    /// <summary>
    /// Модель товара (книги) в каталоге.
    /// </summary>
    public class Product
    {
        /// <summary>Идентификатор товара.</summary>
        public int Id { get; set; }

        /// <summary>Уникальный артикул товара.</summary>
        public string Article { get; set; } = string.Empty;

        /// <summary>Наименование товара.</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Единица измерения.</summary>
        public string Unit { get; set; } = "шт.";

        /// <summary>Базовая цена товара без скидки.</summary>
        public decimal Price { get; set; }

        /// <summary>Автор произведения.</summary>
        public string Author { get; set; } = string.Empty;

        /// <summary>Идентификатор производителя.</summary>
        public int? ManufacturerId { get; set; }

        /// <summary>Наименование производителя (издательства).</summary>
        public string ManufacturerName { get; set; } = string.Empty;

        /// <summary>Идентификатор категории.</summary>
        public int? CategoryId { get; set; }

        /// <summary>Наименование категории товара.</summary>
        public string CategoryName { get; set; } = string.Empty;

        /// <summary>Размер скидки в процентах.</summary>
        public int Discount { get; set; }

        /// <summary>Количество доступных единиц на складе.</summary>
        public int StockQuantity { get; set; }

        /// <summary>Описание товара.</summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>Имя файла изображения товара.</summary>
        public string ImagePath { get; set; } = string.Empty;

        /// <summary>Итоговая цена товара с учетом действующей скидки.</summary>
        public decimal FinalPrice => Discount > 0
            ? Price * (100 - Discount) / 100m
            : Price;
    }
}
