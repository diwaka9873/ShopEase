using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopEase.Core.DTOs.Product;
using ShopEase.Core.Entities;
using ShopEase.Core.Interfaces;

namespace ShopEase.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _productRepo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly IMapper _mapper;

        public ProductsController(IProductRepository productRepo, ICategoryRepository categoryRepo, IMapper mapper)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
            _mapper = mapper;
        }

        /// <summary>
        /// Get all products with search, filter, sort, and pagination
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResponse<ProductResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] ProductQueryParams queryParams)
        {
            var products = await _productRepo.GetAllAsync(queryParams);
            return Ok(products);
        }

        /// <summary>
        /// Get a product by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProductResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null)
                return NotFound(new { Message = $"Product with ID {id} not found" });

            return Ok(_mapper.Map<ProductResponseDto>(product));
        }

        /// <summary>
        /// Create a new product (Admin only)
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ProductResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Validate category exists
            if (!await _categoryRepo.ExistsAsync(dto.CategoryId))
                return BadRequest(new { Message = $"Category with ID {dto.CategoryId} not found" });

            var product = _mapper.Map<Product>(dto);
            var created = await _productRepo.CreateAsync(product);

            // Reload with category
            var full = await _productRepo.GetByIdAsync(created.Id);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, _mapper.Map<ProductResponseDto>(full));
        }

        /// <summary>
        /// Update a product (Admin only)
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ProductResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var product = await _productRepo.GetByIdAsync(id);
            if (product == null)
                return NotFound(new { Message = $"Product with ID {id} not found" });

            if (!await _categoryRepo.ExistsAsync(dto.CategoryId))
                return BadRequest(new { Message = $"Category with ID {dto.CategoryId} not found" });

            // Map updated fields
            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.StockQuantity = dto.StockQuantity;
            product.ImageUrl = dto.ImageUrl;
            product.IsActive = dto.IsActive;
            product.CategoryId = dto.CategoryId;

            var updated = await _productRepo.UpdateAsync(product);
            var full = await _productRepo.GetByIdAsync(updated.Id);
            return Ok(_mapper.Map<ProductResponseDto>(full));
        }

        /// <summary>
        /// Delete a product (Admin only)
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _productRepo.DeleteAsync(id);
            if (!result)
                return NotFound(new { Message = $"Product with ID {id} not found" });

            return NoContent();
        }
    }
}
