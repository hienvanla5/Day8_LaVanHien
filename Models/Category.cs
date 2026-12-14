using System.ComponentModel.DataAnnotations;

namespace ProductCategoryMVC.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Tên danh mục không được để trống")]
        [StringLength(100, ErrorMessage = "Tên danh mục tối đa 100 ký tự")]
        public string? CategoryName { get; set; }
        // Navigation property - thuoc tinh dieu huong
        public ICollection<Product>? Products { get; set; }
    }
}
