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

        public FormRoomCategoryEdit(IRoomCategoryRepository repository)
        {
            InitializeComponent();
            _repository = repository;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название категории!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtCapacity.Text, out int capacity) || !decimal.TryParse(txtBasePrice.Text, out decimal price))
            {
                MessageBox.Show("Вместимость должна быть целым числом, а цена — числом!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _repository.Create(RoomCategory.CreateEntity(0, txtName.Text, capacity, price));

            MessageBox.Show("Категория добавлена!");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}