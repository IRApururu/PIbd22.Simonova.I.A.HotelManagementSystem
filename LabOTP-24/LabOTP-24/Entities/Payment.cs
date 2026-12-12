using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LabOTP_24.Entities;

public class Payment
{
    [Key]
    public int Id { get; internal set; }
    [ForeignKey("Stay")]
    public int StayId { get; internal set; }
    [Column(TypeName = "numeric(10,2)")]
    public decimal Amount { get; internal set; }
    public DateTime PaymentDate { get; internal set; }
    protected Payment() { }

    public static Payment CreateOperation(int id, int stayId, decimal amount, DateTime paymentDate)
    {
        return new Payment
        {
            Id = id,
            StayId = stayId,
            Amount = amount,
            PaymentDate = paymentDate
        };
    }
}