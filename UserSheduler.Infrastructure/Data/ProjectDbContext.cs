using Microsoft.EntityFrameworkCore;
using UserSheduler.Domain.Constants;
using UserSheduler.Domain.Models;

namespace UserSheduler.Infrastructure.Data
{
    public class ProjectDbContext : DbContext
    {
        public ProjectDbContext(DbContextOptions<ProjectDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }

        public DbSet<Work> Works { get; set; }

        public DbSet<Iteration> Iterations { get; set; }

        public DbSet<UserWorkHistory> UserWorkHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Work>().Property(w => w.Title)
                .HasMaxLength(ModelConstants.WorkTitleMaxLength);

            modelBuilder.Entity<Work>()
                .HasIndex(w => w.Title)
                .IsUnique();

            modelBuilder.Entity<Work>()
                .HasMany(s => s.UserWorkHistories)
                .WithOne(u => u.Work)
                .HasForeignKey(u => u.WorkId);

            modelBuilder.Entity<User>().Property(w => w.Name)
                .HasMaxLength(ModelConstants.UserNameMaxLength);

            modelBuilder.Entity<User>()
                .HasIndex(w => w.Name)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasMany(s => s.UserWorkHistories)
                .WithOne(u => u.User)
                .HasForeignKey(u => u.UserId)
                .OnDelete(DeleteBehavior.ClientCascade);

            modelBuilder.Entity<Iteration>()
                .HasMany(s => s.UserWorks)
                .WithOne(u => u.Iteration)
                .HasForeignKey(u => u.IterationId);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Name)
                .IsUnique();

            modelBuilder.Entity<Work>()
                .HasIndex(u => u.Title)
                .IsUnique();
        }
    }
}
