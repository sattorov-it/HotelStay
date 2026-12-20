namespace Domain.Constants;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Manager = "Manager";
    public const string Housekeeper = "Housekeeper";
    public const string Guest = "Guest";

    public static readonly string[] All = { Admin, Manager, Housekeeper, Guest };

    /// <summary>Строки для [Authorize(Roles = ...)].</summary>
    public const string AdminOnly = Admin;
    public const string Staff = Admin + "," + Manager;
    public const string StaffAndHousekeeper = Admin + "," + Manager + "," + Housekeeper;
    public const string StaffAndGuest = Admin + "," + Manager + "," + Guest;
}
