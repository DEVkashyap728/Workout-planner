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
    public partial class TDiet : Form
    {
        public TDiet()
        {
            InitializeComponent();
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            home_page hp  = new home_page();
            hp.Show();
            this.Hide();
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            Weight_Loss w = new Weight_Loss();
            w.Show();
            this.Hide();

        }

        private void button3_Click(object sender, EventArgs e)
        {

            Performance_Endurance pe = new Performance_Endurance();
            pe.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            Muscle_Gain mg = new Muscle_Gain();
            mg.Show();
            this.Hide();



        }

        private void button1_Click(object sender, EventArgs e)
        {

            Health_Specific hs = new Health_Specific();
            hs.Show();
            this.Hide();


        }
    }
}
