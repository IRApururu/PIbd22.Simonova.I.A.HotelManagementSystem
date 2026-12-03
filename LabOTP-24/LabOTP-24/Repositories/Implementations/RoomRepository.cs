using System.Collections.Generic;
using LabOTP_24.Entities;
using LabOTP_24.Repositories.Interfaces;

namespace LabOTP_24.Repositories.Implementations;

internal class RoomRepository : IRoomRepository
{
    public IEnumerable<Room> ReadAll() => new List<Room>();
    public Room ReadById(int id) => Room.CreateEntity(id, "101", 0, 1);
    public void Create(Room room) { }
    public void Update(Room room) { }
    public void Delete(int id) { }
}