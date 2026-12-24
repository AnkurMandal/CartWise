using CartWise.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace CartWise.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Store> Stores => Set<Store>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<Price> Prices => Set<Price>();
    public DbSet<PriceHistory> PriceHistories => Set<PriceHistory>();
    public DbSet<User> Users => Set<User>();
    public DbSet<ShoppingListItem> ShoppingListItems => Set<ShoppingListItem>();
    public DbSet<PriceAlert> PriceAlerts => Set<PriceAlert>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        // Every decimal in this app is money, so set the SQL type once for all of them.
        builder.Properties<decimal>().HavePrecision(10, 2);

        // Every DateTime is stored in UTC.
        builder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Store>(store =>
        {
            store.Property(s => s.Name).HasMaxLength(50);
            store.HasIndex(s => s.Name).IsUnique();
        });

        builder.Entity<Category>(category =>
        {
            category.Property(c => c.Name).HasMaxLength(50);
            category.HasIndex(c => c.Name).IsUnique();
        });

        builder.Entity<Item>(item =>
        {
            item.Property(i => i.Name).HasMaxLength(150);
            item.Property(i => i.Unit).HasMaxLength(30);
            item.HasIndex(i => new { i.Name, i.Unit }).IsUnique();

            // Do not allow deleting a category that still has items.
            item.HasOne(i => i.Category)
                .WithMany(c => c.Items)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Price>(price =>
        {
            price.Property(p => p.Pincode).HasMaxLength(6);

            // Only one current price per item + store + pincode.
            price.HasIndex(p => new { p.ItemId, p.StoreId, p.Pincode }).IsUnique();
            price.ToTable(t => t.HasCheckConstraint("CK_Prices_Amount", "[Amount] > 0"));
        });

        builder.Entity<PriceHistory>(history =>
        {
            history.Property(h => h.Pincode).HasMaxLength(6);

            // Only one snapshot per day. The chart query filters on these columns too.
            history.HasIndex(h => new { h.ItemId, h.Pincode, h.StoreId, h.Date }).IsUnique();
        });

        builder.Entity<User>(user =>
        {
            user.Property(u => u.Name).HasMaxLength(100);
            user.Property(u => u.Email).HasMaxLength(256);
            user.Property(u => u.PasswordHash).HasMaxLength(200);
            user.Property(u => u.Role).HasMaxLength(20);
            user.HasIndex(u => u.Email).IsUnique();
        });

        builder.Entity<ShoppingListItem>(line =>
        {
            // Adding the same item twice should increase the quantity, not create a second row.
            line.HasIndex(l => new { l.UserId, l.ItemId }).IsUnique();
            line.ToTable(t => t.HasCheckConstraint("CK_ShoppingListItems_Quantity", "[Quantity] > 0"));
        });

        builder.Entity<PriceAlert>(alert =>
        {
            alert.Property(a => a.Pincode).HasMaxLength(6);
        });

        builder.Entity<Notification>(notification =>
        {
            notification.Property(n => n.Message).HasMaxLength(300);
        });
    }
}
