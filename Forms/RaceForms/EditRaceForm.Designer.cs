namespace lr3.Forms.Race
{
    partial class EditRaceForm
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
            addBtn = new Button();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            descriptionInput = new RichTextBox();
            ticketPriceInput = new NumericUpDown();
            destinationInput = new TextBox();
            appontmentTime = new DateTimePicker();
            departureDate = new DateTimePicker();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)ticketPriceInput).BeginInit();
            SuspendLayout();
            // 
            // addBtn
            // 
            addBtn.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            addBtn.Location = new Point(76, 467);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(160, 30);
            addBtn.TabIndex = 33;
            addBtn.Text = "Сохранить";
            addBtn.UseVisualStyleBackColor = true;
            addBtn.Click += addBtn_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(52, 285);
            label5.Name = "label5";
            label5.Size = new Size(102, 24);
            label5.TabIndex = 31;
            label5.Text = "Описание";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(52, 218);
            label4.Name = "label4";
            label4.Size = new Size(136, 24);
            label4.TabIndex = 30;
            label4.Text = "Цена билета";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(52, 150);
            label3.Name = "label3";
            label3.Size = new Size(184, 24);
            label3.TabIndex = 29;
            label3.Text = "Пункт назначения";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(52, 85);
            label2.Name = "label2";
            label2.Size = new Size(70, 24);
            label2.TabIndex = 28;
            label2.Text = "Время";
            // 
            // descriptionInput
            // 
            descriptionInput.Location = new Point(52, 312);
            descriptionInput.Name = "descriptionInput";
            descriptionInput.Size = new Size(228, 96);
            descriptionInput.TabIndex = 27;
            descriptionInput.Text = "";
            // 
            // ticketPriceInput
            // 
            ticketPriceInput.Location = new Point(52, 245);
            ticketPriceInput.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
            ticketPriceInput.Name = "ticketPriceInput";
            ticketPriceInput.Size = new Size(228, 30);
            ticketPriceInput.TabIndex = 26;
            // 
            // destinationInput
            // 
            destinationInput.Location = new Point(52, 177);
            destinationInput.Name = "destinationInput";
            destinationInput.Size = new Size(228, 30);
            destinationInput.TabIndex = 25;
            // 
            // appontmentTime
            // 
            appontmentTime.Format = DateTimePickerFormat.Time;
            appontmentTime.Location = new Point(52, 112);
            appontmentTime.Name = "appontmentTime";
            appontmentTime.Size = new Size(228, 30);
            appontmentTime.TabIndex = 24;
            // 
            // departureDate
            // 
            departureDate.Format = DateTimePickerFormat.Short;
            departureDate.Location = new Point(52, 41);
            departureDate.Name = "departureDate";
            departureDate.Size = new Size(228, 30);
            departureDate.TabIndex = 23;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(52, 14);
            label1.Name = "label1";
            label1.Size = new Size(70, 24);
            label1.TabIndex = 34;
            label1.Text = "Время";
            // 
            // EditRaceForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(335, 538);
            Controls.Add(label1);
            Controls.Add(addBtn);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(descriptionInput);
            Controls.Add(ticketPriceInput);
            Controls.Add(destinationInput);
            Controls.Add(appontmentTime);
            Controls.Add(departureDate);
            Font = new Font("Arial", 12F, FontStyle.Italic, GraphicsUnit.Point, 204);
            Name = "EditRaceForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Редактировать Рейс";
            ((System.ComponentModel.ISupportInitialize)ticketPriceInput).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button addBtn;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private RichTextBox descriptionInput;
        private NumericUpDown ticketPriceInput;
        private TextBox destinationInput;
        private DateTimePicker appontmentTime;
        private DateTimePicker departureDate;
        private Label label1;
    }
}