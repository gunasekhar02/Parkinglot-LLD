using myapplication.Models;

namespace myapplication.Interfaces
{
    public interface IPricingStrategy
    {
        public decimal CalculateParkingFee(Ticket ticket, VehicleType vehicleType);
    }
}
