using QuanLyDoAnNhanh.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyDoAnNhanh.Controllers
{
    public class CheckoutController : Controller
    {
        QuanLyDBContext db = new QuanLyDBContext();
        // GET: Checkout
        private int? GetAccountID()
        {
            return Session["AccountID"] as int?;
        }

        // GET: Trang thanh toán
        public ActionResult Index()
        {
            var accountID = GetAccountID();
            if (accountID == null) return RedirectToAction("Login", "Account");

            // Lấy thông tin khách hàng
            var account = db.Accounts.Find(accountID);
            ViewBag.Account = account;

            // Lấy giỏ hàng
            var gioHang = db.GioHangs.FirstOrDefault(x => x.AccountID == accountID);
            if (gioHang == null)
            {
                TempData["Error"] = "Giỏ hàng trống!";
                return RedirectToAction("Index", "Cart");
            }

            var items = db.GioHangChiTiets
                .Where(x => x.GioHangID == gioHang.GioHangID)
                .ToList();

            // Load SanPham
            foreach (var item in items)
            {
                item.SanPham = db.SanPhams.Find(item.SanPhamID);
            }

            if (items.Count == 0)
            {
                TempData["Error"] = "Giỏ hàng trống!";
                return RedirectToAction("Index", "Cart");
            }

            // Lấy danh sách phương thức thanh toán
            ViewBag.PhuongThucThanhToans = db.PhuongThucThanhToans.ToList();

            return View(items);
        }

        // POST: Xử lý đặt hàng
        [HttpPost]
        public ActionResult PlaceOrder(string DiaChiGiao, int PhuongThucThanhToanID, string GhiChu)
        {
            var accountID = GetAccountID();
            if (accountID == null) return RedirectToAction("Login", "Account");

            // INPUT VALIDATION
            if (string.IsNullOrWhiteSpace(DiaChiGiao))
            {
                TempData["Error"] = "Vui lòng nhập địa chỉ giao hàng!";
                return RedirectToAction("Index");
            }
            
            if (DiaChiGiao.Length < 10)
            {
                TempData["Error"] = "Địa chỉ quá ngắn! Vui lòng nhập đầy đủ thông tin.";
                return RedirectToAction("Index");
            }

            // Lấy giỏ hàng
            var gioHang = db.GioHangs.FirstOrDefault(x => x.AccountID == accountID);
            if (gioHang == null)
            {
                TempData["Error"] = "Giỏ hàng trống!";
                return RedirectToAction("Index", "Cart");
            }

            var items = db.GioHangChiTiets
                .Where(x => x.GioHangID == gioHang.GioHangID)
                .ToList();

            if (items.Count == 0)
            {
                TempData["Error"] = "Giỏ hàng trống!";
                return RedirectToAction("Index", "Cart");
            }

            // Tính tổng tiền
            decimal tongTien = items.Sum(x => x.DonGia * x.SoLuong); 
            decimal tongCong = tongTien;

            // Tạo đơn hàng
            var donHang = new DonHang
            {
                AccountID = accountID.Value,
                NgayDat = DateTime.Now,
                TongTien = tongCong,
                DiaChiGiao = DiaChiGiao,
                PhuongThucThanhToanID = PhuongThucThanhToanID,
                TrangThai = "Chờ xác nhận",
                GhiChu = GhiChu
            };

            db.DonHangs.Add(donHang);
            db.SaveChanges();

            // Tạo chi tiết đơn hàng
            foreach (var item in items)
            {
                db.DonHangChiTiets.Add(new DonHangChiTiet
                {
                    DonHangID = donHang.DonHangID,
                    SanPhamID = item.SanPhamID,
                    SoLuong = item.SoLuong,
                    DonGia = item.DonGia,
                    ThanhTien = item.DonGia * item.SoLuong
                });
            }
            db.SaveChanges();

            // Xóa giỏ hàng
            db.GioHangChiTiets.RemoveRange(items);
            db.SaveChanges();

            // Cập nhật Session
            Session["CartCount"] = 0;

            TempData["Success"] = "Đặt hàng thành công!";
            return RedirectToAction("OrderSuccess", new { id = donHang.DonHangID });
        }

        // Trang đặt hàng thành công
        public ActionResult OrderSuccess(int id)
        {
            var accountID = GetAccountID();
            if (accountID == null) return RedirectToAction("Login", "Account");
            
            // SECURITY FIX: Check order ownership
            var donHang = db.DonHangs.FirstOrDefault(x => 
                x.DonHangID == id && x.AccountID == accountID);
            
            if (donHang == null)
            {
                TempData["Error"] = "Đơn hàng không tồn tại hoặc bạn không có quyền xem!";
                return RedirectToAction("Index", "Order");
            }

            var chiTiets = db.DonHangChiTiets
                .Where(x => x.DonHangID == id)
                .ToList();

            foreach (var item in chiTiets)
            {
                item.SanPham = db.SanPhams.Find(item.SanPhamID);
            }

            ViewBag.ChiTiets = chiTiets;
            return View(donHang);
        }
        public ActionResult CancelOrder(int id)
        {
            var AccountID = GetAccountID();
            if (AccountID == null) return RedirectToAction("Login", "Account");
            var donHang = db.DonHangs.FirstOrDefault(x => x.DonHangID == id && x.AccountID == AccountID);
            if(donHang == null)
            {
                TempData["Error"] = "Đơn hàng không tồn tại!";
                return RedirectToAction("Index", "Home");
            }
            if(donHang.TrangThai == "Chờ xác nhận")
            {
                donHang.TrangThai = "Đã hủy";
                db.SaveChanges();
                TempData["Success"] = "Hủy đơn hàng thành công!";
                return RedirectToAction("OrderSuccess", new { id = donHang.DonHangID });
            }
            else
            {
                TempData["Error"] = "Chỉ có thể hủy đơn hàng đang chờ xác nhận!";
                return RedirectToAction("OrderSuccess", new { id = donHang.DonHangID });
            }
        }
       
    }
}