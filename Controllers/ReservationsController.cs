namespace WebApplication4.Controllers;

using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using Models;


[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    // GET: /api/reservations?date=2026-05-10&status=confirmed&roomId=2
    [HttpGet]
    public IActionResult GetReservations([FromQuery] DateTime? date, [FromQuery] string? status, [FromQuery] int? roomId)
    {
        var query = InMemoryDataStore.Reservations.AsQueryable();

        if (date.HasValue) query = query.Where(r => r.Date.Date == date.Value.Date);
        if (!string.IsNullOrEmpty(status)) query = query.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
        if (roomId.HasValue) query = query.Where(r => r.RoomId == roomId.Value);

        return Ok(query.ToList());
    }

    // GET: /api/reservations/5
    [HttpGet("{id}")]
    public IActionResult GetReservationById(int id)
    {
        var reservation = InMemoryDataStore.Reservations.FirstOrDefault(r => r.Id == id);
        return reservation == null ? NotFound() : Ok(reservation);
    }

    // POST: /api/reservations
    [HttpPost]
    public IActionResult CreateReservation([FromBody] Reservation newReservation)
    {
        var room = InMemoryDataStore.Rooms.FirstOrDefault(r => r.Id == newReservation.RoomId);
        if (room == null) return NotFound(new { message = "sala nie istniej" });
        if (!room.IsActive) return BadRequest(new { message = "sala jest nieaktywna" });
        bool isConflict = InMemoryDataStore.Reservations.Any(r =>
            r.RoomId == newReservation.RoomId &&
            r.Date.Date == newReservation.Date.Date &&
            r.StartTime < newReservation.EndTime &&
            r.EndTime > newReservation.StartTime);

        if (isConflict) return Conflict(new { message = "konflikt dat" });

        newReservation.Id = InMemoryDataStore.Reservations.Any() ? InMemoryDataStore.Reservations.Max(r => r.Id) + 1 : 1;
        InMemoryDataStore.Reservations.Add(newReservation);

        return CreatedAtAction(nameof(GetReservationById), new { id = newReservation.Id }, newReservation);
    }

    // DELETE: /api/reservations/5
    [HttpDelete("{id}")]
    public IActionResult DeleteReservation(int id)
    {
        var reservation = InMemoryDataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null) return NotFound();

        InMemoryDataStore.Reservations.Remove(reservation);
        return NoContent();
    }
    
    // PUT: /api/reservations/5
    [HttpPut("{id}")]
    public IActionResult UpdateReservation(int id, [FromBody] Reservation updatedReservation)
    {
        var existingReservation = InMemoryDataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (existingReservation == null) return NotFound(new { message = "rezerwacja nie istniej" });

        var room = InMemoryDataStore.Rooms.FirstOrDefault(r => r.Id == updatedReservation.RoomId);
        if (room == null) return NotFound(new { message = "sala nie istnieje" });
        

        bool isConflict = InMemoryDataStore.Reservations.Any(r =>
            r.Id != id && 
            r.RoomId == updatedReservation.RoomId &&
            r.Date.Date == updatedReservation.Date.Date &&
            r.StartTime < updatedReservation.EndTime &&
            r.EndTime > updatedReservation.StartTime);

        if (isConflict) return Conflict(new { message = "rezerwacja naklada sie na inna" });

        existingReservation.RoomId = updatedReservation.RoomId;
        existingReservation.OrganizerName = updatedReservation.OrganizerName;
        existingReservation.Topic = updatedReservation.Topic;
        existingReservation.Date = updatedReservation.Date;
        existingReservation.StartTime = updatedReservation.StartTime;
        existingReservation.EndTime = updatedReservation.EndTime;
        existingReservation.Status = updatedReservation.Status;

        return Ok(existingReservation);
    }
}