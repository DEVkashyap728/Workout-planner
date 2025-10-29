using System;
using System.IO;
using System.Windows.Forms;

namespace Workout_Planner
{
    public partial class Admin_home_page : Form
    {
        public Admin_home_page()
        {
            InitializeComponent();
        }

        private void btn_data_Click(object sender, EventArgs e)
        {
            // Define the file path
            string filePath = Application.StartupPath + "\\registration\\registration_data.txt";

            // Check if the file exists
            if (File.Exists(filePath))
            {
                // Pass the file content to Form3
                Admin_regisData form3 = new Admin_regisData(filePath); // Pass the file path to Form3
                form3.Show();
                this.Hide();
            }
            else
            {
                // Show an error message if the file doesn't exist
                MessageBox.Show("No file found to display!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            regisData f = new regisData();
            f.Show();
            this.Hide();

        }

        private void Admin_home_page_Load(object sender, EventArgs e)
        {

        }

        private void btnShowFeedback_Click(object sender, EventArgs e)
        {
            Admin_feedback f = new Admin_feedback();
            f.Show();
        }
    }
}
