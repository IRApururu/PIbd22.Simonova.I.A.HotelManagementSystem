using LabOTP_24.Data;
using LabOTP_24.Entities;
using LabOTP_24.Repositories.Interfaces;
using Serilog;
using System;
using System.Collections.Generic;

namespace LabOTP_24.Repositories.Implementations;

internal class StayRepository : IStayRepository
{
    private readonly DataContext _context;
    private readonly ILogger _logger;

    public StayRepository(DataContext context, ILogger logger)
    {
        _context = context;
        _logger = logger;
    }

    public IEnumerable<Stay> ReadAll() => _context.Stays.ToList();

    public void Create(Stay stay)
    {
        _logger.Information("Заселение гостя ID: {GuestId} в номер ID: {RoomId}", stay.GuestId, stay.RoomId);
        _context.Stays.Add(stay);
        _context.SaveChanges();
    }
}