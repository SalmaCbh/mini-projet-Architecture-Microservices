using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using restAPI_test.Context;
using restAPI_test.Models;
using restAPI_test.Services;

namespace restAPI_test.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly CatalogService _catalogService;

        public OrdersController(AppDbContext context, CatalogService catalogService)
        {
            _context = context;
            _catalogService = catalogService;
        }

        // GET /api/orders
        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _context.Orders.ToListAsync();
            return Ok(orders);
        }

        // GET /api/orders/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return NotFound(new { error = $"Commande non trouvée avec l'id: {id}" });
            return Ok(order);
        }

        // POST /api/orders
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            ProductDto? product;
            try
            {
                product = await _catalogService.GetProductById(request.ProductId);
            }
            catch (ServiceUnavailableException ex)
            {
                return StatusCode(503, new { error = ex.Message });
            }

            if (product == null)
                return NotFound(new { error = $"Produit non trouvé avec l'id: {request.ProductId}" });

            if (product.Stock < request.Quantity)
                return BadRequest(new { error = "Stock insuffisant" });

            var order = new Order
            {
                ProductId = request.ProductId,
                ProductName = product.Name,
                Quantity = request.Quantity,
                UnitPrice = product.Price,
                TotalPrice = request.Quantity * product.Price,
                OrderDate = DateTime.UtcNow
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            try
            {
                await _catalogService.UpdateProductStock(request.ProductId, product.Stock - request.Quantity);
            }
            catch (ServiceUnavailableException ex)
            {
                return StatusCode(503, new { error = ex.Message, warning = "Commande créée mais stock non mis à jour", order });
            }

            return CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, order);
        }
    }
}