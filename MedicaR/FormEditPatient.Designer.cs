namespace MedicaR
{
    partial class FormEditPatient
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
            buttonCancel = new Button();
            buttonEdit = new Button();
            comboBoxGender = new ComboBox();
            textBoxPhone = new TextBox();
            textBoxPin = new TextBox();
            textBoxLastName = new TextBox();
            textBoxFirstName = new TextBox();
            labelPhone = new Label();
            labelGender = new Label();
            labelPIN = new Label();
            labelLastName = new Label();
            labelFirstName = new Label();
            SuspendLayout();
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(247, 210);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(146, 23);
            buttonCancel.TabIndex = 23;
            buttonCancel.Text = "Отказ";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // buttonEdit
            // 
            buttonEdit.DialogResult = DialogResult.OK;
            buttonEdit.Location = new Point(50, 210);
            buttonEdit.Name = "buttonEdit";
            buttonEdit.Size = new Size(164, 23);
            buttonEdit.TabIndex = 22;
            buttonEdit.Text = "Редактиране";
            buttonEdit.UseVisualStyleBackColor = true;
            buttonEdit.Click += buttonEdit_Click;
            // 
            // comboBoxGender
            // 
            comboBoxGender.FormattingEnabled = true;
            comboBoxGender.Items.AddRange(new object[] { "мъж", "жена" });
            comboBoxGender.Location = new Point(247, 46);
            comboBoxGender.Name = "comboBoxGender";
            comboBoxGender.Size = new Size(146, 23);
            comboBoxGender.TabIndex = 21;
            // 
            // textBoxPhone
            // 
            textBoxPhone.Location = new Point(247, 106);
            textBoxPhone.Name = "textBoxPhone";
            textBoxPhone.Size = new Size(146, 23);
            textBoxPhone.TabIndex = 20;
            // 
            // textBoxPin
            // 
            textBoxPin.Location = new Point(47, 160);
            textBoxPin.Name = "textBoxPin";
            textBoxPin.Size = new Size(167, 23);
            textBoxPin.TabIndex = 19;
            // 
            // textBoxLastName
            // 
            textBoxLastName.Location = new Point(47, 106);
            textBoxLastName.Name = "textBoxLastName";
            textBoxLastName.Size = new Size(167, 23);
            textBoxLastName.TabIndex = 18;
            // 
            // textBoxFirstName
            // 
            textBoxFirstName.Location = new Point(47, 46);
            textBoxFirstName.Name = "textBoxFirstName";
            textBoxFirstName.Size = new Size(167, 23);
            textBoxFirstName.TabIndex = 17;
            // 
            // labelPhone
            // 
            labelPhone.AutoSize = true;
            labelPhone.Location = new Point(247, 88);
            labelPhone.Name = "labelPhone";
            labelPhone.Size = new Size(56, 15);
            labelPhone.TabIndex = 16;
            labelPhone.Text = "Телефон";
            // 
            // labelGender
            // 
            labelGender.AutoSize = true;
            labelGender.Location = new Point(247, 28);
            labelGender.Name = "labelGender";
            labelGender.Size = new Size(33, 15);
            labelGender.TabIndex = 15;
            labelGender.Text = "Пол:";
            // 
            // labelPIN
            // 
            labelPIN.AutoSize = true;
            labelPIN.Location = new Point(50, 142);
            labelPIN.Name = "labelPIN";
            labelPIN.Size = new Size(31, 15);
            labelPIN.TabIndex = 14;
            labelPIN.Text = "ЕГН:";
            // 
            // labelLastName
            // 
            labelLastName.AutoSize = true;
            labelLastName.Location = new Point(47, 88);
            labelLastName.Name = "labelLastName";
            labelLastName.Size = new Size(61, 15);
            labelLastName.TabIndex = 13;
            labelLastName.Text = "Фамилия:";
            // 
            // labelFirstName
            // 
            labelFirstName.AutoSize = true;
            labelFirstName.Location = new Point(47, 28);
            labelFirstName.Name = "labelFirstName";
            labelFirstName.Size = new Size(34, 15);
            labelFirstName.TabIndex = 12;
            labelFirstName.Text = "Име:";
            // 
            // FormEditPatient
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(448, 275);
            Controls.Add(buttonCancel);
            Controls.Add(buttonEdit);
            Controls.Add(comboBoxGender);
            Controls.Add(textBoxPhone);
            Controls.Add(textBoxPin);
            Controls.Add(textBoxLastName);
            Controls.Add(textBoxFirstName);
            Controls.Add(labelPhone);
            Controls.Add(labelGender);
            Controls.Add(labelPIN);
            Controls.Add(labelLastName);
            Controls.Add(labelFirstName);
            Name = "FormEditPatient";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Редактиране на пациент";
            Load += FormEditPatient_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonCancel;
        private Button buttonEdit;
        private ComboBox comboBoxGender;
        private TextBox textBoxPhone;
        private TextBox textBoxPin;
        private TextBox textBoxLastName;
        private TextBox textBoxFirstName;
        private Label labelPhone;
        private Label labelGender;
        private Label labelPIN;
        private Label labelLastName;
        private Label labelFirstName;
    }
}