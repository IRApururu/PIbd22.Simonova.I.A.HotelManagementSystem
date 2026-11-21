namespace LabOTP_24.Forms
{
    partial class FormBookingAdd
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
            this.lblGuestId = new System.Windows.Forms.Label();
            this.txtGuestId = new System.Windows.Forms.TextBox();
            this.lblRoomId = new System.Windows.Forms.Label();
            this.txtRoomId = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblGuestId.AutoSize = true;
            this.lblGuestId.Location = new System.Drawing.Point(20, 20);
            this.lblGuestId.Text = "ID Гостя:";

            this.txtGuestId.Location = new System.Drawing.Point(20, 40);
            this.txtGuestId.Size = new System.Drawing.Size(200, 22);

            this.lblRoomId.AutoSize = true;
            this.lblRoomId.Location = new System.Drawing.Point(20, 70);
            this.lblRoomId.Text = "ID Номера:";

            this.txtRoomId.Location = new System.Drawing.Point(20, 90);
            this.txtRoomId.Size = new System.Drawing.Size(200, 22);

            this.btnSave.Location = new System.Drawing.Point(20, 130);
            this.btnSave.Size = new System.Drawing.Size(120, 35);
            this.btnSave.Text = "Забронировать";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.ClientSize = new System.Drawing.Size(260, 200);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtRoomId);
            this.Controls.Add(this.lblRoomId);
            this.Controls.Add(this.txtGuestId);
            this.Controls.Add(this.lblGuestId);
            this.Text = "Создание брони";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        }
    }
}