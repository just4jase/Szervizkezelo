using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ServiceDesk.Data;
using ServiceDesk.Models;
using ServiceDesk.Services;
using ServiceDesk.ViewModels;

namespace ServiceDesk.Controllers;

[Authorize]
public class WorkOrdersController : Controller
{
    private readonly AppDbContext _db;
    private readonly IWorkOrderService _svc;

    public WorkOrdersController(AppDbContext db, IWorkOrderService svc)
    {
        _db = db;
        _svc = svc;
    }

    private List<string> CurrentRoles => Roles.All.Where(User.IsInRole).ToList();
    private string? UserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    private void Flash(bool ok, string successMsg, string error) =>
        TempData[ok ? "Success" : "Error"] = ok ? successMsg : error;

    public async Task<IActionResult> Index(WorkOrderStatus? status, bool mine = false)
    {
        var q = _db.WorkOrders
            .Include(w => w.Vehicle).ThenInclude(v => v!.Customer)
            .Include(w => w.Mechanic)
            .AsQueryable();

        if (status.HasValue) q = q.Where(w => w.Status == status.Value);
        if (mine)
        {
            var uid = UserId;
            q = q.Where(w => w.MechanicId == uid);
        }

        ViewBag.Status = status;
        ViewBag.Mine = mine;
        return View(await q.OrderByDescending(w => w.CreatedAt).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var o = await _db.WorkOrders
            .Include(w => w.Vehicle).ThenInclude(v => v!.Customer)
            .Include(w => w.Mechanic)
            .Include(w => w.Items).ThenInclude(i => i.Part)
            .FirstOrDefaultAsync(w => w.Id == id);
        if (o == null) return NotFound();

        var roles = CurrentRoles;
        var vm = new WorkOrderDetailsVm
        {
            Order = o,
            AllowedTransitions = WorkOrderService.Transitions[o.Status]
                .Where(t => WorkOrderService.CanTransition(o.Status, t, roles)).ToList(),
            CanEditItems = WorkOrderService.IsOpen(o.Status) && (User.IsInRole(Roles.Admin) || User.IsInRole(Roles.Mechanic)),
            Parts = new SelectList(
                await _db.Parts.Where(p => p.StockQty > 0).OrderBy(p => p.Name).ToListAsync(), "Id", "Label")
        };
        return View(vm);
    }

    [Authorize(Roles = Roles.AdminOrReceptionist)]
    public async Task<IActionResult> Create()
    {
        await LoadVehicles();
        return View(new WorkOrderCreateVm());
    }

    [HttpPost, Authorize(Roles = Roles.AdminOrReceptionist), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(WorkOrderCreateVm vm)
    {
        if (!await _db.Vehicles.AnyAsync(v => v.Id == vm.VehicleId))
            ModelState.AddModelError(nameof(vm.VehicleId), "A kiválasztott jármű nem létezik.");
        if (!ModelState.IsValid) { await LoadVehicles(vm.VehicleId); return View(vm); }

        var wo = new WorkOrder
        {
            VehicleId = vm.VehicleId,
            Description = vm.Description,
            HourlyRate = vm.HourlyRate,
            Status = WorkOrderStatus.New,
            CreatedAt = DateTime.Now
        };
        _db.WorkOrders.Add(wo);
        await _db.SaveChangesAsync();
        TempData["Success"] = $"A #{wo.Id} munkalap létrejött.";
        return RedirectToAction(nameof(Details), new { id = wo.Id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(int id, WorkOrderStatus target)
    {
        var (ok, error) = await _svc.ChangeStatusAsync(id, target, CurrentRoles, UserId);
        Flash(ok, $"Az állapot módosítva: {StatusText.Of(target)}.", error);
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, Authorize(Roles = Roles.AdminOrMechanic), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddPart(int id, int partId, int quantity)
    {
        var (ok, error) = await _svc.AddPartAsync(id, partId, quantity);
        Flash(ok, "Az alkatrész hozzáadva, a készlet csökkent.", error);
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, Authorize(Roles = Roles.AdminOrMechanic), ValidateAntiForgeryToken]
    public async Task<IActionResult> RemovePart(int id, int itemId)
    {
        var (ok, error) = await _svc.RemovePartAsync(itemId);
        Flash(ok, "A tétel törölve, a készlet visszakerült.", error);
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, Authorize(Roles = Roles.AdminOrMechanic), ValidateAntiForgeryToken]
    public async Task<IActionResult> SetLabor(int id, decimal hours)
    {
        var (ok, error) = await _svc.SetLaborAsync(id, hours);
        Flash(ok, "A munkaóra mentve.", error);
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task LoadVehicles(int? selected = null) =>
        ViewBag.Vehicles = new SelectList(
            await _db.Vehicles.Include(v => v.Customer).OrderBy(v => v.LicensePlate).ToListAsync(),
            "Id", "Label", selected);
}
