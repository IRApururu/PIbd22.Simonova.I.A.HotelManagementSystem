using LabOTP_24.Data;
using LabOTP_24.Entities;
using LabOTP_24.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Collections.Generic;

namespace LabOTP_24.Repositories.Implementations;

internal class RoomRepository : IRoomRepository
{
    private readonly DataContext _context;
    private readonly ILogger _logger;

    public RoomRepository(DataContext context, ILogger logger)
    {
        _context = context;
        _logger = logger;
    }

    public IEnumerable<Room> ReadAll() => _context.Rooms.ToList();
    public Room ReadById(int id) => _context.Rooms.Find(id);

    public void Create(Room room)
    {
        _logger.Information("Добавление номера: {RoomNumber}", room.RoomNumber);
        _context.Rooms.Add(room);
        _context.SaveChanges();
    }

    public void Update(Room room)
    {
        var existing = _context.Rooms.Find(room.Id);
        if (existing != null)
        {
            _context.Entry(existing).State = EntityState.Detached;
        }
        _context.Rooms.Update(room);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        _logger.Information("Удаление номера ID: {Id}", id);
        var room = _context.Rooms.Find(id);
        if (room != null)
        {
            _context.Rooms.Remove(room);
            _context.SaveChanges();
        }
    }
}