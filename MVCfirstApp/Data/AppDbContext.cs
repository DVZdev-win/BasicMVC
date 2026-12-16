using Microsoft.EntityFrameworkCore;
using BasicMVC.Models;

namespace BasicMVC.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Item>()
                        .HasOne(i => i.SerialNumber)
                        .WithOne(s => s.Item)
                        .HasForeignKey<SerialNumber>(s => s.ItemId);

            modelBuilder.Entity<ItemClient>()
                        .HasKey(ic => new
                        {
                            ic.ItemId,
                            ic.ClientId
                        });

            modelBuilder.Entity<ItemClient>()
                        .HasOne(ic => ic.Item)
                        .WithMany(i => i.ItemClients)
                        .HasForeignKey(ic =>ic.ItemId);

            modelBuilder.Entity<ItemClient>()
                        .HasOne(ic => ic.Client)
                        .WithMany(c => c.ItemClients)
                        .HasForeignKey(ic => ic.ClientId);

            modelBuilder.Entity<Item>().HasData(
                new Item { Id=4, Name="microphone", price=40}
                );

            modelBuilder.Entity<SerialNumber>().HasData(
                new SerialNumber { Id = 10, Name = "MIC444", ItemId = 4 }
                );

            modelBuilder.Entity<Category>().HasData(
                new Category { Id=1, Name="Electronics"},
                new Category { Id = 2, Name = "Books" }
                );

            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Item> Items { get; set; }
        public DbSet<SerialNumber> SerialNumbers { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<ItemClient> ItemsClients { get; set; }
    }
}
