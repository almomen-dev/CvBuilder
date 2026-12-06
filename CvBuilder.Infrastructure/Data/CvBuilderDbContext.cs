using CvBuilder.Domain.Entities;
using CvBuilder.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CvBuilder.Infrastructure.Data
{
    // Step 3: EF Core DbContext integrating ASP.NET Core Identity and our domain tables.
    public class CvBuilderDbContext : IdentityDbContext<ApplicationUser>
    {
        public CvBuilderDbContext(DbContextOptions<CvBuilderDbContext> options)
            : base(options)
        {
        }

        public DbSet<Cv> Cvs { get; set; }
        public DbSet<CvSection> CvSections { get; set; }
        public DbSet<Template> Templates { get; set; }
        public DbSet<JobApplication> JobApplications { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Step 1: Always call base.OnModelCreating first so Identity tables are configured.
            base.OnModelCreating(builder);

            // Step 2: Configure ApplicationUser extra columns
            builder.Entity<ApplicationUser>(entity =>
            {
                entity.Property(u => u.FullName)
                    .IsRequired()
                    .HasMaxLength(120);
            });

            // Step 3: Configure Template table
            builder.Entity<Template>(entity =>
            {
                entity.Property(t => t.Name)
                    .IsRequired()
                    .HasMaxLength(80);

                entity.Property(t => t.Description)
                    .HasMaxLength(300);

                entity.Property(t => t.ThumbnailUrl)
                    .HasMaxLength(300);
            });

            // Step 4: Configure Cv table and relationships
            builder.Entity<Cv>(entity =>
            {
                entity.Property(c => c.Title)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(c => c.AccentColor)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(c => c.FontFamily)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(c => c.PublicSlug)
                    .HasMaxLength(150);

                entity.HasIndex(c => c.PublicSlug)
                    .IsUnique();

                entity.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey(c => c.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(c => c.Template)
                    .WithMany(t => t.Cvs)
                    .HasForeignKey(c => c.TemplateId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Step 5: Configure CvSection table and relationship
            builder.Entity<CvSection>(entity =>
            {
                entity.Property(s => s.Content)
                    .IsRequired();

                entity.HasOne(s => s.Cv)
                    .WithMany(c => c.Sections)
                    .HasForeignKey(s => s.CvId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Step 6: Configure JobApplication table and relationships
            builder.Entity<JobApplication>(entity =>
            {
                entity.Property(j => j.CompanyName)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(j => j.Role)
                    .IsRequired()
                    .HasMaxLength(150);

                // Avoid cascading through both User -> Cv -> JobApplication and User -> JobApplication.
                entity.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey(j => j.UserId)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(j => j.Cv)
                    .WithMany(c => c.JobApplications)
                    .HasForeignKey(j => j.CvId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
