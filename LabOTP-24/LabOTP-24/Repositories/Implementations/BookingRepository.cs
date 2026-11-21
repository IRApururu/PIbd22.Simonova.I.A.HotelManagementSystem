using System.Collections.Generic;
using LabOTP_24.Entities;
using LabOTP_24.Repositories.Interfaces;

namespace LabOTP_24.Repositories.Implementations
{
    internal class BookingRepository : IBookingRepository
    {
        public IEnumerable<Booking> ReadAll() => new List<Booking>();
        public void Create(Booking booking) { }
    }
}