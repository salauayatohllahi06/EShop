
using System.ComponentModel.DataAnnotations;

namespace EShop.ViewModels
{
    public class FlashSaleViewModel
    {
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = "Weekly Flash Sale";

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public int? Product1Id { get; set; }

        [Range(1, 99)]
        public decimal Discount1 { get; set; } = 10;

        public int? Product2Id { get; set; }

        [Range(1, 99)]
        public decimal Discount2 { get; set; } = 10;

        public int? Product3Id { get; set; }

        [Range(1, 99)]
        public decimal Discount3 { get; set; } = 10;

        public int? Product4Id { get; set; }

        [Range(1, 99)]
        public decimal Discount4 { get; set; } = 10;
    }
}
