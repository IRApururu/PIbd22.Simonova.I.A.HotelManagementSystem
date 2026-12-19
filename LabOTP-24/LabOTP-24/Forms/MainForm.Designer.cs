namespace LabOTP_24.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem справочникиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem гостиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem номераToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem категорииToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem услугиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem операцииToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem проживаниеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem оказаниеУслугToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem отчетыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem бронированиеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem оплатаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem wordToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem excelToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pdfToolStripMenuItem;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            справочникиToolStripMenuItem = new ToolStripMenuItem();
            гостиToolStripMenuItem = new ToolStripMenuItem();
            номераToolStripMenuItem = new ToolStripMenuItem();
            категорииToolStripMenuItem = new ToolStripMenuItem();
            услугиToolStripMenuItem = new ToolStripMenuItem();
            операцииToolStripMenuItem = new ToolStripMenuItem();
            проживаниеToolStripMenuItem = new ToolStripMenuItem();
            оказаниеУслугToolStripMenuItem = new ToolStripMenuItem();
            отчетыToolStripMenuItem = new ToolStripMenuItem();

            бронированиеToolStripMenuItem = new ToolStripMenuItem();
            оплатаToolStripMenuItem = new ToolStripMenuItem();

            wordToolStripMenuItem = new ToolStripMenuItem();
            excelToolStripMenuItem = new ToolStripMenuItem();
            pdfToolStripMenuItem = new ToolStripMenuItem();

            menuStrip1.SuspendLayout();
            SuspendLayout();

            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { справочникиToolStripMenuItem, операцииToolStripMenuItem, отчетыToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(400, 28);
            menuStrip1.TabIndex = 0;

            // справочникиToolStripMenuItem
            справочникиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { гостиToolStripMenuItem, номераToolStripMenuItem, категорииToolStripMenuItem, услугиToolStripMenuItem });
            справочникиToolStripMenuItem.Name = "справочникиToolStripMenuItem";
            справочникиToolStripMenuItem.Size = new Size(117, 24);
            справочникиToolStripMenuItem.Text = "Справочники";

            // гостиToolStripMenuItem
            гостиToolStripMenuItem.Name = "гостиToolStripMenuItem";
            гостиToolStripMenuItem.Size = new Size(165, 26);
            гостиToolStripMenuItem.Text = "Гости";
            гостиToolStripMenuItem.Click += гостиToolStripMenuItem_Click;

            // номераToolStripMenuItem
            номераToolStripMenuItem.Name = "номераToolStripMenuItem";
            номераToolStripMenuItem.Size = new Size(165, 26);
            номераToolStripMenuItem.Text = "Номера";
            номераToolStripMenuItem.Click += номераToolStripMenuItem_Click;

            // категорииToolStripMenuItem
            категорииToolStripMenuItem.Name = "категорииToolStripMenuItem";
            категорииToolStripMenuItem.Size = new Size(165, 26);
            категорииToolStripMenuItem.Text = "Категории";
            категорииToolStripMenuItem.Click += категорииToolStripMenuItem_Click;

            // услугиToolStripMenuItem
            услугиToolStripMenuItem.Name = "услугиToolStripMenuItem";
            услугиToolStripMenuItem.Size = new Size(165, 26);
            услугиToolStripMenuItem.Text = "Услуги";
            услугиToolStripMenuItem.Click += услугиToolStripMenuItem_Click;

            // операцииToolStripMenuItem
            операцииToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                проживаниеToolStripMenuItem,
                оказаниеУслугToolStripMenuItem,
                бронированиеToolStripMenuItem,
                оплатаToolStripMenuItem
            });
            операцииToolStripMenuItem.Name = "операцииToolStripMenuItem";
            операцииToolStripMenuItem.Size = new Size(95, 24);
            операцииToolStripMenuItem.Text = "Операции";

            // проживаниеToolStripMenuItem
            проживаниеToolStripMenuItem.Name = "проживаниеToolStripMenuItem";
            проживаниеToolStripMenuItem.Size = new Size(198, 26);
            проживаниеToolStripMenuItem.Text = "Проживание";
            проживаниеToolStripMenuItem.Click += проживаниеToolStripMenuItem_Click;

            // оказаниеУслугToolStripMenuItem
            оказаниеУслугToolStripMenuItem.Name = "оказаниеУслугToolStripMenuItem";
            оказаниеУслугToolStripMenuItem.Size = new Size(198, 26);
            оказаниеУслугToolStripMenuItem.Text = "Оказание услуг";
            оказаниеУслугToolStripMenuItem.Click += оказаниеУслугToolStripMenuItem_Click;

            // НАСТРОЙКА НОВЫХ ПУНКТОВ
            бронированиеToolStripMenuItem.Name = "бронированиеToolStripMenuItem";
            бронированиеToolStripMenuItem.Size = new Size(198, 26);
            бронированиеToolStripMenuItem.Text = "Бронирование";
            бронированиеToolStripMenuItem.Click += бронированиеToolStripMenuItem_Click;

            оплатаToolStripMenuItem.Name = "оплатаToolStripMenuItem";
            оплатаToolStripMenuItem.Size = new Size(198, 26);
            оплатаToolStripMenuItem.Text = "Оплата";
            оплатаToolStripMenuItem.Click += оплатаToolStripMenuItem_Click;

            // отчетыToolStripMenuItem
            отчетыToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                wordToolStripMenuItem,
                excelToolStripMenuItem,
                pdfToolStripMenuItem
            });
            отчетыToolStripMenuItem.Name = "отчетыToolStripMenuItem";
            отчетыToolStripMenuItem.Size = new Size(73, 24);
            отчетыToolStripMenuItem.Text = "Отчеты";

            // Пункт "Word"
            wordToolStripMenuItem.Name = "wordToolStripMenuItem";
            wordToolStripMenuItem.Size = new Size(180, 26);
            wordToolStripMenuItem.Text = "Справочники (Word)";
            wordToolStripMenuItem.Click += wordToolStripMenuItem_Click;

            // Пункт "Excel"
            excelToolStripMenuItem.Name = "excelToolStripMenuItem";
            excelToolStripMenuItem.Size = new Size(180, 26);
            excelToolStripMenuItem.Text = "Операции (Excel)";
            excelToolStripMenuItem.Click += excelToolStripMenuItem_Click;

            // Пункт "PDF"
            pdfToolStripMenuItem.Name = "pdfToolStripMenuItem";
            pdfToolStripMenuItem.Size = new Size(180, 26);
            pdfToolStripMenuItem.Text = "Диаграмма (PDF)";
            pdfToolStripMenuItem.Click += pdfToolStripMenuItem_Click;

            // MainForm
            ClientSize = new Size(400, 300);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            Text = "Гостиница";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}