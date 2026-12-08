using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ServiceDesk.Models;

namespace ServiceDesk.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Part> Parts => Set<Part>();
    public DbSet<WorkOrder> WorkOrders => Set<WorkOrder>();
    public DbSet<WorkOrderItem> WorkOrderItems => Set<WorkOrderItem>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<Part>().Property(p => p.UnitPrice).HasPrecision(18, 2);
        b.Entity<Part>().HasIndex(p => p.Sku).IsUnique();
        b.Entity<WorkOrder>().Property(w => w.LaborHours).HasPrecision(8, 2);
        b.Entity<WorkOrder>().Property(w => w.HourlyRate).HasPrecision(18, 2);
        b.Entity<WorkOrderItem>().Property(i => i.UnitPrice).HasPrecision(18, 2);
        b.Entity<Vehicle>().HasIndex(v => v.LicensePlate).IsUnique();

        b.Entity<Vehicle>().HasOne(v => v.Customer).WithMany(c => c.Vehicles)
            .HasForeignKey(v => v.CustomerId).OnDelete(DeleteBehavior.Restrict);

        b.Entity<WorkOrder>().HasOne(w => w.Vehicle).WithMany(v => v.WorkOrders)
            .HasForeignKey(w => w.VehicleId).OnDelete(DeleteBehavior.Restrict);

        b.Entity<WorkOrder>().HasOne(w => w.Mechanic).WithMany()
            .HasForeignKey(w => w.MechanicId).OnDelete(DeleteBehavior.SetNull);

        b.Entity<WorkOrderItem>().HasOne(i => i.WorkOrder).WithMany(w => w.Items)
            .HasForeignKey(i => i.WorkOrderId).OnDelete(DeleteBehavior.Cascade);

        b.Entity<WorkOrderItem>().HasOne(i => i.Part).WithMany()
            .HasForeignKey(i => i.PartId).OnDelete(DeleteBehavior.Restrict);
    }
}
