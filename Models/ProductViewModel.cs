using System.ComponentModel.DataAnnotations;

namespace ProductCategoryMVC.Models
{
    public class ProductViewModel
    {
        [Key]
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public string? Description { get; set; }
        public string? CategoryName { get; set; }
    }
}
