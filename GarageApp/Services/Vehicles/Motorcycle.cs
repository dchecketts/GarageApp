namespace GarageApp.Services.Vehicles;

public class Motorcycle(string licensePlate, string make, string model, string year, string color) : Vehicle(licensePlate, make, model, year, color)
{
    protected override void SetSpaceTypeInt()
    {
        SpaceTypeInt = 0;
    }
}