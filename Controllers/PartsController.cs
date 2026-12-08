using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceDesk.Data;
using ServiceDesk.Models;

namespace ServiceDesk.Controllers;

[Authorize]
public class PartsController : Controller
{
    private readonly AppDbContext _db;
    public PartsController(AppDbContext db) => _db = db;

    // Készletet minden bejelentkezett felhasználó láthat, módosítani csak az Admin tud.
    public async Task<IActionResult> Index() =>
        View(await _db.Parts.OrderBy(p => p.Name).ToListAsync());

    [Authorize(Roles = Roles.Admin)]
    public IActionResult Create() => View(new Part());

    [HttpPost, Authorize(Roles = Roles.Admin), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Sku,UnitPrice,StockQty,MinStock")] Part model)
    {
        if (await _db.Parts.AnyAsync(p => p.Sku == model.Sku))
            ModelState.AddModelError(nameof(Part.Sku), "Ez a cikkszám már létezik.");
        if (!ModelState.IsValid) return View(model);
        _db.Parts.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Az alkatrész felvéve.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Edit(int id)
    {
        var p = await _db.Parts.FindAsync(id);
        return p == null ? NotFound() : View(p);
    }

    [HttpPost, Authorize(Roles = Roles.Admin), ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Sku,UnitPrice,StockQty,MinStock")] Part model)
    {
        if (id != model.Id) return BadRequest();
        if (await _db.Parts.AnyAsync(p => p.Sku == model.Sku && p.Id != model.Id))
            ModelState.AddModelError(nameof(Part.Sku), "Ez a cikkszám már létezik.");
        if (!ModelState.IsValid) return View(model);
        _db.Update(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Az alkatrész mentve.";
        return RedirectToAction(nameof(Index));
    }
}
