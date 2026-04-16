using PJATK_APBD_Cw5_s32529.Models;

namespace PJATK_APBD_Cw5_s32529;

public static class DataStore
{
    // Statyczna lista sal (od razu z 5 przykładowymi rekordami)
    public static List<Room> Rooms { get; set; } = new List<Room>
    {
        new Room { Id = 1, Name = "Sala 101", BuildingCode = "A", Floor = 1, Capacity = 30, HasProjector = true, IsActive = true },
        new Room { Id = 2, Name = "Lab 204", BuildingCode = "B", Floor = 2, Capacity = 24, HasProjector = true, IsActive = true },
        new Room { Id = 3, Name = "Sala 301", BuildingCode = "A", Floor = 3, Capacity = 15, HasProjector = false, IsActive = true },
        new Room { Id = 4, Name = "Magazyn", BuildingCode = "C", Floor = -1, Capacity = 5, HasProjector = false, IsActive = false },
        new Room { Id = 5, Name = "Aula Główna", BuildingCode = "A", Floor = 0, Capacity = 150, HasProjector = true, IsActive = true }
    };

    // Statyczna lista rezerwacji (od razu z 5 przykładowymi rekordami)
    public static List<Reservation> Reservations { get; set; } = new List<Reservation>
    {
        new Reservation { Id = 1, RoomId = 1, OrganizerName = "Jan Kowalski", Topic = "Wykład ASP.NET", Date = new DateTime(2026, 5, 10), StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(10, 0, 0), Status = ReservationStatus.Confirmed },
        new Reservation { Id = 2, RoomId = 2, OrganizerName = "Anna Nowak", Topic = "Laboratorium C#", Date = new DateTime(2026, 5, 10), StartTime = new TimeSpan(10, 15, 0), EndTime = new TimeSpan(11, 45, 0), Status = ReservationStatus.Planned },
        new Reservation { Id = 3, RoomId = 1, OrganizerName = "Piotr Wiśniewski", Topic = "Konsultacje", Date = new DateTime(2026, 5, 11), StartTime = new TimeSpan(15, 0, 0), EndTime = new TimeSpan(16, 0, 0), Status = ReservationStatus.Confirmed },
        new Reservation { Id = 4, RoomId = 5, OrganizerName = "Jan Kowalski", Topic = "Wykład otwarty", Date = new DateTime(2026, 6, 20), StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(12, 0, 0), Status = ReservationStatus.Planned },
        new Reservation { Id = 5, RoomId = 3, OrganizerName = "Ewa Kopacz", Topic = "Spotkanie koła", Date = new DateTime(2026, 5, 15), StartTime = new TimeSpan(18, 0, 0), EndTime = new TimeSpan(20, 0, 0), Status = ReservationStatus.Cancelled }
    };
}