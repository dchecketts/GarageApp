namespace GarageApp.Services.Spaces;

public class ParkingSpace(int spaceType)
{
    public string ReadableSpace = spaceType switch
    {
        0 => "Motorcycle",
        1 => "Compact",
        3 => "Truck",
        _ => "Average"
    };

    private bool _isOccupied;

    public bool CheckOccupied()
    {
        return _isOccupied;
    }

    public void OccupySpace()
    {
        _isOccupied = true;
    }

    public void VacateSpace()
    {
        _isOccupied = false;
    }
}