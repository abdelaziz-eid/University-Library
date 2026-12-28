using Microsoft.EntityFrameworkCore;

namespace projectiti.Models
{
    public class Context : DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server= .; Database=project_iti; Trusted_Connection=True; TrustServerCertificate=True;");

            base.OnConfiguring(optionsBuilder);
        }


        public DbSet<Admin> Admins { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Master> Masters { get; set; }
        public DbSet<Detail> Details { get; set; }

        public DbSet<Student> Students { get; set; }






        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Master>()
            .HasKey(m => m.MasterId); // تعيين المفتاح الأساسي لـ Master

            modelBuilder.Entity<Detail>()
                .HasKey(d => d.DetailId); // تعيين المفتاح الأساسي لـ Detail

            modelBuilder.Entity<Detail>()
                .HasOne(d => d.Master)
                .WithMany(m => m.Details)
                .HasForeignKey(d => d.MasterId) // المفتاح الخارجي الأول
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Student>()
             .HasIndex(s => s.CollegeId)  
              .IsUnique(); 




        }

    }
}
