namespace myapplication.Models
{
    public class ParkingSlot
    {
        public int SlotId { get; set; }
        public VehicleType Type { get; set; }
        public bool IsOccupied { get; set; }
        public Vehicle? ParkedVehicle { get; set; }
    }
}
