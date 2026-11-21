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
            this.lblRoomNumber = new System.Windows.Forms.Label();
            this.txtRoomNumber = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblRoomNumber.AutoSize = true;
            this.lblRoomNumber.Location = new System.Drawing.Point(20, 20);
            this.lblRoomNumber.Text = "Номер комнаты:";

            this.txtRoomNumber.Location = new System.Drawing.Point(20, 40);
            this.txtRoomNumber.Size = new System.Drawing.Size(200, 22);

            this.btnSave.Location = new System.Drawing.Point(20, 80);
            this.btnSave.Size = new System.Drawing.Size(120, 35);
            this.btnSave.Text = "Сохранить";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.ClientSize = new System.Drawing.Size(260, 140);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtRoomNumber);
            this.Controls.Add(this.lblRoomNumber);
            this.Text = "Добавление номера";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        }
    }
}