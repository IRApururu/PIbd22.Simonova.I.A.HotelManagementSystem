using System;
using System.Linq;
using System.Windows.Forms;
using LabOTP_24.Repositories.Interfaces;
using Unity;

namespace LabOTP_24.Forms
{
    public partial class FormRoomCategoriesList : Form
    {
        private readonly IRoomCategoryRepository _repository;
        private readonly IUnityContainer _container;

        public FormRoomCategoriesList(IRoomCategoryRepository repository, IUnityContainer container)
        {
            InitializeComponent();
            _repository = repository;
            _container = container;
        }

        private void FormRoomCategoriesList_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            dataGridViewCategories.DataSource = _repository.ReadAll().ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = _container.Resolve<FormRoomCategoryEdit>();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewCategories.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridViewCategories.CurrentRow.Cells["Id"].Value);
            var category = _repository.ReadById(id);

            if (category != null)
            {
                var editForm = new FormRoomCategoryEdit(_repository, category);
                if (editForm.ShowDialog() == DialogResult.OK) LoadData();
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewCategories.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridViewCategories.CurrentRow.Cells["Id"].Value);

            if (MessageBox.Show("Удалить эту категорию?", "Вопрос", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _repository.Delete(id);
                LoadData();
            }
        }
    }
}