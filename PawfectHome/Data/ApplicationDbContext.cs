using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PawfectHome.Models;

namespace PawfectHome.Data;

// IdentityDbContext gives us the Identity tables (users, roles, claims...)
// and we add our own Animals table beside them.
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Animal> Animals => Set<Animal>();
    public DbSet<AdoptionRequest> AdoptionRequests => Set<AdoptionRequest>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<AdoptionRequest>(entity =>
        {
            entity.HasOne(r => r.Animal)
                .WithMany(a => a.AdoptionRequests)
                .HasForeignKey(r => r.AnimalId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.User)
                .WithMany(u => u.AdoptionRequests)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Database-level guard: one Pending request per user + animal.
            // Status Pending = 0 in AdoptionRequestStatus.
            entity.HasIndex(r => new { r.UserId, r.AnimalId })
                .IsUnique()
                .HasFilter("[Status] = 0");
        });
    }
}
