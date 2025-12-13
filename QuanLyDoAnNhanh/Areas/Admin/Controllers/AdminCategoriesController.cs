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
        public ActionResult Index()
        {
            var AccountID = GetAccountID();
            if (AccountID == null || (string)Session["VaiTro"] != "Admin")
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }
            List<DanhMuc> danhmucs = db.DanhMucs.ToList();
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