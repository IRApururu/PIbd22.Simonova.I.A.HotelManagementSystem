namespace LabOTP_24.Forms
{
    partial class FormRoomEdit
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblRoomNumber;
        private System.Windows.Forms.TextBox txtRoomNumber;
        private System.Windows.Forms.Button btnSave;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblRoomNumber = new Label();
            txtRoomNumber = new TextBox();
            btnSave = new Button();
            label1 = new Label();
            cmbCategory = new ComboBox();
            SuspendLayout();
            // 
            // lblRoomNumber
            // 
            lblRoomNumber.AutoSize = true;
            lblRoomNumber.Location = new Point(20, 20);
            lblRoomNumber.Name = "lblRoomNumber";
            lblRoomNumber.Size = new Size(125, 20);
            lblRoomNumber.TabIndex = 2;
            lblRoomNumber.Text = "Номер комнаты:";
            // 
            // txtRoomNumber
            // 
            txtRoomNumber.Location = new Point(20, 40);
            txtRoomNumber.Name = "txtRoomNumber";
            txtRoomNumber.Size = new Size(200, 27);
            txtRoomNumber.TabIndex = 1;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(20, 150);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 35);
            btnSave.TabIndex = 0;
            btnSave.Text = "Сохранить";
            btnSave.Click += btnSave_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 81);
            label1.Name = "label1";
            label1.Size = new Size(84, 20);
            label1.TabIndex = 3;
            label1.Text = "Категория:";
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(20, 104);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(200, 28);
            cmbCategory.TabIndex = 4;
            // 
            // FormRoomEdit
            // 
            ClientSize = new Size(260, 201);
            Controls.Add(cmbCategory);
            Controls.Add(label1);
            Controls.Add(btnSave);
            Controls.Add(txtRoomNumber);
            Controls.Add(lblRoomNumber);
            Name = "FormRoomEdit";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Добавление номера";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label label1;
        private ComboBox cmbCategory;
    }
}