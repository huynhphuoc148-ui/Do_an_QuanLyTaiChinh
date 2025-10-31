using System.Data.Entity;
using DAL.Entities;

namespace DAL
{
    public class QLTaiChinhContext : DbContext
    {
        public QLTaiChinhContext() : base("name=QLTCConnectionString") { }

        public DbSet<User> Users { get; set; }
        public DbSet<FinanceInfo> FinanceInfos { get; set; }
        public DbSet<Budget> Budgets { get; set; }
        public DbSet<LoaiChiTieu> LoaiChiTieus { get; set; }
        public DbSet<ChiTieu> ChiTieu { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ChiTieu>().ToTable("ChiTieu");
            modelBuilder.Entity<LoaiChiTieu>().ToTable("LoaiChiTieu");
            base.OnModelCreating(modelBuilder);
        }

    }
}
