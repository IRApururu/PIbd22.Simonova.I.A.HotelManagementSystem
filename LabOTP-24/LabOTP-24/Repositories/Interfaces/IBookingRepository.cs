using System.Collections.Generic;
using LabOTP_24.Entities;

namespace LabOTP_24.Repositories.Interfaces
{
    public interface IBookingRepository
    {
        IEnumerable<Booking> ReadAll();
        void Create(Booking booking);
    }
}