using System;
using System.Collections.Generic;
using LabOTP_24.Entities;
using LabOTP_24.Repositories.Interfaces;

namespace LabOTP_24.Repositories.Implementations;

internal class StayRepository : IStayRepository
{
    public IEnumerable<Stay> ReadAll() => new List<Stay>();
    public void Create(Stay stay) { }
}