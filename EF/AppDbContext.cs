using Microsoft.EntityFrameworkCore;
using _365InternDemoArchitectureNLayer.Entities;

namespace _365InternDemoArchitectureNLayer.EF
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Khai báo các bảng
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Tag> Tags { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Movie>(entity =>
            {
                // Title: Bắt buộc, tối đa 100 ký tự
                entity.Property(e => e.Title)
                      .IsRequired()
                      .HasMaxLength(100);

                // Description: Tối đa 1000 ký tự (không bắt buộc)
                entity.Property(e => e.Description)
                      .HasMaxLength(1000);

                // Cấu hình quan hệ 1-N với Category
                entity.HasOne(d => d.Category)
                      .WithMany(p => p.Movies)
                      .HasForeignKey(d => d.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Cấu hình quan hệ N-N với Tag (Bảng trung gian)
                entity.HasMany(d => d.Tags)
                      .WithMany(p => p.Movies)
                      .UsingEntity("MovieTag");
            });

            // === 2. Cấu hình cho CATEGORY ===
            modelBuilder.Entity<Category>(entity =>
            {
                // Name: Bắt buộc, tối đa 100 ký tự
                entity.Property(e => e.Name)
                      .IsRequired()
                      .HasMaxLength(100);
            });

            // === 3. Cấu hình cho TAG ===
            modelBuilder.Entity<Tag>(entity =>
            {
                // Name: Bắt buộc, tối đa 50 ký tự
                entity.Property(e => e.Name)
                      .IsRequired()
                      .HasMaxLength(50);
            });


            
        }
    }
}