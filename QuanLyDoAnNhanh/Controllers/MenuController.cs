using QuanLyDoAnNhanh.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
namespace QuanLyDoAnNhanh.Controllers
{
    public class MenuController : Controller
    {
        QuanLyDBContext db = new QuanLyDBContext();
        // GET: Menu
        public ActionResult Index(string sortOrder)
        {
            var allSP = db.SanPhams.Include("DanhMuc").ToList();
            ViewBag.CurrentID = null;
            switch(sortOrder)
            {
                case "name-asc":
                    allSP = allSP.OrderBy(p => p.TenSanPham).ToList();
                    break;
                case "name-desc":
                    allSP = allSP.OrderByDescending(p => p.TenSanPham).ToList();
                    break;
                case "price-asc":
                    allSP = allSP.OrderBy(p => p.DonGia).ToList();
                    break;
                case "price-desc":
                    allSP = allSP.OrderByDescending(p => p.DonGia).ToList();
                    break;

                default:
                    allSP = allSP.OrderBy(p => p.SanPhamID).ToList();
                    break;
                
            }
            ViewBag.CurrentSort = sortOrder;
            ViewBag.DanhMuc = db.DanhMucs.ToList();
            return View(allSP);
        }
        public ActionResult Detail(int id)
        {
            SanPham sp = db.SanPhams.Where(row => row.SanPhamID == id).First();
            return View(sp);
        }
        public ActionResult Category(int id, string sortOrder)
        {
            var category = db.DanhMucs.FirstOrDefault(row => row.DanhMucID == id);

            if (category == null)
            {
                return HttpNotFound();
            }

            var allSP = db.SanPhams.Include("DanhMuc").ToList();
            var products = allSP.Where(row => row.DanhMucID == id).ToList();

            switch (sortOrder)
            {
                case "name-asc":
                    products = products.OrderBy(p => p.TenSanPham).ToList();
                    break;
                case "name-desc":
                    products = products.OrderByDescending(p => p.TenSanPham).ToList();
                    break;
                case "price-asc":
                    products = products.OrderBy(p => p.DonGia).ToList();
                    break;
                case "price-desc":
                    products = products.OrderByDescending(p => p.DonGia).ToList();
                    break;
                default:
                    products = products.OrderBy(p => p.SanPhamID).ToList();
                    break;
            }
            ViewBag.CurrentID = id;
            ViewBag.CurrentSort = sortOrder;
            ViewBag.DanhMuc = db.DanhMucs.ToList();

            return View("Index", products);
        }
    }
}