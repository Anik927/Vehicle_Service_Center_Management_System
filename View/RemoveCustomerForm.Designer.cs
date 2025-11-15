namespace Final_Project.View
{
    partial class RemoveCustomerForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.button1 = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.DOBlabel = new System.Windows.Forms.Label();
            this.emailLabel = new System.Windows.Forms.Label();
            this.nameLabel = new System.Windows.Forms.Label();
            this.genderLabel = new System.Windows.Forms.Label();
            this.passwordLabel = new System.Windows.Forms.Label();
            this.passwordResetCodeLabel = new System.Windows.Forms.Label();
            this.bloodGroupLabel = new System.Windows.Forms.Label();
            this.phoneNumberLabel = new System.Windows.Forms.Label();
            this.customerIDLabel = new System.Windows.Forms.Label();
            this.userIDLabel = new System.Windows.Forms.Label();
            this.userIDTextBox = new System.Windows.Forms.TextBox();
            this.CusIDTextBox = new System.Windows.Forms.TextBox();
            this.nameTextBox = new System.Windows.Forms.TextBox();
            this.genderTextBox = new System.Windows.Forms.TextBox();
            this.passTextBox = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.passRCTextBox = new System.Windows.Forms.TextBox();
            this.emailTextBox = new System.Windows.Forms.TextBox();
            this.DOBTextBox = new System.Windows.Forms.TextBox();
            this.bloodGrpTextBox = new System.Windows.Forms.TextBox();
            this.phoneNumberTextBox = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Copperplate Gothic Light", 9F);
            this.button1.Location = new System.Drawing.Point(689, 189);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 39;
            this.button1.Text = "Remove";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            this.button1.MouseEnter += new System.EventHandler(this.button1_MouseEnter);
            this.button1.MouseLeave += new System.EventHandler(this.button1_MouseLeave);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Copperplate Gothic Light", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(227, 11);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(327, 21);
            this.label8.TabIndex = 31;
            this.label8.Text = "Choose Customer To Remove";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Copperplate Gothic Light", 8.25F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dataGridView1.Location = new System.Drawing.Point(20, 218);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(759, 225);
            this.dataGridView1.TabIndex = 22;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // DOBlabel
            // 
            this.DOBlabel.AutoSize = true;
            this.DOBlabel.Font = new System.Drawing.Font("Copperplate Gothic Light", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DOBlabel.Location = new System.Drawing.Point(397, 108);
            this.DOBlabel.Name = "DOBlabel";
            this.DOBlabel.Size = new System.Drawing.Size(112, 14);
            this.DOBlabel.TabIndex = 49;
            this.DOBlabel.Text = "Date of Birth : ";
            // 
            // emailLabel
            // 
            this.emailLabel.AutoSize = true;
            this.emailLabel.Font = new System.Drawing.Font("Copperplate Gothic Light", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.emailLabel.Location = new System.Drawing.Point(397, 82);
            this.emailLabel.Name = "emailLabel";
            this.emailLabel.Size = new System.Drawing.Size(54, 14);
            this.emailLabel.TabIndex = 48;
            this.emailLabel.Text = "Email : ";
            // 
            // nameLabel
            // 
            this.nameLabel.AutoSize = true;
            this.nameLabel.Font = new System.Drawing.Font("Copperplate Gothic Light", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nameLabel.Location = new System.Drawing.Point(80, 114);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(51, 14);
            this.nameLabel.TabIndex = 47;
            this.nameLabel.Text = "Name: ";
            // 
            // genderLabel
            // 
            this.genderLabel.AutoSize = true;
            this.genderLabel.Font = new System.Drawing.Font("Copperplate Gothic Light", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.genderLabel.Location = new System.Drawing.Point(80, 143);
            this.genderLabel.Name = "genderLabel";
            this.genderLabel.Size = new System.Drawing.Size(70, 14);
            this.genderLabel.TabIndex = 46;
            this.genderLabel.Text = "Gender : ";
            // 
            // passwordLabel
            // 
            this.passwordLabel.AutoSize = true;
            this.passwordLabel.Font = new System.Drawing.Font("Copperplate Gothic Light", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.passwordLabel.Location = new System.Drawing.Point(80, 172);
            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.Size = new System.Drawing.Size(89, 14);
            this.passwordLabel.TabIndex = 45;
            this.passwordLabel.Text = "Password : ";
            // 
            // passwordResetCodeLabel
            // 
            this.passwordResetCodeLabel.AutoSize = true;
            this.passwordResetCodeLabel.Font = new System.Drawing.Font("Copperplate Gothic Light", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.passwordResetCodeLabel.Location = new System.Drawing.Point(397, 53);
            this.passwordResetCodeLabel.Name = "passwordResetCodeLabel";
            this.passwordResetCodeLabel.Size = new System.Drawing.Size(166, 14);
            this.passwordResetCodeLabel.TabIndex = 44;
            this.passwordResetCodeLabel.Text = "Password Rest Code : ";
            // 
            // bloodGroupLabel
            // 
            this.bloodGroupLabel.AutoSize = true;
            this.bloodGroupLabel.Font = new System.Drawing.Font("Copperplate Gothic Light", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bloodGroupLabel.Location = new System.Drawing.Point(397, 136);
            this.bloodGroupLabel.Name = "bloodGroupLabel";
            this.bloodGroupLabel.Size = new System.Drawing.Size(112, 14);
            this.bloodGroupLabel.TabIndex = 43;
            this.bloodGroupLabel.Text = "Blood Group : ";
            // 
            // phoneNumberLabel
            // 
            this.phoneNumberLabel.AutoSize = true;
            this.phoneNumberLabel.Font = new System.Drawing.Font("Copperplate Gothic Light", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.phoneNumberLabel.Location = new System.Drawing.Point(397, 166);
            this.phoneNumberLabel.Name = "phoneNumberLabel";
            this.phoneNumberLabel.Size = new System.Drawing.Size(119, 14);
            this.phoneNumberLabel.TabIndex = 42;
            this.phoneNumberLabel.Text = "Phone Number : ";
            // 
            // customerIDLabel
            // 
            this.customerIDLabel.AutoSize = true;
            this.customerIDLabel.Font = new System.Drawing.Font("Copperplate Gothic Light", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customerIDLabel.Location = new System.Drawing.Point(80, 85);
            this.customerIDLabel.Name = "customerIDLabel";
            this.customerIDLabel.Size = new System.Drawing.Size(106, 14);
            this.customerIDLabel.TabIndex = 41;
            this.customerIDLabel.Text = "Customer ID : ";
            // 
            // userIDLabel
            // 
            this.userIDLabel.AutoSize = true;
            this.userIDLabel.Font = new System.Drawing.Font("Copperplate Gothic Light", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.userIDLabel.Location = new System.Drawing.Point(80, 56);
            this.userIDLabel.Name = "userIDLabel";
            this.userIDLabel.Size = new System.Drawing.Size(69, 14);
            this.userIDLabel.TabIndex = 40;
            this.userIDLabel.Text = "User ID : ";
            // 
            // userIDTextBox
            // 
            this.userIDTextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 9.75F);
            this.userIDTextBox.Location = new System.Drawing.Point(185, 52);
            this.userIDTextBox.Name = "userIDTextBox";
            this.userIDTextBox.ReadOnly = true;
            this.userIDTextBox.Size = new System.Drawing.Size(143, 22);
            this.userIDTextBox.TabIndex = 50;
            // 
            // CusIDTextBox
            // 
            this.CusIDTextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 9.75F);
            this.CusIDTextBox.Location = new System.Drawing.Point(185, 80);
            this.CusIDTextBox.Name = "CusIDTextBox";
            this.CusIDTextBox.ReadOnly = true;
            this.CusIDTextBox.Size = new System.Drawing.Size(143, 22);
            this.CusIDTextBox.TabIndex = 51;
            // 
            // nameTextBox
            // 
            this.nameTextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 9.75F);
            this.nameTextBox.Location = new System.Drawing.Point(185, 108);
            this.nameTextBox.Name = "nameTextBox";
            this.nameTextBox.ReadOnly = true;
            this.nameTextBox.Size = new System.Drawing.Size(143, 22);
            this.nameTextBox.TabIndex = 52;
            // 
            // genderTextBox
            // 
            this.genderTextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 9.75F);
            this.genderTextBox.Location = new System.Drawing.Point(185, 136);
            this.genderTextBox.Name = "genderTextBox";
            this.genderTextBox.ReadOnly = true;
            this.genderTextBox.Size = new System.Drawing.Size(143, 22);
            this.genderTextBox.TabIndex = 53;
            // 
            // passTextBox
            // 
            this.passTextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 9.75F);
            this.passTextBox.Location = new System.Drawing.Point(185, 167);
            this.passTextBox.Name = "passTextBox";
            this.passTextBox.ReadOnly = true;
            this.passTextBox.Size = new System.Drawing.Size(143, 22);
            this.passTextBox.TabIndex = 54;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Final_Project.Properties.Resources.back;
            this.pictureBox1.Location = new System.Drawing.Point(21, 14);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(30, 27);
            this.pictureBox1.TabIndex = 23;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // passRCTextBox
            // 
            this.passRCTextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 9.75F);
            this.passRCTextBox.Location = new System.Drawing.Point(569, 48);
            this.passRCTextBox.Name = "passRCTextBox";
            this.passRCTextBox.ReadOnly = true;
            this.passRCTextBox.Size = new System.Drawing.Size(140, 22);
            this.passRCTextBox.TabIndex = 55;
            // 
            // emailTextBox
            // 
            this.emailTextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 9.75F);
            this.emailTextBox.Location = new System.Drawing.Point(569, 79);
            this.emailTextBox.Name = "emailTextBox";
            this.emailTextBox.ReadOnly = true;
            this.emailTextBox.Size = new System.Drawing.Size(140, 22);
            this.emailTextBox.TabIndex = 56;
            // 
            // DOBTextBox
            // 
            this.DOBTextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 9.75F);
            this.DOBTextBox.Location = new System.Drawing.Point(569, 105);
            this.DOBTextBox.Name = "DOBTextBox";
            this.DOBTextBox.ReadOnly = true;
            this.DOBTextBox.Size = new System.Drawing.Size(140, 22);
            this.DOBTextBox.TabIndex = 57;
            // 
            // bloodGrpTextBox
            // 
            this.bloodGrpTextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 9.75F);
            this.bloodGrpTextBox.Location = new System.Drawing.Point(569, 133);
            this.bloodGrpTextBox.Name = "bloodGrpTextBox";
            this.bloodGrpTextBox.ReadOnly = true;
            this.bloodGrpTextBox.Size = new System.Drawing.Size(140, 22);
            this.bloodGrpTextBox.TabIndex = 58;
            // 
            // phoneNumberTextBox
            // 
            this.phoneNumberTextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 9.75F);
            this.phoneNumberTextBox.Location = new System.Drawing.Point(569, 161);
            this.phoneNumberTextBox.Name = "phoneNumberTextBox";
            this.phoneNumberTextBox.ReadOnly = true;
            this.phoneNumberTextBox.Size = new System.Drawing.Size(140, 22);
            this.phoneNumberTextBox.TabIndex = 59;
            // 
            // RemoveCustomerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.phoneNumberTextBox);
            this.Controls.Add(this.bloodGrpTextBox);
            this.Controls.Add(this.DOBTextBox);
            this.Controls.Add(this.emailTextBox);
            this.Controls.Add(this.passRCTextBox);
            this.Controls.Add(this.passTextBox);
            this.Controls.Add(this.genderTextBox);
            this.Controls.Add(this.nameTextBox);
            this.Controls.Add(this.CusIDTextBox);
            this.Controls.Add(this.userIDTextBox);
            this.Controls.Add(this.DOBlabel);
            this.Controls.Add(this.emailLabel);
            this.Controls.Add(this.nameLabel);
            this.Controls.Add(this.genderLabel);
            this.Controls.Add(this.passwordLabel);
            this.Controls.Add(this.passwordResetCodeLabel);
            this.Controls.Add(this.bloodGroupLabel);
            this.Controls.Add(this.phoneNumberLabel);
            this.Controls.Add(this.customerIDLabel);
            this.Controls.Add(this.userIDLabel);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "RemoveCustomerForm";
            this.Text = "RemoveCustomerForm";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.RemoveCustomerForm_FormClosed);
            this.Load += new System.EventHandler(this.RemoveCustomerForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label DOBlabel;
        private System.Windows.Forms.Label emailLabel;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.Label genderLabel;
        private System.Windows.Forms.Label passwordLabel;
        private System.Windows.Forms.Label passwordResetCodeLabel;
        private System.Windows.Forms.Label bloodGroupLabel;
        private System.Windows.Forms.Label phoneNumberLabel;
        private System.Windows.Forms.Label customerIDLabel;
        private System.Windows.Forms.Label userIDLabel;
        private System.Windows.Forms.TextBox userIDTextBox;
        private System.Windows.Forms.TextBox CusIDTextBox;
        private System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.TextBox genderTextBox;
        private System.Windows.Forms.TextBox passTextBox;
        private System.Windows.Forms.TextBox passRCTextBox;
        private System.Windows.Forms.TextBox emailTextBox;
        private System.Windows.Forms.TextBox DOBTextBox;
        private System.Windows.Forms.TextBox bloodGrpTextBox;
        private System.Windows.Forms.TextBox phoneNumberTextBox;
    }
}