using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace QuanLyDoAnNhanh.Models
{
    public class PhuongThucThanhToan
    {
        [Key]
        public int PhuongThucThanhToanID { get; set; }
        public string TenPhuongThuc { get; set; } // "Tien Mat", "Thanh Toan Online"
    }
}