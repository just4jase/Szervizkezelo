using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceDesk.Models;

public class Vehicle
{
    public int Id { get; set; }

    [Required(ErrorMessage = "A rendszám kötelező."), StringLength(20), Display(Name = "Rendszám")]
    public string LicensePlate { get; set; } = "";

    [Required(ErrorMessage = "A gyártmány kötelező."), StringLength(50), Display(Name = "Gyártmány")]
    public string Make { get; set; } = "";

    [Required(ErrorMessage = "A típus kötelező."), StringLength(50), Display(Name = "Típus")]
    public string Model { get; set; } = "";

    [Range(1950, 2100, ErrorMessage = "Érvénytelen évjárat."), Display(Name = "Évjárat")]
    public int Year { get; set; } = DateTime.Now.Year;

    [Range(1, int.MaxValue, ErrorMessage = "Válassz ügyfelet."), Display(Name = "Tulajdonos")]
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public List<WorkOrder> WorkOrders { get; set; } = new();

    [NotMapped]
    public string Label => $"{LicensePlate} – {Make} {Model}" + (Customer != null ? $" ({Customer.Name})" : "");
}
