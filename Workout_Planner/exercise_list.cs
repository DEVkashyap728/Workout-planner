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
    public partial class exercise_list : Form
    {
        public exercise_list()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }

        private void btn6_Click(object sender, EventArgs e)
        {
            exercise_list_triceps elt = new exercise_list_triceps();
            elt.Show();
            this.Hide();


        }

        private void btn7_Click(object sender, EventArgs e)
        {
            home_page hp = new home_page();
            hp.Show();
            this.Hide();


        }

        private void btn5_Click(object sender, EventArgs e)
        {
            exercise_list_legs ell = new exercise_list_legs();
            ell.Show();
            this.Hide();
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            exercise_list_shoulder els = new exercise_list_shoulder();
            els.Show();
            this.Hide();
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            exercise_list_biceps eb = new exercise_list_biceps();
            eb.Show();
            this.Hide();
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            exercise_list_back elb = new exercise_list_back();
            elb.Show();
            this.Show();

        }

        private void btn1_Click(object sender, EventArgs e)
        {
            exercise_list_chest elc = new exercise_list_chest();
            elc.Show();
            this.Hide();


        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lb2_Click(object sender, EventArgs e)
        {

        }

        private void lbl1_Click(object sender, EventArgs e)
        {

        }
    }
}
