namespace QuanLyDoAnNhanh.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FixResetTokenFK : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ResetPasswordTokens",
                c => new
                {
                    ResetId = c.Int(nullable: false, identity: true),
                    AccountID = c.Int(nullable: false),
                    OTP = c.String(),
                    ExpireAt = c.DateTime(nullable: false),
                })
                .PrimaryKey(t => t.ResetId)
                .ForeignKey("dbo.Accounts", t => t.AccountID, cascadeDelete: true)
                .Index(t => t.AccountID);
        }

        public override void Down()
        {
            DropForeignKey("dbo.ResetPasswordTokens", "AccountID", "dbo.Accounts");
            DropIndex("dbo.ResetPasswordTokens", new[] { "AccountID" });
            DropTable("dbo.ResetPasswordTokens");
        }
    }
}
