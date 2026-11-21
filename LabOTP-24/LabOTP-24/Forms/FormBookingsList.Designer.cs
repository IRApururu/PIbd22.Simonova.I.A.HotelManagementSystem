namespace LabOTP_24.Forms
{
    partial class FormBookingsList
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewBookings;
        private System.Windows.Forms.Button btnAdd;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dataGridViewBookings = new DataGridView();
            btnAdd = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBookings).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewBookings
            // 
            dataGridViewBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewBookings.ColumnHeadersHeight = 29;
            dataGridViewBookings.Location = new Point(12, 12);
            dataGridViewBookings.Name = "dataGridViewBookings";
            dataGridViewBookings.RowHeadersVisible = false;
            dataGridViewBookings.RowHeadersWidth = 51;
            dataGridViewBookings.Size = new Size(600, 300);
            dataGridViewBookings.TabIndex = 1;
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
            // FormBookingsList
            // 
            ClientSize = new Size(630, 380);
            Controls.Add(btnAdd);
            Controls.Add(dataGridViewBookings);
            Name = "FormBookingsList";
            Text = "Список бронирований";
            Load += FormBookingsList_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewBookings).EndInit();
            ResumeLayout(false);
        }
    }
}