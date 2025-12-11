using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Models
{
    public class Product
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Tên sản phẩm là bắt buộc")]
        [StringLength(100, ErrorMessage = "Tên không được vượt quá 100 ký tự")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Giá sản phẩm là bắt buộc")]
        [Range(0, 1000000000, ErrorMessage = "Giá phải từ 0 đến 1,000,000,000")]
        public decimal Price { get; set; }
        [Url(ErrorMessage = "URL hình ảnh không hợp lệ")]
        public string Image { get; set; }
        public string Description { get; set; }
    }
}