namespace Lab3_NguyenKhanhQuynh_2693.Models
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        // Thuộc tính tính toán nhanh tổng tiền của item này
        public decimal TotalPrice => Quantity * Price;
    }
}
