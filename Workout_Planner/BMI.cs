using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Workout_Planner
{
    public partial class BMI : Form
    {
        public BMI()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {

        }

        private void btn2_Click(object sender, EventArgs e)
        {

            home_page hp = new home_page();
            hp.Show();
            this.Hide();

        }

        private void btn1_Click(object sender, EventArgs e)
        {

      try
    {
        // Check if textboxes are empty
        if (string.IsNullOrWhiteSpace(btnW.Text) || string.IsNullOrWhiteSpace(btnH.Text))
        {
            MessageBox.Show("Please enter both weight and height.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Parse weight and height
        double weight = Convert.ToDouble(btnW.Text); // Weight in kilograms
        double height = Convert.ToDouble(btnH.Text); // Height in meters

        // Validate inputs
        if (weight <= 0 || height <= 0)
        {
            MessageBox.Show("Weight and Height must be positive values.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // Calculate BMI
        double bmi = weight / (height * height);

        // Determine BMI category
        string category;
        if (bmi < 18.5)
        {
            category = "Underweight";
        }
        else if (bmi < 24.9)
        {
            category = "Normal weight";
        }
        else if (bmi < 29.9)
        {
            category = "Overweight";
        }
        else
        {
            category = "Obesity";
        }

        // Display the BMI value and category
      MessageBox.Show(string.Format("Your BMI is: {0:F2}\nCategory: {1}", bmi, category), 
                        "BMI Result", 
                        MessageBoxButtons.OK, 
                        MessageBoxIcon.Information);
    }
    catch (FormatException)
    {
        // Handle invalid numeric inputs
        MessageBox.Show("Please enter valid numeric values for weight and height.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
    catch (Exception ex)
    {
        // Handle unexpected errors
        MessageBox.Show(string.Format("An error occurred: {0}", ex.Message),
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
    }

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbl3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbl2_Click(object sender, EventArgs e)
        {

        }

        private void lbl1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lb2_Click(object sender, EventArgs e)
        {

        }
    }
}
