using Microsoft.AspNetCore.Identity;

namespace Lab3_NguyenKhanhQuynh_2693.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
    }
}
