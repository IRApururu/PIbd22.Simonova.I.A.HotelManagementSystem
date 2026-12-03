using System.Collections.Generic;
using LabOTP_24.Entities;
using LabOTP_24.Repositories.Interfaces;

namespace LabOTP_24.Repositories.Implementations;

internal class GuestRepository : IGuestRepository
{
    public IEnumerable<Guest> ReadAll() => new List<Guest>();
    public Guest ReadById(int id) => Guest.CreateEntity(id, "Тест", "0000", false);
    public void Create(Guest guest) { }
    public void Update(Guest guest) { }
    public void Delete(int id) { }
}