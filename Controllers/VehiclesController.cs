using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ServiceDesk.Data;
using ServiceDesk.Models;

namespace ServiceDesk.Controllers;

[Authorize(Roles = Roles.AdminOrReceptionist)]
public class VehiclesController : Controller
{
    private readonly AppDbContext _db;
    public VehiclesController(AppDbContext db) => _db = db;

    private async Task LoadCustomers(int? selected = null) =>
        ViewBag.Customers = new SelectList(await _db.Customers.OrderBy(c => c.Name).ToListAsync(), "Id", "Name", selected);

    public async Task<IActionResult> Index(string? q)
    {
        var query = _db.Vehicles.Include(v => v.Customer).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(v => v.LicensePlate.Contains(q) || v.Make.Contains(q) || v.Model.Contains(q));
        ViewData["q"] = q;
        return View(await query.OrderBy(v => v.LicensePlate).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await LoadCustomers();
        return View(new Vehicle());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("LicensePlate,Make,Model,Year,CustomerId")] Vehicle model)
    {
        model.LicensePlate = model.LicensePlate?.Trim().ToUpperInvariant() ?? "";
        if (await _db.Vehicles.AnyAsync(v => v.LicensePlate == model.LicensePlate))
            ModelState.AddModelError(nameof(Vehicle.LicensePlate), "Ez a rendszám már szerepel a rendszerben.");
        if (!ModelState.IsValid) { await LoadCustomers(model.CustomerId); return View(model); }

        _db.Vehicles.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "A jármű felvéve.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var v = await _db.Vehicles.FindAsync(id);
        if (v == null) return NotFound();
        await LoadCustomers(v.CustomerId);
        return View(v);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,LicensePlate,Make,Model,Year,CustomerId")] Vehicle model)
    {
        if (id != model.Id) return BadRequest();
        model.LicensePlate = model.LicensePlate?.Trim().ToUpperInvariant() ?? "";
        if (await _db.Vehicles.AnyAsync(v => v.LicensePlate == model.LicensePlate && v.Id != model.Id))
            ModelState.AddModelError(nameof(Vehicle.LicensePlate), "Ez a rendszám már szerepel a rendszerben.");
        if (!ModelState.IsValid) { await LoadCustomers(model.CustomerId); return View(model); }

        _db.Update(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "A jármű adatai mentve.";
        return RedirectToAction(nameof(Index));
    }
}
