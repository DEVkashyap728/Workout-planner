using System;
using System.IO;
using System.Windows.Forms;

namespace Workout_Planner
{
    public partial class Admin_regisData : Form
    {
        private string _filePath;

        
        public Admin_regisData(string filePath)
        {
            InitializeComponent();
            _filePath = filePath;
        }

       
        private void Form3_Load(object sender, EventArgs e)
        {
            if (File.Exists(_filePath))
            {
                
                string fileContent = File.ReadAllText(_filePath);

                
                richTextBox1.Text = fileContent; 
            }
            else
            {
                MessageBox.Show("File not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn5_Click(object sender, EventArgs e)
        {
            Admin_home_page ad = new Admin_home_page();
            ad.Show();
            this.Hide();

        }
    }
}
