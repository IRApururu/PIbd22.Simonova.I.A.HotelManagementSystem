using LabOTP_24.Entities;
using LabOTP_24.Repositories.Interfaces;
using System;
using System.Linq;
using System.Windows.Forms;
using Unity;

namespace LabOTP_24.Forms
{
    public partial class FormGuestsList : Form
    {
        private readonly IGuestRepository _repository;
        private readonly IUnityContainer _container;

        public FormGuestsList(IGuestRepository repository, IUnityContainer container)
        {
            InitializeComponent();
            _repository = repository;
            _container = container;
        }

        private void FormGuestsList_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            dataGridViewGuests.DataSource = _repository.ReadAll().ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = _container.Resolve<FormGuestEdit>();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewGuests.CurrentRow == null) return;

            int id = Convert.ToInt32(dataGridViewGuests.CurrentRow.Cells["Id"].Value);
            var guest = _repository.ReadById(id);

            if (guest != null)
            {
                var editForm = new FormGuestEdit(_repository, guest);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewGuests.CurrentRow == null) return;

            int id = Convert.ToInt32(dataGridViewGuests.CurrentRow.Cells["Id"].Value);

            var result = MessageBox.Show("Вы уверены, что хотите удалить этого гостя?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _repository.Delete(id);
                LoadData();
            }
        }
    }
}