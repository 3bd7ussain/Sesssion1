using Microsoft.EntityFrameworkCore;
using Sesssion1.Models;

namespace Sesssion1.Data

{
    public class ApplicationDbContext: DbContext
    {
        public DbSet<Category> Categories { get; set; }
        protected override  void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.UseSqlServer("Server=.;Database=MyFirstDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Cate1", Description= "this is category 1" },
                new Category { Id = 2, Name = "Cate2", Description = "this is category 2" },
                new Category { Id = 3, Name = "Cate3", Description = "this is category 3" }
                );
        }
    }
}
