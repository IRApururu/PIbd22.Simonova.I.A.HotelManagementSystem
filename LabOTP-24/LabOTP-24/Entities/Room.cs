using LabOTP_24.Entities.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LabOTP_24.Entities;

public class Room
{
    [Key]
    public int Id { get; internal set; }
    [Required]
    [Column(TypeName = "varchar(20)")]
    public string RoomNumber { get; internal set; } = string.Empty;
    public int Status { get; internal set; }
    [ForeignKey("RoomCategory")]
    public int RoomCategoryId { get; internal set; }

    protected Room() { }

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