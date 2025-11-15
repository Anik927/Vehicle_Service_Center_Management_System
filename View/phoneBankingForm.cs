using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Final_Project.Controller;
using Final_Project.Model;

namespace Final_Project.View
{
    internal partial class phoneBankingForm : Form
    {
        Appointment a = new Appointment();
        dynamic userType;
        AppointmentController aa = new AppointmentController();
        string otp;
        Customer ll = null;

        public phoneBankingForm(Appointment a, dynamic userType)
        {
            InitializeComponent();
            this.a = a;
            this.userType = userType;
            CustomerController kl = new CustomerController();
            ll = kl.GetCustomerByCustomerID(a.CustomerID);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void phoneBankingForm_Load(object sender, EventArgs e)
        {
            textBox2.Enabled = false;
            textBox1.Enabled = false;
            textBox1.Text = ll.Email;
        }

        private void button1_Click(object sender, EventArgs e)
        {
                        
                if (textBox2.Enabled == false)
                {
                    textBox2.Enabled = true;

                    
                    Console.WriteLine(ll.Email);

                    string fromEmail = "mirzaanik9272@gmail.com";
                    string toEmail = ll.Email;
                    otp = new Random().Next(100000, 999999).ToString();

                    MailMessage mail = new MailMessage(fromEmail, toEmail);
                    mail.Subject = "Your OTP Code";
                    mail.Body = "Your OTP is: " + otp;

                    SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                    smtp.Credentials = new NetworkCredential(fromEmail, "ysjp lvas ugxm idns");
                    smtp.EnableSsl = true;

                    smtp.Send(mail);

                    MessageBox.Show("OTP has been sent to your email...");

                }
                else if(textBox2.Enabled == true )
                {
                    if (textBox2.Text == otp.ToString())
                    {
                        a.PaymentDetails = "Phone Banking";
                        aa.AddAppointment(a);
                        MessageBox.Show("Appointment Booked Succesfully");
                        if (userType is Customer customer)
                        {
                            this.Hide();
                            CustomerDashBoardForm ll = new CustomerDashBoardForm(customer);
                            ll.Show();
                        }
                        else if (userType is Receptionist receptionist)
                        {
                            this.Hide();
                            ReceptionistDashBoardForm ll = new ReceptionistDashBoardForm(receptionist);
                            ll.Show();
                        }
                    }
                     else
                         MessageBox.Show("Invalid OTP");

            }
            

            

        }

        private void passwordLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
