using LabOTP_24.Data;
using LabOTP_24.Entities;
using LabOTP_24.Repositories.Interfaces;
using Serilog;
using System.Collections.Generic;

namespace LabOTP_24.Repositories.Implementations;

internal class ServiceProvisionRepository : IServiceProvisionRepository
{
    private readonly DataContext _context;
    private readonly ILogger _logger;

    public ServiceProvisionRepository(DataContext context, ILogger logger)
    {
        _context = context;
        _logger = logger;
    }

    public IEnumerable<ServiceProvision> ReadAll() => _context.ServiceProvisions.ToList();

    public void Create(ServiceProvision provision)
    {
        using var transaction = _context.Database.BeginTransaction();
        try
        {
            _logger.Information("Оказание услуги ID: {ServiceId} для проживания ID: {StayId}", provision.ServiceId, provision.StayId);
            _context.ServiceProvisions.Add(provision);
            _context.SaveChanges();

            transaction.Commit();
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Ошибка при добавлении услуги");
            transaction.Rollback();
            throw;
        }
    }
}