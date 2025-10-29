using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.IO;

namespace Workout_Planner
{
    public partial class login : Form
    {
        private string _filePath;
        public login(string filePath)
        {
            _filePath = filePath;
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtPwd.PasswordChar = '*';

        }

        private void btn1_Click(object sender, EventArgs e)
        {

            string userId = txtID.Text;
            string password = txtPwd.Text;


            if (!IsValidEmail(userId))
            {
                MessageBox.Show("Please enter a valid email address.", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (userId == "1234567890" || userId == "dev123@gmail.com" && password == "dev123")
            {
                
                home_page homePage = new home_page();
                homePage.Show();

                
                this.Hide();
            }

            else if (userId == "9311873908" || userId == "dev65721@gmail.com" && password == "dev2003")
            {


              




                Admin_home_page f4 = new Admin_home_page();
                f4.Show();

            }

            else
            {
                
                MessageBox.Show("ID or Password incorrect", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                string defaultFilePath = Application.StartupPath + "\\registration\\registration_data.txt";

                registration registrationForm = new registration(defaultFilePath);
                registrationForm.Show();

               
                this.Hide();
            }

        }

        private void btn2_Click(object sender, EventArgs e)
        {

            Application.Exit();

        }





        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;

            try
            {
                // Define a regular expression for email validation
                string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                return Regex.IsMatch(email, emailPattern);
            }
            catch
            {
                return false;
            }
        }












        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {


        }

        private void pwd_Click(object sender, EventArgs e)
        {

        }

        private void ID_Click(object sender, EventArgs e)
        {

        }

        private void lb1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            string defaultFilePath = Application.StartupPath + "\\registration\\registration_data.txt";
            registration r = new registration(defaultFilePath);
            r.Show();
            this.Hide();

        }
    }
}
