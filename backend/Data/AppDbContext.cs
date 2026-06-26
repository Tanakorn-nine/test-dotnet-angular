using Microsoft.EntityFrameworkCore;
using backend.Models;

namespace backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<TestItem> Testdot { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // เชื่อมเข้าตาราง testdot และคอลัมน์ที่เป็นตัวพิมพ์เล็กทั้งหมดบน Supabase
            modelBuilder.Entity<TestItem>().ToTable("testdot");
            modelBuilder.Entity<TestItem>().Property(p => p.Id).HasColumnName("id");
            modelBuilder.Entity<TestItem>().Property(p => p.Title).HasColumnName("title");
        }
    }
}