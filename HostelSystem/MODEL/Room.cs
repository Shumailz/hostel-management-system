namespace HostelSystem.MODEL
{
    public class Room
    {
        public string RoomType { get; set; }
        public int? Capacity { get; set; }
        public int RoomPrice { get; set; }

        public Room()
        {
            RoomType = "";
            Capacity = null;
            RoomPrice = 0;
        }

        public Room(string roomType, int? capacity, int roomPrice)
        {
            RoomType = roomType;
            Capacity = capacity;
            RoomPrice = roomPrice;
        }
    }
}
