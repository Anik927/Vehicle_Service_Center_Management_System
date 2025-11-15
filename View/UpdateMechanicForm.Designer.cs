namespace Final_Project.View
{
    partial class UpdateMechanicForm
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
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.genderBox = new System.Windows.Forms.GroupBox();
            this.femaleRadioButton = new System.Windows.Forms.RadioButton();
            this.mentalButton = new System.Windows.Forms.RadioButton();
            this.maleradioButton = new System.Windows.Forms.RadioButton();
            this.confirmPasswordTextBox = new System.Windows.Forms.TextBox();
            this.confirmPasswordLabel = new System.Windows.Forms.Label();
            this.bloodGroupDropDownBox = new System.Windows.Forms.ComboBox();
            this.yearDropDownBox = new System.Windows.Forms.ComboBox();
            this.monthDropDownBox = new System.Windows.Forms.ComboBox();
            this.daysDropDownBox = new System.Windows.Forms.ComboBox();
            this.dateOfBirthLabel = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.passwordTextBox = new System.Windows.Forms.TextBox();
            this.passResetCodeTextBox = new System.Windows.Forms.TextBox();
            this.nameTextBox = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.emailTextBox = new System.Windows.Forms.TextBox();
            this.ratingtextBox1 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.feeperjobtextBox2 = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.genderBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "Available",
            "Unavailable"});
            this.comboBox1.Location = new System.Drawing.Point(573, 265);
            this.comboBox1.MaxDropDownItems = 10;
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(138, 22);
            this.comboBox1.TabIndex = 78;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.button1.Location = new System.Drawing.Point(647, 396);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 69;
            this.button1.Text = "Update";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            this.button1.MouseEnter += new System.EventHandler(this.button1_MouseEnter);
            this.button1.MouseLeave += new System.EventHandler(this.button1_MouseLeave);
            // 
            // genderBox
            // 
            this.genderBox.BackColor = System.Drawing.Color.Transparent;
            this.genderBox.Controls.Add(this.femaleRadioButton);
            this.genderBox.Controls.Add(this.mentalButton);
            this.genderBox.Controls.Add(this.maleradioButton);
            this.genderBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.genderBox.ForeColor = System.Drawing.Color.Black;
            this.genderBox.Location = new System.Drawing.Point(233, 181);
            this.genderBox.Name = "genderBox";
            this.genderBox.Size = new System.Drawing.Size(130, 54);
            this.genderBox.TabIndex = 77;
            this.genderBox.TabStop = false;
            // 
            // femaleRadioButton
            // 
            this.femaleRadioButton.AutoSize = true;
            this.femaleRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.femaleRadioButton.Location = new System.Drawing.Point(63, 9);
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
            this.mentalButton.Location = new System.Drawing.Point(0, 34);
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
            this.maleradioButton.Location = new System.Drawing.Point(0, 9);
            this.maleradioButton.Name = "maleradioButton";
            this.maleradioButton.Size = new System.Drawing.Size(53, 19);
            this.maleradioButton.TabIndex = 28;
            this.maleradioButton.TabStop = true;
            this.maleradioButton.Text = "Male";
            this.maleradioButton.UseVisualStyleBackColor = true;
            // 
            // confirmPasswordTextBox
            // 
            this.confirmPasswordTextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.confirmPasswordTextBox.Location = new System.Drawing.Point(233, 321);
            this.confirmPasswordTextBox.Name = "confirmPasswordTextBox";
            this.confirmPasswordTextBox.PasswordChar = '*';
            this.confirmPasswordTextBox.Size = new System.Drawing.Size(130, 22);
            this.confirmPasswordTextBox.TabIndex = 76;
            // 
            // confirmPasswordLabel
            // 
            this.confirmPasswordLabel.AutoSize = true;
            this.confirmPasswordLabel.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.confirmPasswordLabel.Location = new System.Drawing.Point(40, 324);
            this.confirmPasswordLabel.Name = "confirmPasswordLabel";
            this.confirmPasswordLabel.Size = new System.Drawing.Size(163, 15);
            this.confirmPasswordLabel.TabIndex = 75;
            this.confirmPasswordLabel.Text = "Confirm Password :";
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
            this.bloodGroupDropDownBox.Location = new System.Drawing.Point(573, 227);
            this.bloodGroupDropDownBox.MaxDropDownItems = 10;
            this.bloodGroupDropDownBox.Name = "bloodGroupDropDownBox";
            this.bloodGroupDropDownBox.Size = new System.Drawing.Size(49, 22);
            this.bloodGroupDropDownBox.TabIndex = 74;
            // 
            // yearDropDownBox
            // 
            this.yearDropDownBox.DropDownHeight = 139;
            this.yearDropDownBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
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
            this.yearDropDownBox.Location = new System.Drawing.Point(720, 179);
            this.yearDropDownBox.MaxDropDownItems = 10;
            this.yearDropDownBox.Name = "yearDropDownBox";
            this.yearDropDownBox.Size = new System.Drawing.Size(64, 22);
            this.yearDropDownBox.TabIndex = 73;
            this.yearDropDownBox.Text = "Year";
            // 
            // monthDropDownBox
            // 
            this.monthDropDownBox.DropDownHeight = 139;
            this.monthDropDownBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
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
            this.monthDropDownBox.Location = new System.Drawing.Point(629, 179);
            this.monthDropDownBox.MaxDropDownItems = 10;
            this.monthDropDownBox.Name = "monthDropDownBox";
            this.monthDropDownBox.Size = new System.Drawing.Size(85, 22);
            this.monthDropDownBox.TabIndex = 72;
            this.monthDropDownBox.Text = "Month";
            // 
            // daysDropDownBox
            // 
            this.daysDropDownBox.DropDownHeight = 139;
            this.daysDropDownBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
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
            this.daysDropDownBox.Location = new System.Drawing.Point(573, 179);
            this.daysDropDownBox.MaxDropDownItems = 10;
            this.daysDropDownBox.Name = "daysDropDownBox";
            this.daysDropDownBox.Size = new System.Drawing.Size(50, 22);
            this.daysDropDownBox.TabIndex = 71;
            this.daysDropDownBox.Text = "Day";
            // 
            // dateOfBirthLabel
            // 
            this.dateOfBirthLabel.AutoSize = true;
            this.dateOfBirthLabel.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.dateOfBirthLabel.Location = new System.Drawing.Point(444, 182);
            this.dateOfBirthLabel.Name = "dateOfBirthLabel";
            this.dateOfBirthLabel.Size = new System.Drawing.Size(123, 15);
            this.dateOfBirthLabel.TabIndex = 70;
            this.dateOfBirthLabel.Text = "Date Of Birth :";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Final_Project.Properties.Resources.back;
            this.pictureBox1.Location = new System.Drawing.Point(12, 34);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(37, 31);
            this.pictureBox1.TabIndex = 68;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // passwordTextBox
            // 
            this.passwordTextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.passwordTextBox.Location = new System.Drawing.Point(233, 265);
            this.passwordTextBox.Name = "passwordTextBox";
            this.passwordTextBox.PasswordChar = '*';
            this.passwordTextBox.Size = new System.Drawing.Size(130, 22);
            this.passwordTextBox.TabIndex = 66;
            // 
            // passResetCodeTextBox
            // 
            this.passResetCodeTextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.passResetCodeTextBox.Location = new System.Drawing.Point(233, 385);
            this.passResetCodeTextBox.Name = "passResetCodeTextBox";
            this.passResetCodeTextBox.Size = new System.Drawing.Size(130, 22);
            this.passResetCodeTextBox.TabIndex = 65;
            // 
            // nameTextBox
            // 
            this.nameTextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nameTextBox.Location = new System.Drawing.Point(233, 133);
            this.nameTextBox.Name = "nameTextBox";
            this.nameTextBox.Size = new System.Drawing.Size(130, 22);
            this.nameTextBox.TabIndex = 64;
            this.nameTextBox.TextChanged += new System.EventHandler(this.nameTextBox_TextChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(444, 272);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(68, 15);
            this.label9.TabIndex = 63;
            this.label9.Text = "Status :";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(40, 136);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(55, 15);
            this.label8.TabIndex = 62;
            this.label8.Text = "Name :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(40, 203);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(72, 15);
            this.label7.TabIndex = 61;
            this.label7.Text = "Gender :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(40, 265);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(94, 15);
            this.label6.TabIndex = 60;
            this.label6.Text = "Password :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(40, 388);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(187, 15);
            this.label5.TabIndex = 59;
            this.label5.Text = "Password Reset Code :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(448, 136);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(57, 15);
            this.label4.TabIndex = 58;
            this.label4.Text = "Email :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(444, 230);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(119, 15);
            this.label2.TabIndex = 57;
            this.label2.Text = "Blood Group :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Copperplate Gothic Light", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(277, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(224, 21);
            this.label1.TabIndex = 56;
            this.label1.Text = "Update Information";
            // 
            // emailTextBox
            // 
            this.emailTextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.emailTextBox.Location = new System.Drawing.Point(577, 133);
            this.emailTextBox.Name = "emailTextBox";
            this.emailTextBox.Size = new System.Drawing.Size(138, 22);
            this.emailTextBox.TabIndex = 67;
            // 
            // ratingtextBox1
            // 
            this.ratingtextBox1.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.ratingtextBox1.Location = new System.Drawing.Point(573, 310);
            this.ratingtextBox1.Name = "ratingtextBox1";
            this.ratingtextBox1.Size = new System.Drawing.Size(130, 22);
            this.ratingtextBox1.TabIndex = 82;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F);
            this.label3.Location = new System.Drawing.Point(448, 313);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 15);
            this.label3.TabIndex = 81;
            this.label3.Text = "Rating :";
            // 
            // feeperjobtextBox2
            // 
            this.feeperjobtextBox2.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.feeperjobtextBox2.Location = new System.Drawing.Point(573, 357);
            this.feeperjobtextBox2.Name = "feeperjobtextBox2";
            this.feeperjobtextBox2.Size = new System.Drawing.Size(130, 22);
            this.feeperjobtextBox2.TabIndex = 80;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Copperplate Gothic Light", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(448, 360);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(104, 15);
            this.label10.TabIndex = 79;
            this.label10.Text = "Fee Per Job :";
            // 
            // UpdateMechanicForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ratingtextBox1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.feeperjobtextBox2);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.genderBox);
            this.Controls.Add(this.confirmPasswordTextBox);
            this.Controls.Add(this.confirmPasswordLabel);
            this.Controls.Add(this.bloodGroupDropDownBox);
            this.Controls.Add(this.yearDropDownBox);
            this.Controls.Add(this.monthDropDownBox);
            this.Controls.Add(this.daysDropDownBox);
            this.Controls.Add(this.dateOfBirthLabel);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.passwordTextBox);
            this.Controls.Add(this.passResetCodeTextBox);
            this.Controls.Add(this.nameTextBox);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.emailTextBox);
            this.Name = "UpdateMechanicForm";
            this.Text = "UpdateMechanicForm";
            this.Load += new System.EventHandler(this.UpdateMechanicForm_Load);
            this.genderBox.ResumeLayout(false);
            this.genderBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.GroupBox genderBox;
        private System.Windows.Forms.RadioButton femaleRadioButton;
        private System.Windows.Forms.RadioButton mentalButton;
        private System.Windows.Forms.RadioButton maleradioButton;
        private System.Windows.Forms.TextBox confirmPasswordTextBox;
        private System.Windows.Forms.Label confirmPasswordLabel;
        private System.Windows.Forms.ComboBox bloodGroupDropDownBox;
        private System.Windows.Forms.ComboBox yearDropDownBox;
        private System.Windows.Forms.ComboBox monthDropDownBox;
        private System.Windows.Forms.ComboBox daysDropDownBox;
        private System.Windows.Forms.Label dateOfBirthLabel;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox passwordTextBox;
        private System.Windows.Forms.TextBox passResetCodeTextBox;
        private System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox emailTextBox;
        private System.Windows.Forms.TextBox ratingtextBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox feeperjobtextBox2;
        private System.Windows.Forms.Label label10;
    }
}