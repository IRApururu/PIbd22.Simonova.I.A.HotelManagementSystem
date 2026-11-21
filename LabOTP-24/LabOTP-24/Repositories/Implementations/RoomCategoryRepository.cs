using System.Collections.Generic;
using LabOTP_24.Entities;
using LabOTP_24.Repositories.Interfaces;

namespace LabOTP_24.Repositories.Implementations;

internal class RoomCategoryRepository : IRoomCategoryRepository
{
    public IEnumerable<RoomCategory> ReadAll() => new List<RoomCategory>();
    public RoomCategory ReadById(int id) => RoomCategory.CreateEntity(id, "Люкс", 2, 5000m);
    public void Create(RoomCategory category) { }
    public void Update(RoomCategory category) { }
    public void Delete(int id) { }
}