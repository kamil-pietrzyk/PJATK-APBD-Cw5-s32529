using Microsoft.AspNetCore.Mvc;
using PJATK_APBD_Cw5_s32529.Models;

namespace PJATK_APBD_Cw5_s32529.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    // 1. GET /api/rooms
    // GET /api/rooms?minCapacity=20&hasProjector=true&activeOnly=true
    [HttpGet]
    public IActionResult GetRooms([FromQuery] int? minCapacity, [FromQuery] bool? hasProjector, [FromQuery] bool? activeOnly)
    {
        var rooms = DataStore.Rooms.AsQueryable();
        
        if (minCapacity.HasValue)
            rooms = rooms.Where(r => r.Capacity >= minCapacity.Value);
        
        if (hasProjector.HasValue)
            rooms = rooms.Where(r => r.HasProjector == hasProjector.Value);
        
        if (activeOnly.HasValue && activeOnly.Value)
            rooms = rooms.Where(r => r.IsActive);

        return Ok(rooms.ToList()); // Status 200
    }

    // 2. GET /api/rooms/{id}
    [HttpGet("{id}")]
    public IActionResult GetRoom(int id)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null)
            return NotFound($"Sala o ID {id} nie istnieje."); // Status 404

        return Ok(room); // Status 200
    }

    // 3. GET /api/rooms/building/{buildingCode}
    [HttpGet("building/{buildingCode}")]
    public IActionResult GetRoomsByBuilding(string buildingCode)
    {
        var rooms = DataStore.Rooms
            .Where(r => r.BuildingCode.Equals(buildingCode, StringComparison.OrdinalIgnoreCase))
            .ToList();
        
        if (rooms.Count == 0)
            return NotFound($"Brak sal dla budynku o kodzie {buildingCode}.");

        return Ok(rooms); // Status 200
    }

    // 4. POST /api/rooms
    [HttpPost]
    public IActionResult CreateRoom([FromBody] Room room)
    {
        // [ApiController] sprawdza walidację
        
        int newId = DataStore.Rooms.Any() ? DataStore.Rooms.Max(r => r.Id) + 1 : 1;
        room.Id = newId;

        DataStore.Rooms.Add(room);

        // Status 201 Created + link do pobrania nowej sali
        return CreatedAtAction(nameof(GetRoom), new { id = room.Id }, room);
    }

    // 5. PUT /api/rooms/{id}
    [HttpPut("{id}")]
    public IActionResult UpdateRoom(int id, [FromBody] Room updatedRoom)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null)
            return NotFound($"Sala o ID {id} nie istnieje."); // Status 404
        
        room.Name = updatedRoom.Name;
        room.BuildingCode = updatedRoom.BuildingCode;
        room.Floor = updatedRoom.Floor;
        room.Capacity = updatedRoom.Capacity;
        room.HasProjector = updatedRoom.HasProjector;
        room.IsActive = updatedRoom.IsActive;

        return Ok(room); // Status 200
    }

    // 6. DELETE /api/rooms/{id}
    [HttpDelete("{id}")]
    public IActionResult DeleteRoom(int id)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null)
            return NotFound($"Sala o ID {id} nie istnieje."); // Status 404
        
        bool hasReservations = DataStore.Reservations.Any(r => r.RoomId == id);
        if (hasReservations)
            return Conflict("Nie można usunąć sali, ponieważ ma ona przypisane rezerwacje."); // Status 409

        DataStore.Rooms.Remove(room);
        return NoContent(); // Status 204
    }
}