using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SQL___C_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {


            DataTable table = new DataTable();
            table.Columns.Add("ID");
            table.Columns.Add("Name");
            table.Columns.Add("Age");

            table.Rows.Add("1", "Azo", "21");
            table.Rows.Add("2", "Ayşe", "25");
            table.Rows.Add("3", "Fatma", "30");


            dataGridView1.DataSource = table;

        }
    }
}
