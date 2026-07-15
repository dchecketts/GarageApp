namespace GarageApp.Services.Vehicles;

public abstract class Vehicle(string licensePlate, string make, string model, string year, string color)
{
    public int SpaceTypeInt { get; protected set; }

    public string LicensePlate { get; } = licensePlate;

    public string GetDescription => $"{color} {year} {make} {model}";


    protected abstract void SetSpaceTypeInt();
}