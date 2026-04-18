using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuanLyChiTieuCaNhan.Models;

namespace QuanLyChiTieuCaNhan.Data
{
    public class QuanLyChiTieuCaNhanContext : DbContext
    {
        public DbSet<Notification> Notification { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Ăn uống", KieuCategory = "Chi" },
                new Category { CategoryId = 2, CategoryName = "Đi lại", KieuCategory = "Chi" },
                new Category { CategoryId = 3, CategoryName = "Giải trí", KieuCategory = "Chi" },
                new Category { CategoryId = 4, CategoryName = "Lương", KieuCategory = "Thu" },
                 new Category { CategoryId = 5, CategoryName = "Mua sắm", KieuCategory = "Chi" }
            );
        }
        public QuanLyChiTieuCaNhanContext (DbContextOptions<QuanLyChiTieuCaNhanContext> options)
            : base(options)
        {
        }

        public DbSet<QuanLyChiTieuCaNhan.Models.Category> Category { get; set; } = default!;
        public DbSet<QuanLyChiTieuCaNhan.Models.Transaction> Transaction { get; set; } = default!;
        public DbSet<Budget> Budget { get; set; }
    }
}
