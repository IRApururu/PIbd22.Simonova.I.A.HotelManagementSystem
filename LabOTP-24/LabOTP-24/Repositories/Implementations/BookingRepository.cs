using LabOTP_24.Data;
using LabOTP_24.Entities;
using LabOTP_24.Repositories.Interfaces;
using Serilog;
using System.Collections.Generic;

namespace LabOTP_24.Repositories.Implementations
{
    internal class BookingRepository : IBookingRepository
    {
        private readonly DataContext _context;
        private readonly ILogger _logger;

        public BookingRepository(DataContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Booking> ReadAll() => _context.Bookings.ToList();

        public void Create(Booking booking)
        {
            _logger.Information("Создание брони для гостя ID: {GuestId}", booking.GuestId);
            _context.Bookings.Add(booking);
            _context.SaveChanges();
        }
    }
}