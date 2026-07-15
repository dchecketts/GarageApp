namespace GarageApp.Services;
using Vehicles;

public class GarageState
{
    public int HourlyCost { get; } = 3;
    public int FloorCount { get; set; } = 1;
    public int CurrentVehicleCount { get; set; }
    public int MaxSmallSpaces { get; set; }
    public int MaxMediumSpaces { get; set; }
    public int MaxLargeSpaces { get; set; }
    public int MaxMotorcycleSpaces { get; set; }

    public int MaxSpaces { get; set; } = 100;

    public List<Vehicle> Vehicles { get; } = [];
    public List<Ticket.Ticket> Tickets { get; } = [];
    public int NextTicketId { get; set; }


    public int GetRemainingSpaces()
    {
        return MaxSpaces - CurrentVehicleCount;
    }
}