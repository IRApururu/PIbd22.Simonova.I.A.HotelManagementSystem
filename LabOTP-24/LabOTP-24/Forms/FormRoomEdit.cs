using System;
using System.Windows.Forms;
using LabOTP_24.Entities;
using LabOTP_24.Repositories.Interfaces;

namespace LabOTP_24.Forms
{
    public partial class FormRoomEdit : Form
    {
        private readonly IRoomRepository _repository;
        private readonly IRoomCategoryRepository _categoryRepository;
        private int? _editId = null;

        public FormRoomEdit(IRoomRepository repository, IRoomCategoryRepository categoryRepository)
        {
            InitializeComponent();
            _repository = repository;
            _categoryRepository = categoryRepository;

            LoadCategories();
        }
        public FormRoomEdit(IRoomRepository repository, IRoomCategoryRepository categoryRepository, Room room)
            : this(repository, categoryRepository)
        {
            _editId = room.Id;
            txtRoomNumber.Text = room.RoomNumber;
            cmbCategory.SelectedValue = room.RoomCategoryId;
        }
        private void LoadCategories()
        {
            var categories = _categoryRepository.ReadAll().ToList();
            if (categories.Count == 0)
            {
                MessageBox.Show("Сначала создайте хотя бы одну категорию номера!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            cmbCategory.DataSource = categories;
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "Id";
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRoomNumber.Text)) { MessageBox.Show("Введите номер!"); return; }

            if (cmbCategory.SelectedValue == null)
            {
                MessageBox.Show("Выберите категорию!", "Ошибка");
                return;
            }

            int categoryId = (int)cmbCategory.SelectedValue;

            if (_editId.HasValue)
            {
                var updatedRoom = Room.CreateEntity(_editId.Value, txtRoomNumber.Text, 0, categoryId);
                _repository.Update(updatedRoom);
                MessageBox.Show("Номер обновлен!", "Успех");
            }
            else
            {
                var newRoom = Room.CreateEntity(0, txtRoomNumber.Text, 0, categoryId);
                _repository.Create(newRoom);
                MessageBox.Show("Номер добавлен!", "Успех");
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}