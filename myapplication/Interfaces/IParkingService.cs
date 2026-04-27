using myapplication.Models;

namespace myapplication.Interfaces
{
    public interface IParkingService
    {
        public Ticket ParkVehicle(Vehicle vehicle);

        public string UnParkVehicle(string vehicleNumber);

        public object GetStatus();

        public string GetVehicleStatus(string vehicleNumber);
    }
}
