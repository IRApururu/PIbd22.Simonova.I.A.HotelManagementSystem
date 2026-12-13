using System;
using System.Windows.Forms;
using LabOTP_24.Services;

namespace LabOTP_24.Forms
{
    public partial class FormReportPdf : Form
    {
        private readonly ReportService _reportService;

        public FormReportPdf(ReportService reportService)
        {
            InitializeComponent();
            _reportService = reportService;
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF документ (*.pdf)|*.pdf";
                sfd.FileName = "Отчет.pdf";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    txtPath.Text = sfd.FileName;
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPath.Text))
            {
                MessageBox.Show("Выберите путь для сохранения файла!", "Ошибка");
                return;
            }

            try
            {
                _reportService.GeneratePdfReport(txtPath.Text, dtpDate.Value);
                MessageBox.Show("PDF отчет сохранен!", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка");
            }
        }
    }
}