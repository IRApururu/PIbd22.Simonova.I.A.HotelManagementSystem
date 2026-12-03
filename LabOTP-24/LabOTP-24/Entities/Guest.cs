using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LabOTP_24.Entities;

public class Guest
{
    [Key]
    public int Id { get; internal set; }
    [Required]
    [Column(TypeName = "varchar(200)")]
    public string FullName { get; internal set; } = string.Empty;
    [Required]
    [Column(TypeName = "varchar(50)")]
    public string Passport { get; internal set; } = string.Empty;
    public bool IsRegular { get; internal set; }

    protected Guest() { }

    public static Guest CreateEntity(int id, string fullName, string passport, bool isRegular)
    {
        return new Guest
        {
            Id = id,
            FullName = fullName ?? string.Empty,
            Passport = passport ?? string.Empty,
            IsRegular = isRegular
        };
    }
}