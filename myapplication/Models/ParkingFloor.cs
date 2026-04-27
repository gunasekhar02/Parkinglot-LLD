namespace myapplication.Models
{
    public class ParkingFloor
    {
        public int FloorNumber { get; set; }
        public List<ParkingSlot> ParkingSlots { get; set; } = new();
    }
}
