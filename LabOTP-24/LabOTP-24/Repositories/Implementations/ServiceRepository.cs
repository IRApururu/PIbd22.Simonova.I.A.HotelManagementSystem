using LabOTP_24.Data;
using LabOTP_24.Entities;
using LabOTP_24.Repositories.Interfaces;
using System.Collections.Generic;
using Serilog;

namespace LabOTP_24.Repositories.Implementations;

internal class ServiceRepository : IServiceRepository
{
    private readonly DataContext _context;
    private readonly ILogger _logger;

    public ServiceRepository(DataContext context, ILogger logger)
    {
        _context = context;
        _logger = logger;
    }

    public IEnumerable<Service> ReadAll() => _context.Services.ToList();
    public Service ReadById(int id) => _context.Services.Find(id);

    public void Create(Service service)
    {
        _logger.Information("Добавление услуги: {Name}", service.Name);
        _context.Services.Add(service);
        _context.SaveChanges();
    }

    public void Update(Service service)
    {
        _logger.Information("Обновление услуги ID: {Id}", service.Id);
        _context.Services.Update(service);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        _logger.Information("Удаление услуги ID: {Id}", id);
        var service = _context.Services.Find(id);
        if (service != null)
        {
            _context.Services.Remove(service);
            _context.SaveChanges();
        }
    }
}