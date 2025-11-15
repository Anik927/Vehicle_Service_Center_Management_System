namespace Final_Project.View
{
    partial class SignUpForm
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
            this.introLabel = new System.Windows.Forms.Label();
            this.nameLabel = new System.Windows.Forms.Label();
            this.bloodGroupLabel = new System.Windows.Forms.Label();
            this.vehicleIDLabel = new System.Windows.Forms.Label();
            this.phoneNumberLabel = new System.Windows.Forms.Label();
            this.emailLabel = new System.Windows.Forms.Label();
            this.dateOfBirthLabel = new System.Windows.Forms.Label();
            this.passwordResetCodeLabel = new System.Windows.Forms.Label();
            this.confirmPasswordLabel = new System.Windows.Forms.Label();
            this.passwordLabel = new System.Windows.Forms.Label();
            this.nameTextBox = new System.Windows.Forms.TextBox();
            this.confirmPasswordTextBox = new System.Windows.Forms.TextBox();
            this.passwordtextBox = new System.Windows.Forms.TextBox();
            this.passwordResetCodeTextBox = new System.Windows.Forms.TextBox();
            this.phoneNumberTextBox = new System.Windows.Forms.TextBox();
            this.genderLabel = new System.Windows.Forms.Label();
            this.emailTextBox = new System.Windows.Forms.TextBox();
            this.genderBox = new System.Windows.Forms.GroupBox();
            this.femaleRadioButton = new System.Windows.Forms.RadioButton();
            this.mentalButton = new System.Windows.Forms.RadioButton();
            this.maleradioButton = new System.Windows.Forms.RadioButton();
            this.licensePlateTextBox = new System.Windows.Forms.TextBox();
            this.daysDropDownBox = new System.Windows.Forms.ComboBox();
            this.monthDropDownBox = new System.Windows.Forms.ComboBox();
            this.yearDropDownBox = new System.Windows.Forms.ComboBox();
            this.bloodGroupDropDownBox = new System.Windows.Forms.ComboBox();
            this.signUpButton = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.carModelTextBox = new System.Windows.Forms.TextBox();
            this.carModelLabel = new System.Windows.Forms.Label();
            this.genderBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // introLabel
            // 
            this.introLabel.AutoSize = true;
            this.introLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.introLabel.Location = new System.Drawing.Point(282, 10);
            this.introLabel.Name = "introLabel";
            this.introLabel.Size = new System.Drawing.Size(205, 29);
            this.introLabel.TabIndex = 0;
            this.introLabel.Text = "Fill info to register";
            // 
            // nameLabel
            // 
            this.nameLabel.AutoSize = true;
            this.nameLabel.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.nameLabel.Location = new System.Drawing.Point(50, 101);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(55, 15);
            this.nameLabel.TabIndex = 1;
            this.nameLabel.Text = "Name :";
            this.nameLabel.Click += new System.EventHandler(this.nameLabel_Click);
            // 
            // bloodGroupLabel
            // 
            this.bloodGroupLabel.AutoSize = true;
            this.bloodGroupLabel.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.bloodGroupLabel.Location = new System.Drawing.Point(446, 281);
            this.bloodGroupLabel.Name = "bloodGroupLabel";
            this.bloodGroupLabel.Size = new System.Drawing.Size(119, 15);
            this.bloodGroupLabel.TabIndex = 2;
            this.bloodGroupLabel.Text = "Blood Group :";
            // 
            // vehicleIDLabel
            // 
            this.vehicleIDLabel.AutoSize = true;
            this.vehicleIDLabel.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.vehicleIDLabel.Location = new System.Drawing.Point(446, 152);
            this.vehicleIDLabel.Name = "vehicleIDLabel";
            this.vehicleIDLabel.Size = new System.Drawing.Size(115, 15);
            this.vehicleIDLabel.TabIndex = 3;
            this.vehicleIDLabel.Text = "licensePlate :";
            // 
            // phoneNumberLabel
            // 
            this.phoneNumberLabel.AutoSize = true;
            this.phoneNumberLabel.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.phoneNumberLabel.Location = new System.Drawing.Point(50, 285);
            this.phoneNumberLabel.Name = "phoneNumberLabel";
            this.phoneNumberLabel.Size = new System.Drawing.Size(126, 15);
            this.phoneNumberLabel.TabIndex = 4;
            this.phoneNumberLabel.Text = "Phone Number :";
            // 
            // emailLabel
            // 
            this.emailLabel.AutoSize = true;
            this.emailLabel.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.emailLabel.Location = new System.Drawing.Point(52, 335);
            this.emailLabel.Name = "emailLabel";
            this.emailLabel.Size = new System.Drawing.Size(57, 15);
            this.emailLabel.TabIndex = 5;
            this.emailLabel.Text = "Email :";
            // 
            // dateOfBirthLabel
            // 
            this.dateOfBirthLabel.AutoSize = true;
            this.dateOfBirthLabel.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.dateOfBirthLabel.Location = new System.Drawing.Point(446, 233);
            this.dateOfBirthLabel.Name = "dateOfBirthLabel";
            this.dateOfBirthLabel.Size = new System.Drawing.Size(123, 15);
            this.dateOfBirthLabel.TabIndex = 6;
            this.dateOfBirthLabel.Text = "Date Of Birth :";
            // 
            // passwordResetCodeLabel
            // 
            this.passwordResetCodeLabel.AutoSize = true;
            this.passwordResetCodeLabel.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.passwordResetCodeLabel.Location = new System.Drawing.Point(50, 237);
            this.passwordResetCodeLabel.Name = "passwordResetCodeLabel";
            this.passwordResetCodeLabel.Size = new System.Drawing.Size(187, 15);
            this.passwordResetCodeLabel.TabIndex = 7;
            this.passwordResetCodeLabel.Text = "Password Reset Code :";
            // 
            // confirmPasswordLabel
            // 
            this.confirmPasswordLabel.AutoSize = true;
            this.confirmPasswordLabel.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.confirmPasswordLabel.Location = new System.Drawing.Point(50, 190);
            this.confirmPasswordLabel.Name = "confirmPasswordLabel";
            this.confirmPasswordLabel.Size = new System.Drawing.Size(163, 15);
            this.confirmPasswordLabel.TabIndex = 8;
            this.confirmPasswordLabel.Text = "Confirm Password :";
            // 
            // passwordLabel
            // 
            this.passwordLabel.AutoSize = true;
            this.passwordLabel.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.passwordLabel.Location = new System.Drawing.Point(50, 148);
            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.Size = new System.Drawing.Size(94, 15);
            this.passwordLabel.TabIndex = 9;
            this.passwordLabel.Text = "Password :";
            // 
            // nameTextBox
            // 
            this.nameTextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.nameTextBox.Location = new System.Drawing.Point(230, 98);
            this.nameTextBox.Name = "nameTextBox";
            this.nameTextBox.Size = new System.Drawing.Size(142, 22);
            this.nameTextBox.TabIndex = 11;
            // 
            // confirmPasswordTextBox
            // 
            this.confirmPasswordTextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.confirmPasswordTextBox.Location = new System.Drawing.Point(230, 190);
            this.confirmPasswordTextBox.Name = "confirmPasswordTextBox";
            this.confirmPasswordTextBox.PasswordChar = '*';
            this.confirmPasswordTextBox.Size = new System.Drawing.Size(142, 22);
            this.confirmPasswordTextBox.TabIndex = 12;
            // 
            // passwordtextBox
            // 
            this.passwordtextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.passwordtextBox.Location = new System.Drawing.Point(230, 148);
            this.passwordtextBox.Name = "passwordtextBox";
            this.passwordtextBox.PasswordChar = '*';
            this.passwordtextBox.Size = new System.Drawing.Size(142, 22);
            this.passwordtextBox.TabIndex = 13;
            // 
            // passwordResetCodeTextBox
            // 
            this.passwordResetCodeTextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.passwordResetCodeTextBox.Location = new System.Drawing.Point(230, 236);
            this.passwordResetCodeTextBox.Name = "passwordResetCodeTextBox";
            this.passwordResetCodeTextBox.Size = new System.Drawing.Size(142, 22);
            this.passwordResetCodeTextBox.TabIndex = 14;
            // 
            // phoneNumberTextBox
            // 
            this.phoneNumberTextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.phoneNumberTextBox.Location = new System.Drawing.Point(230, 283);
            this.phoneNumberTextBox.Name = "phoneNumberTextBox";
            this.phoneNumberTextBox.Size = new System.Drawing.Size(142, 22);
            this.phoneNumberTextBox.TabIndex = 15;
            // 
            // genderLabel
            // 
            this.genderLabel.AutoSize = true;
            this.genderLabel.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.genderLabel.Location = new System.Drawing.Point(446, 104);
            this.genderLabel.Name = "genderLabel";
            this.genderLabel.Size = new System.Drawing.Size(72, 15);
            this.genderLabel.TabIndex = 16;
            this.genderLabel.Text = "Gender :";
            // 
            // emailTextBox
            // 
            this.emailTextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.emailTextBox.Location = new System.Drawing.Point(230, 328);
            this.emailTextBox.Name = "emailTextBox";
            this.emailTextBox.Size = new System.Drawing.Size(142, 22);
            this.emailTextBox.TabIndex = 17;
            // 
            // genderBox
            // 
            this.genderBox.BackColor = System.Drawing.Color.Transparent;
            this.genderBox.Controls.Add(this.femaleRadioButton);
            this.genderBox.Controls.Add(this.mentalButton);
            this.genderBox.Controls.Add(this.maleradioButton);
            this.genderBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.genderBox.ForeColor = System.Drawing.Color.Black;
            this.genderBox.Location = new System.Drawing.Point(571, 70);
            this.genderBox.Name = "genderBox";
            this.genderBox.Size = new System.Drawing.Size(212, 54);
            this.genderBox.TabIndex = 19;
            this.genderBox.TabStop = false;
            // 
            // femaleRadioButton
            // 
            this.femaleRadioButton.AutoSize = true;
            this.femaleRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.femaleRadioButton.Location = new System.Drawing.Point(64, 32);
            this.femaleRadioButton.Name = "femaleRadioButton";
            this.femaleRadioButton.Size = new System.Drawing.Size(67, 19);
            this.femaleRadioButton.TabIndex = 30;
            this.femaleRadioButton.TabStop = true;
            this.femaleRadioButton.Text = "Female";
            this.femaleRadioButton.UseVisualStyleBackColor = true;
            // 
            // mentalButton
            // 
            this.mentalButton.AutoSize = true;
            this.mentalButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mentalButton.Location = new System.Drawing.Point(138, 32);
            this.mentalButton.Name = "mentalButton";
            this.mentalButton.Size = new System.Drawing.Size(63, 19);
            this.mentalButton.TabIndex = 29;
            this.mentalButton.TabStop = true;
            this.mentalButton.Text = "Mental";
            this.mentalButton.UseVisualStyleBackColor = true;
            // 
            // maleradioButton
            // 
            this.maleradioButton.AutoSize = true;
            this.maleradioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maleradioButton.Location = new System.Drawing.Point(4, 32);
            this.maleradioButton.Name = "maleradioButton";
            this.maleradioButton.Size = new System.Drawing.Size(53, 19);
            this.maleradioButton.TabIndex = 28;
            this.maleradioButton.TabStop = true;
            this.maleradioButton.Text = "Male";
            this.maleradioButton.UseVisualStyleBackColor = true;
            // 
            // licensePlateTextBox
            // 
            this.licensePlateTextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.licensePlateTextBox.Location = new System.Drawing.Point(571, 148);
            this.licensePlateTextBox.Name = "licensePlateTextBox";
            this.licensePlateTextBox.Size = new System.Drawing.Size(142, 22);
            this.licensePlateTextBox.TabIndex = 20;
            // 
            // daysDropDownBox
            // 
            this.daysDropDownBox.DropDownHeight = 139;
            this.daysDropDownBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F);
            this.daysDropDownBox.FormattingEnabled = true;
            this.daysDropDownBox.IntegralHeight = false;
            this.daysDropDownBox.Items.AddRange(new object[] {
            "01",
            "02",
            "03",
            "04",
            "05",
            "06",
            "07",
            "08",
            "09",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23",
            "24",
            "25",
            "26",
            "27",
            "28",
            "29",
            "30",
            "31"});
            this.daysDropDownBox.Location = new System.Drawing.Point(571, 231);
            this.daysDropDownBox.MaxDropDownItems = 10;
            this.daysDropDownBox.Name = "daysDropDownBox";
            this.daysDropDownBox.Size = new System.Drawing.Size(50, 20);
            this.daysDropDownBox.TabIndex = 21;
            this.daysDropDownBox.Text = "Day";
            this.daysDropDownBox.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // monthDropDownBox
            // 
            this.monthDropDownBox.DropDownHeight = 139;
            this.monthDropDownBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F);
            this.monthDropDownBox.FormattingEnabled = true;
            this.monthDropDownBox.IntegralHeight = false;
            this.monthDropDownBox.Items.AddRange(new object[] {
            "January",
            "February",
            "March",
            "April",
            "May",
            "June",
            "July",
            "August",
            "September",
            "October",
            "November",
            "December"});
            this.monthDropDownBox.Location = new System.Drawing.Point(627, 231);
            this.monthDropDownBox.MaxDropDownItems = 10;
            this.monthDropDownBox.Name = "monthDropDownBox";
            this.monthDropDownBox.Size = new System.Drawing.Size(90, 20);
            this.monthDropDownBox.TabIndex = 22;
            this.monthDropDownBox.Text = "Month";
            // 
            // yearDropDownBox
            // 
            this.yearDropDownBox.DropDownHeight = 139;
            this.yearDropDownBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F);
            this.yearDropDownBox.FormattingEnabled = true;
            this.yearDropDownBox.IntegralHeight = false;
            this.yearDropDownBox.Items.AddRange(new object[] {
            "1940 ",
            "1941 ",
            "1942 ",
            "1943 ",
            "1944 ",
            "1945 ",
            "1946 ",
            "1947 ",
            "1948 ",
            "1949",
            "1950 ",
            "1951 ",
            "1952 ",
            "1953 ",
            "1954 ",
            "1955 ",
            "1956 ",
            "1957 ",
            "1958 ",
            "1959",
            "1960",
            "1961 ",
            "1962 ",
            "1963 ",
            "1964 ",
            "1965 ",
            "1966 ",
            "1967 ",
            "1968 ",
            "1969",
            "1970 ",
            "1971 ",
            "1972 ",
            "1973 ",
            "1974 ",
            "1975 ",
            "1976 ",
            "1977 ",
            "1978 ",
            "1979",
            "1980 ",
            "1981 ",
            "1982 ",
            "1983 ",
            "1984 ",
            "1985 ",
            "1986 ",
            "1987 ",
            "1988 ",
            "1989",
            "1990 ",
            "1991 ",
            "1992 ",
            "1993 ",
            "1994 ",
            "1995 ",
            "1996 ",
            "1997 ",
            "1998 ",
            "1999",
            "2000 ",
            "2001 ",
            "2002 ",
            "2003 ",
            "2004 ",
            "2005 ",
            "2006 ",
            "2007 ",
            "2008 ",
            "2009",
            "2010",
            "2011 ",
            "2012 ",
            "2013 ",
            "2014 ",
            "2015 ",
            "2016 ",
            "2017 ",
            "2018 ",
            "2019",
            "2020 ",
            "2021 ",
            "2022 ",
            "2023 ",
            "2024 ",
            "2025"});
            this.yearDropDownBox.Location = new System.Drawing.Point(722, 231);
            this.yearDropDownBox.MaxDropDownItems = 10;
            this.yearDropDownBox.Name = "yearDropDownBox";
            this.yearDropDownBox.Size = new System.Drawing.Size(57, 20);
            this.yearDropDownBox.TabIndex = 23;
            this.yearDropDownBox.Text = "Year";
            // 
            // bloodGroupDropDownBox
            // 
            this.bloodGroupDropDownBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.bloodGroupDropDownBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.bloodGroupDropDownBox.FormattingEnabled = true;
            this.bloodGroupDropDownBox.Items.AddRange(new object[] {
            "A-",
            "A+",
            "AB-",
            "AB+",
            "B-",
            "B+",
            "O-",
            "O+"});
            this.bloodGroupDropDownBox.Location = new System.Drawing.Point(571, 278);
            this.bloodGroupDropDownBox.MaxDropDownItems = 10;
            this.bloodGroupDropDownBox.Name = "bloodGroupDropDownBox";
            this.bloodGroupDropDownBox.Size = new System.Drawing.Size(49, 22);
            this.bloodGroupDropDownBox.TabIndex = 24;
            // 
            // signUpButton
            // 
            this.signUpButton.Font = new System.Drawing.Font("Segoe Print", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.signUpButton.Location = new System.Drawing.Point(705, 393);
            this.signUpButton.Name = "signUpButton";
            this.signUpButton.Size = new System.Drawing.Size(74, 35);
            this.signUpButton.TabIndex = 25;
            this.signUpButton.Text = "Sign Up";
            this.signUpButton.UseVisualStyleBackColor = true;
            this.signUpButton.Click += new System.EventHandler(this.signUpButton_Click);
            this.signUpButton.MouseEnter += new System.EventHandler(this.signUpButton_MouseEnter);
            this.signUpButton.MouseLeave += new System.EventHandler(this.signUpButton_MouseLeave);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
            this.pictureBox1.Image = global::Final_Project.Properties.Resources.back;
            this.pictureBox1.Location = new System.Drawing.Point(36, 32);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(36, 26);
            this.pictureBox1.TabIndex = 27;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // carModelTextBox
            // 
            this.carModelTextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.carModelTextBox.Location = new System.Drawing.Point(571, 190);
            this.carModelTextBox.Name = "carModelTextBox";
            this.carModelTextBox.Size = new System.Drawing.Size(142, 22);
            this.carModelTextBox.TabIndex = 29;
            // 
            // carModelLabel
            // 
            this.carModelLabel.AutoSize = true;
            this.carModelLabel.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.carModelLabel.Location = new System.Drawing.Point(446, 194);
            this.carModelLabel.Name = "carModelLabel";
            this.carModelLabel.Size = new System.Drawing.Size(95, 15);
            this.carModelLabel.TabIndex = 28;
            this.carModelLabel.Text = "car model :";
            // 
            // SignUpForm
            // 
            this.AcceptButton = this.signUpButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.carModelTextBox);
            this.Controls.Add(this.carModelLabel);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.signUpButton);
            this.Controls.Add(this.bloodGroupDropDownBox);
            this.Controls.Add(this.yearDropDownBox);
            this.Controls.Add(this.monthDropDownBox);
            this.Controls.Add(this.daysDropDownBox);
            this.Controls.Add(this.licensePlateTextBox);
            this.Controls.Add(this.genderBox);
            this.Controls.Add(this.emailTextBox);
            this.Controls.Add(this.genderLabel);
            this.Controls.Add(this.phoneNumberTextBox);
            this.Controls.Add(this.passwordResetCodeTextBox);
            this.Controls.Add(this.passwordtextBox);
            this.Controls.Add(this.confirmPasswordTextBox);
            this.Controls.Add(this.nameTextBox);
            this.Controls.Add(this.passwordLabel);
            this.Controls.Add(this.confirmPasswordLabel);
            this.Controls.Add(this.passwordResetCodeLabel);
            this.Controls.Add(this.dateOfBirthLabel);
            this.Controls.Add(this.emailLabel);
            this.Controls.Add(this.phoneNumberLabel);
            this.Controls.Add(this.vehicleIDLabel);
            this.Controls.Add(this.bloodGroupLabel);
            this.Controls.Add(this.nameLabel);
            this.Controls.Add(this.introLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "SignUpForm";
            this.Text = "SignUp";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.SignUpForm_FormClosed);
            this.Load += new System.EventHandler(this.SignUpForm_Load);
            this.genderBox.ResumeLayout(false);
            this.genderBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label introLabel;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.Label bloodGroupLabel;
        private System.Windows.Forms.Label vehicleIDLabel;
        private System.Windows.Forms.Label phoneNumberLabel;
        private System.Windows.Forms.Label emailLabel;
        private System.Windows.Forms.Label dateOfBirthLabel;
        private System.Windows.Forms.Label passwordResetCodeLabel;
        private System.Windows.Forms.Label confirmPasswordLabel;
        private System.Windows.Forms.Label passwordLabel;
        private System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.TextBox confirmPasswordTextBox;
        private System.Windows.Forms.TextBox passwordtextBox;
        private System.Windows.Forms.TextBox passwordResetCodeTextBox;
        private System.Windows.Forms.TextBox phoneNumberTextBox;
        private System.Windows.Forms.Label genderLabel;
        private System.Windows.Forms.TextBox emailTextBox;
        private System.Windows.Forms.GroupBox genderBox;
        private System.Windows.Forms.TextBox licensePlateTextBox;
        private System.Windows.Forms.ComboBox daysDropDownBox;
        private System.Windows.Forms.ComboBox monthDropDownBox;
        private System.Windows.Forms.ComboBox yearDropDownBox;
        private System.Windows.Forms.ComboBox bloodGroupDropDownBox;
        private System.Windows.Forms.Button signUpButton;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.RadioButton femaleRadioButton;
        private System.Windows.Forms.RadioButton mentalButton;
        private System.Windows.Forms.RadioButton maleradioButton;
        private System.Windows.Forms.TextBox carModelTextBox;
        private System.Windows.Forms.Label carModelLabel;
    }
}