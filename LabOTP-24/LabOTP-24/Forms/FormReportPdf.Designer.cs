namespace LabOTP_24.Forms
{
    partial class FormReportPdf
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblPath;
        private System.Windows.Forms.TextBox txtPath;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Button btnSave;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblPath = new System.Windows.Forms.Label();
            this.txtPath = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.btnSave = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblPath
            this.lblPath.AutoSize = true;
            this.lblPath.Location = new System.Drawing.Point(20, 20);
            this.lblPath.Text = "Путь до файла:";

            // txtPath
            this.txtPath.Location = new System.Drawing.Point(130, 17);
            this.txtPath.Size = new System.Drawing.Size(250, 22);

            // btnBrowse
            this.btnBrowse.Location = new System.Drawing.Point(390, 15);
            this.btnBrowse.Size = new System.Drawing.Size(80, 25);
            this.btnBrowse.Text = "Выбрать";
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);

            // lblDate
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(20, 60);
            this.lblDate.Text = "Дата:";

            // dtpDate
            this.dtpDate.Location = new System.Drawing.Point(130, 57);
            this.dtpDate.Size = new System.Drawing.Size(200, 22);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            // btnSave
            this.btnSave.Location = new System.Drawing.Point(150, 110);
            this.btnSave.Size = new System.Drawing.Size(150, 40);
            this.btnSave.Text = "Сформировать";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // FormReportPdf
            this.ClientSize = new System.Drawing.Size(500, 180);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.txtPath);
            this.Controls.Add(this.lblPath);
            this.Text = "Отчет: Диаграмма (PDF)";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}