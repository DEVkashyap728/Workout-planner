using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Workout_Planner
{
    public partial class registration : Form
    {
        private string _filePath;

       
        public registration(string filePath)
        {
            InitializeComponent();
            _filePath = filePath;
            txtpwd.PasswordChar = '*';
        }

       
        private void Form2_Load(object sender, EventArgs e)
        {
            
        }

        
        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        
        private void btn1_Click(object sender, EventArgs e)
        {
            string email = txtE.Text;
            string phoneNumber = txtP.Text;
            string password = txtpwd.Text;
            string name = txtN.Text;

            
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(phoneNumber) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please fill all details.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            if (!IsValidEmail(email))
            {
                MessageBox.Show("Please enter a valid email address.", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            if (!IsValidPhoneNumber(phoneNumber))
            {
                MessageBox.Show("Please enter a valid phone number (10 digits).", "Invalid Phone Number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            if (email == "dev123@gmail.com" || phoneNumber == "123456789" || password == "dev123")
            {
                MessageBox.Show("Email or Phone Number already taken", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }







            string directoryPath = Application.StartupPath + "\\registration\\";
            Directory.CreateDirectory(directoryPath);

            string filePath = directoryPath + "registration_data.txt";

            using (StreamWriter sw = new StreamWriter(filePath, append: true))  // 'true' means append to the file
            {
                sw.WriteLine(txt_name.Text + ": " + txtN.Text);
                sw.WriteLine(lblLn.Text + ": " + textLn.Text);
                sw.WriteLine(ID.Text + ": " + txtE.Text);
                sw.WriteLine(txt_id.Text + ": " + txtP.Text);

                sw.WriteLine("--------------------------");  // Separator for multiple entries
            }
















            // Proceed to login form after successful registration
            string defaultFilePath = Application.StartupPath + "\\registration\\registration_data.txt";
            login l = new login(defaultFilePath);
            l.Show();
            this.Hide();
        
        
        }

        // Button click event to go back to the login form
        private void btn_back_Click(object sender, EventArgs e)
        {
            string defaultFilePath = Application.StartupPath + "\\registration\\registration_data.txt";
            login l = new login(defaultFilePath);
            l.Show();
            this.Hide();
        }

        // Utility function to validate email
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, emailPattern);
        }

        // Utility function to validate phone number
        private bool IsValidPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber)) return false;
            string phonePattern = @"^\d{10}$";
            return Regex.IsMatch(phoneNumber, phonePattern);
        }










       
  









    }
}
