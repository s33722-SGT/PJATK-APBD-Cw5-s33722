namespace WebApplication4.Controllers;

using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Models;


[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    // GET: /api/rooms?minCapacity=20&hasProjector=true&activeOnly=true
    [HttpGet]
    public IActionResult GetRooms([FromQuery] int? minCapacity, [FromQuery] bool? hasProjector, [FromQuery] bool? activeOnly)
    {
        var query = InMemoryDataStore.Rooms.AsQueryable();

        if (minCapacity.HasValue) query = query.Where(r => r.Capacity >= minCapacity.Value);
        if (hasProjector.HasValue) query = query.Where(r => r.HasProjector == hasProjector.Value);
        if (activeOnly.HasValue && activeOnly.Value) query = query.Where(r => r.IsActive);

        return Ok(query.ToList());
    }

    // GET: /api/rooms/5
    [HttpGet("{id}")]
    public IActionResult GetRoomById(int id)
    {
        var room = InMemoryDataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null)
            return NotFound();
        
        return Ok(room);
    }

    // GET: /api/rooms/building/A
    [HttpGet("building/{buildingCode}")]
    public IActionResult GetRoomsByBuilding(string buildingCode)
    {
        var rooms = InMemoryDataStore.Rooms
            .Where(r => r.BuildingCode.Equals(buildingCode, System.StringComparison.OrdinalIgnoreCase))
            .ToList();
        
        return Ok(rooms);
    }

    // POST: /api/rooms
    [HttpPost]
    public IActionResult CreateRoom([FromBody] Room newRoom)
    {
        int newId;
        if (InMemoryDataStore.Rooms.Any())
            newId = InMemoryDataStore.Rooms.Max(r => r.Id) + 1;
        else
            newId = 1;
        
        newRoom.Id = newId;
        InMemoryDataStore.Rooms.Add(newRoom);

        return CreatedAtAction(nameof(GetRoomById), new { id = newRoom.Id }, newRoom);
    }

    // PUT: /api/rooms/5
    [HttpPut("{id}")]
    public IActionResult UpdateRoom(int id, [FromBody] Room updatedRoom)
    {
        var existingRoom = InMemoryDataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (existingRoom == null)
            return NotFound();

        existingRoom.Name = updatedRoom.Name;
        existingRoom.BuildingCode = updatedRoom.BuildingCode;
        existingRoom.Floor = updatedRoom.Floor;
        existingRoom.Capacity = updatedRoom.Capacity;
        existingRoom.HasProjector = updatedRoom.HasProjector;
        existingRoom.IsActive = updatedRoom.IsActive;

        return Ok(existingRoom);
    }

    // DELETE: /api/rooms/5
    [HttpDelete("{id}")]
    public IActionResult DeleteRoom(int id)
    {
        var room = InMemoryDataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null)
            return NotFound();

        if (InMemoryDataStore.Reservations.Any(res => res.RoomId == id))
            return Conflict(new
            {
                message = "najpierw usun te sale z rezerwacji"
            });

        InMemoryDataStore.Rooms.Remove(room);
        return NoContent();
    }
}