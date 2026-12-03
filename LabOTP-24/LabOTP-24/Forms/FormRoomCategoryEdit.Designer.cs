namespace LabOTP_24.Forms
{
    partial class FormRoomCategoryEdit
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCapacity;
        private System.Windows.Forms.TextBox txtCapacity;
        private System.Windows.Forms.Label lblBasePrice;
        private System.Windows.Forms.TextBox txtBasePrice;
        private System.Windows.Forms.Button btnSave;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblCapacity = new System.Windows.Forms.Label();
            this.txtCapacity = new System.Windows.Forms.TextBox();
            this.lblBasePrice = new System.Windows.Forms.Label();
            this.txtBasePrice = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(20, 20);
            this.lblName.Text = "Название:";

            this.txtName.Location = new System.Drawing.Point(20, 40);
            this.txtName.Size = new System.Drawing.Size(200, 22);

            this.lblCapacity.AutoSize = true;
            this.lblCapacity.Location = new System.Drawing.Point(20, 70);
            this.lblCapacity.Text = "Вместимость (чел):";

            this.txtCapacity.Location = new System.Drawing.Point(20, 90);
            this.txtCapacity.Size = new System.Drawing.Size(200, 22);

            this.lblBasePrice.AutoSize = true;
            this.lblBasePrice.Location = new System.Drawing.Point(20, 120);
            this.lblBasePrice.Text = "Базовая цена:";

            this.txtBasePrice.Location = new System.Drawing.Point(20, 140);
            this.txtBasePrice.Size = new System.Drawing.Size(200, 22);

            this.btnSave.Location = new System.Drawing.Point(20, 180);
            this.btnSave.Size = new System.Drawing.Size(120, 35);
            this.btnSave.Text = "Сохранить";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.ClientSize = new System.Drawing.Size(260, 240);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtBasePrice);
            this.Controls.Add(this.lblBasePrice);
            this.Controls.Add(this.txtCapacity);
            this.Controls.Add(this.lblCapacity);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Text = "Добавление категории";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        }
    }
}