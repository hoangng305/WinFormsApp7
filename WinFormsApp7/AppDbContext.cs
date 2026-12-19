using Microsoft.EntityFrameworkCore;

namespace WinFormsApp7
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Sửa lại Server nếu chạy trên máy khác (máy này đang chạy dịch vụ MSSQL$SQLEXPRESS)
            optionsBuilder.UseSqlServer(
                "Server=.\\SQLEXPRESS;" +
                "Database=QuanLySinhVien;" +
                "Trusted_Connection=True;TrustServerCertificate=True;"
            );
        }
    }
}
