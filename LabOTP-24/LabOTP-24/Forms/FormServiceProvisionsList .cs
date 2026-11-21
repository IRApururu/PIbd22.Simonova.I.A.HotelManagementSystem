using System;
using System.Linq;
using System.Windows.Forms;
using LabOTP_24.Repositories.Interfaces;
using Unity;

namespace LabOTP_24.Forms
{
    public partial class FormServiceProvisionsList : Form
    {
        private readonly IServiceProvisionRepository _repository;
        private readonly IUnityContainer _container;

        public FormServiceProvisionsList(IServiceProvisionRepository repository, IUnityContainer container)
        {
            InitializeComponent();
            _repository = repository;
            _container = container;
        }

        private void FormServiceProvisionsList_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            dataGridViewProvisions.DataSource = _repository.ReadAll().ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = _container.Resolve<FormServiceProvisionAdd>();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }
    }
}