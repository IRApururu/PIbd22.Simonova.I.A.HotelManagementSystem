using System.Collections.Generic;
using LabOTP_24.Entities;

namespace LabOTP_24.Repositories.Interfaces;

public interface IServiceProvisionRepository
{
    IEnumerable<ServiceProvision> ReadAll();
    void Create(ServiceProvision provision);
}