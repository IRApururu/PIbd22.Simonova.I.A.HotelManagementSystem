using System.Collections.Generic;
using LabOTP_24.Entities;

namespace LabOTP_24.Repositories.Interfaces;

public interface IServiceRepository
{
    IEnumerable<Service> ReadAll();
    Service ReadById(int id);
    void Create(Service service);
    void Update(Service service);
    void Delete(int id);
}