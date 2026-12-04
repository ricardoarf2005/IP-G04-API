using AssetLog.Api.Models;
using AssetLog.Api.Models.Olap;
using Microsoft.EntityFrameworkCore;

namespace AssetLog.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // OLTP
    public DbSet<Equipment> Equipments { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<StockNotification> StockNotifications { get; set; }
    public DbSet<Tracking> Trackings { get; set; }
    public DbSet<User> Users { get; set; }

    // OLAP (Star Schema)
    public DbSet<DimDate> DimDates { get; set; }
    public DbSet<DimDepartment> DimDepartments { get; set; }
    public DbSet<DimEquipment> DimEquipments { get; set; }
    public DbSet<DimOrderStatus> DimOrderStatuses { get; set; }
    public DbSet<DimReturnCondition> DimReturnConditions { get; set; }
    public DbSet<DimUser> DimUsers { get; set; }
    public DbSet<FactOrder> FactOrders { get; set; }
    public DbSet<FactOrderItem> FactOrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.User)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.Approver)
            .WithMany()
            .HasForeignKey(o => o.ApproverId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Tracking>()
            .HasOne(t => t.User)
            .WithMany(u => u.Trackings)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Tracking>()
            .HasOne(t => t.Approver)
            .WithMany()
            .HasForeignKey(t => t.ApproverId)
            .OnDelete(DeleteBehavior.Restrict);

        // OLAP Dimensions - Chaves naturais únicas
        modelBuilder.Entity<DimDate>()
            .HasIndex(d => d.FullDate)
            .IsUnique();

        modelBuilder.Entity<DimDepartment>()
            .HasIndex(d => d.DepartmentId)
            .IsUnique();

        modelBuilder.Entity<DimEquipment>()
            .HasIndex(e => e.EquipmentId)
            .IsUnique();

        modelBuilder.Entity<DimOrderStatus>()
            .HasIndex(s => s.StatusId)
            .IsUnique();

        modelBuilder.Entity<DimReturnCondition>()
            .HasIndex(r => r.ConditionCode)
            .IsUnique();

        modelBuilder.Entity<DimUser>()
            .HasIndex(u => u.UserId)
            .IsUnique();

        // OLAP Fact: fact_orders
        modelBuilder.Entity<FactOrder>(entity =>
        {
            entity.HasIndex(f => f.OrderId).IsUnique();

            entity.HasOne(f => f.OrderDate)
                .WithMany()
                .HasForeignKey(f => f.OrderDateKey)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(f => f.ApprovalDate)
                .WithMany()
                .HasForeignKey(f => f.ApprovalDateKey)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(f => f.ReturnDate)
                .WithMany()
                .HasForeignKey(f => f.ReturnDateKey)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(f => f.RequesterUser)
                .WithMany()
                .HasForeignKey(f => f.RequesterUserKey)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(f => f.Department)
                .WithMany()
                .HasForeignKey(f => f.DepartmentKey)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(f => f.ApproverUser)
                .WithMany()
                .HasForeignKey(f => f.ApproverUserKey)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(f => f.OrderStatus)
                .WithMany()
                .HasForeignKey(f => f.OrderStatusKey)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(f => f.ReturnCondition)
                .WithMany()
                .HasForeignKey(f => f.ReturnConditionKey)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // OLAP Fact: fact_order_items
        modelBuilder.Entity<FactOrderItem>(entity =>
        {
            entity.HasIndex(f => f.OrderItemId).IsUnique();
            entity.HasIndex(f => f.OrderId);

            entity.HasOne(f => f.OrderDate)
                .WithMany()
                .HasForeignKey(f => f.OrderDateKey)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(f => f.ReturnDate)
                .WithMany()
                .HasForeignKey(f => f.ReturnDateKey)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(f => f.Equipment)
                .WithMany()
                .HasForeignKey(f => f.EquipmentKey)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(f => f.RequesterUser)
                .WithMany()
                .HasForeignKey(f => f.RequesterUserKey)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(f => f.Department)
                .WithMany()
                .HasForeignKey(f => f.DepartmentKey)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(f => f.ApproverUser)
                .WithMany()
                .HasForeignKey(f => f.ApproverUserKey)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(f => f.OrderStatus)
                .WithMany()
                .HasForeignKey(f => f.OrderStatusKey)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(f => f.ReturnCondition)
                .WithMany()
                .HasForeignKey(f => f.ReturnConditionKey)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
