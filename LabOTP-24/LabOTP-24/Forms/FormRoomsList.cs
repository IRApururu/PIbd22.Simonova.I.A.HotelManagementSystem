using System;
using System.Linq;
using System.Windows.Forms;
using LabOTP_24.Repositories.Interfaces;
using Unity;

namespace LabOTP_24.Forms
{
    public partial class FormRoomsList : Form
    {
        private readonly IRoomRepository _repository;
        private readonly IUnityContainer _container;

        public FormRoomsList(IRoomRepository repository, IUnityContainer container)
        {
            InitializeComponent();
            _repository = repository;
            _container = container;
        }

        private void FormRoomsList_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            dataGridViewRooms.DataSource = _repository.ReadAll().ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = _container.Resolve<FormRoomEdit>();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewRooms.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridViewRooms.CurrentRow.Cells["Id"].Value);
            var room = _repository.ReadById(id);

            if (room != null)
            {
                var categoryRepo = _container.Resolve<IRoomCategoryRepository>();
                var editForm = new FormRoomEdit(_repository, categoryRepo, room);
                if (editForm.ShowDialog() == DialogResult.OK) LoadData();
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewRooms.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridViewRooms.CurrentRow.Cells["Id"].Value);

            if (MessageBox.Show("Удалить этот номер?", "Вопрос", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _repository.Delete(id);
                LoadData();
            }
        }
    }
}