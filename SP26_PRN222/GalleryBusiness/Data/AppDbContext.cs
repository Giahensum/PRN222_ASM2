using Microsoft.EntityFrameworkCore;
using GalleryBusiness.Models;

namespace GalleryBusiness.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<BorrowRecord> BorrowRecords { get; set; }
        public DbSet<Session> Sessions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Email không được trùng
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // ISBN không được trùng
            modelBuilder.Entity<Book>()
                .HasIndex(b => b.ISBN)
                .IsUnique();

            // Seed data – tài khoản mặc định
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    ID = 1,
                    FullName = "Admin FPT",
                    Email = "admin@fpt.edu.vn",
                    Password = "Admin@123",
                    Role = "Admin",
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new User
                {
                    ID = 2,
                    FullName = "Nguyễn Văn A",
                    Email = "student@fpt.edu.vn",
                    Password = "Student@123",
                    Role = "Student",
                    CreatedAt = new DateTime(2024, 1, 1)
                }
            );

            // Seed data – sách mẫu
            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    ID = 1,
                    Title = "Lập trình C# cơ bản",
                    Author = "Nguyễn Quốc Trị",
                    Category = "Công nghệ",
                    ISBN = "978-604-000-01",
                    Quantity = 5,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new Book
                {
                    ID = 2,
                    Title = "Clean Code",
                    Author = "Robert C. Martin",
                    Category = "Công nghệ",
                    ISBN = "978-013-235-08",
                    Quantity = 3,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new Book
                {
                    ID = 3,
                    Title = "Nhà Giả Kim",
                    Author = "Paulo Coelho",
                    Category = "Văn học",
                    ISBN = "978-604-000-03",
                    Quantity = 7,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new Book
                {
                    ID = 4,
                    Title = "Đắc Nhân Tâm",
                    Author = "Dale Carnegie",
                    Category = "Kỹ năng sống",
                    ISBN = "978-604-000-04",
                    Quantity = 4,
                    CreatedAt = new DateTime(2024, 1, 1)
                }
            );
        }
    }
}