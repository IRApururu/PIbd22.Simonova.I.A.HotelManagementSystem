using System.Collections.Generic;
using LabOTP_24.Entities;
using LabOTP_24.Repositories.Interfaces;

namespace LabOTP_24.Repositories.Implementations;

internal class ServiceProvisionRepository : IServiceProvisionRepository
{
    public IEnumerable<ServiceProvision> ReadAll() => new List<ServiceProvision>();
    public void Create(ServiceProvision provision) { }
}