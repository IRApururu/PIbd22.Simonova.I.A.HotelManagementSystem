using System;
using System.Windows.Forms;
using LabOTP_24.Entities;
using LabOTP_24.Repositories.Interfaces;

namespace LabOTP_24.Forms
{
    public partial class FormGuestEdit : Form
    {
        private readonly IGuestRepository _repository;
        private int? _editId = null;

        public FormGuestEdit(IGuestRepository repository)
        {
            InitializeComponent();
            _repository = repository;
        }

        public FormGuestEdit(IGuestRepository repository, Guest guest) : this(repository)
        {
            _editId = guest.Id;
            txtFullName.Text = guest.FullName;
            txtPassport.Text = guest.Passport;
            chkIsRegular.Checked = guest.IsRegular;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Поле 'ФИО' не может быть пустым!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassport.Text))
            {
                MessageBox.Show("Поле 'Паспорт' не может быть пустым!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_editId.HasValue)
                {
                    var updatedGuest = Guest.CreateEntity(_editId.Value, txtFullName.Text, txtPassport.Text, chkIsRegular.Checked);
                    _repository.Update(updatedGuest);
                    MessageBox.Show("Гость успешно обновлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var newGuest = Guest.CreateEntity(0, txtFullName.Text, txtPassport.Text, chkIsRegular.Checked);
                    _repository.Create(newGuest);
                    MessageBox.Show("Гость успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка при сохранении. Возможно, вы ввели некорректные данные.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}