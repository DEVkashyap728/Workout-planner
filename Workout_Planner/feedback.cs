// Form2.cs
using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Workout_Planner
{
    public partial class feedback : Form
    {
        public feedback()
        {
            InitializeComponent();
            LoadFeedbackData();
        }

        private void btnsub_Click(object sender, EventArgs e)
        {
            string feedback = textFB.Text.Trim();

            if (string.IsNullOrEmpty(feedback))
            {
                MessageBox.Show("Please enter feedback before submitting.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SaveFeedbackData(feedback);
            MessageBox.Show("Feedback submitted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            textFB.Clear(); // Clear the TextBox after submitting
        }

        private void btnB_Click(object sender, EventArgs e)
        {
            home_page h = new home_page();
            h.Show();
            
        }

        private void textFB_TextChanged(object sender, EventArgs e)
        {
            // Event left empty as it is not needed for functionality
        }

        // Save feedback to feedback.csv
        private void SaveFeedbackData(string feedback)
        {
            string filePath = Application.StartupPath + "\\feedback.csv";

            try
            {
                // Append feedback to the file
                using (StreamWriter sw = new StreamWriter(filePath, append: true))
                {
                    sw.WriteLine(feedback);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving feedback: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Load the last feedback entry from feedback.csv
        private void LoadFeedbackData()
        {
            string filePath = Application.StartupPath + "\\feedback.csv";

            try
            {
                if (File.Exists(filePath))
                {
                    // Read all lines and load the last one (if available)
                    string[] feedbackEntries = File.ReadAllLines(filePath);
                    if (feedbackEntries.Length > 0)
                    {
                        textFB.Text = feedbackEntries.Last(); // Show the last feedback entry
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading feedback: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
