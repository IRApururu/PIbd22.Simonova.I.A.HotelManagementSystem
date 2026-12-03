namespace LabOTP_24.Forms
{
    partial class FormStaysList
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewStays;
        private System.Windows.Forms.Button btnAdd;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dataGridViewStays = new DataGridView();
            btnAdd = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewStays).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewStays
            // 
            dataGridViewStays.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewStays.ColumnHeadersHeight = 29;
            dataGridViewStays.Location = new Point(12, 12);
            dataGridViewStays.Name = "dataGridViewStays";
            dataGridViewStays.RowHeadersVisible = false;
            dataGridViewStays.RowHeadersWidth = 51;
            dataGridViewStays.Size = new Size(600, 300);
            dataGridViewStays.TabIndex = 1;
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
            // FormStaysList
            // 
            ClientSize = new Size(630, 380);
            Controls.Add(btnAdd);
            Controls.Add(dataGridViewStays);
            Name = "FormStaysList";
            Text = "Список проживаний";
            Load += FormStaysList_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewStays).EndInit();
            ResumeLayout(false);
        }
    }
}