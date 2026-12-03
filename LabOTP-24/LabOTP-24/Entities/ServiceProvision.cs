using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LabOTP_24.Entities;

public class ServiceProvision
{
    [Key]
    public int Id { get; internal set; }
    public int Quantity { get; internal set; }
    [ForeignKey("Stay")]
    public int StayId { get; internal set; }
    [ForeignKey("Service")]
    public int ServiceId { get; internal set; }

    protected ServiceProvision() { }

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