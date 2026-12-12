using System;
using System.Windows.Forms;
using LabOTP_24.Entities;
using LabOTP_24.Repositories.Interfaces;

namespace LabOTP_24.Forms
{
    public partial class FormBookingAdd : Form
    {
        private readonly IBookingRepository _repository;

        public FormBookingAdd(IBookingRepository repository)
        {
            InitializeComponent();
            _repository = repository;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtGuestId.Text, out int guestId) || !int.TryParse(txtRoomId.Text, out int roomId))
            {
                MessageBox.Show("Введите корректные ID!"); return;
            }

            try
            {
                _repository.Create(Booking.CreateOperation(0, guestId, roomId, DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(5), 0));
                MessageBox.Show("Бронирование успешно создано!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception)
            {
                MessageBox.Show("Ошибка сохранения!",
                                "Ошибка базы данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

    }
}