using System.ComponentModel.DataAnnotations;

namespace ShopEase.Core.Entities
{
    public class CartItem
    {
        public int Id { get; set; }

        [Required]
        public int Quantity { get; set; } = 1;

        // Foreign Keys
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public int ProductId { get; set; }

        // Navigation properties
        public AppUser User { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}
