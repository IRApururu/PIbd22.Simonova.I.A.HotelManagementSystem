namespace LabOTP_24.Entities.Enums;

[System.Flags]
public enum ServiceType
{
    None = 0,
    MiniBar = 1,
    Laundry = 2,
    Transfer = 4,
    Other = 8
}