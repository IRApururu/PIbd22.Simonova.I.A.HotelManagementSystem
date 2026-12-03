namespace LabOTP_24.Forms
{
    partial class FormServiceProvisionAdd
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblStayId;
        private System.Windows.Forms.TextBox txtStayId;
        private System.Windows.Forms.Label lblServiceId;
        private System.Windows.Forms.TextBox txtServiceId;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Button btnSave;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblStayId = new System.Windows.Forms.Label();
            this.txtStayId = new System.Windows.Forms.TextBox();
            this.lblServiceId = new System.Windows.Forms.Label();
            this.txtServiceId = new System.Windows.Forms.TextBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblStayId.AutoSize = true;
            this.lblStayId.Location = new System.Drawing.Point(20, 20);
            this.lblStayId.Text = "ID Проживания:";

            this.txtStayId.Location = new System.Drawing.Point(20, 40);
            this.txtStayId.Size = new System.Drawing.Size(200, 22);

            this.lblServiceId.AutoSize = true;
            this.lblServiceId.Location = new System.Drawing.Point(20, 70);
            this.lblServiceId.Text = "ID Услуги:";

            this.txtServiceId.Location = new System.Drawing.Point(20, 90);
            this.txtServiceId.Size = new System.Drawing.Size(200, 22);

            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(20, 120);
            this.lblQuantity.Text = "Количество:";

            this.txtQuantity.Location = new System.Drawing.Point(20, 140);
            this.txtQuantity.Size = new System.Drawing.Size(200, 22);

            this.btnSave.Location = new System.Drawing.Point(20, 180);
            this.btnSave.Size = new System.Drawing.Size(120, 35);
            this.btnSave.Text = "Добавить";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.ClientSize = new System.Drawing.Size(260, 240);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.txtServiceId);
            this.Controls.Add(this.lblServiceId);
            this.Controls.Add(this.txtStayId);
            this.Controls.Add(this.lblStayId);
            this.Text = "Оказание услуги";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        }
    }
}