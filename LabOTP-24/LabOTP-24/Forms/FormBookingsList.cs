using System;
using System.Linq;
using System.Windows.Forms;
using LabOTP_24.Repositories.Interfaces;
using Unity;

namespace LabOTP_24.Forms
{
    public partial class FormBookingsList : Form
    {
        private readonly IBookingRepository _repository;
        private readonly IUnityContainer _container;

        public FormBookingsList(IBookingRepository repository, IUnityContainer container)
        {
            InitializeComponent();
            _repository = repository;
            _container = container;
        }

        private void FormBookingsList_Load(object sender, EventArgs e)
        {
            dataGridViewBookings.DataSource = _repository.ReadAll().ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = _container.Resolve<FormBookingAdd>();
            if (form.ShowDialog() == DialogResult.OK)
                dataGridViewBookings.DataSource = _repository.ReadAll().ToList();
        }
    }
}