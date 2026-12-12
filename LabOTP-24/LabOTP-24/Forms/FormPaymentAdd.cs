using System;
using System.Windows.Forms;
using LabOTP_24.Entities;
using LabOTP_24.Repositories.Interfaces;

namespace LabOTP_24.Forms
{
    public partial class FormPaymentAdd : Form
    {
        private readonly IPaymentRepository _repository;

        public FormPaymentAdd(IPaymentRepository repository)
        {
            InitializeComponent();
            _repository = repository;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtStayId.Text, out int stayId) || !decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                MessageBox.Show("Введите корректные данные!"); return;
            }

            try
            {
                _repository.Create(Payment.CreateOperation(0, stayId, amount, DateTime.UtcNow));
                MessageBox.Show("Оплата успешно проведена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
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