using Lab3_NguyenKhanhQuynh_2693.Helper;
using Lab3_NguyenKhanhQuynh_2693.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab3_NguyenKhanhQuynh_2693.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _dbcontext;

        public CartController(ApplicationDbContext context)
        {
            _dbcontext = context;
        }
        public IActionResult Index()
        {
            // Lấy giỏ hàng từ Session, nếu chưa có thì tạo list trống
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();

            // Tính tổng tiền để hiển thị (có thể dùng ViewBag hoặc ViewModel)
            ViewBag.Total = cart.Sum(s => s.Quantity * s.Price);
            return View(cart);
        }

        public IActionResult AddToCart(int id)
        {
            // Logic thêm sản phẩm vào Session/Database ở đây
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult AddToCart(int id, int quantity = 1)
        {
            // 1. Lấy sản phẩm từ DB để đảm bảo thông tin chính xác (tránh lấy ID thể loại nhầm)
            var product = _dbcontext.Products
                                    .Include(p => p.Category) // Load cả Category để lấy tên thể loại
                                    .FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return Json(new { success = false, message = "Không tìm thấy sản phẩm." });
            }

            // 2. Lấy giỏ hàng từ Session
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();

            // 3. Kiểm tra xem sản phẩm đã có trong giỏ chưa
            var cartItem = cart.FirstOrDefault(p => p.ProductId == id);
            if (cartItem == null)
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                    Quantity = quantity,
                    ImageUrl = product.ImageUrl
                });
            }
            else
            {
                cartItem.Quantity += quantity;
            }

            // 4. Lưu lại vào Session
            HttpContext.Session.SetObjectAsJson("Cart", cart);

            // 5. Trả về tổng số lượng để cập nhật Header
            return Json(new
            {
                success = true,
                cartCount = cart.Count
            });
        }
        public IActionResult RemoveFromCart(int id)
        {
            // 1. Lấy giỏ hàng hiện tại từ Session
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart");

            if (cart != null)
            {
                // 2. Tìm sản phẩm có ID trùng khớp
                var itemToRemove = cart.FirstOrDefault(p => p.ProductId == id);

                if (itemToRemove != null)
                {
                    // 3. Xóa sản phẩm khỏi danh sách
                    cart.Remove(itemToRemove);
                }

                // 4. Lưu lại giỏ hàng mới vào Session
                HttpContext.Session.SetObjectAsJson("Cart", cart);
            }

            // 5. Quay lại trang giỏ hàng để cập nhật hiển thị
            return RedirectToAction("Index");
        }

        // Hàm xóa lẻ từng sản phẩm bằng AJAX
        [HttpPost]
        public IActionResult AjaxRemove(int id)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart");
            if (cart != null)
            {
                cart.RemoveAll(x => x.ProductId == id);
                HttpContext.Session.SetObjectAsJson("Cart", cart);
            }
            var count = cart?.Sum(x => x.Quantity) ?? 0;
            return Json(new
            {
                success = true,
                // Sửa từ cart.Sum(x => x.Quantity) thành cart.Count
                cartCount = cart.Count
            });
        }

        // Hàm thanh toán các sản phẩm đã chọn
        [HttpPost]
        [Authorize]
        public IActionResult Checkout(List<int> ids)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart");
            if (cart != null && ids != null)
            {
                // Xóa những sản phẩm đã chọn thanh toán
                cart.RemoveAll(x => ids.Contains(x.ProductId));
                HttpContext.Session.SetObjectAsJson("Cart", cart);
            }
            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int id, int quantity)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart");
            if (cart != null)
            {
                var item = cart.FirstOrDefault(x => x.ProductId == id);
                if (item != null)
                {
                    item.Quantity = quantity > 0 ? quantity : 1; // Đảm bảo số lượng ít nhất là 1
                    HttpContext.Session.SetObjectAsJson("Cart", cart);
                }
            }

            var updatedItem = cart?.FirstOrDefault(x => x.ProductId == id);
            return Json(new
            {
                success = true,
                itemTotal = (updatedItem.Price * updatedItem.Quantity).ToString("#,##0"),
                cartCount = cart.Count
            });
        }
    }
}
