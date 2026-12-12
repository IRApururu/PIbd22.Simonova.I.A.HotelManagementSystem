using System;
using System.Windows.Forms;
using LabOTP_24.Entities;
using LabOTP_24.Repositories.Interfaces;

namespace LabOTP_24.Forms
{
    public partial class FormServiceProvisionAdd : Form
    {
        private readonly IServiceProvisionRepository _repository;

        public FormServiceProvisionAdd(IServiceProvisionRepository repository)
        {
            InitializeComponent();
            _repository = repository;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStayId.Text) || string.IsNullOrWhiteSpace(txtServiceId.Text) || string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtStayId.Text, out int stayId) ||
                !int.TryParse(txtServiceId.Text, out int serviceId) ||
                !int.TryParse(txtQuantity.Text, out int quantity))
            {
                MessageBox.Show("Все значения должны быть целыми числами!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _repository.Create(ServiceProvision.CreateOperation(0, quantity, stayId, serviceId));
                MessageBox.Show("Услуга успешно оказана!");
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