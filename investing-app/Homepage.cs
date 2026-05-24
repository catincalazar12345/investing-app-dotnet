using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace investing_app
{
    public partial class Homepage : Form
    {
        public Homepage()
        {
            InitializeComponent();

            lblName.Text = Session.CurrentInvestor.Name;
            lblEmail.Text = Session.CurrentInvestor.Email;
            lblPhone.Text = Session.CurrentInvestor.PhoneNumber;
            lblBalance.Text=Session.CurrentInvestor.Balance.ToString();

            PortfolioRepository _portfolioRepo = new PortfolioRepository();

            var portfolios = _portfolioRepo.GetPortfoliosByInvestorId(Session.CurrentInvestor.InvestorId);

            cmbView.DataSource = portfolios;
            cmbView.DisplayMember = "Name";  
            cmbView.ValueMember = "PortfolioId";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnCreate_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to log out?", 
                "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes) {
                this.Close();
                var login = new LoginForm();
                login.Show();
            }
            

        }
    }
}
