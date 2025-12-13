using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QuanLyDoAnNhanh.Models
{
    /// <summary>
    /// Data Transfer Object cho sản phẩm - dùng để trả về từ API
    /// </summary>
    public class ProductDTO
    {
        public int SanPhamID { get; set; }
        public string TenSanPham { get; set; }
        public decimal? DonGia { get; set; }
        public string MoTa { get; set; }
        public string HinhAnh { get; set; }
        public int? DanhMucID { get; set; }
        public string TenDanhMuc { get; set; }
    }

    /// <summary>
    /// Response wrapper cho danh sách sản phẩm có phân trang
    /// </summary>
    public class ProductListResponse
    {
        public List<ProductDTO> Products { get; set; }
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
    }

    /// <summary>
    /// DTO cho danh mục sản phẩm
    /// </summary>
    public class CategoryDTO
    {
        public int DanhMucID { get; set; }
        public string TenDanhMuc { get; set; }
        public int ProductCount { get; set; }
    }
}