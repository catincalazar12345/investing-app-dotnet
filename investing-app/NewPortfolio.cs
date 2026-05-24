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
    public partial class NewPortfolio : Form
    {
        public NewPortfolio()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            bool isValid = true;
            if(string.IsNullOrEmpty(txtName.Text)) {
                MessageBox.Show("Please set a portfolio name.", "Empty field");
                isValid = false;
            }
            if(!decimal.TryParse(txtBalance.Text, out decimal balance))
            {
                MessageBox.Show("Please enter a valid number.", "Empty field");
                isValid = false;
            }
            else if (balance < 0)
            {
                MessageBox.Show("Please enter a positive value.", "Wrong value");
                isValid = false;
            }
            else if(balance> Session.CurrentInvestor.Balance)
            {
                MessageBox.Show("Balance entered exceeds available balance.", "Warning");
                isValid = false;
            }
            if (!isValid)
            {
                return;
            }

            Session.CurrentInvestor.Balance -= balance;
            var invRepo = new InvestorsRepository();
            invRepo.UpdateInvestor(Session.CurrentInvestor);

            var portfolio = new Portfolio()
            {
                InvestorId = Session.CurrentInvestor.InvestorId,
                CreatedAt= DateTime.Now,
                Balance=balance,
                PortfolioName=txtName.Text,
            };
            var repo = new PortfolioRepository();
            repo.CreatePortfolio(portfolio);
            this.Close();

        }
    }
}
