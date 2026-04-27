namespace myapplication.Models
{
    public class Ticket
    {
        public Guid TikcetId { get; set; }
        public string VehicleNumber { get; set; }
        public DateTime EntryTime { get; set; }
        public DateTime? ExitTime { get; set; }

        public decimal ParkingFee { get; set; }
        public int SlotId { get; set; }

        public int FloorNumber { get; set; }    
    }
}
