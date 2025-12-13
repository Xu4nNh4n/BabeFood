using QuanLyDoAnNhanh.Models;
using QuanLyDoAnNhanh.Helpers;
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
        public ActionResult Index(string search, int page = 1)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            // Lấy danh sách tài khoản
            var query = db.Accounts.AsQueryable();

            // Tìm kiếm
            if (!string.IsNullOrEmpty(search))
            {
                search = search.Trim();
                query = query.Where(acc => acc.HoTen.Contains(search) ||
                                          acc.Email.Contains(search) ||
                                          acc.TenDangNhap.Contains(search) ||
                                          (acc.SoDienThoai != null && acc.SoDienThoai.Contains(search)));
            }

            // Sắp xếp và phân trang
            int pageSize = 10;
            var orderedQuery = query.OrderByDescending(x => x.AccountID);
            int totalItems = orderedQuery.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            // Đảm bảo page hợp lệ
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var accounts = orderedQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Truyền thông tin phân trang qua ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalItems = totalItems;
            ViewBag.SearchQuery = search;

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

            // Hash mật khẩu trước khi lưu
            account.MatKhau = PasswordHelper.HashPassword(account.MatKhau);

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

                try
                {
                    // Xóa tất cả giỏ hàng của tài khoản này
                    var gioHangs = db.GioHangs.Where(x => x.AccountID == id).ToList();
                    foreach (var gioHang in gioHangs)
                    {
                        // Xóa chi tiết giỏ hàng trước
                        var chiTiets = db.GioHangChiTiets.Where(x => x.GioHangID == gioHang.GioHangID).ToList();
                        db.GioHangChiTiets.RemoveRange(chiTiets);
                        
                        // Xóa giỏ hàng
                        db.GioHangs.Remove(gioHang);
                    }

                    // Xóa tất cả đơn hàng của tài khoản này (nếu có)
                    var donHangs = db.DonHangs.Where(x => x.AccountID == id).ToList();
                    foreach (var donHang in donHangs)
                    {
                        // Xóa chi tiết đơn hàng trước
                        var chiTiets = db.DonHangChiTiets.Where(x => x.DonHangID == donHang.DonHangID).ToList();
                        db.DonHangChiTiets.RemoveRange(chiTiets);
                        
                        // Xóa đơn hàng
                        db.DonHangs.Remove(donHang);
                    }

                    // Cuối cùng xóa tài khoản
                    db.Accounts.Remove(account);
                    db.SaveChanges();
                    
                    TempData["Success"] = "Xóa tài khoản thành công!";
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Lỗi khi xóa tài khoản: " + ex.Message;
                }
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
            
            try
            {
                // Hash mật khẩu mới
                string hashedPassword = PasswordHelper.HashPassword(MatKhauMoi);
                
                // Chỉ update MatKhau field, không validate các field khác
                account.MatKhau = hashedPassword;
                db.Entry(account).Property(x => x.MatKhau).IsModified = true;
                db.Configuration.ValidateOnSaveEnabled = false; // Tắt validation
                db.SaveChanges();
                db.Configuration.ValidateOnSaveEnabled = true; // Bật lại validation
                
                ViewBag.Success = "Đổi mật khẩu thành công!";
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Lỗi: " + ex.Message;
            }
            
            return View();
        }
    }
}