using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudentMarket.Models;

namespace StudentMarket.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Item> Items { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Faculty> Faculties { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<ItemTag> ItemTags { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ItemTag>()
                .HasKey(it => new { it.ItemId, it.TagId });

            builder.Entity<ItemTag>()
                .HasOne(it => it.Item)
                .WithMany(it => it.ItemTags)
                .HasForeignKey(it => it.ItemId);

            builder.Entity<ItemTag>()
                .HasOne(it => it.Tag)
                .WithMany(it => it.ItemTags)
                .HasForeignKey(it => it.TagId);

            builder.Entity<Message>()
                .HasOne(m => m.Sender)
                .WithMany(m => m.MessagesSent)
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Message>()
                .HasOne(m => m.Receiver)
                .WithMany(m => m.MessagesReceived)
                .HasForeignKey(m => m.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Item>()
                .Property(i => i.Price)
                .HasPrecision(18, 2);

            builder.Entity<ApplicationUser>()
                .HasOne(u => u.Faculty)
                .WithMany(f => f.Students)
                .HasForeignKey(u => u.FacultyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ApplicationUser>()
                .Property(e => e.FullName)
                .HasConversion(
                    v => StudentMarket.Services.EncryptionProvider.Encrypt(v), // On Save
                    v => StudentMarket.Services.EncryptionProvider.Decrypt(v)  // On Read
                );

            builder.Entity<Transaction>()
                .Property(e => e.ShippingAddress)
                .HasConversion(
                    v => StudentMarket.Services.EncryptionProvider.Encrypt(v),
                    v => StudentMarket.Services.EncryptionProvider.Decrypt(v)
                );
        }
    }
}
