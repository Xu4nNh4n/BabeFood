using QuanLyDoAnNhanh.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyDoAnNhanh.Areas.Admin.Controllers
{
    public class AdminCategoriesController : Controller
    {
        public int? GetAccountID()
        {
            return (int?)Session["AccountID"];
        }
        QuanLyDBContext db = new QuanLyDBContext();
        // GET: Admin/Categories
        public ActionResult Index(string search, int page = 1)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            // Lấy danh sách danh mục
            var query = db.DanhMucs.AsQueryable();

            // Tìm kiếm
            if (!string.IsNullOrEmpty(search))
            {
                search = search.Trim();
                query = query.Where(dm => dm.TenDanhMuc.Contains(search));
            }

            // Phân trang
            int pageSize = 10;
            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            // Đảm bảo page hợp lệ
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var danhmucs = query
                .OrderBy(dm => dm.DanhMucID)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Truyền thông tin phân trang qua ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalItems = totalItems;
            ViewBag.SearchQuery = search;

            return View(danhmucs);
        }
        public ActionResult Create()
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }
            return View();
        }
        [HttpPost]
        public ActionResult Create(DanhMuc danhmuc)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }
            if (ModelState.IsValid)
            {
                db.DanhMucs.Add(danhmuc);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(danhmuc);
        }
        public ActionResult Delete(int id)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }
            DanhMuc danhmuc = db.DanhMucs.Where(item => item.DanhMucID == id).FirstOrDefault();
            return View(danhmuc);
        }
        [HttpPost]
        public ActionResult Delete(int id, DanhMuc dmc)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }
            DanhMuc dm = db.DanhMucs.Where(item => item.DanhMucID == id).FirstOrDefault();
            db.DanhMucs.Remove(dm);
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
            DanhMuc danhmuc = db.DanhMucs.Find(id);
            if (danhmuc == null) return HttpNotFound();
            return View(danhmuc);
        }

        [HttpPost]
        public ActionResult Edit(DanhMuc danhmuc)
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }
            if (ModelState.IsValid)
            {
                var dm = db.DanhMucs.Find(danhmuc.DanhMucID);
                if (dm != null)
                {
                    dm.TenDanhMuc = danhmuc.TenDanhMuc;
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
            }
            return View(danhmuc);
        }
    }
}