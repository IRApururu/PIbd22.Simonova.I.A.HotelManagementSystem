using LabOTP_24.Data;
using LabOTP_24.Entities;
using LabOTP_24.Repositories.Interfaces;
using Serilog;
using System.Collections.Generic;

namespace LabOTP_24.Repositories.Implementations
{
    internal class PaymentRepository : IPaymentRepository
    {
        private readonly DataContext _context;
        private readonly ILogger _logger;

        public PaymentRepository(DataContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Payment> ReadAll() => _context.Payments.ToList();

        public void Create(Payment payment)
        {
            _logger.Information("Проведение оплаты для проживания ID: {StayId}", payment.StayId);
            _context.Payments.Add(payment);
            _context.SaveChanges();
        }
    }
}