using System;
using System.Windows.Forms;
using LabOTP_24.Services;

namespace LabOTP_24.Forms
{
    public partial class FormReportExcel : Form
    {
        private readonly ReportService _reportService;

        public FormReportExcel(ReportService reportService)
        {
            InitializeComponent();
            _reportService = reportService;
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel документ (*.xlsx)|*.xlsx";
                sfd.FileName = "Операции.xlsx";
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
                MessageBox.Show("Сначала выберите путь для сохранения!", "Ошибка");
                return;
            }

            try
            {
                _reportService.GenerateExcelReport(txtPath.Text, dtpFrom.Value, dtpTo.Value);
                MessageBox.Show("Отчет Excel сохранен!", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка");
            }
        }
    }
}