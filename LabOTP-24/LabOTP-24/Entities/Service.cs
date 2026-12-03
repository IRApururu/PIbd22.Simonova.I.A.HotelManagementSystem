namespace LabOTP_24.Entities;

public class Service
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int Type { get; private set; }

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