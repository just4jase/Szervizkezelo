using Microsoft.EntityFrameworkCore;
using ServiceDesk.Data;
using ServiceDesk.Models;

namespace ServiceDesk.Services;

public interface IWorkOrderService
{
    Task<(bool Ok, string Error)> ChangeStatusAsync(int id, WorkOrderStatus target, IReadOnlyCollection<string> roles, string? userId);
    Task<(bool Ok, string Error)> AddPartAsync(int id, int partId, int quantity);
    Task<(bool Ok, string Error)> RemovePartAsync(int itemId);
    Task<(bool Ok, string Error)> SetLaborAsync(int id, decimal hours);
}

/// <summary>
/// A munkalap-folyamat üzleti szabályai egy helyen (nem a controllerben):
/// állapotgép + szerepkör alapú átmenetek, készletkezelés, lezárás előfeltételei.
/// </summary>
public class WorkOrderService : IWorkOrderService
{
    private readonly AppDbContext _db;
    public WorkOrderService(AppDbContext db) => _db = db;

    public static readonly Dictionary<WorkOrderStatus, WorkOrderStatus[]> Transitions = new()
    {
        [WorkOrderStatus.New] = new[] { WorkOrderStatus.InProgress, WorkOrderStatus.Cancelled },
        [WorkOrderStatus.InProgress] = new[] { WorkOrderStatus.Done, WorkOrderStatus.Cancelled },
        [WorkOrderStatus.Done] = new[] { WorkOrderStatus.Delivered, WorkOrderStatus.InProgress },
        [WorkOrderStatus.Delivered] = Array.Empty<WorkOrderStatus>(),
        [WorkOrderStatus.Cancelled] = Array.Empty<WorkOrderStatus>()
    };

    public static bool IsOpen(WorkOrderStatus s) => s is WorkOrderStatus.New or WorkOrderStatus.InProgress;

    public static bool CanTransition(WorkOrderStatus from, WorkOrderStatus to, IEnumerable<string> roles)
    {
        if (!Transitions[from].Contains(to)) return false;
        var r = roles.ToList();
        if (r.Contains(Roles.Admin)) return true;
        if (r.Contains(Roles.Mechanic) && (to == WorkOrderStatus.InProgress || to == WorkOrderStatus.Done)) return true;
        if (r.Contains(Roles.Receptionist) && (to == WorkOrderStatus.Delivered || to == WorkOrderStatus.Cancelled)) return true;
        return false;
    }

    public async Task<(bool Ok, string Error)> ChangeStatusAsync(
        int id, WorkOrderStatus target, IReadOnlyCollection<string> roles, string? userId)
    {
        var wo = await _db.WorkOrders.Include(w => w.Items).FirstOrDefaultAsync(w => w.Id == id);
        if (wo == null) return (false, "A munkalap nem található.");

        if (!CanTransition(wo.Status, target, roles))
            return (false, "Ez az állapotváltás a szerepköröddel nem engedélyezett.");

        if (target == WorkOrderStatus.Done && wo.LaborHours <= 0)
            return (false, "Az elkészültté tétel előtt add meg a ledolgozott munkaórát.");

        if (target == WorkOrderStatus.InProgress && wo.MechanicId == null && roles.Contains(Roles.Mechanic))
            wo.MechanicId = userId;

        if (target == WorkOrderStatus.Cancelled)
        {
            foreach (var item in wo.Items)
            {
                var part = await _db.Parts.FindAsync(item.PartId);
                if (part != null) part.StockQty += item.Quantity;
            }
        }

        if (target == WorkOrderStatus.Delivered || target == WorkOrderStatus.Cancelled)
            wo.ClosedAt = DateTime.Now;

        wo.Status = target;
        await _db.SaveChangesAsync();
        return (true, "");
    }

    public async Task<(bool Ok, string Error)> AddPartAsync(int id, int partId, int quantity)
    {
        if (quantity <= 0) return (false, "A mennyiség legalább 1 legyen.");

        var wo = await _db.WorkOrders.Include(w => w.Items).FirstOrDefaultAsync(w => w.Id == id);
        if (wo == null) return (false, "A munkalap nem található.");
        if (!IsOpen(wo.Status)) return (false, "Lezárt munkalaphoz nem adható alkatrész.");

        var part = await _db.Parts.FindAsync(partId);
        if (part == null) return (false, "Az alkatrész nem található.");
        if (part.StockQty < quantity) return (false, $"Nincs elég készlet: {part.StockQty} db érhető el.");

        part.StockQty -= quantity;

        var existing = wo.Items.FirstOrDefault(i => i.PartId == partId);
        if (existing != null) existing.Quantity += quantity;
        else wo.Items.Add(new WorkOrderItem { PartId = partId, Quantity = quantity, UnitPrice = part.UnitPrice });

        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            return (false, "Közben megváltozott a készlet, kérlek próbáld újra.");
        }
        return (true, "");
    }

    public async Task<(bool Ok, string Error)> RemovePartAsync(int itemId)
    {
        var item = await _db.WorkOrderItems.Include(i => i.WorkOrder).FirstOrDefaultAsync(i => i.Id == itemId);
        if (item == null) return (false, "A tétel nem található.");
        if (!IsOpen(item.WorkOrder!.Status)) return (false, "Lezárt munkalapról nem törölhető tétel.");

        var part = await _db.Parts.FindAsync(item.PartId);
        if (part != null) part.StockQty += item.Quantity;

        _db.WorkOrderItems.Remove(item);
        await _db.SaveChangesAsync();
        return (true, "");
    }

    public async Task<(bool Ok, string Error)> SetLaborAsync(int id, decimal hours)
    {
        if (hours < 0 || hours > 200) return (false, "A munkaóra 0 és 200 között lehet.");
        var wo = await _db.WorkOrders.FindAsync(id);
        if (wo == null) return (false, "A munkalap nem található.");
        if (!IsOpen(wo.Status)) return (false, "Lezárt munkalap munkaórája nem módosítható.");
        wo.LaborHours = hours;
        await _db.SaveChangesAsync();
        return (true, "");
    }
}
