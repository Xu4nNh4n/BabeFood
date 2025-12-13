using QuanLyDoAnNhanh.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyDoAnNhanh.Areas.Admin.Controllers
{
    public class AdminStatisticsController : Controller
    {
        public int? GetAccountID()
        {
            return (int?)Session["AccountID"];
        }
        QuanLyDBContext db = new QuanLyDBContext();
        // GET: Admin/AdminStatistics
        public ActionResult Index()
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            DateTime today = DateTime.Today;

            // Tổng doanh thu
            var tongDoanhThu = db.DonHangs
                .Where(x => x.TrangThai == "Đã giao")
                .Sum(x => (decimal?)x.TongTien) ?? 0;

            // Tổng số đơn hàng
            var tongDonHang = db.DonHangs.Count();

            // Tổng đơn hoàn thành
            var tongDonHoanThanh = db.DonHangs.Count(x => x.TrangThai == "Đã giao");

            // Doanh thu trung bình
            var doanhThuTrungBinh = tongDonHoanThanh > 0 ? tongDoanhThu / tongDonHoanThanh : 0;

            // Doanh thu tháng này
            var doanhThuThangNay = db.DonHangs
                .Where(x => x.NgayDat.Month == today.Month && x.NgayDat.Year == today.Year)
                .Where(x => x.TrangThai == "Đã giao")
                .Sum(x => (decimal?)x.TongTien) ?? 0;

            // Doanh thu tháng trước
            var thangTruoc = today.AddMonths(-1);
            var doanhThuThangTruoc = db.DonHangs
                .Where(x => x.NgayDat.Month == thangTruoc.Month && x.NgayDat.Year == thangTruoc.Year)
                .Where(x => x.TrangThai == "Đã giao")
                .Sum(x => (decimal?)x.TongTien) ?? 0;

            // Tính phần trăm tăng trưởng
            double percentTangTruong = 0;
            if (doanhThuThangTruoc > 0)
            {
                percentTangTruong = ((double)(doanhThuThangNay - doanhThuThangTruoc) / (double)doanhThuThangTruoc) * 100;
            }
            else if (doanhThuThangNay > 0)
            {
                percentTangTruong = 100;
            }

            ViewBag.TongDoanhThu = tongDoanhThu;
            ViewBag.TongDonHang = tongDonHang;
            ViewBag.TongDonHoanThanh = tongDonHoanThanh;
            ViewBag.DoanhThuTrungBinh = doanhThuTrungBinh;
            ViewBag.DoanhThuThangNay = doanhThuThangNay;
            ViewBag.DoanhThuThangTruoc = doanhThuThangTruoc;
            ViewBag.PercentTangTruong = percentTangTruong;

            return View();
        }
        public ActionResult ByMonth(int? year)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            int selectedYear = year ?? DateTime.Now.Year;

            // Danh sách các tháng trong năm
            var monthlyRevenue = new List<MonthlyRevenue>();

            for (int month = 1; month <= 12; month++)
            {
                var revenue = db.DonHangs
                    .Where(x => x.NgayDat.Year == selectedYear && x.NgayDat.Month == month)
                    .Where(x => x.TrangThai == "Đã giao")
                    .Sum(x => (decimal?)x.TongTien) ?? 0;

                var orderCount = db.DonHangs
                    .Where(x => x.NgayDat.Year == selectedYear && x.NgayDat.Month == month)
                    .Where(x => x.TrangThai == "Đã giao")
                    .Count();

                monthlyRevenue.Add(new MonthlyRevenue
                {
                    Month = month,
                    Year = selectedYear,
                    Revenue = revenue,
                    OrderCount = orderCount
                });
            }

            ViewBag.SelectedYear = selectedYear;
            ViewBag.AvailableYears = db.DonHangs
                .Select(x => x.NgayDat.Year)
                .Distinct()
                .OrderByDescending(x => x)
                .ToList();

            return View(monthlyRevenue);
        }

        // GET: Thống kê theo năm
        public ActionResult ByYear()
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            // Lấy danh sách các năm có đơn hàng
            var years = db.DonHangs
                .Select(x => x.NgayDat.Year)
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            var yearlyRevenue = new List<YearlyRevenue>();

            foreach (var year in years)
            {
                var revenue = db.DonHangs
                    .Where(x => x.NgayDat.Year == year)
                    .Where(x => x.TrangThai == "Đã giao")
                    .Sum(x => (decimal?)x.TongTien) ?? 0;

                var orderCount = db.DonHangs
                    .Where(x => x.NgayDat.Year == year)
                    .Where(x => x.TrangThai == "Đã giao")
                    .Count();

                yearlyRevenue.Add(new YearlyRevenue
                {
                    Year = year,
                    Revenue = revenue,
                    OrderCount = orderCount
                });
            }

            return View(yearlyRevenue);
        }

        // API: Lấy dữ liệu cho biểu đồ theo tháng
        [HttpGet]
        public JsonResult GetMonthlyData(int year)
        {
            if (Session["AccountID"] == null || (string)Session["VaiTro"] != "Admin")
            {
                return Json(new { success = false, message = "Không có quyền truy cập" }, JsonRequestBehavior.AllowGet);
            }
            var data = new List<object>();

            for (int month = 1; month <= 12; month++)
            {
                var revenue = db.DonHangs
                    .Where(x => x.NgayDat.Year == year && x.NgayDat.Month == month)
                    .Where(x => x.TrangThai == "Đã giao")
                    .Sum(x => (decimal?)x.TongTien) ?? 0;

                data.Add(new
                {
                    month = $"T{month}",
                    revenue = revenue
                });
            }

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        // API: Lấy dữ liệu cho biểu đồ theo năm
        [HttpGet]
        public JsonResult GetYearlyData()
        {
            if (Session["AccountID"] == null || (string)Session["VaiTro"] != "Admin")
            {
                return Json(new { success = false, message = "Không có quyền truy cập" }, JsonRequestBehavior.AllowGet);
            }
            var years = db.DonHangs
                .Select(x => x.NgayDat.Year)
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            var data = years.Select(year => new
            {
                year = year,
                revenue = db.DonHangs
                    .Where(x => x.NgayDat.Year == year)
                    .Where(x => x.TrangThai == "Đã giao")
                    .Sum(x => (decimal?)x.TongTien) ?? 0
            }).ToList();

            return Json(data, JsonRequestBehavior.AllowGet);
        }
    }
}