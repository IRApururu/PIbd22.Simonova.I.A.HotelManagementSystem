using LabOTP_24.Entities;
using LabOTP_24.Entities.Enums;
using LabOTP_24.Repositories.Interfaces;
using System;
using System.Windows.Forms;
using System.Xml.Linq;

namespace LabOTP_24.Forms
{
    public partial class FormServiceEdit : Form
    {
        private readonly IServiceRepository _repository;

        public FormServiceEdit(IServiceRepository repository)
        {
            InitializeComponent();
            _repository = repository;

            cmbType.DataSource = Enum.GetValues(typeof(ServiceType));
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Заполните название и цену!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Цена должна быть числом!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedType = (int)(ServiceType)cmbType.SelectedItem;

            _repository.Create(Service.CreateEntity(0, txtName.Text, price, selectedType));

            MessageBox.Show("Услуга добавлена!");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}