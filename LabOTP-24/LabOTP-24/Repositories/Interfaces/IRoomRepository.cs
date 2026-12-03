using System.Collections.Generic;
using LabOTP_24.Entities;

namespace LabOTP_24.Repositories.Interfaces;

public interface IRoomRepository
{
    IEnumerable<Room> ReadAll();
    Room ReadById(int id);
    void Create(Room room);
    void Update(Room room);
    void Delete(int id);
}