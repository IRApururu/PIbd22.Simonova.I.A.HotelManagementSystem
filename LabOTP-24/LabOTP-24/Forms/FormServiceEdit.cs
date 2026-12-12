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
        private int? _editId = null;

        public FormServiceEdit(IServiceRepository repository)
        {
            InitializeComponent();
            _repository = repository;

            cmbType.DataSource = Enum.GetValues(typeof(ServiceType));
        }
        public FormServiceEdit(IServiceRepository repository, Service service) : this(repository)
        {
            _editId = service.Id;
            txtName.Text = service.Name;
            txtPrice.Text = service.Price.ToString();
            cmbType.SelectedItem = (ServiceType)service.Type;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Заполните поля!"); return;
            }
            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Цена - число!"); return;
            }

            var selectedType = (int)(ServiceType)cmbType.SelectedItem;

            if (_editId.HasValue)
            {
                var updatedService = Service.CreateEntity(_editId.Value, txtName.Text, price, selectedType);
                _repository.Update(updatedService);
                MessageBox.Show("Услуга обновлена!");
            }
            else
            {
                var newService = Service.CreateEntity(0, txtName.Text, price, selectedType);
                _repository.Create(newService);
                MessageBox.Show("Услуга добавлена!");
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}