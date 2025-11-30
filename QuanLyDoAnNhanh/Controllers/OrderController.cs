using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QuanLyDoAnNhanh.Models;
namespace QuanLyDoAnNhanh.Controllers
{
    public class OrderController : Controller
    {
        private int? GetAccountID()
        {
            return Session["AccountID"] as int?;
        }
        QuanLyDBContext db = new QuanLyDBContext();
        // GET: Order
        public ActionResult Index()
        {
            var accountID = (int?)Session["AccountID"];
            if (accountID == null) return RedirectToAction("Login", "Account");
            var donHang = db.DonHangs.Where(x => x.AccountID == accountID).OrderByDescending(x => x.NgayDat).ToList();
            return View(donHang);
        }
        public ActionResult DetailOrder(int id)
        {
            var AccountID = GetAccountID();
            if (AccountID == null) return RedirectToAction("Login", "Account");
            var donHang = db.DonHangs.FirstOrDefault(x => x.DonHangID == id && x.AccountID == AccountID);
            if (donHang == null) return HttpNotFound();
            var chiTiets = db.DonHangChiTiets.Where(x => x.DonHangID == id).Where(x => x.DonHang.AccountID == AccountID).ToList();
            foreach (var item in chiTiets)
            {
                item.SanPham = db.SanPhams.Find(item.SanPhamID);
                item.DonHang = donHang; // Gán DonHang vào để View truy cập được
            }
            donHang.PhuongThucThanhToan = db.PhuongThucThanhToans.Find(donHang.PhuongThucThanhToanID);
            return View(chiTiets);
        }

    }
}