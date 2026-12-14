using ProductCategoryMVC.Models;

namespace ProductCategoryMVC.Data
{
    public class SeedData
    {

        public static List<Category> Categories = new List<Category>()
        {
            new Category { CategoryId = 1, CategoryName = "Electronics" },
            new Category { CategoryId = 2, CategoryName = "Books" },
        };


        public static List<Product> Products = new List<Product>()
        {
            new Product { ProductId = 1, ProductName = "Laptop", ProductPrice = 999.99m, CategoryId = 1, Description = "Laptop hiệu năng cao, thiết kế gọn nhẹ phù hợp học tập và làm việc." },
            new Product { ProductId = 2, ProductName = "Smartphone", ProductPrice = 499.99m, CategoryId = 1, Description = "Điện thoại thông minh màn hình sắc nét, pin bền bỉ cho cả ngày dài." },
            new Product { ProductId = 3, ProductName = "Novel", ProductPrice = 19.99m, CategoryId = 2, Description = "Tiểu thuyết lôi cuốn với cốt truyện giàu cảm xúc, phù hợp đọc thư giãn." },
            new Product { ProductId = 4, ProductName = "Textbook", ProductPrice = 59.99m, CategoryId = 2, Description = "Giáo trình trình bày khoa học, đầy đủ kiến thức nền tảng và ví dụ thực hành." },
        };
    }
}
