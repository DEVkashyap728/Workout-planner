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
    public partial class home_page : Form
    {
        public home_page()
        {
            InitializeComponent();
        }

        private void toolStripContainer1_TopToolStripPanel_Click(object sender, EventArgs e)
        {

        }

        private void lb1_Click(object sender, EventArgs e)
        {

        }

        private void about_Click(object sender, EventArgs e)
        {

        }

        private void btn2_Click(object sender, EventArgs e)
        {
            BMI bmi = new BMI();
            bmi.Show();
            this.Hide();


        }

        private void btn3_Click(object sender, EventArgs e)
        {

            exercise_list el = new exercise_list();
            el.Show();
            this.Hide();

        }

        private void btn4_Click(object sender, EventArgs e)
        {
            string defaultFilePath = Application.StartupPath + "\\registration\\registration_data.txt";

            login l = new login(defaultFilePath);
            l.Show();
            this.Hide();

        }

        private void btn1_Click(object sender, EventArgs e)
        {

            home_page hp = new home_page();
            hp.Show();
            this.Hide();


        }

        private void lbl1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void home_page_Load(object sender, EventArgs e)
        {

        }

        private void btn5_Click(object sender, EventArgs e)
        {
            duration d = new duration();
            d.Show();
            this.Hide();
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            TDiet d = new TDiet();
            d.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            feedback f = new feedback();
            f.Show();
            
        }
    }
}
