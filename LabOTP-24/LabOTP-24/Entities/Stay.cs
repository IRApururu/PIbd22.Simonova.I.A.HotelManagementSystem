using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LabOTP_24.Entities;

public class Stay
{
    [Key]
    public int Id { get; internal set; }
    public DateTime CheckInDate { get; internal set; }
    public DateTime? CheckOutDate { get; internal set; }
    [ForeignKey("Booking")]
    public int? BookingId { get; internal set; }
    [ForeignKey("Guest")]
    public int GuestId { get; internal set; }
    [ForeignKey("Room")]
    public int RoomId { get; internal set; }

    protected Stay() { }

    public static Stay CreateOperation(int id, DateTime checkInDate, DateTime? checkOutDate, int? bookingId, int guestId, int roomId)
    {
        return new Stay
        {
            Id = id,
            CheckInDate = checkInDate,
            CheckOutDate = checkOutDate,
            BookingId = bookingId,
            GuestId = guestId,
            RoomId = roomId
        };
    }
}