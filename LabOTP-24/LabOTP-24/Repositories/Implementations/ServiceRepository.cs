using System.Collections.Generic;
using LabOTP_24.Entities;
using LabOTP_24.Repositories.Interfaces;

namespace LabOTP_24.Repositories.Implementations;

internal class ServiceRepository : IServiceRepository
{
    public IEnumerable<Service> ReadAll() => new List<Service>();
    public Service ReadById(int id) => Service.CreateEntity(id, "Трансфер", 1000m, 4);
    public void Create(Service service) { }
    public void Update(Service service) { }
    public void Delete(int id) { }
}