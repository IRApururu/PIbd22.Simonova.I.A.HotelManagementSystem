using LabOTP_24.Entities.Enums;

namespace LabOTP_24.Entities;

public class Room
{
    public int Id { get; private set; }
    public string RoomNumber { get; private set; } = string.Empty;
    public int Status { get; private set; }
    public int RoomCategoryId { get; private set; }

    public static Room CreateEntity(int id, string roomNumber, int status, int roomCategoryId)
    {
        return new Room
        {
            Id = id,
            RoomNumber = roomNumber ?? string.Empty,
            Status = status,
            RoomCategoryId = roomCategoryId
        };
    }
}