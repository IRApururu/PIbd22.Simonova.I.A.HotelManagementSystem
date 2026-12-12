using LabOTP_24.Data;
using LabOTP_24.Entities;
using LabOTP_24.Repositories.Interfaces;
using System.Collections.Generic;
using Serilog;

namespace LabOTP_24.Repositories.Implementations;

internal class GuestRepository : IGuestRepository
{
    private readonly DataContext _context;
    private readonly ILogger _logger;

    public GuestRepository(DataContext context, ILogger logger)
    {
        _context = context;
        _logger = logger;
    }

    public IEnumerable<Guest> ReadAll() => _context.Guests.ToList();
    public Guest ReadById(int id) => _context.Guests.Find(id);

    public void Create(Guest guest)
    {
        _logger.Information("Добавление гостя: {Name}", guest.FullName);
        _context.Guests.Add(guest);
        _context.SaveChanges();
    }

    public void Update(Guest guest)
    {
        _logger.Information("Обновление гостя ID: {Id}", guest.Id);

        var existingGuest = _context.Guests.Find(guest.Id);

        if (existingGuest != null)
        {
            existingGuest.FullName = guest.FullName;
            existingGuest.Passport = guest.Passport;
            existingGuest.IsRegular = guest.IsRegular;

            _context.SaveChanges();
        }
    }

    public void Delete(int id)
    {
        _logger.Information("Удаление гостя ID: {Id}", id);
        var guest = _context.Guests.Find(id);
        if (guest != null)
        {
            _context.Guests.Remove(guest);
            _context.SaveChanges();
        }
    }
}