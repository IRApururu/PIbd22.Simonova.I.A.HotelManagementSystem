namespace LabOTP_24.Forms
{
    partial class FormServiceProvisionsList
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewProvisions;
        private System.Windows.Forms.Button btnAdd;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dataGridViewProvisions = new DataGridView();
            btnAdd = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewProvisions).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewProvisions
            // 
            dataGridViewProvisions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewProvisions.ColumnHeadersHeight = 29;
            dataGridViewProvisions.Location = new Point(12, 12);
            dataGridViewProvisions.Name = "dataGridViewProvisions";
            dataGridViewProvisions.RowHeadersVisible = false;
            dataGridViewProvisions.RowHeadersWidth = 51;
            dataGridViewProvisions.Size = new Size(600, 300);
            dataGridViewProvisions.TabIndex = 1;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 330);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 30);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Добавить";
            btnAdd.Click += btnAdd_Click;
            // 
            // FormServiceProvisionsList
            // 
            ClientSize = new Size(630, 380);
            Controls.Add(btnAdd);
            Controls.Add(dataGridViewProvisions);
            Name = "FormServiceProvisionsList";
            Text = "Список оказанных услуг";
            Load += FormServiceProvisionsList_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewProvisions).EndInit();
            ResumeLayout(false);
        }
    }
}