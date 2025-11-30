using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace QuanLyDoAnNhanh.Models
{
    public class DonHangChiTiet
    {
        [Key]
        public int DonHangChiTietID { get; set; }
        public int DonHangID { get; set; }
        public int SanPhamID { get; set; }

        public int SoLuong { get; set; }
        public decimal DonGia { get; set; } // Copy từ SanPham
        public decimal ThanhTien { get; set; }

        public virtual DonHang DonHang { get; set; }
        public virtual SanPham SanPham { get; set; }
    }
}