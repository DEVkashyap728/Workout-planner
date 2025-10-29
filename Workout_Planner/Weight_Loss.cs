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
    public partial class Weight_Loss : Form
    {
        public Weight_Loss()
        {
            InitializeComponent();
        }

        private void Weight_Loss_Load(object sender, EventArgs e)
        {

        }

        private void btn7_Click(object sender, EventArgs e)
        {
            TDiet d = new TDiet();
            d.Show();
            this.Hide();

        }
    }
}
