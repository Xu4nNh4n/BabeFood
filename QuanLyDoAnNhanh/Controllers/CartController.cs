//Giỏ hàng
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QuanLyDoAnNhanh.Models;
namespace QuanLyDoAnNhanh.Controllers
{
    public class CartController : Controller
    {
        QuanLyDBContext db = new QuanLyDBContext();
        private int? GetAccountID()
        {
            return (int?)Session["AccountID"];
        }
        private GioHang GetOrCreateGioHang(int accountID)
        {
            var gioHang = db.GioHangs.FirstOrDefault(x => x.AccountID == accountID);
            if (gioHang == null)
            {
                gioHang = new GioHang { AccountID = accountID };
                db.GioHangs.Add(gioHang);
                db.SaveChanges();
            }
            return gioHang;
        }
        // GET: Cart
        public ActionResult Index()
        {
            var accountID = GetAccountID();
            if(accountID == null)
            {
                TempData["Message"] = "Vui lòng đăng nhập để xem giỏ hàng!";
                return RedirectToAction("Login", "Account");
            }
            var gioHang = GetOrCreateGioHang(accountID.Value);
            var items = db.GioHangChiTiets.Where(x => x.GioHangID == gioHang.GioHangID).ToList();
            foreach(var item in items)
            {
                item.SanPham = db.SanPhams.Find(item.SanPhamID);
            }    
            return View(items);
        }
        // Thêm vào giỏ hàng
        public ActionResult AddCart(int id, int quantity = 1)
        {
            var accountID = GetAccountID();

            // Nếu chưa đăng nhập, lưu URL hiện tại và chuyển sang đăng nhập
            if (accountID == null)
            {
                TempData["ReturnUrl"] = Request.UrlReferrer?.ToString();
                TempData["Message"] = "Vui lòng đăng nhập để thêm sản phẩm vào giỏ hàng!";
                return RedirectToAction("Login", "Account");
            }

            // INPUT VALIDATION: Quantity limits
            if (quantity <= 0)
            {
                TempData["Error"] = "Số lượng không hợp lệ!";
                return Redirect(Request.UrlReferrer?.ToString() ?? "/Menu");
            }
            
            if (quantity > 100)
            {
                TempData["Error"] = "Số lượng tối đa là 100!";
                return Redirect(Request.UrlReferrer?.ToString() ?? "/Menu");
            }

            var sanPham = db.SanPhams.Find(id);
            if (sanPham == null) return HttpNotFound();

            var gioHang = GetOrCreateGioHang(accountID.Value);

            // Kiểm tra đã có SP trong giỏ chưa
            var item = db.GioHangChiTiets.FirstOrDefault(x =>
                x.GioHangID == gioHang.GioHangID && x.SanPhamID == id);

            if (item != null)
            {
                // Đã có -> tăng số lượng
                item.SoLuong += quantity;
                
                // Check max quantity
                if (item.SoLuong > 100)
                {
                    TempData["Error"] = "Số lượng trong giỏ vượt quá 100!";
                    return Redirect(Request.UrlReferrer?.ToString() ?? "/Menu");
                }
            }
            else
            {
                // Chưa có -> thêm mới
                db.GioHangChiTiets.Add(new GioHangChiTiet
                {
                    GioHangID = gioHang.GioHangID,
                    SanPhamID = id,
                    SoLuong = quantity,
                    DonGia = sanPham.DonGia.Value
                });
            }
            db.SaveChanges();

            // Cập nhật số lượng giỏ hàng vào Session
            UpdateCartCount(accountID.Value);

            TempData["Success"] = $"Đã thêm {sanPham.TenSanPham} vào giỏ hàng!";

            // Quay lại trang trước đó
            return Redirect(Request.UrlReferrer?.ToString() ?? "/Menu");
        }

        // Tăng số lượng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Increase(int id)
        {
            var accountID = GetAccountID();
            if (accountID == null) return RedirectToAction("Login", "Account");

            var gioHang = GetOrCreateGioHang(accountID.Value);
            var item = db.GioHangChiTiets.FirstOrDefault(x =>
                x.GioHangID == gioHang.GioHangID && x.SanPhamID == id);

            if (item != null)
            {
                if (item.SoLuong >= 100)
                {
                    TempData["Error"] = "Số lượng tối đa là 100!";
                }
                else
                {
                    item.SoLuong++;
                    db.SaveChanges();
                    UpdateCartCount(accountID.Value);
                }
            }
            return RedirectToAction("Index");
        }

        // Giảm số lượng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Decrease(int id)
        {
            var accountID = GetAccountID();
            if (accountID == null) return RedirectToAction("Login", "Account");

            var gioHang = GetOrCreateGioHang(accountID.Value);
            var item = db.GioHangChiTiets.FirstOrDefault(x =>
                x.GioHangID == gioHang.GioHangID && x.SanPhamID == id);

            if (item != null)
            {
                item.SoLuong--;
                if (item.SoLuong <= 0)
                {
                    db.GioHangChiTiets.Remove(item);
                }
                db.SaveChanges();
                UpdateCartCount(accountID.Value);
            }
            return RedirectToAction("Index");
        }

        // Xóa sản phẩm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Remove(int id)
        {
            var accountID = GetAccountID();
            if (accountID == null) return RedirectToAction("Login", "Account");

            var gioHang = GetOrCreateGioHang(accountID.Value);
            var item = db.GioHangChiTiets.FirstOrDefault(x =>
                x.GioHangID == gioHang.GioHangID && x.SanPhamID == id);

            if (item != null)
            {
                db.GioHangChiTiets.Remove(item);
                db.SaveChanges();
                UpdateCartCount(accountID.Value);
                TempData["Success"] = "Đã xóa sản phẩm khỏi giỏ hàng!";
            }
            return RedirectToAction("Index");
        }

        // Xóa toàn bộ giỏ hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Clear()
        {
            var accountID = GetAccountID();
            if (accountID == null) return RedirectToAction("Login", "Account");

            var gioHang = db.GioHangs.FirstOrDefault(x => x.AccountID == accountID);
            if (gioHang != null)
            {
                var items = db.GioHangChiTiets.Where(x => x.GioHangID == gioHang.GioHangID).ToList();
                db.GioHangChiTiets.RemoveRange(items);
                db.SaveChanges();
                UpdateCartCount(accountID.Value);
                TempData["Success"] = "Đã xóa toàn bộ giỏ hàng!";
            }
            return RedirectToAction("Index");
        }

        // Cập nhật số lượng trong giỏ vào Session
        private void UpdateCartCount(int accountID)
        {
            var gioHang = db.GioHangs.FirstOrDefault(x => x.AccountID == accountID);
            if (gioHang != null)
            {
                var count = db.GioHangChiTiets
                    .Where(x => x.GioHangID == gioHang.GioHangID)
                    .Count();
                Session["CartCount"] = count;
            }
            else
            {
                Session["CartCount"] = 0;
            }
        }

        // Lấy số lượng giỏ hàng (dùng cho Ajax)
        public JsonResult GetCartCount()
        {
            var accountID = GetAccountID();
            if (accountID == null) return Json(new { count = 0 }, JsonRequestBehavior.AllowGet);

            var gioHang = db.GioHangs.FirstOrDefault(x => x.AccountID == accountID);
            if (gioHang != null)
            {
                var count = db.GioHangChiTiets
                    .Where(x => x.GioHangID == gioHang.GioHangID)
                    .Sum(x => (int?)x.SoLuong) ?? 0;
                return Json(new { count = count }, JsonRequestBehavior.AllowGet);
            }
            return Json(new { count = 0 }, JsonRequestBehavior.AllowGet);
        }
    }
}