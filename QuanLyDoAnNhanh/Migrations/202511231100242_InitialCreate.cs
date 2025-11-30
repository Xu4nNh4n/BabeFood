namespace QuanLyDoAnNhanh.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Accounts",
                c => new
                    {
                        AccountID = c.Int(nullable: false, identity: true),
                        HoTen = c.String(),
                        SoDienThoai = c.String(),
                        DiaChi = c.String(),
                        TenDangNhap = c.String(),
                        MatKhau = c.String(),
                        Email = c.String(),
                        VaiTro = c.String(),
                    })
                .PrimaryKey(t => t.AccountID);
            
            CreateTable(
                "dbo.DonHangs",
                c => new
                    {
                        DonHangID = c.Int(nullable: false, identity: true),
                        NgayDat = c.DateTime(nullable: false),
                        TongTien = c.Decimal(nullable: false, precision: 18, scale: 2),
                        DiaChiGiao = c.String(),
                        AccountID = c.Int(nullable: false),
                        PhuongThucThanhToanID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.DonHangID)
                .ForeignKey("dbo.Accounts", t => t.AccountID, cascadeDelete: true)
                .ForeignKey("dbo.PhuongThucThanhToans", t => t.PhuongThucThanhToanID, cascadeDelete: true)
                .Index(t => t.AccountID)
                .Index(t => t.PhuongThucThanhToanID);
            
            CreateTable(
                "dbo.DonHangChiTiets",
                c => new
                    {
                        DonHangChiTietID = c.Int(nullable: false, identity: true),
                        DonHangID = c.Int(nullable: false),
                        SanPhamID = c.Int(nullable: false),
                        SoLuong = c.Int(nullable: false),
                        DonGia = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ThanhTien = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.DonHangChiTietID)
                .ForeignKey("dbo.DonHangs", t => t.DonHangID, cascadeDelete: true)
                .ForeignKey("dbo.SanPhams", t => t.SanPhamID, cascadeDelete: true)
                .Index(t => t.DonHangID)
                .Index(t => t.SanPhamID);
            
            CreateTable(
                "dbo.SanPhams",
                c => new
                    {
                        SanPhamID = c.Int(nullable: false, identity: true),
                        TenSanPham = c.String(),
                        DonGia = c.Decimal(precision: 18, scale: 2),
                        MoTa = c.String(),
                        HinhAnh = c.String(),
                        DanhMucID = c.Int(),
                    })
                .PrimaryKey(t => t.SanPhamID)
                .ForeignKey("dbo.DanhMucs", t => t.DanhMucID)
                .Index(t => t.DanhMucID);
            
            CreateTable(
                "dbo.DanhMucs",
                c => new
                    {
                        DanhMucID = c.Int(nullable: false, identity: true),
                        TenDanhMuc = c.String(),
                    })
                .PrimaryKey(t => t.DanhMucID);
            
            CreateTable(
                "dbo.PhuongThucThanhToans",
                c => new
                    {
                        PhuongThucThanhToanID = c.Int(nullable: false, identity: true),
                        TenPhuongThuc = c.String(),
                    })
                .PrimaryKey(t => t.PhuongThucThanhToanID);
            
            CreateTable(
                "dbo.GioHangChiTiets",
                c => new
                    {
                        GioHangChiTietID = c.Int(nullable: false, identity: true),
                        GioHangID = c.Int(nullable: false),
                        SanPhamID = c.Int(nullable: false),
                        SoLuong = c.Int(nullable: false),
                        DonGia = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.GioHangChiTietID)
                .ForeignKey("dbo.GioHangs", t => t.GioHangID, cascadeDelete: true)
                .ForeignKey("dbo.SanPhams", t => t.SanPhamID, cascadeDelete: true)
                .Index(t => t.GioHangID)
                .Index(t => t.SanPhamID);
            
            CreateTable(
                "dbo.GioHangs",
                c => new
                    {
                        GioHangID = c.Int(nullable: false, identity: true),
                        AccountID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.GioHangID)
                .ForeignKey("dbo.Accounts", t => t.AccountID, cascadeDelete: true)
                .Index(t => t.AccountID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.GioHangChiTiets", "SanPhamID", "dbo.SanPhams");
            DropForeignKey("dbo.GioHangs", "AccountID", "dbo.Accounts");
            DropForeignKey("dbo.GioHangChiTiets", "GioHangID", "dbo.GioHangs");
            DropForeignKey("dbo.DonHangs", "PhuongThucThanhToanID", "dbo.PhuongThucThanhToans");
            DropForeignKey("dbo.DonHangs", "AccountID", "dbo.Accounts");
            DropForeignKey("dbo.DonHangChiTiets", "SanPhamID", "dbo.SanPhams");
            DropForeignKey("dbo.SanPhams", "DanhMucID", "dbo.DanhMucs");
            DropForeignKey("dbo.DonHangChiTiets", "DonHangID", "dbo.DonHangs");
            DropIndex("dbo.GioHangs", new[] { "AccountID" });
            DropIndex("dbo.GioHangChiTiets", new[] { "SanPhamID" });
            DropIndex("dbo.GioHangChiTiets", new[] { "GioHangID" });
            DropIndex("dbo.SanPhams", new[] { "DanhMucID" });
            DropIndex("dbo.DonHangChiTiets", new[] { "SanPhamID" });
            DropIndex("dbo.DonHangChiTiets", new[] { "DonHangID" });
            DropIndex("dbo.DonHangs", new[] { "PhuongThucThanhToanID" });
            DropIndex("dbo.DonHangs", new[] { "AccountID" });
            DropTable("dbo.GioHangs");
            DropTable("dbo.GioHangChiTiets");
            DropTable("dbo.PhuongThucThanhToans");
            DropTable("dbo.DanhMucs");
            DropTable("dbo.SanPhams");
            DropTable("dbo.DonHangChiTiets");
            DropTable("dbo.DonHangs");
            DropTable("dbo.Accounts");
        }
    }
}
