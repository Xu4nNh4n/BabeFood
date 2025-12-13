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
        [Required(ErrorMessage = "Tên sản phẩm không được để trống!")]
        public string TenSanPham { get; set; }
        [Required(ErrorMessage = "Giá sản phẩm không được để trống!")]
        [Range(1, 999999999, ErrorMessage = "Giá phải lớn hơn 0!")]
        public decimal? DonGia { get; set; }
        public string MoTa { get; set; }
        public string HinhAnh { get; set; }
        [Required(ErrorMessage = "Bạn phải chọn danh mục!")]
        public int? DanhMucID { get; set; }

        public virtual DanhMuc DanhMuc { get; set; }
    }
}