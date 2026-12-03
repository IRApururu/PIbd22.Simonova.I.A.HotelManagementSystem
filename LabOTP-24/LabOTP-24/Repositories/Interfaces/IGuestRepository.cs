using System.Collections.Generic;
using LabOTP_24.Entities;

namespace LabOTP_24.Repositories.Interfaces;

public interface IGuestRepository
{
    IEnumerable<Guest> ReadAll();
    Guest ReadById(int id);
    void Create(Guest guest);
    void Update(Guest guest);
    void Delete(int id);
}