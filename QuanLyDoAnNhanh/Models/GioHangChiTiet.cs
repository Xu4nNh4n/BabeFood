using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QuanLyDoAnNhanh.Models
{
    public class GioHangChiTiet
    {
        [Key]
        public int GioHangChiTietID { get; set; }
        public int GioHangID { get; set; }
        public int SanPhamID { get; set; }

        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }

        public virtual GioHang GioHang { get; set; }
        public virtual SanPham SanPham { get; set; }
    }
}