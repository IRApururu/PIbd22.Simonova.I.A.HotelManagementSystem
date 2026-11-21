namespace LabOTP_24.Entities;

public class Guest
{
    public int Id { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public string Passport { get; private set; } = string.Empty;
    public bool IsRegular { get; private set; }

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