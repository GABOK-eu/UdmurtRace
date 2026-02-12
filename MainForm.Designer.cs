namespace lr3
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnRaces = new Button();
            btnClients = new Button();
            btnSales = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnRaces
            // 
            btnRaces.Font = new Font("Impact", 20.25F, FontStyle.Italic);
            btnRaces.Location = new Point(102, 135);
            btnRaces.Name = "btnRaces";
            btnRaces.Size = new Size(376, 53);
            btnRaces.TabIndex = 0;
            btnRaces.Text = "Рейсы";
            btnRaces.UseVisualStyleBackColor = true;
            btnRaces.Click += btnRaces_Click;
            // 
            // btnClients
            // 
            btnClients.Font = new Font("Impact", 20.25F, FontStyle.Italic, GraphicsUnit.Point, 204);
            btnClients.Location = new Point(102, 209);
            btnClients.Name = "btnClients";
            btnClients.Size = new Size(376, 53);
            btnClients.TabIndex = 1;
            btnClients.Text = "Клиенты";
            btnClients.UseVisualStyleBackColor = true;
            btnClients.Click += btnClients_Click;
            // 
            // btnSales
            // 
            btnSales.Font = new Font("Impact", 20.25F, FontStyle.Italic);
            btnSales.Location = new Point(102, 283);
            btnSales.Name = "btnSales";
            btnSales.Size = new Size(376, 54);
            btnSales.TabIndex = 2;
            btnSales.Text = "Билеты";
            btnSales.UseVisualStyleBackColor = true;
            btnSales.Click += btnSales_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Impact", 30F, FontStyle.Italic);
            label1.ForeColor = SystemColors.WindowFrame;
            label1.Location = new Point(43, 43);
            label1.Name = "label1";
            label1.Size = new Size(497, 63);
            label1.TabIndex = 3;
            label1.Text = "Выбери своего бойца";
            label1.Click += label1_Click;
            // 
            // MainForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(584, 391);
            Controls.Add(label1);
            Controls.Add(btnSales);
            Controls.Add(btnClients);
            Controls.Add(btnRaces);
            Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Главная Форма";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRaces;
        private Button btnClients;
        private Button btnSales;
        private Label label1;
    }
}
