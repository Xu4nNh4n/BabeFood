using QuanLyDoAnNhanh.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyDoAnNhanh.Areas.Admin.Controllers
{
    public class AdminProductsController : Controller
    {
        public int? GetAccountID()
        {
            return (int?)Session["AccountID"];
        }
        QuanLyDBContext db = new QuanLyDBContext();
        // GET: Admin/AdminProducts
        public ActionResult Index(string search, int page = 1)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            // Lấy danh sách sản phẩm
            var query = db.SanPhams.Include("DanhMuc").AsQueryable();

            // Tìm kiếm
            if (!string.IsNullOrEmpty(search))
            {
                search = search.Trim();
                query = query.Where(sp => sp.TenSanPham.Contains(search) || 
                                          sp.MoTa.Contains(search) ||
                                          sp.DanhMuc.TenDanhMuc.Contains(search));
            }

            // Phân trang
            int pageSize = 10;
            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            // Đảm bảo page hợp lệ
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var sanphams = query
                .OrderBy(sp => sp.SanPhamID)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Truyền thông tin phân trang qua ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalItems = totalItems;
            ViewBag.SearchQuery = search;

            return View(sanphams);
        }
        public ActionResult Profile(int id)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }
            SanPham sanpham = db.SanPhams.Where(item => item.SanPhamID == id).FirstOrDefault();
            if (sanpham == null) return HttpNotFound();
            return View(sanpham);
        }
        public ActionResult Create()
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }
            ViewBag.DanhMuc = db.DanhMucs.ToList();
            return View();
        }
        [HttpPost]
        public ActionResult Create(SanPham sanpham, HttpPostedFileBase imageFile, string imageUrl)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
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

                return RedirectToAction("Index");
            }

            // Nếu ModelState không hợp lệ
            ViewBag.DanhMuc = db.DanhMucs.ToList();
            return View(sanpham);
        }
        public ActionResult Delete(int id)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }
            SanPham sanpham = db.SanPhams.Where(item => item.SanPhamID == id).FirstOrDefault();
            if (sanpham == null)
                return HttpNotFound();
            return View(sanpham);
        }
        [HttpPost]
        public ActionResult Delete(int id, SanPham spp)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }
            SanPham sp = db.SanPhams.Where(item => item.SanPhamID == id).FirstOrDefault();
            db.SanPhams.Remove(sp);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult Edit(int id)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }
            SanPham sanpham = db.SanPhams.Find(id);
            if (sanpham == null) return HttpNotFound();
            ViewBag.DanhMuc = db.DanhMucs.ToList();
            return View(sanpham);
        }
        [HttpPost]
        public ActionResult Edit(SanPham sanpham, HttpPostedFileBase imageFile, string imageUrl)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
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

                    // Xử lý ảnh: ưu tiên file nếu có, không thì link, không có gì thì giữ nguyên ảnh cũ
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
                    // Nếu không có file mới và không có URL mới, giữ nguyên ảnh hiện tại (sp.HinhAnh)

                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
            }
            ViewBag.DanhMuc = db.DanhMucs.ToList();
            return View(sanpham);
        }

    }
}