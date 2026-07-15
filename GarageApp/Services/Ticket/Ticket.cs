namespace GarageApp.Services.Ticket;

public class Ticket(int id, string licensePlate, TimeSpan time)
{
    public int GetId()
    {
        return id;
    }

    public string GetLicencePlate()
    {
        return licensePlate;
    }

    public TimeSpan GetStartTime()
    {
        return time;
    }
}