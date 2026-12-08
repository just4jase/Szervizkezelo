using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceDesk.Models;

public class Part
{
    public int Id { get; set; }

    [Required(ErrorMessage = "A név kötelező."), StringLength(100), Display(Name = "Megnevezés")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "A cikkszám kötelező."), StringLength(30), Display(Name = "Cikkszám")]
    public string Sku { get; set; } = "";

    [Range(0, 10_000_000, ErrorMessage = "Érvénytelen ár."), Display(Name = "Egységár (Ft)")]
    public decimal UnitPrice { get; set; }

    // ConcurrencyCheck: két egyidejű foglalás nem tudja "duplán" elvinni ugyanazt a készletet.
    [ConcurrencyCheck, Range(0, 100_000, ErrorMessage = "Érvénytelen készlet."), Display(Name = "Készlet (db)")]
    public int StockQty { get; set; }

    [Range(0, 100_000), Display(Name = "Minimum készlet (db)")]
    public int MinStock { get; set; }

    [NotMapped]
    public string Label => $"{Name} ({Sku}) – {Money.Ft(UnitPrice)}, készlet: {StockQty} db";
}
