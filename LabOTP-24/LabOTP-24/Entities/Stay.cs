using System;

namespace LabOTP_24.Entities;

public class Stay
{
    public int Id { get; private set; }
    public DateTime CheckInDate { get; private set; }
    public DateTime? CheckOutDate { get; private set; }
    public int GuestId { get; private set; }
    public int RoomId { get; private set; }

    public static Stay CreateOperation(int id, DateTime checkInDate, DateTime? checkOutDate, int guestId, int roomId)
    {
        return new Stay
        {
            Id = id,
            CheckInDate = checkInDate,
            CheckOutDate = checkOutDate,
            GuestId = guestId,
            RoomId = roomId
        };
    }
}