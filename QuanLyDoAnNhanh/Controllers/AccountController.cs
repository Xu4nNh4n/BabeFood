using QuanLyDoAnNhanh.Models;
using QuanLyDoAnNhanh.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web;
using System.Web.Mvc;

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
            var account = db.Accounts.FirstOrDefault(a => a.TenDangNhap == TenDangNhap);
            
            // Kiểm tra tên đăng nhập và xác thực mật khẩu bằng hash
            if (account != null && PasswordHelper.VerifyPassword(MatKhau, account.MatKhau))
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
                    return RedirectToAction("AdminHome", "Admin");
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
            if (tk == null)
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
            if (KiemTraEmail == true)
            {
                ViewBag.Error = "Email đã được sử dụng";
                return View(tk);
            }
            if (tk.MatKhau != XacNhanMK)
            {
                ViewBag.Error = "Mật khẩu và xác nhận mật khẩu không khớp";
                return View(tk);
            }
            
            // Hash mật khẩu trước khi lưu
            tk.MatKhau = PasswordHelper.HashPassword(tk.MatKhau);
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
            if (accountID == null) return RedirectToAction("Login", "Account");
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
            if (account != null)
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
            
            // Xác thực mật khẩu cũ bằng hash
            if (!PasswordHelper.VerifyPassword(MatKhauCu, account.MatKhau))
            {
                ViewBag.Error = "Mật khẩu cũ không đúng";
                return View();
            }
            if (MatKhauMoi != XacNhanMatKhau)
            {
                ViewBag.Error = "Mật khẩu mới không khớp!";
                return View();
            }
            
            // Hash mật khẩu mới trước khi lưu
            account.MatKhau = PasswordHelper.HashPassword(MatKhauMoi);
            db.SaveChanges();
            ViewBag.Success = "Đổi mật khẩu thành công!";
            return View();
        }
        [HttpGet]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ForgotPassword(string Email)
        {
            var user = db.Accounts.FirstOrDefault(x => x.Email == Email);

            if (user == null)
            {
                ViewBag.Error = "Email không tồn tại!";
                return View();
            }

            string otp = new Random().Next(100000, 999999).ToString();

            ResetPasswordToken token = new ResetPasswordToken
            {
                AccountID = user.AccountID,
                OTP = otp,
                ExpireAt = DateTime.Now.AddMinutes(5)
            };

            db.ResetPasswordTokens.Add(token);
            db.SaveChanges();

            SendMail(Email, "Mã khôi phục mật khẩu", $"Mã OTP của bạn là: {otp}");

            Session["Email"] = Email;

            return RedirectToAction("VerifyOTP");
        }
        public void SendMail(string to, string subject, string body)
        {

            var fromAddress = new MailAddress("xu4nnh4nnnn@gmail.com", "BabeFood");
            var toAddress = new MailAddress(to);

            var smtp = new SmtpClient
            {
                Host = "smtp.gmail.com",
                Port = 587,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(
                    "xu4nnh4nnnn@gmail.com",
                    "jfdtzrtakxyshrkv"   // app password
                )
            };

            using (var message = new MailMessage(fromAddress, toAddress)
            {
                Subject = subject,
                Body = body,
                SubjectEncoding = Encoding.UTF8,
                BodyEncoding = Encoding.UTF8
            })
            {
                smtp.Send(message);
            }
        }
        [HttpGet]
        public ActionResult VerifyOTP()
        {
            return View();
        }

        [HttpPost]
        public ActionResult VerifyOTP(string OTP)
        {
            string email = Session["Email"] as string;
            var user = db.Accounts.FirstOrDefault(x => x.Email == email);

            var token = db.ResetPasswordTokens
                          .Where(t => t.AccountID == user.AccountID && t.OTP == OTP)
                          .OrderByDescending(t => t.ExpireAt)
                          .FirstOrDefault();

            if (token == null || token.ExpireAt < DateTime.Now)
            {
                ViewBag.Error = "Mã OTP không đúng hoặc đã hết hạn!";
                return View();
            }

            Session["UserID"] = user.AccountID;
            return RedirectToAction("ResetPassword");
        }
        [HttpGet]
        public ActionResult ResetPassword()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ResetPassword(string Password)
        {
            int userId = (int)Session["UserID"];
            var user = db.Accounts.Find(userId);

            // Hash mật khẩu mới trước khi lưu
            user.MatKhau = PasswordHelper.HashPassword(Password);
            db.SaveChanges();

            return RedirectToAction("Login");
        }
    }
    }