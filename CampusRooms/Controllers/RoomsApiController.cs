using CampusRooms.Data;
using CampusRooms.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusRooms.Controllers
{
    [ApiController]
    [Route("api/rooms")]
    public class RoomsApiController : ControllerBase
    {
        private readonly AppDbContext _db;

        public RoomsApiController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public ActionResult<List<RoomDto>> GetAll()
        {
            List<RoomDto> rooms = _db.Rooms
                .Include(r => r.Building)
                .OrderBy(r => r.Code)
                .Select(r => new RoomDto
                {
                    Id = r.Id,
                    Code = r.Code,
                    Name = r.Name,
                    Seats = r.Seats,
                    HasProjector = r.HasProjector,
                    BuildingId = r.BuildingId,
                    BuildingName = r.Building != null ? r.Building.Name : null
                })
                .ToList();
            return Ok(rooms);
        }

        [HttpGet("{id:int}")]
        public ActionResult<RoomDto> GetOne(int id)
        {
            Room? room = _db.Rooms
                .Include(r => r.Building)
                .FirstOrDefault(r => r.Id == id);
            if (room == null)
            {
                return NotFound();
            }
            return Ok(RoomDto.FromRoom(room));
        }

        [HttpPost]
        public ActionResult<RoomDto> Create(RoomInput input)
        {
            if (!BuildingExists(input.BuildingId))
            {
                ModelState.AddModelError(nameof(RoomInput.BuildingId), "There is no building with that id");
                return ValidationProblem(ModelState);
            }

            Room room = new Room
            {
                Code = input.Code,
                Name = input.Name,
                Seats = input.Seats,
                HasProjector = input.HasProjector,
                BuildingId = input.BuildingId
            };
            _db.Rooms.Add(room);
            try
            {
                _db.SaveChanges();
            }
            catch (DbUpdateException)
            {
                return Conflict(new { message = $"Another room already has the code {input.Code}" });
            }

            _db.Entry(room).Reference(r => r.Building).Load();
            RoomDto dto = RoomDto.FromRoom(room);
            return CreatedAtAction(nameof(GetOne), new { id = room.Id }, dto);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, RoomInput input)
        {
            Room? room = _db.Rooms.Find(id);
            if (room == null)
            {
                return NotFound();
            }

            if (!BuildingExists(input.BuildingId))
            {
                ModelState.AddModelError(nameof(RoomInput.BuildingId), "There is no building with that id");
                return ValidationProblem(ModelState);
            }

            room.Code = input.Code;
            room.Name = input.Name;
            room.Seats = input.Seats;
            room.HasProjector = input.HasProjector;
            room.BuildingId = input.BuildingId;
            try
            {
                _db.SaveChanges();
            }
            catch (DbUpdateException)
            {
                return Conflict(new { message = $"Another room already has the code {input.Code}" });
            }

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            Room? room = _db.Rooms.Find(id);
            if (room == null)
            {
                return NotFound();
            }
            _db.Rooms.Remove(room);
            _db.SaveChanges();
            return NoContent();
        }

        private bool BuildingExists(int? buildingId)
        {
            return buildingId != null && _db.Buildings.Any(b => b.Id == buildingId);
        }
    }
}
