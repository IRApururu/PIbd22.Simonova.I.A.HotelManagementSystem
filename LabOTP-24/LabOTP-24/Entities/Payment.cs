using System;

namespace LabOTP_24.Entities;

public class Payment
{
    public int Id { get; private set; }
    public int StayId { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime PaymentDate { get; private set; }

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