using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QuanLyDoAnNhanh.Models;

namespace QuanLyDoAnNhanh.Controllers
{
    public class AccountController : Controller
    {
        QuanLyDBContext db = new QuanLyDBContext();

        public ActionResult Index()
        {

            return View();
        }

        // GET: Đăng nhập
        public ActionResult Login()
        {
            return View();
        }

        // POST: Đăng nhập
        [HttpPost]
        public ActionResult Login(string TenDangNhap, string MatKhau)
        {
            var account = db.Accounts.FirstOrDefault( a=> a.TenDangNhap == TenDangNhap && a.MatKhau == MatKhau);
            if(account != null)
            {
                Session["AccountID"] = account.AccountID;
                Session["HoTen"] = account.HoTen;
                Session["Email"] = account.Email;
                Session["DiaChi"] = account.DiaChi;
                Session["TenDangNhap"] = account.TenDangNhap;
                Session["VaiTro"] = account.VaiTro;
                UpdateCartCount(account.AccountID);
                if (account.VaiTro == "Admin")
                {
                    return RedirectToAction("Index", "Admin");
                }
                else
                {
                    return RedirectToAction("Index", "Home");
                }
            }    
                
            ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không đúng";
            return View(); 
        }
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
        // GET: Đăng ký
        public ActionResult Register()
        {
            return View(new Account());
        }

        // POST: Đăng ký
        [HttpPost]
        public ActionResult Register(Account tk, string XacNhanMK)
        {
            if(tk == null)
            {
                ViewBag.Error = "Dữ liệu gửi lên không hợp lệ";
                return View();
            }
            var KiemtraTenDangNhap = db.Accounts.Any(x => x.TenDangNhap == tk.TenDangNhap);
            if (KiemtraTenDangNhap == true)
            {
                ViewBag.Error = "Tên đăng nhập đã tồn tại";
                return View(tk);
            }
            var KiemTraEmail = db.Accounts.Any(x => x.Email == tk.Email);
            if(KiemTraEmail == true)
            {
                ViewBag.Error = "Email đã được sử dụng";
                return View(tk);
            }
            if(tk.MatKhau != XacNhanMK)
            {
            ViewBag.Error = "Mật khẩu và xác nhận mật khẩu không khớp";
            return View(tk);
            }
            tk.VaiTro = "Customer";
            db.Accounts.Add(tk);
            db.SaveChanges();
            ViewBag.Success = "Đăng ký thành công";
            return RedirectToAction("Login");
            // Kiểm tra tên đăng nhập đã tồn tại chưa
        }

        // Đăng xuất
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // GET: Thông tin cá nhân
        public ActionResult Profile()
        {
            var accountID = (int?)Session["AccountID"];
            if (accountID == null) return RedirectToAction("Login","Account");
            var account = db.Accounts.Find(accountID);
            if (account == null) return HttpNotFound("Có lỗi sảy ra hãy báo cho admin để được chỉnh sửa");
            return View(account);
        }

        // POST: Cập nhật thông tin
        [HttpPost]
        public ActionResult Profile(Account tk)
        {
            var accountID = (int?)(Session["AccountID"]);
            if (accountID == null) return RedirectToAction("Login", "Account");
            var account = db.Accounts.Find(accountID);
            if(account != null)
            {
                account.HoTen = tk.HoTen;
                account.Email = tk.Email;
                account.SoDienThoai = tk.SoDienThoai;
                account.DiaChi = tk.DiaChi;
                db.SaveChanges();
                Session["Hoten"] = account.HoTen;
                ViewBag.Success = "Cập nhật thông tin thành công";
            }    
            // QUAN TRỌNG: Trả về account từ DB
            return View(account);
        }

        // GET: Đổi mật khẩu
        public ActionResult ChangePassword()
        {
            var accountID = (int?)Session["AccountID"];
            if (accountID == null) return RedirectToAction("Login", "Account");
            return View();
        }

        // POST: Đổi mật khẩu
        [HttpPost]
        public ActionResult ChangePassword(string MatKhauCu, string MatKhauMoi, string XacNhanMatKhau)
        {
            var accountID = (int?)Session["AccountID"];
            if (accountID == null) return RedirectToAction("Login", "Account");
            var account = db.Accounts.Find(accountID);
            if(account.MatKhau != MatKhauCu)
            {
                ViewBag.Error = "Mật khẩu cũ không đúng";
                return View();
            }    
            if(MatKhauMoi != XacNhanMatKhau)
            {
                ViewBag.Error = "Mật khẩu mới không khớp!";
                return View();
            }
            account.MatKhau = MatKhauMoi;
            db.SaveChanges();
            ViewBag.Success = "Đổi mật khẩu thành công!";
            return View();
        }
    }
}