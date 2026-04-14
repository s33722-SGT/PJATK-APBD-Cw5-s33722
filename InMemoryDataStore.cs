namespace WebApplication4;

using System;
using System.Collections.Generic;
using Models;



public static class InMemoryDataStore
{
    public static List<Room> Rooms { get; set; } = new()
    {
        new Room { Id = 1, Name = "Lab 101", BuildingCode = "A", Floor = 1, Capacity = 15, HasProjector = true, IsActive = true },
        new Room { Id = 2, Name = "Sala 204", BuildingCode = "B", Floor = 2, Capacity = 24, HasProjector = true, IsActive = true },
        new Room { Id = 3, Name = "Sala 357", BuildingCode = "A", Floor = 3, Capacity = 5, HasProjector = true, IsActive = true },
        new Room { Id = 4, Name = "Sala 358", BuildingCode = "B", Floor = 3, Capacity = 16, HasProjector = true, IsActive = true },
        new Room { Id = 5, Name = "Sala 121", BuildingCode = "B", Floor = 1, Capacity = 16, HasProjector = true, IsActive = true }
    };

    public static List<Reservation> Reservations { get; set; } = new()
    {
        new Reservation { Id = 1, RoomId = 1, OrganizerName = "Jan Nowak", Topic = "PPJ", Date = new DateTime(2026, 5, 10), StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(10, 0, 0), Status = "confirmed" },
        new Reservation { Id = 2, RoomId = 2, OrganizerName = "Jan Nowak", Topic = "PCO", Date = new DateTime(2026, 5, 10), StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(10, 0, 0), Status = "confirmed" },
        new Reservation { Id = 3, RoomId = 3, OrganizerName = "Jan Nowak", Topic = "SOP", Date = new DateTime(2026, 1, 29), StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(10, 0, 0), Status = "confirmed" }
    };
}