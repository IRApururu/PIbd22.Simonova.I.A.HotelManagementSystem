using LabOTP_24.Builders;
using LabOTP_24.Entities;
using LabOTP_24.Repositories.Interfaces;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LabOTP_24.Services
{
    public class ReportService
    {
        private readonly IGuestRepository _guestRepo;
        private readonly IStayRepository _stayRepo;
        private readonly IBookingRepository _bookingRepo;
        private readonly IPaymentRepository _paymentRepo;
        private readonly IServiceProvisionRepository _provisionRepo;
        private readonly IRoomRepository _roomRepo;
        private readonly IServiceRepository _serviceRepo;
        private readonly IRoomCategoryRepository _categoryRepo;
        private readonly ILogger _logger;

        public ReportService(
            IGuestRepository guestRepo,
            IStayRepository stayRepo,
            IBookingRepository bookingRepo,
            IPaymentRepository paymentRepo,
            IServiceProvisionRepository provisionRepo,
            IRoomRepository roomRepo,
            IServiceRepository serviceRepo,
            IRoomCategoryRepository categoryRepo,
            ILogger logger)
        {
            _guestRepo = guestRepo;
            _stayRepo = stayRepo;
            _bookingRepo = bookingRepo;
            _paymentRepo = paymentRepo;
            _provisionRepo = provisionRepo;
            _roomRepo = roomRepo;
            _serviceRepo = serviceRepo;
            _categoryRepo = categoryRepo;
            _logger = logger;
        }

        public void GenerateWordReport(string path, bool includeGuests, bool includeRooms, bool includeServices, bool includeCategories)
        {
            try
            {
                using (var wordBuilder = new WordBuilder(path))
                {
                    if (includeGuests)
                    {
                        var guests = _guestRepo.ReadAll().ToList();
                        var headers = new[] { "ID", "ФИО", "Паспорт", "Постоянный" };
                        var rows = guests.Select(g => new[] { g.Id.ToString(), g.FullName, g.Passport, g.IsRegular ? "Да" : "Нет" }).ToList();

                        wordBuilder.AddHeader("Справочник: Гости");
                        wordBuilder.AddTable(headers, rows);
                    }

                    if (includeRooms)
                    {
                        var rooms = _roomRepo.ReadAll().ToList();
                        var headers = new[] { "ID", "Номер", "Статус", "ID Категории" };
                        var rows = rooms.Select(r => new[] { r.Id.ToString(), r.RoomNumber, r.Status.ToString(), r.RoomCategoryId.ToString() }).ToList();

                        wordBuilder.AddHeader("Справочник: Номера");
                        wordBuilder.AddTable(headers, rows);
                    }

                    if (includeServices)
                    {
                        var services = _serviceRepo.ReadAll().ToList();
                        var headers = new[] { "ID", "Название", "Цена", "Тип" };
                        var rows = services.Select(s => new[] { s.Id.ToString(), s.Name, s.Price.ToString(), s.Type.ToString() }).ToList();

                        wordBuilder.AddHeader("Справочник: Услуги");
                        wordBuilder.AddTable(headers, rows);
                    }

                    if (includeCategories)
                    {
                        var categories = _categoryRepo.ReadAll().ToList();
                        var headers = new[] { "ID", "Название", "Вместимость", "Цена" };
                        var rows = categories.Select(c => new[] { c.Id.ToString(), c.Name, c.Capacity.ToString(), c.BasePrice.ToString() }).ToList();

                        wordBuilder.AddHeader("Справочник: Категории");
                        wordBuilder.AddTable(headers, rows);
                    }
                }

                _logger.Information("Word отчет сформирован: {Path}", path);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Ошибка Word отчета");
                throw;
            }
        }

        public void GenerateExcelReport(string path, DateTime from, DateTime to, List<int> selectedGuestIds)
        {
            try
            {
                var guests = _guestRepo.ReadAll()
                    .Where(g => selectedGuestIds.Contains(g.Id))
                    .ToList();

                var bookings = _bookingRepo.ReadAll()
                    .Where(b => b.StartDate <= to && b.EndDate >= from).ToList();

                var stays = _stayRepo.ReadAll()
                    .Where(s => s.CheckInDate >= from && s.CheckInDate <= to).ToList();

                var payments = _paymentRepo.ReadAll()
                    .Where(p => p.PaymentDate >= from && p.PaymentDate <= to).ToList();

                var headers = new[] { "Гость (ФИО)", "Паспорт", "Брони (шт.)", "Проживания (шт.)", "Оплачено (руб.)" };

                var rows = guests.Select(g => new[] {
                    g.FullName,
                    g.Passport,
                    bookings.Count(b => b.GuestId == g.Id).ToString(),
                    stays.Count(s => s.GuestId == g.Id).ToString(),
                    payments.Where(p => stays.Any(s => s.Id == p.StayId && s.GuestId == g.Id))
                        .Sum(p => p.Amount).ToString()
                }).ToList();

                var totalBookings = rows.Sum(r => int.Parse(r[2]));
                var totalStays = rows.Sum(r => int.Parse(r[3]));
                var totalPayments = rows.Sum(r => decimal.Parse(r[4]));

                new ExcelBuilder().CreateDocument(
                    path,
                    $"Отчет по операциям гостей ({from:dd.MM.yyyy} - {to:dd.MM.yyyy})",
                    rows,
                    headers,
                    new[] { "ИТОГО:", "", totalBookings.ToString(), totalStays.ToString(), totalPayments.ToString() }
                );

                _logger.Information("Excel отчет сформирован: {Path}", path);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Ошибка Excel отчета");
                throw;
            }
        }

        public void GeneratePdfReport(string path, DateTime date)
        {
            try
            {
                var staysOnDate = _stayRepo.ReadAll()
                    .Where(s => s.CheckInDate.Date == date.Date)
                    .Select(s => s.Id)
                    .ToList();

                var provisions = _provisionRepo.ReadAll()
                    .Where(p => staysOnDate.Contains(p.StayId))
                    .ToList();

                var services = _serviceRepo.ReadAll().ToList();

                var chartData = provisions
                    .GroupBy(p => p.ServiceId)
                    .Select(g => {
                        var name = services.FirstOrDefault(s => s.Id == g.Key)?.Name ?? $"Услуга {g.Key}";
                        return (Label: name, Value: (double)g.Sum(x => x.Quantity));
                    })
                    .ToList();

                if (!chartData.Any())
                {
                    chartData.Add(("Нет данных", 1));
                }

                new PdfBuilder()
                    .AddHeader($"Статистика услуг за {date:dd.MM.yyyy}")
                    .AddPieChart("Распределение", chartData)
                    .Build(path);

                _logger.Information("PDF отчет сформирован: {Path}", path);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Ошибка PDF отчета");
                throw;
            }
        }
        public IEnumerable<Guest> GetAllGuests()
        {
            return _guestRepo.ReadAll().ToList();
        }
    }
}