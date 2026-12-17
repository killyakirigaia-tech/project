using BookStore.Data;
using BookStore.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Controllers
{
    /// <summary>
    /// Контроллер для создания, просмотра и редактирования заказов.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrdersController(AppDbContext context) => _context = context;

        /// <summary>
        /// Возвращает список всех заказов.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
        {
            return await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Status)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.OrderId)
                .ToListAsync();
        }

        public record CreateOrderItemDto(string ProductArticle, int Quantity);
        public record CreateOrderDto(int? UserId, List<CreateOrderItemDto> Items);

        /// <summary>
        /// Создает новый заказ с автоматическим номером (Max + 1) и кодом получения.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Order>> CreateOrder([FromBody] CreateOrderDto dto)
        {
            if (dto.Items == null || dto.Items.Count == 0)
                return BadRequest("Заказ не может быть пустым.");

            int nextId = (await _context.Orders.MaxAsync(o => (int?)o.OrderId) ?? 0) + 1;
            int pickupCode = Random.Shared.Next(100, 1000);

            var order = new Order
            {
                OrderId = nextId,
                OrderDate = DateTime.Now.Date,
                UserId = dto.UserId,
                PickupCode = pickupCode,
                StatusId = 1,
                OrderItems = dto.Items.Select(i => new OrderItem
                {
                    ProductArticle = i.ProductArticle,
                    Quantity = i.Quantity
                }).ToList()
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return Ok(order);
        }

        public record UpdateOrderDto(DateTime? DeliveryDate, int StatusId);

        /// <summary>
        /// Обновляет дату доставки и статус заказа.
        /// </summary>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateOrder(int id, [FromBody] UpdateOrderDto dto)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return NotFound("Заказ не найден.");

            order.DeliveryDate = dto.DeliveryDate;
            order.StatusId = dto.StatusId;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
