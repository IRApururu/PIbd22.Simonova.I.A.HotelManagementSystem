using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LabOTP_24.Entities;

public class Service
{
    [Key]
    public int Id { get; internal set; }
    [Required]
    [Column(TypeName = "varchar(100)")]
    public string Name { get; internal set; } = string.Empty;
    [Column(TypeName = "numeric(10,2)")]
    public decimal Price { get; internal set; }
    public int Type { get; internal set; }

    protected Service() { }

    public static Service CreateEntity(int id, string name, decimal price, int type)
    {
        return new Service
        {
            Id = id,
            Name = name ?? string.Empty,
            Price = price,
            Type = type
        };
    }
}