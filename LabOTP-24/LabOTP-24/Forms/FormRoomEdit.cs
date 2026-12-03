using System;
using System.Windows.Forms;
using LabOTP_24.Entities;
using LabOTP_24.Repositories.Interfaces;

namespace LabOTP_24.Forms
{
    public partial class FormRoomEdit : Form
    {
        private readonly IRoomRepository _repository;

        public FormRoomEdit(IRoomRepository repository)
        {
            InitializeComponent();
            _repository = repository;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRoomNumber.Text))
            {
                MessageBox.Show("Введите номер комнаты!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _repository.Create(Room.CreateEntity(0, txtRoomNumber.Text, 0, 1));

            MessageBox.Show("Номер добавлен!");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}