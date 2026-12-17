using Microsoft.EntityFrameworkCore;
using AccessControlApi.Entities;

namespace AccessControlApi.Data;

public class AccessControlDbContext : DbContext
{
    public AccessControlDbContext(
        DbContextOptions<AccessControlDbContext> options)
        : base(options)
    {
    }
    
    public DbSet<User> Users => Set<User>();
    public DbSet<Card> Cards => Set<Card>();
    public DbSet<Reader> Readers => Set<Reader>();
    public DbSet<AccessGroup> AccessGroups => Set<AccessGroup>();
    public DbSet<AccessEvent> Events => Set<AccessEvent>();
    public DbSet<AccessRule> AccessRules => Set<AccessRule>();
    public DbSet<AdminAccount> AdminAccounts => Set<AdminAccount>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Card>(e =>
        {
            e.HasIndex(c => c.Uid).IsUnique();
            e.Property(c => c.Uid).HasMaxLength(8);

            e.HasOne(c => c.User)
                .WithMany(u => u.Cards)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.SetNull);   // usunięcie użytkownika odpina karty
        });

        modelBuilder.Entity<User>(e =>
        {
            e.Property(u => u.Name).HasMaxLength(50);

            e.HasOne(u => u.AccessGroup)
                .WithMany(g => g.Users)
                .HasForeignKey(u => u.AccessGroupId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Reader>(e =>
        {
            e.HasIndex(r => r.SerialNumber).IsUnique();
            e.Property(r => r.SerialNumber).HasMaxLength(50);
            e.Property(r => r.Location).HasMaxLength(50);
        });

        modelBuilder.Entity<AccessGroup>(e =>
        {
            e.Property(g => g.Name).HasMaxLength(100);
            
            e.HasMany(g => g.Readers).WithMany();
        });

        modelBuilder.Entity<AccessEvent>(e =>
        {
            e.Property(x => x.ScannedCardUid).HasMaxLength(64);
            e.Property(x => x.AccessResult).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.DenyReason).HasConversion<string>().HasMaxLength(30);

            // historia nie może znikać razem z użytkownikiem, kartą, czytnikiem
            e.HasOne(x => x.Reader).WithMany().HasForeignKey(x => x.ReaderId)
                .OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.Card).WithMany().HasForeignKey(x => x.CardId)
                .OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            e.HasIndex(x => x.Timestamp);
            e.HasIndex(x => new { x.ReaderId, x.Timestamp });
            e.HasIndex(x => new { x.UserId, x.Timestamp });
        });

        modelBuilder.Entity<AccessRule>(e =>
        {
            e.HasOne(r => r.AccessGroup)
                .WithMany(g => g.Rules)
                .HasForeignKey(r => r.AccessGroupId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        
        modelBuilder.Entity<AdminAccount>(e =>
        {
            e.HasIndex(a => a.Username).IsUnique();
            e.Property(a => a.Username)
                .HasMaxLength(50)
                .IsRequired();
            e.Property(a => a.Fullname)
                .HasMaxLength(50)
                .IsRequired();
            e.Property(a => a.PasswordHash)
                .HasMaxLength(100)
                .IsRequired();
            // enum -> tekst
            e.Property(a => a.Role)
                .HasConversion<string>()
                .HasMaxLength(20);
        });
    }
}