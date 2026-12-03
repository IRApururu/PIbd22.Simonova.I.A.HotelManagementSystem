using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LabOTP_24.Entities;

public class RoomCategory
{
    [Key]
    public int Id { get; internal set; }
    [Required]
    [Column(TypeName = "varchar(100)")]
    public string Name { get; internal set; } = string.Empty;
    public int Capacity { get; internal set; }
    [Column(TypeName = "numeric(10,2)")]
    public decimal BasePrice { get; internal set; }

    protected RoomCategory() { }

    public static RoomCategory CreateEntity(int id, string name, int capacity, decimal basePrice)
    {
        return new RoomCategory
        {
            Id = id,
            Name = name ?? string.Empty,
            Capacity = capacity,
            BasePrice = basePrice
        };
    }
}