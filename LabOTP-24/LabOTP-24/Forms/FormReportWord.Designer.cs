namespace LabOTP_24.Forms
{
    partial class FormReportWord
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.GroupBox groupBox;
        private System.Windows.Forms.CheckBox chkGuests;
        private System.Windows.Forms.CheckBox chkRooms;
        private System.Windows.Forms.CheckBox chkServices;
        private System.Windows.Forms.CheckBox chkCategories;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnSave = new Button();
            groupBox = new GroupBox();
            chkCategories = new CheckBox();
            chkServices = new CheckBox();
            chkRooms = new CheckBox();
            chkGuests = new CheckBox();
            groupBox.SuspendLayout();
            SuspendLayout();
            // 
            // btnSave
            // 
            btnSave.Location = new Point(291, 75);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(157, 40);
            btnSave.TabIndex = 0;
            btnSave.Text = "Сформировать";
            btnSave.Click += btnSave_Click;
            // 
            // groupBox
            // 
            groupBox.Controls.Add(chkCategories);
            groupBox.Controls.Add(chkServices);
            groupBox.Controls.Add(chkRooms);
            groupBox.Controls.Add(chkGuests);
            groupBox.Location = new Point(20, 20);
            groupBox.Name = "groupBox";
            groupBox.Size = new Size(250, 150);
            groupBox.TabIndex = 1;
            groupBox.TabStop = false;
            // 
            // chkCategories
            // 
            chkCategories.AutoSize = true;
            chkCategories.Location = new Point(15, 115);
            chkCategories.Name = "chkCategories";
            chkCategories.Size = new Size(171, 24);
            chkCategories.TabIndex = 0;
            chkCategories.Text = "Категории номеров";
            // 
            // chkServices
            // 
            chkServices.AutoSize = true;
            chkServices.Location = new Point(15, 85);
            chkServices.Name = "chkServices";
            chkServices.Size = new Size(77, 24);
            chkServices.TabIndex = 1;
            chkServices.Text = "Услуги";
            // 
            // chkRooms
            // 
            chkRooms.AutoSize = true;
            chkRooms.Location = new Point(15, 55);
            chkRooms.Name = "chkRooms";
            chkRooms.Size = new Size(87, 24);
            chkRooms.TabIndex = 2;
            chkRooms.Text = "Номера";
            // 
            // chkGuests
            // 
            chkGuests.AutoSize = true;
            chkGuests.Location = new Point(15, 25);
            chkGuests.Name = "chkGuests";
            chkGuests.Size = new Size(69, 24);
            chkGuests.TabIndex = 3;
            chkGuests.Text = "Гости";
            // 
            // FormReportWord
            // 
            ClientSize = new Size(470, 189);
            Controls.Add(btnSave);
            Controls.Add(groupBox);
            Name = "FormReportWord";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Отчет: Справочники (Word)";
            groupBox.ResumeLayout(false);
            groupBox.PerformLayout();
            ResumeLayout(false);
        }
    }
}