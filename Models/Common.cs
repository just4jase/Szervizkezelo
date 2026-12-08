using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace ServiceDesk.Models;

public enum WorkOrderStatus
{
    [Display(Name = "Új")] New = 0,
    [Display(Name = "Folyamatban")] InProgress = 1,
    [Display(Name = "Elkészült")] Done = 2,
    [Display(Name = "Átadva")] Delivered = 3,
    [Display(Name = "Visszavonva")] Cancelled = 4
}

public static class Roles
{
    public const string Admin = "Admin";
    public const string Receptionist = "Receptionist";
    public const string Mechanic = "Mechanic";
    public const string AdminOrReceptionist = Admin + "," + Receptionist;
    public const string AdminOrMechanic = Admin + "," + Mechanic;
    public static readonly string[] All = { Admin, Receptionist, Mechanic };
}

public static class StatusText
{
    public static string Of(WorkOrderStatus s) => s switch
    {
        WorkOrderStatus.New => "Új",
        WorkOrderStatus.InProgress => "Folyamatban",
        WorkOrderStatus.Done => "Elkészült",
        WorkOrderStatus.Delivered => "Átadva",
        WorkOrderStatus.Cancelled => "Visszavonva",
        _ => s.ToString()
    };

    public static string Badge(WorkOrderStatus s) => s switch
    {
        WorkOrderStatus.New => "bg-secondary",
        WorkOrderStatus.InProgress => "bg-warning text-dark",
        WorkOrderStatus.Done => "bg-info text-dark",
        WorkOrderStatus.Delivered => "bg-success",
        WorkOrderStatus.Cancelled => "bg-danger",
        _ => "bg-light text-dark"
    };

    public static string Action(WorkOrderStatus target) => target switch
    {
        WorkOrderStatus.InProgress => "Munka megkezdése / újranyitás",
        WorkOrderStatus.Done => "Elkészült",
        WorkOrderStatus.Delivered => "Átadás az ügyfélnek",
        WorkOrderStatus.Cancelled => "Visszavonás",
        _ => target.ToString()
    };
}

public static class Money
{
    public static string Ft(decimal v) =>
        v.ToString("#,0", CultureInfo.InvariantCulture).Replace(',', ' ') + " Ft";
}
