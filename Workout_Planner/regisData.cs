using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Workout_Planner
{
    public partial class regisData : Form
    {
        DataTable table = new DataTable("table");
        int index;

        public regisData()
        {
            InitializeComponent();
        }

        // Event for Form Load
        private void Form3_Load(object sender, EventArgs e)
        {
            // Define columns for the DataTable
            table.Columns.Add("Name", Type.GetType("System.String"));
            table.Columns.Add("Last Name", Type.GetType("System.String"));
            table.Columns.Add("Salary", Type.GetType("System.String"));
            table.Columns.Add("Phone Number", Type.GetType("System.String"));

            // Bind DataTable to DataGridView
            dataGridView1.DataSource = table;

            // Load data from the file into the table
            LoadTableData();
        }

        // Add new row to the table
        private void button1_Click(object sender, EventArgs e)
        {
            table.Rows.Add(textBox1.Text, textBox2.Text, textBox3.Text, textBox4.Text);
        }

        // Clear input fields
        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
            textBox3.Text = string.Empty;
            textBox4.Text = string.Empty;
        }

        // Populate input fields when a row is selected
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            index = e.RowIndex;
            if (index >= 0 && index < dataGridView1.Rows.Count)
            {
                DataGridViewRow row = dataGridView1.Rows[index];
                textBox1.Text = (row.Cells[0].Value != null ? row.Cells[0].Value.ToString() : string.Empty);
                textBox2.Text = (row.Cells[1].Value != null ? row.Cells[1].Value.ToString() : string.Empty);
                textBox3.Text = (row.Cells[2].Value != null ? row.Cells[2].Value.ToString() : string.Empty);
                textBox4.Text = (row.Cells[3].Value != null ? row.Cells[3].Value.ToString() : string.Empty);




            }



        }

        // Update the selected row
        private void button3_Click(object sender, EventArgs e)
        {
            if (index >= 0 && index < table.Rows.Count)
            {
                DataGridViewRow newData = dataGridView1.Rows[index];
                newData.Cells[0].Value = textBox1.Text;
                newData.Cells[1].Value = textBox2.Text;
                newData.Cells[2].Value = textBox3.Text;
                newData.Cells[3].Value = textBox4.Text;
            }
        } 

        // Delete the selected row
        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentCell != null)
            {
                index = dataGridView1.CurrentCell.RowIndex;
                if (index >= 0 && index < table.Rows.Count)
                {
                    dataGridView1.Rows.RemoveAt(index);
                }
            }
        }

        
        private void button5_Click(object sender, EventArgs e)
        {
            // Save data before navigating back
            SaveTableData();

            Admin_home_page ad = new Admin_home_page();
            ad.Show();
            this.Hide();
             // Close the current form
        }

        // Save data to a CSV file
        private void SaveTableData()
        {
            string filePath = Application.StartupPath + "\\table_data.csv";

            using (StreamWriter sw = new StreamWriter(filePath))
            {
                // Write column headers
                string[] columnNames = table.Columns.Cast<DataColumn>().Select(column => column.ColumnName).ToArray();
                sw.WriteLine(string.Join(",", columnNames));

                // Write rows
                foreach (DataRow row in table.Rows)
                {
                    string[] rowValues = row.ItemArray.Select(field => field.ToString()).ToArray();
                    sw.WriteLine(string.Join(",", rowValues));
                }
            }
        }

        // Load data from a CSV file
        private void LoadTableData()
        {
            string filePath = Application.StartupPath + "\\table_data.csv";

            if (File.Exists(filePath))
            {
                using (StreamReader sr = new StreamReader(filePath))
                {
                    string line;
                    bool isHeader = true;

                    while ((line = sr.ReadLine()) != null)
                    {
                        if (isHeader)
                        {
                            isHeader = false; // Skip the header row
                            continue;
                        }

                        string[] rowValues = line.Split(',');
                        if (rowValues.Length == table.Columns.Count)
                        {
                            table.Rows.Add(rowValues);
                        }
                    }
                }
            }
        }

        
    }
}
