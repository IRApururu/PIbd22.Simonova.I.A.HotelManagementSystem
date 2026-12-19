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
            lblPath = new Label();
            txtPath = new TextBox();
            btnBrowse = new Button();
            lblFrom = new Label();
            dtpFrom = new DateTimePicker();
            lblTo = new Label();
            dtpTo = new DateTimePicker();
            btnSave = new Button();
            clbGuests = new CheckedListBox();
            SuspendLayout();
            // 
            // lblPath
            // 
            lblPath.AutoSize = true;
            lblPath.Location = new Point(20, 20);
            lblPath.Name = "lblPath";
            lblPath.Size = new Size(112, 20);
            lblPath.TabIndex = 7;
            lblPath.Text = "Путь до файла:";
            // 
            // txtPath
            // 
            txtPath.Location = new Point(130, 17);
            txtPath.Name = "txtPath";
            txtPath.Size = new Size(250, 27);
            txtPath.TabIndex = 6;
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(390, 15);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(40, 25);
            btnBrowse.TabIndex = 5;
            btnBrowse.Text = "...";
            btnBrowse.Click += btnBrowse_Click;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(28, 236);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(97, 20);
            lblFrom.TabIndex = 4;
            lblFrom.Text = "Дата начала:";
            // 
            // dtpFrom
            // 
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(138, 233);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(200, 27);
            dtpFrom.TabIndex = 3;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Location = new Point(28, 276);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(90, 20);
            lblTo.TabIndex = 2;
            lblTo.Text = "Дата конца:";
            // 
            // dtpTo
            // 
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(138, 273);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(200, 27);
            dtpTo.TabIndex = 1;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(158, 336);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(150, 40);
            btnSave.TabIndex = 0;
            btnSave.Text = "Сформировать";
            btnSave.Click += btnSave_Click;
            // 
            // clbGuests
            // 
            clbGuests.FormattingEnabled = true;
            clbGuests.Location = new Point(138, 71);
            clbGuests.Name = "clbGuests";
            clbGuests.Size = new Size(200, 136);
            clbGuests.TabIndex = 8;
            // 
            // FormReportExcel
            // 
            ClientSize = new Size(450, 388);
            Controls.Add(clbGuests);
            Controls.Add(btnSave);
            Controls.Add(dtpTo);
            Controls.Add(lblTo);
            Controls.Add(dtpFrom);
            Controls.Add(lblFrom);
            Controls.Add(btnBrowse);
            Controls.Add(txtPath);
            Controls.Add(lblPath);
            Name = "FormReportExcel";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Отчет: Операции (Excel)";
            Load += FormReportExcel_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private CheckedListBox clbGuests;
    }
}