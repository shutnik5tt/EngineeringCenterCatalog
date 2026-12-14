using EngineeringCenterCatalog.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EngineeringCenterCatalog.Data
{
    public class CatalogContext(DbContextOptions<CatalogContext> options) : IdentityDbContext(options)
    {
        public DbSet<Publication> Publications { get; set; } = default!;
        public DbSet<Copy> Copies { get; set; } = default!;
        public DbSet<DocumentType> DocumentTypes { get; set; } = default!;
        public DbSet<Topic> Topics { get; set; } = default!;
        public DbSet<Room> Rooms { get; set; } = default!;
        public DbSet<Rack> Racks { get; set; } = default!;
        public DbSet<Shelf> Shelves { get; set; } = default!;
        public DbSet<Favorite> Favorites { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Publication>().HasIndex(p => p.SourceKey).IsUnique();
            builder.Entity<Publication>().HasIndex(p => p.ISBN);
            builder.Entity<Publication>().HasIndex(p => p.DOI);

            builder.Entity<Publication>()
                .HasOne(p => p.DocumentType)
                .WithMany(d => d.Publications)
                .HasForeignKey(p => p.DocumentTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Publication>()
                .HasOne(p => p.Topic)
                .WithMany(t => t.Publications)
                .HasForeignKey(p => p.TopicId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<DocumentType>().HasIndex(d => d.Name).IsUnique();
            builder.Entity<Topic>().HasIndex(t => t.Name).IsUnique();
            builder.Entity<Room>().HasIndex(r => r.Name).IsUnique();

            builder.Entity<Copy>().HasIndex(c => c.InventoryNumber).IsUnique();
            builder.Entity<Copy>().Property(c => c.Status).HasConversion<string>().HasMaxLength(20);

            builder.Entity<Copy>()
                .HasOne(c => c.Publication)
                .WithMany(p => p.Copies)
                .HasForeignKey(c => c.PublicationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Copy>()
                .HasOne(c => c.Shelf)
                .WithMany(s => s.Copies)
                .HasForeignKey(c => c.ShelfId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Rack>().HasIndex(r => new { r.RoomId, r.Number }).IsUnique();

            builder.Entity<Rack>()
                .HasOne(r => r.Room)
                .WithMany(room => room.Racks)
                .HasForeignKey(r => r.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Shelf>().HasIndex(s => new { s.RackId, s.Number }).IsUnique();

            builder.Entity<Favorite>().HasIndex(f => new { f.UserId, f.PublicationId }).IsUnique();

            builder.Entity<Favorite>()
                .HasOne(f => f.Publication)
                .WithMany()
                .HasForeignKey(f => f.PublicationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Shelf>()
                .HasOne(s => s.Rack)
                .WithMany(r => r.Shelves)
                .HasForeignKey(s => s.RackId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
