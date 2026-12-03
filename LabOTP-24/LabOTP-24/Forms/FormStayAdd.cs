using System;
using System.Windows.Forms;
using LabOTP_24.Entities;
using LabOTP_24.Repositories.Interfaces;

namespace LabOTP_24.Forms
{
    public partial class FormStayAdd : Form
    {
        private readonly IStayRepository _repository;

        public FormStayAdd(IStayRepository repository)
        {
            InitializeComponent();
            _repository = repository;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtGuestId.Text) || string.IsNullOrWhiteSpace(txtRoomId.Text))
            {
                MessageBox.Show("Заполните ID гостя и ID номера!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtGuestId.Text, out int guestId) || !int.TryParse(txtRoomId.Text, out int roomId))
            {
                MessageBox.Show("ID должны быть целыми числами!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _repository.Create(Stay.CreateOperation(0, DateTime.Now, null, guestId, roomId));

            MessageBox.Show("Заселение оформлено!");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}