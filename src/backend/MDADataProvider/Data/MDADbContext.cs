using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MDADomain.Entities;
using MDADataProviders.Entities;

namespace MDADataProviders.Data;

public class MDADbContext : IdentityDbContext<MDAUser>
{
    private static readonly ILoggerFactory _consoleLogger = LoggerFactory.Create(builder => { builder.AddConsole(); });

    public MDADbContext(DbContextOptions<MDADbContext> options) : base(options)
    {
    }

    public MDADbContext() : base()
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseLoggerFactory(_consoleLogger)
            .EnableSensitiveDataLogging()
            .EnableDetailedErrors();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuration de la relation MDAUser -> User (many-to-one optional)
        modelBuilder.Entity<MDAUser>(entity =>
        {
            entity.HasOne(m => m.User)
                .WithMany()
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            // Auto-include pour charger automatiquement User quand on charge MDAUser
            entity.Navigation(m => m.User).AutoInclude();
        });

        // Configuration de l'entité User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Username).IsUnique();
            entity.HasIndex(u => u.Email).IsUnique();

            entity.HasOne(u => u.AvatarPhoto)
                .WithMany()
                .HasForeignKey(u => u.AvatarPhotoId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Configuration de l'entité Listing
        modelBuilder.Entity<Listing>(entity =>
        {
            // Relation vers Owner (User) - obligatoire
            entity.HasOne(l => l.Owner)
                .WithMany()
                .HasForeignKey(l => l.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relation vers Category - obligatoire
            entity.HasOne(l => l.Category)
                .WithMany()
                .HasForeignKey(l => l.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relation vers Photos - optionnelle, plusieurs photos par listing
            entity.HasMany(l => l.Photos)
                .WithOne()
                .HasForeignKey(p => p.ListingId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuration des enums
            entity.Property(l => l.Status)
                .HasDefaultValue(ListingStatus.ACTIVE)
                .IsRequired();

            entity.Property(l => l.Type)
                .IsRequired();
        });

        modelBuilder.Entity<Photo>(entity =>
        {
            // Index sur ListingId pour optimiser les requêtes
            entity.HasIndex(p => p.ListingId);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            // Index unique sur le label pour éviter les doublons
            entity.HasIndex(c => c.Label).IsUnique();
        });

        modelBuilder.Entity<Conversation>(entity =>
        {
            // Relation vers Listing - obligatoire
            entity.HasOne(c => c.Listing)
                .WithMany()
                .HasForeignKey(c => c.ListingId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relation vers Borrower (User) - obligatoire
            entity.HasOne(c => c.Borrower)
                .WithMany()
                .HasForeignKey(c => c.BorrowerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Message>(entity =>
        {
            // Relation vers Conversation - obligatoire
            entity.HasOne(m => m.Conversation)
                .WithMany()
                .HasForeignKey(m => m.ConversationId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relation vers Sender (User) - obligatoire
            entity.HasOne(m => m.Sender)
                .WithMany()
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relation vers Booking - optionnelle
            entity.HasOne(m => m.Booking)
                .WithMany()
                .HasForeignKey(m => m.BookingId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            // Relation vers Borrower (User) - obligatoire
            entity.HasOne(b => b.Borrower)
                .WithMany()
                .HasForeignKey(b => b.BorrowerId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relation vers Listing - obligatoire
            entity.HasOne(b => b.Listing)
                .WithMany()
                .HasForeignKey(b => b.ListingId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuration de l'enum Status avec valeur par défaut
            entity.Property(b => b.Status)
                .HasDefaultValue(BookingStatus.PENDING)
                .IsRequired();
        });

        modelBuilder.Entity<Unavailability>(entity =>
        {
            // Relation vers Listing - obligatoire
            entity.HasOne(u => u.Listing)
                .WithMany()
                .HasForeignKey(u => u.ListingId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Document>(entity =>
        {
            // Relation vers User - obligatoire
            entity.HasOne(d => d.User)
                .WithMany()
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuration de l'enum Type - obligatoire
            entity.Property(d => d.Type)
                .IsRequired();

            // Configuration de l'enum Status avec valeur par défaut
            entity.Property(d => d.Status)
                .HasDefaultValue(DocumentStatus.PENDING)
                .IsRequired();

            // Index sur UserId pour optimiser les requêtes
            entity.HasIndex(d => d.UserId);
        });
    }

    public DbSet<MDAUser>? MDAUsers { get; set; }
    public new DbSet<User>? Users { get; set; }
    public DbSet<Photo>? Photos { get; set; }
    public DbSet<Category>? Categories { get; set; }
    public DbSet<Listing>? Listings { get; set; }
    public DbSet<Conversation>? Conversations { get; set; }
    public DbSet<Message>? Messages { get; set; }
    public DbSet<Booking>? Bookings { get; set; }
    public DbSet<Unavailability>? Unavailabilities { get; set; }
    public DbSet<Document>? Documents { get; set; }
}
