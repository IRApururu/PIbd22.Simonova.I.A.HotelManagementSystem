namespace LabOTP_24.Forms
{
    partial class FormGuestEdit
    {
        private System.ComponentModel.IContainer components = null;

        // Элементы формы
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblPassport;
        private System.Windows.Forms.TextBox txtPassport;
        private System.Windows.Forms.CheckBox chkIsRegular;
        private System.Windows.Forms.Button btnSave;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblPassport = new System.Windows.Forms.Label();
            this.txtPassport = new System.Windows.Forms.TextBox();
            this.chkIsRegular = new System.Windows.Forms.CheckBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // Надпись "ФИО"
            this.lblFullName.AutoSize = true;
            this.lblFullName.Location = new System.Drawing.Point(20, 20);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Text = "ФИО:";

            // Поле ввода ФИО
            this.txtFullName.Location = new System.Drawing.Point(20, 40);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(250, 22);
            this.txtFullName.TabIndex = 0;

            // Надпись "Паспорт"
            this.lblPassport.AutoSize = true;
            this.lblPassport.Location = new System.Drawing.Point(20, 80);
            this.lblPassport.Name = "lblPassport";
            this.lblPassport.Text = "Паспорт:";

            // Поле ввода Паспорта
            this.txtPassport.Location = new System.Drawing.Point(20, 100);
            this.txtPassport.Name = "txtPassport";
            this.txtPassport.Size = new System.Drawing.Size(250, 22);
            this.txtPassport.TabIndex = 1;

            // Галочка "Постоянный клиент"
            this.chkIsRegular.AutoSize = true;
            this.chkIsRegular.Location = new System.Drawing.Point(20, 140);
            this.chkIsRegular.Name = "chkIsRegular";
            this.chkIsRegular.Size = new System.Drawing.Size(160, 20);
            this.chkIsRegular.TabIndex = 2;
            this.chkIsRegular.Text = "Постоянный клиент";
            this.chkIsRegular.UseVisualStyleBackColor = true;

            // Кнопка "Сохранить"
            this.btnSave.Location = new System.Drawing.Point(20, 180);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 35);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // Настройки самой формы
            this.ClientSize = new System.Drawing.Size(300, 240);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.chkIsRegular);
            this.Controls.Add(this.txtPassport);
            this.Controls.Add(this.lblPassport);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.lblFullName);
            this.Name = "FormGuestEdit";
            this.Text = "Добавление гостя";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        }
    }
}