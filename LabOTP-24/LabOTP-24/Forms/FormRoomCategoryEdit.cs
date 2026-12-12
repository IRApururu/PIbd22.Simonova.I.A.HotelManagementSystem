using LabOTP_24.Entities;
using LabOTP_24.Repositories.Interfaces;
using System;
using System.Windows.Forms;
using System.Xml.Linq;

namespace LabOTP_24.Forms
{
    public partial class FormRoomCategoryEdit : Form
    {
        private readonly IRoomCategoryRepository _repository;
        private int? _editId = null;

        public FormRoomCategoryEdit(IRoomCategoryRepository repository)
        {
            InitializeComponent();
            _repository = repository;
        }
        public FormRoomCategoryEdit(IRoomCategoryRepository repository, RoomCategory category) : this(repository)
        {
            _editId = category.Id;
            txtName.Text = category.Name;
            txtCapacity.Text = category.Capacity.ToString();
            txtBasePrice.Text = category.BasePrice.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Введите название!"); return; }
            if (!int.TryParse(txtCapacity.Text, out int capacity) || !decimal.TryParse(txtBasePrice.Text, out decimal price))
            {
                MessageBox.Show("Проверьте числа!"); return;
            }

            if (_editId.HasValue)
            {
                var updatedCategory = RoomCategory.CreateEntity(_editId.Value, txtName.Text, capacity, price);
                _repository.Update(updatedCategory);
                MessageBox.Show("Категория обновлена!");
            }
            else
            {
                var newCategory = RoomCategory.CreateEntity(0, txtName.Text, capacity, price);
                _repository.Create(newCategory);
                MessageBox.Show("Категория добавлена!");
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}