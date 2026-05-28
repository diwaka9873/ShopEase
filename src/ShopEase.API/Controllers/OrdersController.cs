using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopEase.Core.DTOs.Order;
using ShopEase.Core.Entities;
using ShopEase.Core.Interfaces;

namespace ShopEase.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderRepository _orderRepo;
        private readonly ICartRepository _cartRepo;
        private readonly IMapper _mapper;

        public OrdersController(IOrderRepository orderRepo, ICartRepository cartRepo, IMapper mapper)
        {
            _orderRepo = orderRepo;
            _cartRepo = cartRepo;
            _mapper = mapper;
        }

        private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("User not authenticated");

        /// <summary>Get current user's orders</summary>
        [HttpGet]
        public async Task<IActionResult> GetMyOrders()
        {
            var orders = await _orderRepo.GetUserOrdersAsync(GetUserId());
            return Ok(_mapper.Map<List<OrderResponseDto>>(orders));
        }

        /// <summary>Get all orders (Admin only)</summary>
        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _orderRepo.GetAllOrdersAsync();
            return Ok(_mapper.Map<List<OrderResponseDto>>(orders));
        }

        /// <summary>Get order by ID</summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _orderRepo.GetByIdAsync(id);
            if (order == null) return NotFound(new { Message = "Order not found" });

            var userId = GetUserId();
            var isAdmin = User.IsInRole("Admin");
            if (order.UserId != userId && !isAdmin)
                return Forbid();

            return Ok(_mapper.Map<OrderResponseDto>(order));
        }

        /// <summary>Place an order from cart items</summary>
        [HttpPost]
        public async Task<IActionResult> PlaceOrder([FromBody] CreateOrderDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userId = GetUserId();
            var cartItems = await _cartRepo.GetUserCartAsync(userId);

            if (!cartItems.Any())
                return BadRequest(new { Message = "Cart is empty. Add items before placing an order." });

            var order = new Order
            {
                UserId = userId,
                ShippingAddress = dto.ShippingAddress,
                ShippingCity = dto.ShippingCity,
                Notes = dto.Notes,
                Status = "Pending",
                OrderItems = cartItems.Select(ci => new OrderItem
                {
                    ProductId = ci.ProductId,
                    Quantity = ci.Quantity,
                    UnitPrice = ci.Product.Price,
                    TotalPrice = ci.Product.Price * ci.Quantity
                }).ToList(),
                TotalAmount = cartItems.Sum(ci => ci.Product.Price * ci.Quantity)
            };

            var created = await _orderRepo.CreateAsync(order);
            await _cartRepo.ClearCartAsync(userId);

            return CreatedAtAction(nameof(GetById), new { id = created.Id },
                _mapper.Map<OrderResponseDto>(created));
        }

        /// <summary>Update order status (Admin only)</summary>
        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateOrderStatusDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var updated = await _orderRepo.UpdateStatusAsync(id, dto.Status);
                return Ok(_mapper.Map<OrderResponseDto>(updated));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { Message = "Order not found" });
            }
        }
    }
}
