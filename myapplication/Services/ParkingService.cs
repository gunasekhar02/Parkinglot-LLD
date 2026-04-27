using myapplication.Interfaces;
using myapplication.Models;
using myapplication.Repository;
namespace myapplication.Services
{
    public class ParkingService:IParkingService
    {
        private readonly ParkingRepository _parkingRepository;
        private readonly IPricingStrategy _pricingStrategy;

        public ParkingService(ParkingRepository parkingRepository,IPricingStrategy pricingStrategy)
        {
            _parkingRepository = parkingRepository;
            _pricingStrategy = pricingStrategy;
        }

        public object GetStatus()
        {
            var floors = _parkingRepository.ParkingLot.Floors;
            return floors.Select(f => new
            {
                f.FloorNumber,
                Slots = f.ParkingSlots.Select(s => new
                {
                    s.SlotId,
                    s.IsOccupied,
                    Vehicle = s.ParkedVehicle?.VehicleNumber
                })
            }).ToList();
        }

        public string GetVehicleStatus(string vehicleNumber)
        {
            var floors = _parkingRepository.ParkingLot.Floors;
            foreach(var floor in floors)
            {
                var slot = floor.ParkingSlots.FirstOrDefault(s => s.ParkedVehicle!=null && s.ParkedVehicle!.VehicleNumber == vehicleNumber);
                if (slot != null)
                {
                    return $"Vehicle of Type {slot.Type} and VehicleNumber {vehicleNumber} is in slot {slot.SlotId} in Floor {floor.FloorNumber}";
                }
            }
            return "vehicle not found";
        }

        public Ticket ParkVehicle(Vehicle vehicle)
        {
            var floors = _parkingRepository.ParkingLot.Floors;
            foreach (var floor in floors)
            {
                var slot = floor.ParkingSlots.FirstOrDefault(s => !s.IsOccupied && s.Type == vehicle.Type);
                if (slot != null)
                {
                    slot.IsOccupied = true;
                    slot.ParkedVehicle = vehicle;
                    slot.Type = vehicle.Type;
                    var ticket = new Ticket
                    {
                        TikcetId = Guid.NewGuid(),
                        VehicleNumber = vehicle.VehicleNumber,
                        EntryTime = DateTime.Now,
                        SlotId = slot.SlotId,
                        FloorNumber = floor.FloorNumber
                    };
                    _parkingRepository.Tickets.Add(ticket);
                    return ticket;
                }
               

            }
            throw new Exception("No slot available");
        }
        public string UnParkVehicle(string vehicleNumber)
        {
            var ticket = _parkingRepository.Tickets.FirstOrDefault(t => t.VehicleNumber == vehicleNumber && t.ExitTime == null);
            if (ticket == null)
            {
                throw new Exception("Vehicle not found");
            }
            ticket.ExitTime = DateTime.Now;
            var floor = _parkingRepository.ParkingLot.Floors.FirstOrDefault(f => f.FloorNumber == ticket.FloorNumber);
            var slot = floor.ParkingSlots.FirstOrDefault(s => s.SlotId == ticket.SlotId);
            var price= _pricingStrategy.CalculateParkingFee(ticket, slot.Type);
            slot.IsOccupied = false;
            slot.ParkedVehicle = null;
            return $"Vehicle {vehicleNumber} unparked. Parking fee: {price:C}";
        }

        
    }
}
