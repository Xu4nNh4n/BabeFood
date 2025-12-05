using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QuanLyDoAnNhanh.Models;
namespace QuanLyDoAnNhanh.Controllers
{

    public class AdminController : Controller
    {
        public int? GetAccountID()
        {
            return (int?)Session["AccountID"];
        }
        QuanLyDBContext db = new QuanLyDBContext();
        // GET: Admin
        public ActionResult Index()
        {
            DateTime today = DateTime.Today;
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account");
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

            //Doanh thu theo 7 ngày/ tháng/ năm trong biểu đồ cột
            ViewBag.DanhSachDanhMuc = db.DanhMucs.Take(5).ToList();

            //Top sản phẩm bán chạy - Dùng JOIN để optimize
            ViewBag.DanhSachSanPham = db.SanPhams.Take(5).ToList();
            List<DonHang> donHangs = db.DonHangs.OrderByDescending(item => item.NgayDat).Where(item => item.TrangThai == "Chờ xác nhận").Take(5).ToList();
            return View(donHangs);
        }
        public ActionResult SanPham()
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }
            List<SanPham> sanphams = db.SanPhams.ToList();
            return View(sanphams);
        }
        public ActionResult ProfileSanPham(int id)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }
            SanPham sanpham = db.SanPhams.Where(item => item.SanPhamID == id).FirstOrDefault();
            if (sanpham == null) return HttpNotFound();
            return View(sanpham);
        }
        public ActionResult AddSanPham()
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }
            ViewBag.DanhMuc = db.DanhMucs.ToList();
            return View();
        }
        [HttpPost]
        public ActionResult AddSanPham(SanPham sanpham, HttpPostedFileBase imageFile, string imageUrl)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }
            if (ModelState.IsValid)
            {
                // Ưu tiên file upload
                if (imageFile != null && imageFile.ContentLength > 0)
                {
                    // Kiểm tra kích thước
                    if (imageFile.ContentLength > 2 * 1024 * 1024)
                    {
                        ModelState.AddModelError("", "Kích thước hình ảnh không được vượt quá 2MB.");
                        ViewBag.DanhMuc = db.DanhMucs.ToList();
                        return View(sanpham);
                    }

                    // Kiểm tra định dạng
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var fileExtension = Path.GetExtension(imageFile.FileName).ToLower();
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        ModelState.AddModelError("", "Định dạng hình ảnh không hợp lệ. Vui lòng chọn file JPG, JPEG, PNG hoặc GIF.");
                        ViewBag.DanhMuc = db.DanhMucs.ToList();
                        return View(sanpham);
                    }

                    // Lưu file vào thư mục
                    var fileName = Guid.NewGuid() + fileExtension;
                    var path = Path.Combine(Server.MapPath("~/Img/"), fileName);
                    imageFile.SaveAs(path);

                    sanpham.HinhAnh = "/Img/" + fileName;
                }
                else if (!string.IsNullOrEmpty(imageUrl))
                {
                    // Nếu không có file nhưng có link ảnh
                    sanpham.HinhAnh = imageUrl;
                }
                else
                {
                    // Không có file và link
                    sanpham.HinhAnh = "/Img/default.png";
                }

                // Thêm sản phẩm vào database
                db.SanPhams.Add(sanpham);
                db.SaveChanges();

                return RedirectToAction("SanPham");
            }

            // Nếu ModelState không hợp lệ
            ViewBag.DanhMuc = db.DanhMucs.ToList();
            return View(sanpham);
        }
        public ActionResult DeleteSanPham(int id)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }
            SanPham sanpham = db.SanPhams.Where(item => item.SanPhamID == id).FirstOrDefault();
            return View(sanpham);
        }
        [HttpPost]
        public ActionResult DeleteSanPham(int id, SanPham spp)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }
            SanPham sp = db.SanPhams.Where(item => item.SanPhamID == id).FirstOrDefault();
            db.SanPhams.Remove(sp);
            db.SaveChanges();
            return RedirectToAction("SanPham");
        }
        public ActionResult EditSanPham(int id)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }
            SanPham sanpham = db.SanPhams.Find(id);
            if (sanpham == null) return HttpNotFound();
            ViewBag.DanhMuc = db.DanhMucs.ToList();
            return View(sanpham);
        }
        [HttpPost]
        public ActionResult EditSanPham(SanPham sanpham, HttpPostedFileBase imageFile, string imageUrl)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }
            if (ModelState.IsValid)
            {
                var sp = db.SanPhams.Find(sanpham.SanPhamID);
                if (sp != null)
                {
                    sp.TenSanPham = sanpham.TenSanPham;
                    sp.DonGia = sanpham.DonGia;
                    sp.MoTa = sanpham.MoTa;
                    sp.DanhMucID = sanpham.DanhMucID;

                    // Xử lý ảnh: ưu tiên file nếu có, không thì link
                    if (imageFile != null && imageFile.ContentLength > 0)
                    {
                        var fileName = Path.GetFileName(imageFile.FileName);
                        var path = Path.Combine(Server.MapPath("~/Img/"), fileName);
                        imageFile.SaveAs(path);
                        sp.HinhAnh = "/Img/" + fileName;
                    }
                    else if (!string.IsNullOrEmpty(imageUrl))
                    {
                        sp.HinhAnh = imageUrl;
                    }

                    db.SaveChanges();
                    return RedirectToAction("SanPham");
                }
            }
            ViewBag.DanhMuc = db.DanhMucs.ToList();
            return View(sanpham);
        }
        public ActionResult DanhMuc()
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }
            List<DanhMuc> danhmucs = db.DanhMucs.ToList();
            return View(danhmucs);
        }
        public ActionResult AddDanhMuc()
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }
        [HttpPost]
        public ActionResult AddDanhMuc(DanhMuc danhmuc)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }
            if (ModelState.IsValid)
            {
                db.DanhMucs.Add(danhmuc);
                db.SaveChanges();
                return RedirectToAction("DanhMuc");
            }
            return View(danhmuc);
        }
        public ActionResult DeleteDanhMuc(int id)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }
            DanhMuc danhmuc = db.DanhMucs.Where(item => item.DanhMucID == id).FirstOrDefault();
            return View(danhmuc);
        }
        [HttpPost]
        public ActionResult DeleteDanhMuc(int id, DanhMuc dmc)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }
            DanhMuc dm = db.DanhMucs.Where(item => item.DanhMucID == id).FirstOrDefault();
            db.DanhMucs.Remove(dm);
            db.SaveChanges();
            return RedirectToAction("DanhMuc");
        }
        public ActionResult EditDanhMuc(int id)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }
            DanhMuc danhmuc = db.DanhMucs.Find(id);
            if (danhmuc == null) return HttpNotFound();
            return View(danhmuc);
        }

        [HttpPost]
        public ActionResult EditDanhMuc(DanhMuc danhmuc)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }
            if (ModelState.IsValid)
            {
                var dm = db.DanhMucs.Find(danhmuc.DanhMucID);
                if (dm != null)
                {
                    dm.TenDanhMuc = danhmuc.TenDanhMuc;
                    db.SaveChanges();
                    return RedirectToAction("DanhMuc");
                }
            }
            return View(danhmuc);
        }
        public ActionResult DonHang() 
        { 
            var accountID = GetAccountID();
            if (accountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }
            List<DonHang> donHangs = db.DonHangs.AsEnumerable().OrderBy(item =>
            {
                switch(item.TrangThai)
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
        public ActionResult DetailDonHang(int id)
        {
            var DonHang = db.DonHangs.Where(item => item.DonHangID == id).FirstOrDefault();
            return View(DonHang);
        }
        [HttpPost]
        public JsonResult UpdateTrangThai(int id, string trangThai)
        {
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