using QuanLyDoAnNhanh.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyDoAnNhanh.Areas.Admin.Controllers
{
    public class AdminOrdersController : Controller
    {
        public int? GetAccountID()
        {
            return (int?)Session["AccountID"];
        }
        QuanLyDBContext db = new QuanLyDBContext();
        // GET: Admin/AdminOrders
        public ActionResult Index(string search, int page = 1)
        {
            var accountID = GetAccountID();
            if (accountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            // Lấy danh sách đơn hàng với Include
            var query = db.DonHangs.Include("KhachHang").AsQueryable();

            // Tìm kiếm
            if (!string.IsNullOrEmpty(search))
            {
                search = search.Trim();
                query = query.Where(dh => dh.KhachHang.HoTen.Contains(search) ||
                                          dh.DiaChiGiao.Contains(search) ||
                                          dh.TrangThai.Contains(search) ||
                                          dh.DonHangID.ToString().Contains(search));
            }

            // Sắp xếp theo trạng thái và ngày đặt
            var donHangs = query.AsEnumerable().OrderBy(item =>
            {
                switch (item.TrangThai)
                {
                    case "Chờ xác nhận": return 1;
                    case "Đã xác nhận": return 2;
                    case "Đang giao hàng": return 3;
                    case "Đã Giao": return 4;
                    case "Đã hủy": return 5;
                    default: return 999;
                }
            }).ThenByDescending(item => item.NgayDat);

            // Phân trang
            int pageSize = 10;
            int totalItems = donHangs.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            // Đảm bảo page hợp lệ
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var result = donHangs
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Truyền thông tin phân trang qua ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalItems = totalItems;
            ViewBag.SearchQuery = search;

            return View(result);
        }
        public ActionResult Detail(int id)
        {
            if (GetAccountID() == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }
            var DonHang = db.DonHangs.Where(item => item.DonHangID == id).FirstOrDefault();
            return View(DonHang);
        }
        [HttpPost]
        public JsonResult UpdateTrangThai(int id, string trangThai)
        {
            if (GetAccountID() == null || (string)Session["VaiTro"] != "Admin")
            {
                return Json(new { success = false, message = "Không có quyền!" });
            }
            var don = db.DonHangs.FirstOrDefault(x => x.DonHangID == id);
            if (don == null)
            {
                return Json(new { success = false, message = "Không tìm thấy đơn hàng" });
            }

            don.TrangThai = trangThai;
            db.SaveChanges();

            return Json(new { success = true, message = "Cập nhật thành công" });
        }
    }
}