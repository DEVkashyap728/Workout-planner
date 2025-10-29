using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;


namespace Workout_Planner
{
    public partial class Admin_feedback : Form
    {
        public Admin_feedback()
        {
            InitializeComponent();
            LoadFeedbackData();
        }


                private void LoadFeedbackData()
        {
            string filePath = Application.StartupPath + "\\feedback.csv";

            try
            {
                if (File.Exists(filePath))
                {
                    string[] feedbackEntries = File.ReadAllLines(filePath);
                    if (feedbackEntries.Length > 0)
                    {
                        // Display all feedbacks in a TextBox or ListBox
                        // Here we use a ListBox to display each feedback entry
                        foreach (var feedback in feedbackEntries)
                        {
                            listBoxFeedback.Items.Add(feedback);
                        }
                    }
                    else
                    {
                        MessageBox.Show("No feedback available.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading feedback: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }







        private void listBoxFeedback_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Admin_home_page ad = new Admin_home_page();
            ad.Show();
            
        }
    }
}
