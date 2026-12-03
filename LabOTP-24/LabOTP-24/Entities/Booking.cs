using System;

namespace LabOTP_24.Entities;

public class Booking
{
    public int Id { get; private set; }
    public int GuestId { get; private set; }
    public int RoomId { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public int Status { get; private set; }

    public static Booking CreateOperation(int id, int guestId, int roomId, DateTime startDate, DateTime endDate, int status)
    {
        return new Booking
        {
            Id = id,
            GuestId = guestId,
            RoomId = roomId,
            StartDate = startDate,
            EndDate = endDate,
            Status = status
        };
    }
}