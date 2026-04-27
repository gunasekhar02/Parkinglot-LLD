using myapplication.Models;

namespace myapplication.Repository
{
    public class ParkingRepository
    {
        public ParkingLot ParkingLot { get; set; } = new ParkingLot();
        public List<Ticket> Tickets { get; set; } = new List<Ticket>();

        public ParkingRepository()
        {
            ParkingLot = new ParkingLot
            {
                Name = "City Center Parking",
                Floors = new List<ParkingFloor>()
            };

            for (int i = 1; i <= 3; i++)
            {
                var floor = new ParkingFloor
                {
                    FloorNumber = i,
                    ParkingSlots = new List<ParkingSlot>()
                };

                for (int j = 1; j <= 10; j++)
                {
                    floor.ParkingSlots.Add(new ParkingSlot
                    {
                        SlotId = j
                        ,
                        IsOccupied = false,
                        Type = j <= 2 ? VehicleType.Bike : j <= 7 ? VehicleType.Car :VehicleType.Truck
                    });
                }

                ParkingLot.Floors.Add(floor);
            }
        }
    }
}
