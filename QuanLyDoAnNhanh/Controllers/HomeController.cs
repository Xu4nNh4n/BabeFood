using QuanLyDoAnNhanh.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyDoAnNhanh.Controllers
{
    public class HomeController : Controller
    {
        QuanLyDBContext db = new QuanLyDBContext();
        // GET: Home
        public ActionResult Index()
        {
            List<SanPham> sanPhams = db.SanPhams.Where(item => item.DanhMuc.TenDanhMuc!= "Combo")
                                .OrderBy(x => Guid.NewGuid())
                                .Take(6)
                                .ToList();
            ViewBag.Combo = db.SanPhams.Where(item => item.DanhMuc.TenDanhMuc == "Combo")
                                .OrderBy(x => Guid.NewGuid())
                                .Take(4)
                                .ToList();

            return View(sanPhams);
        }
    }
}