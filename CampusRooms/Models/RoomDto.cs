namespace CampusRooms.Models
{
    public class RoomDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";
        public int Seats { get; set; }
        public bool HasProjector { get; set; }
        public int? BuildingId { get; set; }
        public string? BuildingName { get; set; }

        public static RoomDto FromRoom(Room room)
        {
            return new RoomDto
            {
                Id = room.Id,
                Code = room.Code,
                Name = room.Name,
                Seats = room.Seats,
                HasProjector = room.HasProjector,
                BuildingId = room.BuildingId,
                BuildingName = room.Building?.Name
            };
        }
    }
}
