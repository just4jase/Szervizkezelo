using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ServiceDesk.Models;

namespace ServiceDesk.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider sp)
    {
        var db = sp.GetRequiredService<AppDbContext>();

        if (!db.Database.GetMigrations().Any())
        {
            throw new InvalidOperationException(
                "Még nincs migráció a projektben. Futtasd egyszer a projekt mappájában: " +
                "dotnet ef migrations add InitialCreate");
        }

        await db.Database.MigrateAsync();

        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = sp.GetRequiredService<UserManager<AppUser>>();

        foreach (var role in Roles.All)
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        async Task<AppUser> EnsureUser(string userName, string fullName, string password, string role)
        {
            var user = await userManager.FindByNameAsync(userName);
            if (user == null)
            {
                user = new AppUser { UserName = userName, Email = $"{userName}@szerviz.local", FullName = fullName, EmailConfirmed = true };
                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                    throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
                await userManager.AddToRoleAsync(user, role);
            }
            return user;
        }

        await EnsureUser("admin", "Kovács Admin", "Admin123!", Roles.Admin);
        await EnsureUser("recepcio", "Nagy Réka", "Recepcio123!", Roles.Receptionist);
        var mechanic = await EnsureUser("szerelo", "Tóth Szabolcs", "Szerelo123!", Roles.Mechanic);

        if (await db.Customers.AnyAsync()) return;

        var c1 = new Customer { Name = "Szabó Péter", Phone = "+36 30 123 4567", Email = "peter@example.com" };
        var c2 = new Customer { Name = "Horváth Anna", Phone = "+36 20 765 4321" };
        var c3 = new Customer { Name = "Kiss & Társa Kft.", Phone = "+36 1 555 0101", Email = "flotta@kisstarsa.example" };
        db.Customers.AddRange(c1, c2, c3);

        var v1 = new Vehicle { LicensePlate = "ABC-123", Make = "Suzuki", Model = "Swift", Year = 2016, Customer = c1 };
        var v2 = new Vehicle { LicensePlate = "DEF-456", Make = "Skoda", Model = "Octavia", Year = 2019, Customer = c2 };
        var v3 = new Vehicle { LicensePlate = "GHI-789", Make = "Ford", Model = "Transit", Year = 2020, Customer = c3 };
        db.Vehicles.AddRange(v1, v2, v3);

        var oil = new Part { Name = "Motorolaj 5W-30 (1 l)", Sku = "OIL-5W30", UnitPrice = 3500, StockQty = 40, MinStock = 10 };
        var filter = new Part { Name = "Olajszűrő", Sku = "FLT-OIL-01", UnitPrice = 2800, StockQty = 12, MinStock = 5 };
        var pads = new Part { Name = "Fékbetét szett (első)", Sku = "BRK-PAD-F", UnitPrice = 18500, StockQty = 6, MinStock = 4 };
        var bulb = new Part { Name = "H7 izzó", Sku = "BLB-H7", UnitPrice = 2200, StockQty = 3, MinStock = 5 };
        var wiper = new Part { Name = "Ablaktörlő lapát (pár)", Sku = "WPR-01", UnitPrice = 6400, StockQty = 8, MinStock = 3 };
        db.Parts.AddRange(oil, filter, pads, bulb, wiper);
        await db.SaveChangesAsync();

        db.WorkOrders.Add(new WorkOrder
        {
            VehicleId = v1.Id, Description = "Nyikorgó fék, zajos kerék.",
            Status = WorkOrderStatus.New, CreatedAt = DateTime.Now.AddHours(-3)
        });

        var wo2 = new WorkOrder
        {
            VehicleId = v2.Id, Description = "Éves olajcsere és szűrőcsere.",
            Status = WorkOrderStatus.InProgress, CreatedAt = DateTime.Now.AddDays(-1), MechanicId = mechanic.Id
        };
        wo2.Items.Add(new WorkOrderItem { PartId = oil.Id, Quantity = 5, UnitPrice = oil.UnitPrice });
        wo2.Items.Add(new WorkOrderItem { PartId = filter.Id, Quantity = 1, UnitPrice = filter.UnitPrice });
        oil.StockQty -= 5; filter.StockQty -= 1;
        db.WorkOrders.Add(wo2);

        var wo3 = new WorkOrder
        {
            VehicleId = v3.Id, Description = "Első fékbetét csere, izzócsere.",
            Status = WorkOrderStatus.Done, CreatedAt = DateTime.Now.AddDays(-2), MechanicId = mechanic.Id,
            LaborHours = 2.5m
        };
        wo3.Items.Add(new WorkOrderItem { PartId = pads.Id, Quantity = 1, UnitPrice = pads.UnitPrice });
        wo3.Items.Add(new WorkOrderItem { PartId = bulb.Id, Quantity = 2, UnitPrice = bulb.UnitPrice });
        pads.StockQty -= 1; bulb.StockQty -= 2;
        db.WorkOrders.Add(wo3);

        await db.SaveChangesAsync();
    }
}
