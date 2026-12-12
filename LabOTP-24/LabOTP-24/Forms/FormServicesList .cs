using System;
using System.Linq;
using System.Windows.Forms;
using LabOTP_24.Repositories.Interfaces;
using Unity;

namespace LabOTP_24.Forms
{
    public partial class FormServicesList : Form
    {
        private readonly IServiceRepository _repository;
        private readonly IUnityContainer _container;

        public FormServicesList(IServiceRepository repository, IUnityContainer container)
        {
            InitializeComponent();
            _repository = repository;
            _container = container;
        }

        private void FormServicesList_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            dataGridViewServices.DataSource = _repository.ReadAll().ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = _container.Resolve<FormServiceEdit>();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewServices.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridViewServices.CurrentRow.Cells["Id"].Value);
            var service = _repository.ReadById(id);

            if (service != null)
            {
                var editForm = new FormServiceEdit(_repository, service);
                if (editForm.ShowDialog() == DialogResult.OK) LoadData();
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewServices.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridViewServices.CurrentRow.Cells["Id"].Value);

            if (MessageBox.Show("Удалить эту услугу?", "Вопрос", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _repository.Delete(id);
                LoadData();
            }
        }
    }
}