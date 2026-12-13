using LabOTP_24.Data;
using LabOTP_24.Forms;
using LabOTP_24.Repositories.Implementations;
using LabOTP_24.Repositories.Interfaces;
using LabOTP_24.Services;
using Serilog;
using System;
using System.Text;
using System.Windows.Forms;
using Unity;
using Unity.Injection;

namespace LabOTP_24
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            Log.Logger = new LoggerConfiguration()
                .WriteTo.File("Logs/log.txt", rollingInterval: RollingInterval.Day)
                .CreateLogger();

            ApplicationConfiguration.Initialize();

            var container = CreateContainer();

            Application.Run(container.Resolve<MainForm>());
        }

        private static IUnityContainer CreateContainer()
        {
            var container = new UnityContainer();

            string connString = "Host=localhost;Port=5432;Database=hotel_db;Username=postgres;Password=12345";

            container.RegisterType<DataContext>(new InjectionConstructor(connString));
            container.RegisterInstance<ILogger>(Log.Logger);
            container.RegisterType<ReportService>();

            container.RegisterType<IGuestRepository, GuestRepository>();
            container.RegisterType<IRoomRepository, RoomRepository>();
            container.RegisterType<IRoomCategoryRepository, RoomCategoryRepository>();
            container.RegisterType<IServiceRepository, ServiceRepository>();
            container.RegisterType<IStayRepository, StayRepository>();
            container.RegisterType<IServiceProvisionRepository, ServiceProvisionRepository>();

            container.RegisterType<IBookingRepository, BookingRepository>();
            container.RegisterType<IPaymentRepository, PaymentRepository>();

            // Формы
            container.RegisterType<MainForm>();

            container.RegisterType<FormGuestsList>();
            container.RegisterType<FormGuestEdit>();

            container.RegisterType<FormRoomsList>();
            container.RegisterType<FormRoomEdit>();

            container.RegisterType<FormRoomCategoriesList>();
            container.RegisterType<FormRoomCategoryEdit>();

            container.RegisterType<FormServicesList>();
            container.RegisterType<FormServiceEdit>();

            container.RegisterType<FormStaysList>();
            container.RegisterType<FormStayAdd>();

            container.RegisterType<FormServiceProvisionsList>();
            container.RegisterType<FormServiceProvisionAdd>();

            container.RegisterType<FormBookingsList>();
            container.RegisterType<FormBookingAdd>();
            container.RegisterType<FormPaymentsList>();
            container.RegisterType<FormPaymentAdd>();

            container.RegisterType<FormReportWord>();
            container.RegisterType<FormReportExcel>();
            container.RegisterType<FormReportPdf>();

            return container;
        }
    }
}