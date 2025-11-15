using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Final_Project.Model;

namespace Final_Project.View
{
    public partial class ForgetPasswordForm : Form
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();
        public ForgetPasswordForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(userIDBox.Text) && !string.IsNullOrWhiteSpace(textBox1.Text)) 
            {
                string id = userIDBox.Text; 
                
                SqlCommand cmd = sda.GetQuery("SELECT PasswordResetCode FROM [User] WHERE UserID = @UserID");
                cmd.Parameters.AddWithValue("@UserID", id);
                cmd.Connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                string storedCode = null;
                if (reader.Read())
                {
                    storedCode = reader["PasswordResetCode"].ToString();
                }
                
                reader.Close();
                cmd.Connection.Close();

                if (storedCode == null)
                {
                    MessageBox.Show("User not found.");
                    return;
                }
                
                string inputCode = textBox1.Text.Trim();

                if (storedCode == inputCode)
                {
                    MessageBox.Show("Password reset code matched!."); 
                    this.Hide();
                    ForgetPassword2Form ff = new ForgetPassword2Form(userIDBox.Text);
                    ff.Show();
                }
                else
                {
                    MessageBox.Show("Incorrect reset code.");
                }
            }

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginForm jj = new LoginForm();
            jj.Show();
        }
    }
}
