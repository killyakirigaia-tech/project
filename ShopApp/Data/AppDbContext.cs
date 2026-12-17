using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ShopApp.Models;
using EfContext = BookStore.Data.AppDbContext;
using EfOrder = BookStore.Data.Models.Order;
using EfOrderItem = BookStore.Data.Models.OrderItem;

namespace ShopApp.Data
{
    /// <summary>
    /// Сервис доступа к базе данных MS SQL Server для оконного приложения через библиотеку BookStore.Data.
    /// </summary>
    public class AppDbContext
    {
        private readonly string _connectionString;

        /// <summary>
        /// Инициализирует сервис доступа к данным с указанной строкой подключения к MS SQL Server.
        /// </summary>
        /// <param name="connectionString">Строка подключения к MS SQL Server.</param>
        public AppDbContext(string connectionString)
        {
            _connectionString = connectionString;
            using var db = CreateContext();
            db.Database.EnsureCreated();
        }

        private EfContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<EfContext>()
                .UseSqlServer(_connectionString)
                .Options;
            return new EfContext(options);
        }

        /// <summary>
        /// Возвращает список всех товаров из каталога.
        /// </summary>
        public List<Product> GetProducts()
        {
            using var db = CreateContext();
            var list = db.Products
                .Include(p => p.Manufacturer)
                .Include(p => p.Category)
                .Include(p => p.Unit)
                .ToList();

            return list.Select((p, index) => new Product
            {
                Id = index + 1,
                Article = p.Article,
                Name = p.Title,
                Unit = p.Unit?.Name ?? "шт.",
                Price = p.Price,
                Author = p.Author,
                ManufacturerId = p.ManufacturerId,
                ManufacturerName = p.Manufacturer?.Name ?? string.Empty,
                CategoryId = p.CategoryId,
                CategoryName = p.Category?.Name ?? string.Empty,
                Discount = p.Discount,
                StockQuantity = p.StockQuantity,
                Description = p.Description ?? string.Empty,
                ImagePath = p.Photo ?? string.Empty
            }).ToList();
        }

        /// <summary>
        /// Возвращает отсортированный список производителей.
        /// </summary>
        public List<string> GetManufacturers()
        {
            using var db = CreateContext();
            return db.Manufacturers
                .OrderBy(m => m.Name)
                .Select(m => m.Name)
                .ToList();
        }

        /// <summary>
        /// Проверяет учетные данные пользователя при входе.
        /// </summary>
        public User? Authenticate(string login, string password)
        {
            using var db = CreateContext();
            var user = db.Users
                .Include(u => u.Role)
                .FirstOrDefault(u => u.Login == login && u.Password == password);

            if (user == null) return null;

            return new User
            {
                Id = user.UserId,
                FullName = user.FullName,
                Login = user.Login,
                Role = user.Role?.RoleName ?? string.Empty
            };
        }

        /// <summary>
        /// Сохраняет новый заказ в базе данных MS SQL Server.
        /// </summary>
        public void SaveOrder(Order order)
        {
            using var db = CreateContext();

            int nextOrderNumber = (db.Orders.Max(o => (int?)o.OrderId) ?? 0) + 1;
            int pickupCode = Random.Shared.Next(100, 1000);

            var newStatus = db.OrderStatuses.FirstOrDefault(s => s.StatusName == "Новый");
            int statusId = newStatus?.StatusId ?? 1;

            var efOrder = new EfOrder
            {
                OrderId = nextOrderNumber,
                OrderDate = order.OrderDate.Date,
                DeliveryDate = order.DeliveryDate?.Date,
                UserId = order.UserId,
                PickupCode = pickupCode,
                StatusId = statusId,
                OrderItems = order.OrderItems.Select(item => new EfOrderItem
                {
                    ProductArticle = item.Article,
                    Quantity = item.Quantity
                }).ToList()
            };

            db.Orders.Add(efOrder);

            foreach (var item in order.OrderItems)
            {
                var dbProduct = db.Products.FirstOrDefault(p => p.Article == item.Article);
                if (dbProduct != null)
                {
                    dbProduct.StockQuantity = Math.Max(0, dbProduct.StockQuantity - item.Quantity);
                }
            }

            db.SaveChanges();

            order.Id = nextOrderNumber;
            order.OrderNumber = nextOrderNumber;
            order.PickupCode = pickupCode.ToString();
        }

        /// <summary>
        /// Возвращает список всех заказов для менеджера и администратора.
        /// </summary>
        public List<Order> GetOrders()
        {
            using var db = CreateContext();
            var orders = db.Orders
                .Include(o => o.User)
                .Include(o => o.Status)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.OrderId)
                .ToList();

            return orders.Select(o => new Order
            {
                Id = o.OrderId,
                OrderNumber = o.OrderId,
                OrderDate = o.OrderDate,
                DeliveryDate = o.DeliveryDate,
                UserId = o.UserId,
                UserName = o.User?.FullName ?? "Гость",
                PickupCode = o.PickupCode.ToString(),
                Status = o.Status?.StatusName ?? "Новый",
                TotalAmount = o.OrderItems.Sum(oi => oi.Quantity * (oi.Product?.FinalPrice ?? 0))
            }).ToList();
        }

        /// <summary>
        /// Возвращает список позиций указанного заказа.
        /// </summary>
        public List<OrderItem> GetOrderItems(int orderId)
        {
            using var db = CreateContext();
            return db.OrderItems
                .Include(oi => oi.Product)
                .Where(oi => oi.OrderId == orderId)
                .Select(oi => new OrderItem
                {
                    Id = oi.OrderItemId,
                    OrderId = oi.OrderId,
                    Article = oi.ProductArticle,
                    ProductName = oi.Product != null ? oi.Product.Title : oi.ProductArticle,
                    Author = oi.Product != null ? oi.Product.Author : string.Empty,
                    Quantity = oi.Quantity,
                    Price = oi.Product != null ? oi.Product.FinalPrice : 0
                }).ToList();
        }

        /// <summary>
        /// Обновляет статус и дату доставки заказа.
        /// </summary>
        public void UpdateOrderStatus(int orderId, string statusName, DateTime? deliveryDate)
        {
            using var db = CreateContext();
            var order = db.Orders.FirstOrDefault(o => o.OrderId == orderId);
            if (order == null) return;

            var status = db.OrderStatuses.FirstOrDefault(s => s.StatusName == statusName);
            if (status != null)
            {
                order.StatusId = status.StatusId;
            }

            order.DeliveryDate = deliveryDate?.Date;
            db.SaveChanges();
        }
    }
}
