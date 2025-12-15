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
        public ActionResult Index(string sortOrder, int page = 1, int pageSize = 9)
        {
            ViewBag.DanhMuc = db.DanhMucs.ToList();
            return View();
        }
        public ActionResult Detail(int id)
        {
            SanPham sp = db.SanPhams.Where(row => row.SanPhamID == id).First();
            return View(sp);
        }
    }
}