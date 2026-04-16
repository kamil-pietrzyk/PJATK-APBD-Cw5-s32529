using Microsoft.AspNetCore.Mvc;
using PJATK_APBD_Cw5_s32529.Models;

namespace PJATK_APBD_Cw5_s32529.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    // 1. GET /api/reservations
    // GET /api/reservations?date=2026-05-10&status=confirmed&roomId=2
    [HttpGet]
    public IActionResult GetReservations([FromQuery] DateTime? date, [FromQuery] string? status, [FromQuery] int? roomId)
    {
        var reservations = DataStore.Reservations.AsQueryable();

        if (date.HasValue)
            reservations = reservations.Where(r => r.Date.Date == date.Value.Date);
        
        if (!string.IsNullOrEmpty(status))
            reservations = reservations.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
        
        if (roomId.HasValue)
            reservations = reservations.Where(r => r.RoomId == roomId.Value);

        return Ok(reservations.ToList());
    }

    // 2. GET /api/reservations/{id}
    [HttpGet("{id}")]
    public IActionResult GetReservation(int id)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null)
            return NotFound($"Rezerwacja o ID {id} nie istnieje.");

        return Ok(reservation);
    }

    // 3. POST /api/reservations
    [HttpPost]
    public IActionResult CreateReservation([FromBody] Reservation reservation)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room == null)
            return BadRequest($"Sala o ID {reservation.RoomId} nie istnieje.");
        
        if (!room.IsActive)
            return BadRequest($"Sala o ID {reservation.RoomId} jest nieaktywna i nie można w niej dodawać rezerwacji.");

        // Omijanie anulowanych rezerwacji
        bool hasConflict = DataStore.Reservations.Any(r => 
            r.RoomId == reservation.RoomId &&
            r.Date.Date == reservation.Date.Date &&
            r.StartTime < reservation.EndTime && r.EndTime > reservation.StartTime &&
            r.Status != "cancelled"
        );

        if (hasConflict)
            return Conflict("409 Conflict: Istnieje już rezerwacja tej sali w podanym przedziale czasowym.");
        
        int newId = DataStore.Reservations.Any() ? DataStore.Reservations.Max(r => r.Id) + 1 : 1;
        reservation.Id = newId;

        DataStore.Reservations.Add(reservation);

        return CreatedAtAction(nameof(GetReservation), new { id = reservation.Id }, reservation);
    }

    // 4. PUT /api/reservations/{id}
    [HttpPut("{id}")]
    public IActionResult UpdateReservation(int id, [FromBody] Reservation updatedReservation)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null)
            return NotFound($"Rezerwacja o ID {id} nie istnieje.");

        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == updatedReservation.RoomId);
        if (room == null)
            return BadRequest($"Sala o ID {updatedReservation.RoomId} nie istnieje.");
        
        // Omijanie anulowanych rezerwacji, włacznie z aktualnie rozpatrywaną
        bool hasConflict = DataStore.Reservations.Any(r => 
            r.Id != id &&
            r.RoomId == updatedReservation.RoomId &&
            r.Date.Date == updatedReservation.Date.Date &&
            r.StartTime < updatedReservation.EndTime && r.EndTime > updatedReservation.StartTime &&
            r.Status != "cancelled"
        );

        if (hasConflict)
            return Conflict("Zaktualizowane godziny kolidują z inną rezerwacją.");

        // Aktualizacja całej rezerwacji
        reservation.RoomId = updatedReservation.RoomId;
        reservation.OrganizerName = updatedReservation.OrganizerName;
        reservation.Topic = updatedReservation.Topic;
        reservation.Date = updatedReservation.Date;
        reservation.StartTime = updatedReservation.StartTime;
        reservation.EndTime = updatedReservation.EndTime;
        reservation.Status = updatedReservation.Status;

        return Ok(reservation);
    }

    // 5. DELETE /api/reservations/{id}
    [HttpDelete("{id}")]
    public IActionResult DeleteReservation(int id)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null)
            return NotFound($"Rezerwacja o ID {id} nie istnieje.");

        DataStore.Reservations.Remove(reservation);
        return NoContent(); // 204 No Content
    }
}