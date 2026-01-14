using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaCSMSAPI.Data;
using PharmaCSMSAPI.DTOs;
using PharmaCSMSAPI.Models;

namespace PharmaCSMSAPI.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= PLACE ORDER =================
        [HttpPost]
        public async Task<IActionResult> PlaceOrder(CreateOrderRequest request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var order = new Order
                {
                    SellerId = request.SellerId,
                    OrderDate = DateTime.Now,
                    Status = "Placed",
                    OrderItems = new List<OrderItem>()
                };

                decimal total = 0;

                foreach (var item in request.Products)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);

                    if (product == null || product.Quantity < item.Quantity)
                        return BadRequest("Insufficient stock");

                    order.OrderItems.Add(new OrderItem
                    {
                        ProductId = product.ProductId,
                        OrderedQuantity = item.Quantity,
                        Price = product.SellingPrice,
                        AvailableQuantityBefore = product.Quantity
                    });

                    product.Quantity -= item.Quantity;
                    total += product.SellingPrice * item.Quantity;
                }

                order.TotalAmount = total;

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { message = "Order placed successfully" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, ex.Message);
            }
        }

        // ================= SELLER ORDER HISTORY =================
        [HttpGet("seller/{sellerId}")]
        public async Task<IActionResult> GetOrdersBySeller(int sellerId)
        {
            var orders = await _context.Orders
                .Where(o => o.SellerId == sellerId)
                .OrderBy(o => o.OrderDate)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderDate,
                    o.TotalAmount,
                    o.Status,
                    ItemsCount = o.OrderItems.Count
                })
                .ToListAsync();

            return Ok(orders);
        }
    }
}
