using System.Collections.Generic;
using LabOTP_24.Entities;
using LabOTP_24.Repositories.Interfaces;

namespace LabOTP_24.Repositories.Implementations
{
    internal class PaymentRepository : IPaymentRepository
    {
        public IEnumerable<Payment> ReadAll() => new List<Payment>();
        public void Create(Payment payment) { }
    }
}