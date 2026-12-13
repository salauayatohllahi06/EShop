
using System.ComponentModel.DataAnnotations;

namespace EShop.Models
{
    public class FlashSale
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = "Weekly Flash Sale";

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<FlashSaleItem> Items { get; set; }
            = new List<FlashSaleItem>();
    }
}
