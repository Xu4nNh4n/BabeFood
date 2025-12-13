using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace QuanLyDoAnNhanh.Models
{
    public class Account
    {
        [Key]

        public int AccountID { get; set; }  // Identity
        [Required(ErrorMessage = "Họ tên không được để trống!")]
        public string HoTen { get; set; }
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ!")]
        public string SoDienThoai { get; set; }
        [Required(ErrorMessage = "Địa chỉ không được bỏ trống")]
        public string DiaChi { get; set; }
        [Required(ErrorMessage = "Tên đăng nhập không được để trống!")]
        [MinLength(4, ErrorMessage = "Tên đăng nhập phải có ít nhất 4 ký tự!")]
        public string TenDangNhap { get; set; }
        [Required(ErrorMessage = "Mật khẩu không được để trống!")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu phải có từ 6-100 ký tự!")]
        public string MatKhau { get; set; }
        [Required(ErrorMessage = "Email không được để trống!")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ!")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Vui lòng chọn vai trò!")]
        public string VaiTro { get; set; } // "Admin", "User"
        public virtual ICollection<DonHang> DonHangs { get; set; }
    }
}