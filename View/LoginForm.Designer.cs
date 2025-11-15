namespace Final_Project
{
    partial class LoginForm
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
            this.welcomeLebel = new System.Windows.Forms.Label();
            this.userIDLabel = new System.Windows.Forms.Label();
            this.userIDTextBox = new System.Windows.Forms.TextBox();
            this.loginbutton = new System.Windows.Forms.Button();
            this.passwordlabel = new System.Windows.Forms.Label();
            this.passwordTextBox = new System.Windows.Forms.TextBox();
            this.contactUsButton = new System.Windows.Forms.Button();
            this.signUpButton = new System.Windows.Forms.Button();
            this.forgotPasswordbutton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // welcomeLebel
            // 
            this.welcomeLebel.AutoSize = true;
            this.welcomeLebel.BackColor = System.Drawing.Color.Transparent;
            this.welcomeLebel.Font = new System.Drawing.Font("Lucida Calligraphy", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.welcomeLebel.ForeColor = System.Drawing.Color.White;
            this.welcomeLebel.Location = new System.Drawing.Point(132, 9);
            this.welcomeLebel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.welcomeLebel.Name = "welcomeLebel";
            this.welcomeLebel.Size = new System.Drawing.Size(523, 52);
            this.welcomeLebel.TabIndex = 0;
            this.welcomeLebel.Text = "Vehicle Service Center";
            // 
            // userIDLabel
            // 
            this.userIDLabel.AutoSize = true;
            this.userIDLabel.BackColor = System.Drawing.Color.Transparent;
            this.userIDLabel.Font = new System.Drawing.Font("Century Schoolbook", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.userIDLabel.ForeColor = System.Drawing.Color.Lime;
            this.userIDLabel.Location = new System.Drawing.Point(255, 158);
            this.userIDLabel.Name = "userIDLabel";
            this.userIDLabel.Size = new System.Drawing.Size(72, 19);
            this.userIDLabel.TabIndex = 1;
            this.userIDLabel.Text = "User ID";
            // 
            // userIDTextBox
            // 
            this.userIDTextBox.BackColor = System.Drawing.Color.LightGray;
            this.userIDTextBox.Location = new System.Drawing.Point(355, 158);
            this.userIDTextBox.MaxLength = 4;
            this.userIDTextBox.Name = "userIDTextBox";
            this.userIDTextBox.Size = new System.Drawing.Size(132, 21);
            this.userIDTextBox.TabIndex = 3;
            this.userIDTextBox.TextChanged += new System.EventHandler(this.userIDTextBox_TextChanged);
            // 
            // loginbutton
            // 
            this.loginbutton.BackColor = System.Drawing.Color.LightGray;
            this.loginbutton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.loginbutton.Font = new System.Drawing.Font("Perpetua Titling MT", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loginbutton.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.loginbutton.Location = new System.Drawing.Point(486, 249);
            this.loginbutton.Name = "loginbutton";
            this.loginbutton.Size = new System.Drawing.Size(63, 31);
            this.loginbutton.TabIndex = 6;
            this.loginbutton.Text = "Login";
            this.loginbutton.UseVisualStyleBackColor = false;
            this.loginbutton.Click += new System.EventHandler(this.loginbutton_Click);
            this.loginbutton.MouseEnter += new System.EventHandler(this.Loginbutton_MouseEnter);
            this.loginbutton.MouseLeave += new System.EventHandler(this.Loginbutton_MouseLeave);
            // 
            // passwordlabel
            // 
            this.passwordlabel.AutoSize = true;
            this.passwordlabel.BackColor = System.Drawing.Color.Transparent;
            this.passwordlabel.Font = new System.Drawing.Font("Century Schoolbook", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.passwordlabel.ForeColor = System.Drawing.Color.Lime;
            this.passwordlabel.Location = new System.Drawing.Point(255, 200);
            this.passwordlabel.Name = "passwordlabel";
            this.passwordlabel.Size = new System.Drawing.Size(90, 19);
            this.passwordlabel.TabIndex = 8;
            this.passwordlabel.Text = "Password";
            // 
            // passwordTextBox
            // 
            this.passwordTextBox.BackColor = System.Drawing.Color.LightGray;
            this.passwordTextBox.Location = new System.Drawing.Point(355, 198);
            this.passwordTextBox.Name = "passwordTextBox";
            this.passwordTextBox.PasswordChar = '*';
            this.passwordTextBox.Size = new System.Drawing.Size(132, 21);
            this.passwordTextBox.TabIndex = 9;
            // 
            // contactUsButton
            // 
            this.contactUsButton.BackColor = System.Drawing.Color.LightGray;
            this.contactUsButton.Font = new System.Drawing.Font("Sitka Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.contactUsButton.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.contactUsButton.Location = new System.Drawing.Point(187, 348);
            this.contactUsButton.Name = "contactUsButton";
            this.contactUsButton.Size = new System.Drawing.Size(83, 31);
            this.contactUsButton.TabIndex = 10;
            this.contactUsButton.Text = "Contact Us";
            this.contactUsButton.UseVisualStyleBackColor = false;
            this.contactUsButton.Click += new System.EventHandler(this.contactUsButton_Click);
            this.contactUsButton.MouseEnter += new System.EventHandler(this.ContactUsButton_MouseEnter);
            this.contactUsButton.MouseLeave += new System.EventHandler(this.ContactUsButton_MouseLeave);
            // 
            // signUpButton
            // 
            this.signUpButton.BackColor = System.Drawing.Color.LightGray;
            this.signUpButton.Font = new System.Drawing.Font("Sitka Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.signUpButton.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.signUpButton.Location = new System.Drawing.Point(535, 348);
            this.signUpButton.Name = "signUpButton";
            this.signUpButton.Size = new System.Drawing.Size(63, 31);
            this.signUpButton.TabIndex = 11;
            this.signUpButton.Text = "SignUp";
            this.signUpButton.UseVisualStyleBackColor = false;
            this.signUpButton.Click += new System.EventHandler(this.signUpButton_Click);
            this.signUpButton.MouseEnter += new System.EventHandler(this.SignUpButton_MouseEnter);
            this.signUpButton.MouseLeave += new System.EventHandler(this.SignUpButton_MouseLeave);
            // 
            // forgotPasswordbutton
            // 
            this.forgotPasswordbutton.BackColor = System.Drawing.Color.LightGray;
            this.forgotPasswordbutton.Font = new System.Drawing.Font("Sitka Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.forgotPasswordbutton.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.forgotPasswordbutton.Location = new System.Drawing.Point(335, 348);
            this.forgotPasswordbutton.Name = "forgotPasswordbutton";
            this.forgotPasswordbutton.Size = new System.Drawing.Size(124, 31);
            this.forgotPasswordbutton.TabIndex = 12;
            this.forgotPasswordbutton.Text = "Forgot Password";
            this.forgotPasswordbutton.UseVisualStyleBackColor = false;
            this.forgotPasswordbutton.Click += new System.EventHandler(this.forgotPasswordbutton_Click);
            this.forgotPasswordbutton.MouseEnter += new System.EventHandler(this.ForgotPasswordbutton_MouseEnter);
            this.forgotPasswordbutton.MouseLeave += new System.EventHandler(this.ForgotPasswordbutton_MouseLeave);
            // 
            // LoginForm
            // 
            this.AcceptButton = this.loginbutton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Final_Project.Properties.Resources.download;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(799, 449);
            this.Controls.Add(this.forgotPasswordbutton);
            this.Controls.Add(this.signUpButton);
            this.Controls.Add(this.contactUsButton);
            this.Controls.Add(this.passwordTextBox);
            this.Controls.Add(this.passwordlabel);
            this.Controls.Add(this.loginbutton);
            this.Controls.Add(this.userIDTextBox);
            this.Controls.Add(this.userIDLabel);
            this.Controls.Add(this.welcomeLebel);
            this.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "LoginForm";
            this.Text = "Login";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.LoginForm_FormClosed);
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label welcomeLebel;
        private System.Windows.Forms.Label userIDLabel;
        private System.Windows.Forms.TextBox userIDTextBox;
        private System.Windows.Forms.Button loginbutton;
        private System.Windows.Forms.Label passwordlabel;
        private System.Windows.Forms.TextBox passwordTextBox;
        private System.Windows.Forms.Button contactUsButton;
        private System.Windows.Forms.Button signUpButton;
        private System.Windows.Forms.Button forgotPasswordbutton;
        
    }
}