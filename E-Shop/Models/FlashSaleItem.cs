
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EShop.Models
{
    public class FlashSaleItem
    {
        public int Id { get; set; }

        public int FlashSaleId { get; set; }

        public FlashSale? FlashSale { get; set; }

        public int ProductId { get; set; }

        public Product? Product { get; set; }

        [Range(1, 99)]
        [Column(TypeName = "numeric(5,2)")]
        public decimal DiscountPercentage { get; set; }
    }
}
