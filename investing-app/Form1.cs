using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace investing_app
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            var investor = Session.CurrentInvestor;
            Debug.WriteLine(investor.ToString());
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        
    }
}
