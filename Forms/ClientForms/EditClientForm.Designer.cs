namespace lr3.Forms.ClientForms
{
    partial class EditClientForm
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
            phoneInput = new MaskedTextBox();
            label6 = new Label();
            addressInput = new TextBox();
            nameInput = new TextBox();
            emailInput = new TextBox();
            surnameInput = new TextBox();
            addBtn = new Button();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            patronymicInput = new TextBox();
            SuspendLayout();
            // 
            // phoneInput
            // 
            phoneInput.Location = new Point(39, 346);
            phoneInput.Mask = "+7 999 999-99-99";
            phoneInput.Name = "phoneInput";
            phoneInput.Size = new Size(228, 26);
            phoneInput.TabIndex = 55;
            phoneInput.ValidatingType = typeof(DateTime);
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(39, 388);
            label6.Name = "label6";
            label6.Size = new Size(54, 18);
            label6.TabIndex = 54;
            label6.Text = "Адрес";
            label6.Click += label6_Click;
            // 
            // addressInput
            // 
            addressInput.Location = new Point(39, 414);
            addressInput.Name = "addressInput";
            addressInput.Size = new Size(228, 26);
            addressInput.TabIndex = 53;
            // 
            // nameInput
            // 
            nameInput.Location = new Point(39, 74);
            nameInput.Name = "nameInput";
            nameInput.Size = new Size(228, 26);
            nameInput.TabIndex = 52;
            // 
            // emailInput
            // 
            emailInput.Location = new Point(39, 278);
            emailInput.Name = "emailInput";
            emailInput.Size = new Size(228, 26);
            emailInput.TabIndex = 51;
            // 
            // surnameInput
            // 
            surnameInput.Location = new Point(39, 147);
            surnameInput.Name = "surnameInput";
            surnameInput.Size = new Size(228, 26);
            surnameInput.TabIndex = 50;
            // 
            // addBtn
            // 
            addBtn.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            addBtn.Location = new Point(77, 501);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(126, 30);
            addBtn.TabIndex = 49;
            addBtn.Text = "Сохранить";
            addBtn.UseVisualStyleBackColor = true;
            addBtn.Click += addBtn_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(39, 320);
            label5.Name = "label5";
            label5.Size = new Size(132, 18);
            label5.TabIndex = 48;
            label5.Text = "Номер телефона";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(39, 252);
            label4.Name = "label4";
            label4.Size = new Size(48, 18);
            label4.TabIndex = 47;
            label4.Text = "Email";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(33, 184);
            label3.Name = "label3";
            label3.Size = new Size(77, 18);
            label3.TabIndex = 46;
            label3.Text = "Отчество";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(39, 121);
            label2.Name = "label2";
            label2.Size = new Size(72, 18);
            label2.TabIndex = 45;
            label2.Text = "Фамилия";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 48);
            label1.Name = "label1";
            label1.Size = new Size(40, 18);
            label1.TabIndex = 44;
            label1.Text = "Имя";
            // 
            // patronymicInput
            // 
            patronymicInput.Location = new Point(39, 210);
            patronymicInput.Name = "patronymicInput";
            patronymicInput.Size = new Size(228, 26);
            patronymicInput.TabIndex = 43;
            // 
            // EditClientForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(306, 582);
            Controls.Add(phoneInput);
            Controls.Add(label6);
            Controls.Add(addressInput);
            Controls.Add(nameInput);
            Controls.Add(emailInput);
            Controls.Add(surnameInput);
            Controls.Add(addBtn);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(patronymicInput);
            Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "EditClientForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Редактировать клиента";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MaskedTextBox phoneInput;
        private Label label6;
        private TextBox addressInput;
        private TextBox nameInput;
        private TextBox emailInput;
        private TextBox surnameInput;
        private Button addBtn;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox patronymicInput;
    }
}