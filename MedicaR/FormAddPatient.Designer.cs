namespace MedicaR
{
    partial class FormAddPatient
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
            labelFirstName = new Label();
            labelLastName = new Label();
            labelPIN = new Label();
            labelGender = new Label();
            labelPhone = new Label();
            textBoxFirstName = new TextBox();
            textBoxLastName = new TextBox();
            textBoxPin = new TextBox();
            textBoxPhone = new TextBox();
            comboBoxGender = new ComboBox();
            buttonAdd = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // labelFirstName
            // 
            labelFirstName.AutoSize = true;
            labelFirstName.Location = new Point(46, 43);
            labelFirstName.Name = "labelFirstName";
            labelFirstName.Size = new Size(34, 15);
            labelFirstName.TabIndex = 0;
            labelFirstName.Text = "Име:";
            // 
            // labelLastName
            // 
            labelLastName.AutoSize = true;
            labelLastName.Location = new Point(46, 103);
            labelLastName.Name = "labelLastName";
            labelLastName.Size = new Size(61, 15);
            labelLastName.TabIndex = 1;
            labelLastName.Text = "Фамилия:";
            // 
            // labelPIN
            // 
            labelPIN.AutoSize = true;
            labelPIN.Location = new Point(49, 157);
            labelPIN.Name = "labelPIN";
            labelPIN.Size = new Size(31, 15);
            labelPIN.TabIndex = 2;
            labelPIN.Text = "ЕГН:";
            // 
            // labelGender
            // 
            labelGender.AutoSize = true;
            labelGender.Location = new Point(246, 43);
            labelGender.Name = "labelGender";
            labelGender.Size = new Size(33, 15);
            labelGender.TabIndex = 3;
            labelGender.Text = "Пол:";
            // 
            // labelPhone
            // 
            labelPhone.AutoSize = true;
            labelPhone.Location = new Point(246, 103);
            labelPhone.Name = "labelPhone";
            labelPhone.Size = new Size(56, 15);
            labelPhone.TabIndex = 4;
            labelPhone.Text = "Телефон";
            // 
            // textBoxFirstName
            // 
            textBoxFirstName.Location = new Point(46, 61);
            textBoxFirstName.Name = "textBoxFirstName";
            textBoxFirstName.Size = new Size(167, 23);
            textBoxFirstName.TabIndex = 5;
            // 
            // textBoxLastName
            // 
            textBoxLastName.Location = new Point(46, 121);
            textBoxLastName.Name = "textBoxLastName";
            textBoxLastName.Size = new Size(167, 23);
            textBoxLastName.TabIndex = 6;
            // 
            // textBoxPin
            // 
            textBoxPin.Location = new Point(46, 175);
            textBoxPin.Name = "textBoxPin";
            textBoxPin.Size = new Size(167, 23);
            textBoxPin.TabIndex = 7;
            // 
            // textBoxPhone
            // 
            textBoxPhone.Location = new Point(246, 121);
            textBoxPhone.Name = "textBoxPhone";
            textBoxPhone.Size = new Size(146, 23);
            textBoxPhone.TabIndex = 8;
            // 
            // comboBoxGender
            // 
            comboBoxGender.FormattingEnabled = true;
            comboBoxGender.Items.AddRange(new object[] { "мъж", "жена" });
            comboBoxGender.Location = new Point(246, 61);
            comboBoxGender.Name = "comboBoxGender";
            comboBoxGender.Size = new Size(146, 23);
            comboBoxGender.TabIndex = 9;
            // 
            // buttonAdd
            // 
            buttonAdd.DialogResult = DialogResult.OK;
            buttonAdd.Location = new Point(49, 225);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(164, 23);
            buttonAdd.TabIndex = 10;
            buttonAdd.Text = "Добавяне";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(246, 225);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(146, 23);
            buttonCancel.TabIndex = 11;
            buttonCancel.Text = "Отказ";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // FormAddPatient
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(446, 281);
            Controls.Add(buttonCancel);
            Controls.Add(buttonAdd);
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
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAddPatient";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Добавяне на пациент";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelFirstName;
        private Label labelLastName;
        private Label labelPIN;
        private Label labelGender;
        private Label labelPhone;
        private TextBox textBoxFirstName;
        private TextBox textBoxLastName;
        private TextBox textBoxPin;
        private TextBox textBoxPhone;
        private ComboBox comboBoxGender;
        private Button buttonAdd;
        private Button buttonCancel;
    }
}