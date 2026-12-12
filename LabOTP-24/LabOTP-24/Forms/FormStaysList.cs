using System;
using System.Linq;
using System.Windows.Forms;
using LabOTP_24.Repositories.Interfaces;
using Unity;

namespace LabOTP_24.Forms
{
    public partial class FormStaysList : Form
    {
        private readonly IStayRepository _repository;
        private readonly IUnityContainer _container;

        public FormStaysList(IStayRepository repository, IUnityContainer container)
        {
            InitializeComponent();
            _repository = repository;
            _container = container;
        }

        private void FormStaysList_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            dataGridViewStays.DataSource = _repository.ReadAll().ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var bookingRepo = _container.Resolve<IBookingRepository>();
            var form = new FormStayAdd(_repository, bookingRepo);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }
    }
}