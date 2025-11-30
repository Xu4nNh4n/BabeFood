using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace QuanLyDoAnNhanh.Models
{
    public class DonHang
    {
        [Key]
        public int DonHangID { get; set; }
        public DateTime NgayDat { get; set; }
        public decimal TongTien { get; set; }
        public string DiaChiGiao { get; set; }

        public int AccountID { get; set; }
        public int PhuongThucThanhToanID { get; set; }
        public string TrangThai { get; set; }  // "Chờ xác nhận", "Đang giao", "Đã giao", "Đã hủy"
        public string GhiChu { get; set; }     // Ghi chú từ khách hàng
        public virtual Account KhachHang { get; set; }
        public virtual PhuongThucThanhToan PhuongThucThanhToan { get; set; }
        public virtual ICollection<DonHangChiTiet> ChiTiets { get; set; }
    }
}