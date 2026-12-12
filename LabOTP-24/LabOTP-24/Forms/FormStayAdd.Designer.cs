namespace LabOTP_24.Forms
{
    partial class FormStayAdd
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblGuestId;
        private System.Windows.Forms.TextBox txtGuestId;
        private System.Windows.Forms.Label lblRoomId;
        private System.Windows.Forms.TextBox txtRoomId;
        private System.Windows.Forms.Button btnSave;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblGuestId = new Label();
            txtGuestId = new TextBox();
            lblRoomId = new Label();
            txtRoomId = new TextBox();
            btnSave = new Button();
            cmbBooking = new ComboBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // lblGuestId
            // 
            lblGuestId.AutoSize = true;
            lblGuestId.Location = new Point(20, 20);
            lblGuestId.Name = "lblGuestId";
            lblGuestId.Size = new Size(68, 20);
            lblGuestId.TabIndex = 4;
            lblGuestId.Text = "ID Гостя:";
            // 
            // txtGuestId
            // 
            txtGuestId.Location = new Point(20, 40);
            txtGuestId.Name = "txtGuestId";
            txtGuestId.Size = new Size(200, 27);
            txtGuestId.TabIndex = 3;
            // 
            // lblRoomId
            // 
            lblRoomId.AutoSize = true;
            lblRoomId.Location = new Point(20, 70);
            lblRoomId.Name = "lblRoomId";
            lblRoomId.Size = new Size(87, 20);
            lblRoomId.TabIndex = 2;
            lblRoomId.Text = "ID Номера:";
            // 
            // txtRoomId
            // 
            txtRoomId.Location = new Point(20, 90);
            txtRoomId.Name = "txtRoomId";
            txtRoomId.Size = new Size(200, 27);
            txtRoomId.TabIndex = 1;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(12, 185);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 35);
            btnSave.TabIndex = 0;
            btnSave.Text = "Заселить";
            btnSave.Click += btnSave_Click;
            // 
            // cmbBooking
            // 
            cmbBooking.FormattingEnabled = true;
            cmbBooking.Location = new Point(20, 143);
            cmbBooking.Name = "cmbBooking";
            cmbBooking.Size = new Size(200, 28);
            cmbBooking.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 120);
            label1.Name = "label1";
            label1.Size = new Size(56, 20);
            label1.TabIndex = 6;
            label1.Text = "Бронь:";
            // 
            // FormStayAdd
            // 
            ClientSize = new Size(260, 232);
            Controls.Add(label1);
            Controls.Add(cmbBooking);
            Controls.Add(btnSave);
            Controls.Add(txtRoomId);
            Controls.Add(lblRoomId);
            Controls.Add(txtGuestId);
            Controls.Add(lblGuestId);
            Name = "FormStayAdd";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Оформление проживания";
            ResumeLayout(false);
            PerformLayout();
        }

        private ComboBox cmbBooking;
        private Label label1;
    }
}