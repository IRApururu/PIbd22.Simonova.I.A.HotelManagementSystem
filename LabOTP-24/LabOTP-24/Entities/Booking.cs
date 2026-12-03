using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LabOTP_24.Entities;

public class Booking
{
    [Key]
    public int Id { get; internal set; }
    [ForeignKey("Guest")]
    public int GuestId { get; internal set; }
    [ForeignKey("Room")]
    public int RoomId { get; internal set; }
    public DateTime StartDate { get; internal set; }
    public DateTime EndDate { get; internal set; }
    public int Status { get; internal set; }
    protected Booking() { }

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