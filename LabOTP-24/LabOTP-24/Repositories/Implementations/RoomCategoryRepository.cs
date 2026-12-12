using LabOTP_24.Data;
using LabOTP_24.Entities;
using LabOTP_24.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Collections.Generic;


namespace LabOTP_24.Repositories.Implementations;

internal class RoomCategoryRepository : IRoomCategoryRepository
{
    private readonly DataContext _context;
    private readonly ILogger _logger;

    public RoomCategoryRepository(DataContext context, ILogger logger)
    {
        _context = context;
        _logger = logger;
    }

    public IEnumerable<RoomCategory> ReadAll() => _context.RoomCategories.ToList();
    public RoomCategory ReadById(int id) => _context.RoomCategories.Find(id);

    public void Create(RoomCategory category)
    {
        _logger.Information("Добавление категории: {Name}", category.Name);
        _context.RoomCategories.Add(category);
        _context.SaveChanges();
    }

    public void Update(RoomCategory category)
    {
        var existing = _context.RoomCategories.Find(category.Id);
        if (existing != null)
        {
            _context.Entry(existing).State = EntityState.Detached;
        }
        _context.RoomCategories.Update(category);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        _logger.Information("Удаление категории ID: {Id}", id);
        var category = _context.RoomCategories.Find(id);
        if (category != null)
        {
            _context.RoomCategories.Remove(category);
            _context.SaveChanges();
        }
    }
}