namespace myapplication.Models
{
    public class ParkingLot
    {
        public string Name { get; set; }
        public List<ParkingFloor> Floors { get; set; } = new();
    }
}
