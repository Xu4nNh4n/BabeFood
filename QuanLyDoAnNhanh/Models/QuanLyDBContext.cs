using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
namespace QuanLyDoAnNhanh.Models
{
    public class QuanLyDBContext : DbContext
    {
        public QuanLyDBContext() : base("MyConnectionString") 
        {
            // Tắt automatic model compatibility check
            Database.SetInitializer<QuanLyDBContext>(null);
        }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<DanhMuc> DanhMucs { get; set; }
        public DbSet<SanPham> SanPhams { get; set; }

        public DbSet<GioHang> GioHangs { get; set; }
        public DbSet<GioHangChiTiet> GioHangChiTiets { get; set; }

        public DbSet<DonHang> DonHangs { get; set; }
        public DbSet<DonHangChiTiet> DonHangChiTiets { get; set; }

        public DbSet<PhuongThucThanhToan> PhuongThucThanhToans { get; set; }
        public DbSet<ResetPasswordToken> ResetPasswordTokens { get; set; }
    }
}