using QuanLyDoAnNhanh.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyDoAnNhanh.Areas.Admin.Controllers
{
    public class AdminAccountsController : Controller
    {
        public int? GetAccountID()
        {
            return (int?)Session["AccountID"];
        }
        QuanLyDBContext db = new QuanLyDBContext();
        // GET: Admin/AdminAccounts
        public ActionResult Index()
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });

            }

            var accounts = db.Accounts.OrderByDescending(x => x.AccountID).ToList();
            return View(accounts);
        }

        public ActionResult Create()
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            return View(new Account());
        }

        // POST: Tạo tài khoản mới
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Account account, string XacNhanMK)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            if (account == null)
            {
                ViewBag.Error = "Dữ liệu không hợp lệ";
                return View(account);
            }

            // Kiểm tra tên đăng nhập
            var existUsername = db.Accounts.Any(x => x.TenDangNhap == account.TenDangNhap);
            if (existUsername)
            {
                ViewBag.Error = "Tên đăng nhập đã tồn tại";
                return View(account);
            }

            // Kiểm tra email
            var existEmail = db.Accounts.Any(x => x.Email == account.Email);
            if (existEmail)
            {
                ViewBag.Error = "Email đã được sử dụng";
                return View(account);
            }

            // Kiểm tra mật khẩu
            if (account.MatKhau != XacNhanMK)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp";
                return View(account);
            }

            // Đặt vai trò mặc định nếu không có
            if (string.IsNullOrEmpty(account.VaiTro))
            {
                account.VaiTro = "Customer";
            }

            db.Accounts.Add(account);
            db.SaveChanges();

            TempData["Success"] = "Tạo tài khoản thành công!";
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            var account = db.Accounts.Find(id);
            if (account == null)
            {
                return HttpNotFound();
            }

            return View(account);
        }

        // POST: Sửa tài khoản
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Account account)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            if (ModelState.IsValid)
            {
                var existingAccount = db.Accounts.Find(account.AccountID);
                if (existingAccount != null)
                {
                    existingAccount.HoTen = account.HoTen;
                    existingAccount.Email = account.Email;
                    existingAccount.SoDienThoai = account.SoDienThoai;
                    existingAccount.DiaChi = account.DiaChi;
                    existingAccount.VaiTro = account.VaiTro;

                    db.SaveChanges();
                    TempData["Success"] = "Cập nhật tài khoản thành công!";
                    return RedirectToAction("Index");
                }
            }

            return View(account);
        }

        // GET: Xóa tài khoản
        public ActionResult Delete(int id)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            var account = db.Accounts.Find(id);
            if (account == null)
            {
                return HttpNotFound();
            }

            return View(account);
        }

        // POST: Xóa tài khoản
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            var account = db.Accounts.Find(id);
            if (account != null)
            {
                // Kiểm tra không cho xóa tài khoản admin đang đăng nhập
                if (account.AccountID == AccountID)
                {
                    TempData["Error"] = "Không thể xóa tài khoản đang đăng nhập!";
                    return RedirectToAction("Index");
                }

                db.Accounts.Remove(account);
                db.SaveChanges();
                TempData["Success"] = "Xóa tài khoản thành công!";
            }

            return RedirectToAction("Index");
        }

        // POST: Thay đổi vai trò
        [HttpPost]
        public ActionResult ChangeRole(int id, string role)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return Json(new { success = false, message = "Không có quyền" });
            }

            var account = db.Accounts.Find(id);
            if (account != null)
            {
                // Không cho đổi role của chính mình
                if (account.AccountID == AccountID)
                {
                    return Json(new { success = false, message = "Không thể thay đổi vai trò của chính mình!" });
                }

                account.VaiTro = role;
                db.SaveChanges();
                return Json(new { success = true, message = "Đã thay đổi vai trò thành công!" });
            }

            return Json(new { success = false, message = "Không tìm thấy tài khoản" });
        }

        // GET: Xem chi tiết tài khoản
        public ActionResult Details(int id)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            var account = db.Accounts.Find(id);
            if (account == null)
            {
                return HttpNotFound();
            }

            // Lấy thống kê đơn hàng của user này
            ViewBag.TongDonHang = db.DonHangs.Count(x => x.AccountID == id);
            ViewBag.TongChiTieu = db.DonHangs
                .Where(x => x.AccountID == id && x.TrangThai == "Đã giao")
                .Sum(x => (decimal?)x.TongTien) ?? 0;

            return View(account);
        }
        public ActionResult ChangePassword()
        {
            var accountID = (int?)Session["AccountID"];
            if (accountID == null) return RedirectToAction("Login", "Account", new { area = "" });

            return View();
        }

        // POST: Đổi mật khẩu
        [HttpPost]
        public ActionResult ChangePassword(string MatKhauCu, string MatKhauMoi, string XacNhanMatKhau)
        {
            var accountID = (int?)Session["AccountID"];
            if (accountID == null) return RedirectToAction("Login", "Account", new { area = "" });

            var account = db.Accounts.Find(accountID);
            if (account.MatKhau != MatKhauCu)
            {
                ViewBag.Error = "Mật khẩu cũ không đúng";
                return View();
            }
            if (MatKhauMoi != XacNhanMatKhau)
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