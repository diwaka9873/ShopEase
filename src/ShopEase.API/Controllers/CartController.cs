using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopEase.Core.DTOs.Cart;
using ShopEase.Core.Entities;
using ShopEase.Core.Interfaces;

namespace ShopEase.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ICartRepository _cartRepo;
        private readonly IProductRepository _productRepo;
        private readonly IMapper _mapper;

        public CartController(ICartRepository cartRepo, IProductRepository productRepo, IMapper mapper)
        {
            _cartRepo = cartRepo;
            _productRepo = productRepo;
            _mapper = mapper;
        }

        private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("User not authenticated");

        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var userId = GetUserId();
            var items = await _cartRepo.GetUserCartAsync(userId);
            var response = new CartResponseDto
            {
                Items = _mapper.Map<List<CartItemResponseDto>>(items)
            };
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var userId = GetUserId();
            var product = await _productRepo.GetByIdAsync(dto.ProductId);
            if (product == null) return BadRequest(new { Message = "Product not found" });
            if (product.StockQuantity < dto.Quantity)
                return BadRequest(new { Message = $"Only {product.StockQuantity} in stock" });

            var existingItem = await _cartRepo.GetCartItemAsync(userId, dto.ProductId);
            if (existingItem != null)
            {
                existingItem.Quantity += dto.Quantity;
                if (existingItem.Quantity > product.StockQuantity)
                    return BadRequest(new { Message = "Exceeds stock" });
                var updated = await _cartRepo.UpdateAsync(existingItem);
                return Ok(_mapper.Map<CartItemResponseDto>(updated));
            }

            var cartItem = new CartItem { UserId = userId, ProductId = dto.ProductId, Quantity = dto.Quantity };
            var created = await _cartRepo.AddAsync(cartItem);
            return Ok(_mapper.Map<CartItemResponseDto>(created));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateQuantity(int id, [FromBody] UpdateCartItemDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var userId = GetUserId();
            var cartItem = await _cartRepo.GetByIdAsync(id);
            if (cartItem == null || cartItem.UserId != userId) return NotFound(new { Message = "Cart item not found" });
            cartItem.Quantity = dto.Quantity;
            var updated = await _cartRepo.UpdateAsync(cartItem);
            return Ok(_mapper.Map<CartItemResponseDto>(updated));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveItem(int id)
        {
            var userId = GetUserId();
            var cartItem = await _cartRepo.GetByIdAsync(id);
            if (cartItem == null || cartItem.UserId != userId) return NotFound(new { Message = "Cart item not found" });
            await _cartRepo.RemoveAsync(id);
            return NoContent();
        }

        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart()
        {
            await _cartRepo.ClearCartAsync(GetUserId());
            return NoContent();
        }
    }
}
