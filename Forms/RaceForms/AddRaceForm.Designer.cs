namespace lr3.Forms
{
    partial class AddRaceForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            departureDate = new DateTimePicker();
            mySqlDataAdapter1 = new MySql.Data.MySqlClient.MySqlDataAdapter();
            appontmentTime = new DateTimePicker();
            destinationInput = new TextBox();
            ticketPriceInput = new NumericUpDown();
            descriptionInput = new RichTextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            addBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)ticketPriceInput).BeginInit();
            SuspendLayout();
            // 
            // departureDate
            // 
            departureDate.Format = DateTimePickerFormat.Short;
            departureDate.Location = new Point(34, 84);
            departureDate.Name = "departureDate";
            departureDate.Size = new Size(228, 30);
            departureDate.TabIndex = 0;
            // 
            // mySqlDataAdapter1
            // 
            mySqlDataAdapter1.DeleteCommand = null;
            mySqlDataAdapter1.InsertCommand = null;
            mySqlDataAdapter1.SelectCommand = null;
            mySqlDataAdapter1.UpdateCommand = null;
            // 
            // appontmentTime
            // 
            appontmentTime.Format = DateTimePickerFormat.Time;
            appontmentTime.Location = new Point(34, 155);
            appontmentTime.Name = "appontmentTime";
            appontmentTime.Size = new Size(228, 30);
            appontmentTime.TabIndex = 1;
            // 
            // destinationInput
            // 
            destinationInput.Location = new Point(34, 220);
            destinationInput.Name = "destinationInput";
            destinationInput.Size = new Size(228, 30);
            destinationInput.TabIndex = 2;
            destinationInput.TextChanged += destinationInput_TextChanged;
            // 
            // ticketPriceInput
            // 
            ticketPriceInput.Location = new Point(34, 288);
            ticketPriceInput.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
            ticketPriceInput.Name = "ticketPriceInput";
            ticketPriceInput.Size = new Size(228, 30);
            ticketPriceInput.TabIndex = 3;
            // 
            // descriptionInput
            // 
            descriptionInput.Location = new Point(34, 355);
            descriptionInput.Name = "descriptionInput";
            descriptionInput.Size = new Size(228, 96);
            descriptionInput.TabIndex = 4;
            descriptionInput.Text = "";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 58);
            label1.Name = "label1";
            label1.Size = new Size(177, 23);
            label1.TabIndex = 5;
            label1.Text = "Дата отправления";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 129);
            label2.Name = "label2";
            label2.Size = new Size(69, 23);
            label2.TabIndex = 6;
            label2.Text = "Время";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 194);
            label3.Name = "label3";
            label3.Size = new Size(170, 23);
            label3.TabIndex = 7;
            label3.Text = "Пункт назначения";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(34, 262);
            label4.Name = "label4";
            label4.Size = new Size(125, 23);
            label4.TabIndex = 8;
            label4.Text = "Цена билета";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(34, 329);
            label5.Name = "label5";
            label5.Size = new Size(98, 23);
            label5.TabIndex = 9;
            label5.Text = "Описание";
            // 
            // addBtn
            // 
            addBtn.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            addBtn.Location = new Point(82, 518);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(129, 30);
            addBtn.TabIndex = 22;
            addBtn.Text = "Добавить";
            addBtn.UseVisualStyleBackColor = true;
            addBtn.Click += addBtn_Click;
            // 
            // AddRaceForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(306, 582);
            Controls.Add(addBtn);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(descriptionInput);
            Controls.Add(ticketPriceInput);
            Controls.Add(destinationInput);
            Controls.Add(appontmentTime);
            Controls.Add(departureDate);
            Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AddRaceForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Добавить рейс";
            ((System.ComponentModel.ISupportInitialize)ticketPriceInput).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker departureDate;
        private MySql.Data.MySqlClient.MySqlDataAdapter mySqlDataAdapter1;
        private DateTimePicker appontmentTime;
        private TextBox destinationInput;
        private NumericUpDown ticketPriceInput;
        private RichTextBox descriptionInput;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button addBtn;
    }
}