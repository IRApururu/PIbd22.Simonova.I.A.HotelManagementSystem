using System;
using System.Windows.Forms;
using Unity;

namespace LabOTP_24.Forms
{
    public partial class MainForm : Form
    {
        private readonly IUnityContainer _container;

        public MainForm(IUnityContainer container)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));
        }

        private void гостиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = _container.Resolve<FormGuestsList>();
            form.Show();
        }

        private void номераToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = _container.Resolve<FormRoomsList>();
            form.Show();
        }

        private void категорииToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = _container.Resolve<FormRoomCategoriesList>();
            form.Show();
        }

        private void услугиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = _container.Resolve<FormServicesList>();
            form.Show();
        }

        private void проживаниеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = _container.Resolve<FormStaysList>();
            form.Show();
        }

        private void оказаниеУслугToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = _container.Resolve<FormServiceProvisionsList>();
            form.Show();
        }
        private void бронированиеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = _container.Resolve<FormBookingsList>();
            form.Show();
        }

        private void оплатаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = _container.Resolve<FormPaymentsList>();
            form.Show();
        }

        private void wordToolStripMenuItem_Click(object sender, EventArgs e) => _container.Resolve<FormReportWord>().Show();
        private void excelToolStripMenuItem_Click(object sender, EventArgs e) => _container.Resolve<FormReportExcel>().Show();
        private void pdfToolStripMenuItem_Click(object sender, EventArgs e) => _container.Resolve<FormReportPdf>().Show();
    }
}