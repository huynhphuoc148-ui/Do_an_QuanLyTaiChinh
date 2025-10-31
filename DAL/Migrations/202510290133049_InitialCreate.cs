namespace DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Budgets",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TenKhoan = c.String(),
                        LoaiKhoan = c.String(),
                        SoTien = c.Decimal(nullable: false, precision: 18, scale: 2),
                        NgayChi = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.ChiTieux",
                c => new
                    {
                        MaChi = c.Int(nullable: false, identity: true),
                        MaLoai = c.Int(nullable: false),
                        SoTien = c.Decimal(nullable: false, precision: 18, scale: 2),
                        NgayChi = c.DateTime(nullable: false),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.MaChi)
                .ForeignKey("dbo.LoaiChiTieux", t => t.MaLoai, cascadeDelete: true)
                .Index(t => t.MaLoai);
            
            CreateTable(
                "dbo.LoaiChiTieux",
                c => new
                    {
                        MaLoai = c.Int(nullable: false, identity: true),
                        TenLoai = c.String(),
                    })
                .PrimaryKey(t => t.MaLoai);
            
            CreateTable(
                "dbo.FinanceInfoes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserName = c.String(),
                        Balance = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Income = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Expense = c.Decimal(nullable: false, precision: 18, scale: 2),
                        LastUpdate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Transactions",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SoTien = c.Decimal(nullable: false, precision: 18, scale: 2),
                        MoTa = c.String(),
                        NgayGiaoDich = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Username = c.String(),
                        Phone = c.String(),
                        Password = c.String(),
                        Name = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ChiTieux", "MaLoai", "dbo.LoaiChiTieux");
            DropIndex("dbo.ChiTieux", new[] { "MaLoai" });
            DropTable("dbo.Users");
            DropTable("dbo.Transactions");
            DropTable("dbo.FinanceInfoes");
            DropTable("dbo.LoaiChiTieux");
            DropTable("dbo.ChiTieux");
            DropTable("dbo.Budgets");
        }
    }
}
