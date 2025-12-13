namespace QuanLyDoAnNhanh.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddValidationToAccount : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.SanPhams", "DanhMucID", "dbo.DanhMucs");
            DropIndex("dbo.SanPhams", new[] { "DanhMucID" });
            AlterColumn("dbo.Accounts", "HoTen", c => c.String(nullable: false));
            AlterColumn("dbo.Accounts", "DiaChi", c => c.String(nullable: false));
            AlterColumn("dbo.Accounts", "TenDangNhap", c => c.String(nullable: false));
            AlterColumn("dbo.Accounts", "MatKhau", c => c.String(nullable: false));
            AlterColumn("dbo.Accounts", "Email", c => c.String(nullable: false));
            AlterColumn("dbo.Accounts", "VaiTro", c => c.String(nullable: false));
            AlterColumn("dbo.SanPhams", "TenSanPham", c => c.String(nullable: false));
            AlterColumn("dbo.SanPhams", "DonGia", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.SanPhams", "DanhMucID", c => c.Int(nullable: false));
            AlterColumn("dbo.DanhMucs", "TenDanhMuc", c => c.String(nullable: false));
            CreateIndex("dbo.SanPhams", "DanhMucID");
            AddForeignKey("dbo.SanPhams", "DanhMucID", "dbo.DanhMucs", "DanhMucID", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.SanPhams", "DanhMucID", "dbo.DanhMucs");
            DropIndex("dbo.SanPhams", new[] { "DanhMucID" });
            AlterColumn("dbo.DanhMucs", "TenDanhMuc", c => c.String());
            AlterColumn("dbo.SanPhams", "DanhMucID", c => c.Int());
            AlterColumn("dbo.SanPhams", "DonGia", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.SanPhams", "TenSanPham", c => c.String());
            AlterColumn("dbo.Accounts", "VaiTro", c => c.String());
            AlterColumn("dbo.Accounts", "Email", c => c.String());
            AlterColumn("dbo.Accounts", "MatKhau", c => c.String());
            AlterColumn("dbo.Accounts", "TenDangNhap", c => c.String());
            AlterColumn("dbo.Accounts", "DiaChi", c => c.String());
            AlterColumn("dbo.Accounts", "HoTen", c => c.String());
            CreateIndex("dbo.SanPhams", "DanhMucID");
            AddForeignKey("dbo.SanPhams", "DanhMucID", "dbo.DanhMucs", "DanhMucID");
        }
    }
}
