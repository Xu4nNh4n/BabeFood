using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace QuanLyDoAnNhanh.Models
{
    public class DanhMuc
    {
        [Key]
        public int DanhMucID { get; set; }
        [Required(ErrorMessage = "Tên danh mục không được để trống!")]
        public string TenDanhMuc { get; set; }
    }
}