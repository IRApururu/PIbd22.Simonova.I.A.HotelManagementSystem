namespace LabOTP_24.Entities;

public class ServiceProvision
{
    public int Id { get; private set; }
    public int Quantity { get; private set; }
    public int StayId { get; private set; }
    public int ServiceId { get; private set; }

    public static ServiceProvision CreateOperation(int id, int quantity, int stayId, int serviceId)
    {
        return new ServiceProvision
        {
            Id = id,
            Quantity = quantity,
            StayId = stayId,
            ServiceId = serviceId
        };
    }
}