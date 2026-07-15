namespace GarageApp.Services.Vehicles;

public class Truck(string licensePlate, string make, string model, string year, string color) : Vehicle(licensePlate, make, model, year, color)
{
    protected override void SetSpaceTypeInt()
    {
        SpaceTypeInt = 3;
    }
}