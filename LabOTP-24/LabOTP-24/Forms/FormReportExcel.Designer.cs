namespace LabOTP_24.Forms
{
    partial class FormReportExcel
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblPath;
        private System.Windows.Forms.TextBox txtPath;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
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
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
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
            this.btnBrowse.Size = new System.Drawing.Size(40, 25);
            this.btnBrowse.Text = "...";
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);

            // lblFrom
            this.lblFrom.AutoSize = true;
            this.lblFrom.Location = new System.Drawing.Point(20, 60);
            this.lblFrom.Text = "Дата начала:";

            // dtpFrom
            this.dtpFrom.Location = new System.Drawing.Point(130, 57);
            this.dtpFrom.Size = new System.Drawing.Size(200, 22);
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            // lblTo
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(20, 100);
            this.lblTo.Text = "Дата конца:";

            // dtpTo
            this.dtpTo.Location = new System.Drawing.Point(130, 97);
            this.dtpTo.Size = new System.Drawing.Size(200, 22);
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            // btnSave
            this.btnSave.Location = new System.Drawing.Point(150, 150);
            this.btnSave.Size = new System.Drawing.Size(150, 40);
            this.btnSave.Text = "Сформировать";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // FormReportExcel
            this.ClientSize = new System.Drawing.Size(450, 220);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.txtPath);
            this.Controls.Add(this.lblPath);
            this.Text = "Отчет: Операции (Excel)";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}