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
    public partial class exercise_list_back : Form
    {
        public exercise_list_back()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            home_page hp = new home_page();
            hp.Show();
            this.Hide();

        }

        private void btn7_Click(object sender, EventArgs e)
        {
            exercise_list el = new exercise_list();
            el.Show();
            this.Hide();
        }

        private void lbl1_Click(object sender, EventArgs e)
        {

        }

        private void lb2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void exercise_list_back_Load(object sender, EventArgs e)
        {

        }
    }
}
