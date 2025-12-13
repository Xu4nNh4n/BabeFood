using QuanLyDoAnNhanh.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyDoAnNhanh.Areas.Admin.Controllers
{
    public class AdminHomeController : Controller
    {
        public int? GetAccountID()
        {
            return (int?)Session["AccountID"];
        }
        QuanLyDBContext db = new QuanLyDBContext();
        // GET: Admin/Home
        public ActionResult Index()
        {
            DateTime today = DateTime.Today;
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }
            //Tong san pham
            ViewBag.TongSanPham = db.SanPhams.Count();

            //Tong don hang hom nay
            var tomorrow = today.AddDays(1);
            var yesterday = today.AddDays(-1);
            ViewBag.TongDonHang = db.DonHangs.Where(item => item.NgayDat >= today && item.NgayDat <= tomorrow).Count();
            double TongHomNay = db.DonHangs.Where(item => item.NgayDat >= today && item.NgayDat < tomorrow).Count();
            double TongHomQua = db.DonHangs.Where(item => item.NgayDat >= yesterday && item.NgayDat < today).Count();
            double percentDonHang = 0;

            if (TongHomQua > 0) percentDonHang = ((TongHomNay - TongHomQua) / TongHomQua) * 100;
            else if (TongHomNay > 0) percentDonHang = 100;
            else percentDonHang = 0;
            ViewBag.PercentDonHang = percentDonHang;

            //Tong khach hang
            ViewBag.TongKhachHang = db.Accounts.Where(item => item.VaiTro == "Customer").Count();

            //Doanh thu tháng
            ViewBag.DoanhThuThang = db.DonHangs.Where(item => item.NgayDat.Month == today.Month && item.NgayDat.Year == today.Year).Where(item => item.TrangThai == "Đã giao").Sum(item => (decimal?)item.TongTien) ?? 0;


            int month = today.Month;
            int year = today.Year;

            // Doanh thu tháng này
            decimal doanhThuThangNay = db.DonHangs
                .Where(d => d.TrangThai == "Đã giao"
                        && d.NgayDat.Month == month
                        && d.NgayDat.Year == year)
                .Sum(d => (decimal?)d.TongTien) ?? 0;

            // Doanh thu tháng trước
            DateTime lastMonth = today.AddMonths(-1);
            decimal doanhThuThangTruoc = db.DonHangs
                .Where(d => d.TrangThai == "Đã giao"
                        && d.NgayDat.Month == lastMonth.Month
                        && d.NgayDat.Year == lastMonth.Year)
                .Sum(d => (decimal?)d.TongTien) ?? 0;

            double percent = 0;

            if (doanhThuThangTruoc > 0)
            {
                percent = (double)((doanhThuThangNay - doanhThuThangTruoc) / doanhThuThangTruoc) * 100;
            }
            else if (doanhThuThangNay > 0)
            {
                percent = 100;
            }
            else
            {
                percent = 0;
            }
            ViewBag.PercentDoanhThu = Math.Round(percent, 2);

            List<DonHang> donHangs = db.DonHangs.OrderByDescending(item => item.NgayDat).Where(item => item.TrangThai == "Chờ xác nhận").Take(5).ToList();
            return View(donHangs);
        }
        public JsonResult GetLast7Days()
        {
            if (Session["AccountID"] == null || (string)Session["VaiTro"] != "Admin")
            {
                return Json(new { success = false, message = "Không có quyền truy cập" }, JsonRequestBehavior.AllowGet);
            }
            DateTime today = DateTime.Today;

            var data = Enumerable.Range(0, 7)
                .Select(i =>
                {
                    var day = today.AddDays(-i);
                    var count = db.DonHangs.Count(d => d.NgayDat.Day == day.Day &&
                                                       d.NgayDat.Month == day.Month &&
                                                       d.NgayDat.Year == day.Year);
                    return new
                    {
                        date = day.ToString("dd/MM"),
                        orders = count
                    };
                })
                .Reverse()
                .ToList();

            return Json(data, JsonRequestBehavior.AllowGet);
        }
    }
}