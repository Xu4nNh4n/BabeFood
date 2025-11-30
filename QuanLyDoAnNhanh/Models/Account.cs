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
        public string HoTen { get; set; }
        public string SoDienThoai { get; set; }
        public string DiaChi { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string Email { get; set; }
        public string VaiTro { get; set; } // "Admin", "User"
        public virtual ICollection<DonHang> DonHangs { get; set; }
    }
}