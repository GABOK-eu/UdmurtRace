namespace lr3.Forms.SalesForms
{
    partial class EditSaleForm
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
            notesInput = new RichTextBox();
            label4 = new Label();
            racesCombo = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            statusesCombo = new ComboBox();
            label1 = new Label();
            clientsCombo = new ComboBox();
            SuspendLayout();
            // 
            // addBtn
            // 
            addBtn.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            addBtn.Location = new Point(154, 538);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(114, 30);
            addBtn.TabIndex = 20;
            addBtn.Text = "Добавить";
            addBtn.UseVisualStyleBackColor = true;
            addBtn.Click += addBtn_Click;
            // 
            // notesInput
            // 
            notesInput.Location = new Point(29, 352);
            notesInput.Name = "notesInput";
            notesInput.Size = new Size(402, 130);
            notesInput.TabIndex = 19;
            notesInput.Text = "";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(29, 138);
            label4.Name = "label4";
            label4.Size = new Size(128, 23);
            label4.TabIndex = 18;
            label4.Text = "Номер рейса";
            // 
            // racesCombo
            // 
            racesCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            racesCombo.FormattingEnabled = true;
            racesCombo.Location = new Point(29, 164);
            racesCombo.Name = "racesCombo";
            racesCombo.Size = new Size(402, 31);
            racesCombo.TabIndex = 17;
            racesCombo.SelectedIndexChanged += racesCombo_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(29, 326);
            label3.Name = "label3";
            label3.Size = new Size(119, 23);
            label3.TabIndex = 16;
            label3.Text = "Примечания";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(29, 232);
            label2.Name = "label2";
            label2.Size = new Size(73, 23);
            label2.TabIndex = 15;
            label2.Text = "Статус";
            // 
            // statusesCombo
            // 
            statusesCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            statusesCombo.Location = new Point(29, 258);
            statusesCombo.Name = "statusesCombo";
            statusesCombo.Size = new Size(402, 31);
            statusesCombo.TabIndex = 14;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 44);
            label1.Name = "label1";
            label1.Size = new Size(73, 23);
            label1.TabIndex = 13;
            label1.Text = "Клиент";
            // 
            // clientsCombo
            // 
            clientsCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            clientsCombo.FormattingEnabled = true;
            clientsCombo.Location = new Point(29, 70);
            clientsCombo.Name = "clientsCombo";
            clientsCombo.Size = new Size(402, 31);
            clientsCombo.TabIndex = 12;
            // 
            // EditSaleForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(460, 616);
            Controls.Add(addBtn);
            Controls.Add(notesInput);
            Controls.Add(label4);
            Controls.Add(racesCombo);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(statusesCombo);
            Controls.Add(label1);
            Controls.Add(clientsCombo);
            Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "EditSaleForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Редактировать продажу билетов";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button addBtn;
        private RichTextBox notesInput;
        private Label label4;
        private ComboBox racesCombo;
        private Label label3;
        private Label label2;
        private ComboBox statusesCombo;
        private Label label1;
        private ComboBox clientsCombo;
    }
}