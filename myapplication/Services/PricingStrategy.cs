using myapplication.Interfaces;
using myapplication.Models;

namespace myapplication.Services
{
    public class PricingStrategy : IPricingStrategy
    {
        public decimal CalculateParkingFee(Ticket ticket, VehicleType vehicleType)
        {
            if(ticket.ExitTime == null)
            {
                throw new InvalidOperationException("Exit time must be set to calculate parking fee.");
            }
            var hrs = (decimal)Math.Ceiling((ticket.ExitTime.Value - ticket.EntryTime).TotalHours);

            decimal rate = vehicleType switch
            {
                VehicleType.Bike => hrs * 10,
                VehicleType.Car => hrs * 20,
                VehicleType.Truck => hrs * 30,
                _ => 0
            };

            return rate;
        }
    }
}
