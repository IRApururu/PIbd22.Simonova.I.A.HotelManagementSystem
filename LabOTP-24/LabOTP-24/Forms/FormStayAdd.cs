using System;
using System.Windows.Forms;
using LabOTP_24.Entities;
using LabOTP_24.Repositories.Interfaces;

namespace LabOTP_24.Forms
{
    public partial class FormStayAdd : Form
    {
        private readonly IStayRepository _repository;
        private readonly IBookingRepository _bookingRepository;

        public FormStayAdd(IStayRepository repository, IBookingRepository bookingRepository)
        {
            InitializeComponent();
            _repository = repository;
            _bookingRepository = bookingRepository;
            LoadBooking();
            cmbBooking.SelectedIndexChanged += CmbBooking_SelectedIndexChanged;
        }
        private void LoadBooking()
        {
            var allBookings = _bookingRepository.ReadAll().ToList();

            var existingStays = _repository.ReadAll().ToList();

            var usedBookingIds = existingStays
                .Where(s => s.BookingId.HasValue)
                .Select(s => s.BookingId.Value)
                .ToList();

            var availableBookings = allBookings
                .Where(b => !usedBookingIds.Contains(b.Id))
                .ToList();

            availableBookings.Insert(0, Booking.CreateOperation(0, 0, 0, DateTime.MinValue, DateTime.MinValue, 0));

            cmbBooking.DataSource = availableBookings;

            cmbBooking.Format += (s, e) =>
            {
                var b = (Booking)e.ListItem;
                if (b.Id == 0)
                    e.Value = "Без брони (заселение с нуля)";
                else
                    e.Value = $"Бронь №{b.Id} (Гость: {b.GuestId}, Номер: {b.RoomId})";
            };
            cmbBooking.ValueMember = "Id";
        }
        private void CmbBooking_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBooking.SelectedItem is Booking selectedBooking && selectedBooking.Id != 0)
            {
                txtGuestId.Text = selectedBooking.GuestId.ToString();
                txtRoomId.Text = selectedBooking.RoomId.ToString();

                txtGuestId.ReadOnly = true;
                txtRoomId.ReadOnly = true;
            }
            else
            {
                txtGuestId.Text = "";
                txtRoomId.Text = "";
                txtGuestId.ReadOnly = false;
                txtRoomId.ReadOnly = false;
            }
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

            int? bookingId = null;
            if (cmbBooking.SelectedValue != null)
            {
                int selectedBookingId = (int)cmbBooking.SelectedValue;
                if (selectedBookingId > 0)
                {
                    bookingId = selectedBookingId;
                }
            }

            try
            {
                _repository.Create(Stay.CreateOperation(0, DateTime.UtcNow, null, bookingId, guestId, roomId));
                MessageBox.Show("Проживание оформлено!", "Успех");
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