using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using BCrypt.Net;
using Final_Project.Model;

namespace Final_Project.View
{
    public partial class ForgetPassword2Form : Form
    {
        string userID;
        string pass;
        SqlDbDataAccess sda = new SqlDbDataAccess();
        public ForgetPassword2Form(string userID)
        {
            InitializeComponent();
            this.userID = userID;
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(!string.IsNullOrWhiteSpace(userIDBox.Text) && !string.IsNullOrWhiteSpace(textBox1.Text))
            {
                if (userIDBox.Text == textBox1.Text)
                {
                    if (Regex.IsMatch(userIDBox.Text, @"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{6,}$"))
                    {
                        pass = BCrypt.Net.BCrypt.HashPassword(userIDBox.Text);
                        SqlCommand cmdUser = sda.GetQuery("UPDATE [User] SET Password = @Password WHERE UserID = @UserID");                        
                        cmdUser.Parameters.AddWithValue("@Password", pass);                        
                        cmdUser.Parameters.AddWithValue("@UserID", userID);
                        cmdUser.Connection.Open();

                        int rowsAffected = cmdUser.ExecuteNonQuery();
                        cmdUser.Connection.Close();
                        this.Hide();
                        LoginForm kk = new LoginForm();
                        kk.Show();
                        
                        if (rowsAffected > 0)
                            MessageBox.Show("Password updated successfully!");
                        else
                            MessageBox.Show("Update failed. UserID may be incorrect.");
                    }
                    else
                        MessageBox.Show("Password must have at least one letter, one number, and 6+ characters.");
                }
                else
                    MessageBox.Show("Kire Bhai\nKana naki\nPassword Doesn't Match");
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            ForgetPasswordForm ff = new ForgetPasswordForm();
            ff.Show();
        }
    }
}
