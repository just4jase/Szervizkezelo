using System.ComponentModel.DataAnnotations;

namespace ServiceDesk.Models;

public class Customer
{
    public int Id { get; set; }

    [Required(ErrorMessage = "A név kötelező."), StringLength(100), Display(Name = "Név")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "A telefonszám kötelező."), StringLength(30), Display(Name = "Telefon")]
    public string Phone { get; set; } = "";

    [EmailAddress(ErrorMessage = "Érvénytelen e-mail cím."), StringLength(100), Display(Name = "E-mail")]
    public string? Email { get; set; }

    public List<Vehicle> Vehicles { get; set; } = new();
}
