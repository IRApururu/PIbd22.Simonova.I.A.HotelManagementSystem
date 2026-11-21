using System;
using System.Linq;
using System.Windows.Forms;
using LabOTP_24.Repositories.Interfaces;
using Unity;

namespace LabOTP_24.Forms
{
    public partial class FormPaymentsList : Form
    {
        private readonly IPaymentRepository _repository;
        private readonly IUnityContainer _container;

        public FormPaymentsList(IPaymentRepository repository, IUnityContainer container)
        {
            InitializeComponent();
            _repository = repository;
            _container = container;
        }

        private void FormPaymentsList_Load(object sender, EventArgs e)
        {
            dataGridViewPayments.DataSource = _repository.ReadAll().ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = _container.Resolve<FormPaymentAdd>();
            if (form.ShowDialog() == DialogResult.OK)
                dataGridViewPayments.DataSource = _repository.ReadAll().ToList();
        }
    }
}