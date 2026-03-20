using System.ComponentModel.DataAnnotations;
namespace Lab3_NguyenKhanhQuynh_2693.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required, StringLength(100)]
        public string Name { get; set; }
        [Range(0.01, 1000000000.00, ErrorMessage = "Giá sản phẩm phải nằm trong khoảng từ 0.01 đến 1 tỷ VNĐ")]
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string? ImageUrl { get; set; }
        public List<ProductImage>? Images { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
