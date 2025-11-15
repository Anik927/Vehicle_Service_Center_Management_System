using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Final_Project.Controller;
using Final_Project.Model;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Net;
using System.Net.Mail;

namespace Final_Project.View
{
    internal partial class CardBankingForm : Form
    {
        Appointment a = new Appointment();
        dynamic userType;
        AppointmentController aa = new AppointmentController();

        public CardBankingForm(Appointment a, dynamic userType)
        {
            InitializeComponent();
            this.a = a;
            this.userType = userType;
        }

        private void CardBankingForm_Load(object sender, EventArgs e)
        {
            textBox2.Enabled = false;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if((Regex.IsMatch(cardNumberTextBox.Text, @"^\d{13,19}$") && Regex.IsMatch(expiryTextBox.Text, @"^(0[1-9]|1[0-2])\/\d{2}$") 
                &&Regex.IsMatch(cvvTextBox.Text, @"^\d{3,4}$")))
            {
                if (textBox2.Enabled == false)
                { 
                    textBox2.Enabled = true;

                    CustomerController kl = new CustomerController();
                    Customer ll = kl.GetCustomerByCustomerID(a.CustomerID);
                    Console.WriteLine(ll.Email);

                    string fromEmail = "mirzaanik9272@gmail.com";
                    string toEmail = ll.Email;
                    string otp = new Random().Next(100000, 999999).ToString();

                    MailMessage mail = new MailMessage(fromEmail, toEmail);
                    mail.Subject = "Your OTP Code";
                    mail.Body = "Your OTP is: " + otp;

                    SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                    smtp.Credentials = new NetworkCredential(fromEmail, "ysjp lvas ugxm idns");
                    smtp.EnableSsl = true;

                    smtp.Send(mail);
                }

                else if (textBox2.Enabled == true && textBox2.Text == "1111")
                {
                    a.PaymentDetails = "Card Banking";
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

                    else if (userType is Admin admin)
                    {
                        this.Hide();
                        AdminAddRemovePowerForm ll = new AdminAddRemovePowerForm(admin);
                        ll.Show();
                    }

                }
            }
        }
    }
}
