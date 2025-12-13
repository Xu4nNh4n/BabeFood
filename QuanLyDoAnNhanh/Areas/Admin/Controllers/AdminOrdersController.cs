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
        public ActionResult Index()
        {
            var accountID = GetAccountID();
            if (accountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }
            List<DonHang> donHangs = db.DonHangs.AsEnumerable().OrderBy(item =>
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
            }).ThenByDescending(item => item.NgayDat).ToList();
            return View(donHangs);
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