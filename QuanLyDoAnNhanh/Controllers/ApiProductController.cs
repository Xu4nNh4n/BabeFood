using QuanLyDoAnNhanh.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyDoAnNhanh.Controllers
{
    public class ApiProductController : Controller
    {
        // GET: ApiProduct
        QuanLyDBContext db = new QuanLyDBContext();

        /// <summary>
        /// Lấy tất cả sản phẩm có phân trang
        /// GET: /ApiProduct/GetAll?page=1&pageSize=12
        /// </summary>
        [HttpGet]
        public JsonResult GetAll(int page = 1, int pageSize = 12, string sortOrder = null)
        {
            try
            {
                var query = db.SanPhams.Include("DanhMuc").AsQueryable();

                // Sắp xếp
                switch (sortOrder)
                {
                    case "name-asc":
                        query = query.OrderBy(p => p.TenSanPham);
                        break;
                    case "name-desc":
                        query = query.OrderByDescending(p => p.TenSanPham);
                        break;
                    case "price-asc":
                        query = query.OrderBy(p => p.DonGia);
                        break;
                    case "price-desc":
                        query = query.OrderByDescending(p => p.DonGia);
                        break;
                    default:
                        query = query.OrderBy(p => p.SanPhamID);
                        break;
                }

                int totalItems = query.Count();
                int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

                var products = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList()
                    .Select(p => new ProductDTO
                    {
                        SanPhamID = p.SanPhamID,
                        TenSanPham = p.TenSanPham,
                        DonGia = p.DonGia,
                        MoTa = p.MoTa,
                        HinhAnh = p.HinhAnh,
                        DanhMucID = p.DanhMucID,
                        TenDanhMuc = p.DanhMuc != null ? p.DanhMuc.TenDanhMuc : null
                    }).ToList();

                var response = new ProductListResponse
                {
                    Products = products,
                    TotalItems = totalItems,
                    TotalPages = totalPages,
                    CurrentPage = page,
                    PageSize = pageSize
                };

                return Json(response, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Lấy sản phẩm theo ID
        /// GET: /ApiProduct/GetById/{id}
        /// </summary>
        [HttpGet]
        public JsonResult GetById(int id)
        {
            try
            {
                var product = db.SanPhams.Include("DanhMuc")
                    .FirstOrDefault(p => p.SanPhamID == id);

                if (product == null)
                {
                    Response.StatusCode = 404;
                    return Json(new { error = "Sản phẩm không tồn tại" }, JsonRequestBehavior.AllowGet);
                }

                var dto = new ProductDTO
                {
                    SanPhamID = product.SanPhamID,
                    TenSanPham = product.TenSanPham,
                    DonGia = product.DonGia,
                    MoTa = product.MoTa,
                    HinhAnh = product.HinhAnh,
                    DanhMucID = product.DanhMucID,
                    TenDanhMuc = product.DanhMuc != null ? product.DanhMuc.TenDanhMuc : null
                };

                return Json(dto, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Lấy sản phẩm theo danh mục
        /// GET: /ApiProduct/GetByCategory/{categoryId}?page=1&pageSize=12
        /// </summary>
        [HttpGet]
        public JsonResult GetByCategory(int categoryId, int page = 1, int pageSize = 12, string sortOrder = null)
        {
            try
            {
                var query = db.SanPhams.Include("DanhMuc")
                    .Where(p => p.DanhMucID == categoryId)
                    .AsQueryable();

                // Sắp xếp
                switch (sortOrder)
                {
                    case "name-asc":
                        query = query.OrderBy(p => p.TenSanPham);
                        break;
                    case "name-desc":
                        query = query.OrderByDescending(p => p.TenSanPham);
                        break;
                    case "price-asc":
                        query = query.OrderBy(p => p.DonGia);
                        break;
                    case "price-desc":
                        query = query.OrderByDescending(p => p.DonGia);
                        break;
                    default:
                        query = query.OrderBy(p => p.SanPhamID);
                        break;
                }

                int totalItems = query.Count();
                int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

                var products = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList()
                    .Select(p => new ProductDTO
                    {
                        SanPhamID = p.SanPhamID,
                        TenSanPham = p.TenSanPham,
                        DonGia = p.DonGia,
                        MoTa = p.MoTa,
                        HinhAnh = p.HinhAnh,
                        DanhMucID = p.DanhMucID,
                        TenDanhMuc = p.DanhMuc != null ? p.DanhMuc.TenDanhMuc : null
                    }).ToList();

                var response = new ProductListResponse
                {
                    Products = products,
                    TotalItems = totalItems,
                    TotalPages = totalPages,
                    CurrentPage = page,
                    PageSize = pageSize
                };

                return Json(response, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Tìm kiếm sản phẩm theo từ khóa
        /// GET: /ApiProduct/Search?q={keyword}&page=1&pageSize=12
        /// </summary>
        [HttpGet]
        public JsonResult Search(string q, int page = 1, int pageSize = 12)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(q))
                {
                    return GetAll(page, pageSize);
                }

                var query = db.SanPhams.Include("DanhMuc")
                    .Where(p => p.TenSanPham.Contains(q) ||
                                (p.MoTa != null && p.MoTa.Contains(q)) ||
                                (p.DanhMuc != null && p.DanhMuc.TenDanhMuc.Contains(q)))
                    .OrderBy(p => p.TenSanPham)
                    .AsQueryable();

                int totalItems = query.Count();
                int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

                var products = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList()
                    .Select(p => new ProductDTO
                    {
                        SanPhamID = p.SanPhamID,
                        TenSanPham = p.TenSanPham,
                        DonGia = p.DonGia,
                        MoTa = p.MoTa,
                        HinhAnh = p.HinhAnh,
                        DanhMucID = p.DanhMucID,
                        TenDanhMuc = p.DanhMuc != null ? p.DanhMuc.TenDanhMuc : null
                    }).ToList();

                var response = new ProductListResponse
                {
                    Products = products,
                    TotalItems = totalItems,
                    TotalPages = totalPages,
                    CurrentPage = page,
                    PageSize = pageSize
                };

                return Json(response, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Lấy danh sách tất cả danh mục
        /// GET: /ApiProduct/GetCategories
        /// </summary>
        [HttpGet]
        public JsonResult GetCategories()
        {
            try
            {
                var categories = db.DanhMucs
                    .ToList()
                    .Select(c => new CategoryDTO
                    {
                        DanhMucID = c.DanhMucID,
                        TenDanhMuc = c.TenDanhMuc,
                        ProductCount = db.SanPhams.Count(p => p.DanhMucID == c.DanhMucID)
                    }).ToList();

                return Json(categories, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}