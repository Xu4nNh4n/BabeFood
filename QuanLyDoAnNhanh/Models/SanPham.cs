using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace QuanLyDoAnNhanh.Models
{
    public class SanPham
    {
        [Key]
        public int SanPhamID { get; set; }
        public string TenSanPham { get; set; }
        public decimal? DonGia { get; set; }
        public string MoTa { get; set; }
        public string HinhAnh { get; set; }
        public int? DanhMucID { get; set; }

        public virtual DanhMuc DanhMuc { get; set; }
    }
}