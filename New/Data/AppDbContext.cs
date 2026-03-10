using Microsoft.EntityFrameworkCore;
using New.DTOs;

namespace New.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { }

        public DbSet<StudentDtos.StudentResponseDto> StudentResponses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StudentDtos.StudentResponseDto>()
                .HasNoKey();
        }
    }
}
