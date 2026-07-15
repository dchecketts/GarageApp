namespace GarageApp.Services.Vehicles;

public class Compact(string licensePlate, string make, string model, string year, string color) : Vehicle(licensePlate, make, model, year, color)
{
    protected override void SetSpaceTypeInt()
    {
        SpaceTypeInt = 1;
    }
}