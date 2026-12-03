using System.Collections.Generic;
using LabOTP_24.Entities;

namespace LabOTP_24.Repositories.Interfaces;

public interface IStayRepository
{
    IEnumerable<Stay> ReadAll();
    void Create(Stay stay);
}