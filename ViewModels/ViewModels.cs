using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using ServiceDesk.Models;

namespace ServiceDesk.ViewModels;

public class LoginVm
{
    [Required(ErrorMessage = "Add meg a felhasználónevet."), Display(Name = "Felhasználónév")]
    public string UserName { get; set; } = "";

    [Required(ErrorMessage = "Add meg a jelszót."), DataType(DataType.Password), Display(Name = "Jelszó")]
    public string Password { get; set; } = "";

    [Display(Name = "Maradjak bejelentkezve")]
    public bool RememberMe { get; set; }
}

public class WorkOrderCreateVm
{
    [Range(1, int.MaxValue, ErrorMessage = "Válassz járművet."), Display(Name = "Jármű")]
    public int VehicleId { get; set; }

    [Required(ErrorMessage = "A hibaleírás kötelező."), StringLength(500), Display(Name = "Hibaleírás")]
    public string Description { get; set; } = "";

    [Range(1000, 100000, ErrorMessage = "Az óradíj 1 000 és 100 000 Ft között lehet."), Display(Name = "Óradíj (Ft)")]
    public decimal HourlyRate { get; set; } = 12000m;
}

public class WorkOrderDetailsVm
{
    public WorkOrder Order { get; set; } = null!;
    public List<WorkOrderStatus> AllowedTransitions { get; set; } = new();
    public SelectList Parts { get; set; } = null!;
    public bool CanEditItems { get; set; }
}

public class DashboardVm
{
    public Dictionary<WorkOrderStatus, int> Counts { get; set; } = new();
    public List<Part> LowStock { get; set; } = new();
}
