namespace LabOTP_24.Forms
{
    partial class FormPaymentAdd
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblStayId;
        private System.Windows.Forms.TextBox txtStayId;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.TextBox txtAmount;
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
            this.lblAmount = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblStayId.AutoSize = true;
            this.lblStayId.Location = new System.Drawing.Point(20, 20);
            this.lblStayId.Text = "ID Проживания:";

            this.txtStayId.Location = new System.Drawing.Point(20, 40);
            this.txtStayId.Size = new System.Drawing.Size(200, 22);

            this.lblAmount.AutoSize = true;
            this.lblAmount.Location = new System.Drawing.Point(20, 70);
            this.lblAmount.Text = "Сумма:";

            this.txtAmount.Location = new System.Drawing.Point(20, 90);
            this.txtAmount.Size = new System.Drawing.Size(200, 22);

            this.btnSave.Location = new System.Drawing.Point(20, 130);
            this.btnSave.Size = new System.Drawing.Size(120, 35);
            this.btnSave.Text = "Оплатить";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.ClientSize = new System.Drawing.Size(260, 200);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.txtStayId);
            this.Controls.Add(this.lblStayId);
            this.Text = "Оплата проживания";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        }
    }
}