using System;
using System.Windows.Forms;
using LabOTP_24.Services;

namespace LabOTP_24.Forms;

public partial class FormReportWord : Form
{
    private readonly ReportService _reportService;

    public FormReportWord(ReportService reportService)
    {
        InitializeComponent();
        _reportService = reportService;
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (!chkGuests.Checked && !chkRooms.Checked && !chkServices.Checked && !chkCategories.Checked)
        {
            MessageBox.Show("Выберите хотя бы один справочник для выгрузки!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using (SaveFileDialog sfd = new SaveFileDialog())
        {
            sfd.Filter = "Word документ (*.docx)|*.docx";
            sfd.FileName = "Справочники.docx";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _reportService.GenerateWordReport(
                        sfd.FileName,
                        chkGuests.Checked,
                        chkRooms.Checked,
                        chkServices.Checked,
                        chkCategories.Checked);

                    MessageBox.Show("Отчет Word успешно сохранен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}