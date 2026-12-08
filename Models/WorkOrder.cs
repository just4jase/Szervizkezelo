using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceDesk.Models;

public class WorkOrder
{
    public int Id { get; set; }

    public int VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }

    [Required, StringLength(500), Display(Name = "Hibaleírás")]
    public string Description { get; set; } = "";

    public WorkOrderStatus Status { get; set; } = WorkOrderStatus.New;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? ClosedAt { get; set; }

    public string? MechanicId { get; set; }
    public AppUser? Mechanic { get; set; }

    [Display(Name = "Munkaóra")]
    public decimal LaborHours { get; set; }

    [Display(Name = "Óradíj (Ft)")]
    public decimal HourlyRate { get; set; } = 12000m;

    public List<WorkOrderItem> Items { get; set; } = new();

    [NotMapped] public decimal PartsTotal => Items.Sum(i => i.Quantity * i.UnitPrice);
    [NotMapped] public decimal LaborTotal => LaborHours * HourlyRate;
    [NotMapped] public decimal Total => PartsTotal + LaborTotal;
}

public class WorkOrderItem
{
    public int Id { get; set; }
    public int WorkOrderId { get; set; }
    public WorkOrder? WorkOrder { get; set; }
    public int PartId { get; set; }
    public Part? Part { get; set; }
    public int Quantity { get; set; }

    // Az árat a felvétel pillanatában rögzítjük, így a későbbi áremelés nem írja át a régi munkalapokat.
    public decimal UnitPrice { get; set; }
}
