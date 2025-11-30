using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace QuanLyDoAnNhanh.Models
{
    public class GioHang
    {
        [Key]
        public int GioHangID { get; set; }
        public int AccountID { get; set; }
        public virtual Account KhachHang { get; set; }
        public virtual ICollection<GioHangChiTiet> ChiTiets { get; set; }
    }
}