using System.Collections.Generic;
using LabOTP_24.Entities;

namespace LabOTP_24.Repositories.Interfaces;

public interface IRoomCategoryRepository
{
    IEnumerable<RoomCategory> ReadAll();
    RoomCategory ReadById(int id);
    void Create(RoomCategory category);
    void Update(RoomCategory category);
    void Delete(int id);
}