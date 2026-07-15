using GarageApp.Services.Spaces;

namespace GarageApp.Services;

public class Floor
{
    private List<ParkingSpace> _parkingSpaces = [];
    private int _numberOfMotorcycleSpaces = 10;
    private int _numberOfCompactSpaces = 30;
    private int _numberOfAverageSpaces = 40;
    private int _numberOfTruckSpaces = 20;

    public void CreateFloor()
    {
        int i = 0;
        do
        {
            _parkingSpaces.Add(new ParkingSpace(0));
            i++;
        } while (i < _numberOfMotorcycleSpaces);

        i = 0;
        do
        {
            _parkingSpaces.Add(new ParkingSpace(1));
            i++;
        } while (i < _numberOfCompactSpaces);

        i = 0;
        do
        {
            _parkingSpaces.Add(new ParkingSpace(2));
            i++;
        } while (i < _numberOfAverageSpaces);

        i = 0;
        do
        {
            _parkingSpaces.Add(new ParkingSpace(3));
            i++;
        } while (i < _numberOfTruckSpaces);
    }
}