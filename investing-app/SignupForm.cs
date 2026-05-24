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
    public partial class SignupForm : Form
    {

        Investor newInvestor;
        public SignupForm()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            epInvestors.Clear();
            bool isValid = true;

            if (string.IsNullOrEmpty(txtName.Text))
            {
                epInvestors.SetError(txtName, "Field must not be empty.");
                isValid = false;
            }
            if (string.IsNullOrEmpty(txtEmail.Text))
            {
                epInvestors.SetError(txtEmail, "Field must not be empty.");
                isValid = false;
            }
            if (string.IsNullOrEmpty(txtPhone.Text))
            {
                epInvestors.SetError(txtPhone, "Field must not be empty.");
                isValid = false;
            }
            if (!decimal.TryParse(txtBalance.Text, out decimal balance))
            {
                epInvestors.SetError(txtBalance, "Field must not be empty or must be of number type");
                isValid = false;
            }
            else if (balance < 0)
            {
                epInvestors.SetError(txtBalance, "Starting balance cannot be a negative value.");
                isValid = false;
            }
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                epInvestors.SetError(txtPassword, "Password is mandatory.");
                isValid = false;
            }
            else if (txtPassword.Text.Length <= 4)
            {
                epInvestors.SetError(txtPassword, "Password must be longer than 4 characters.");
                isValid = false;
            }

            if (!isValid)
            {
                return;
            }

            newInvestor = new Investor()
            {
                Name = txtName.Text,
                Email = txtEmail.Text,
                PhoneNumber = txtPhone.Text,
                Balance = balance,
                Password = txtPassword.Text,
            };

            var repo = new InvestorsRepository();
            repo.CreateInvestor(newInvestor);
            Session.CurrentInvestor= newInvestor;
            var form = new Homepage();
            this.Hide();
            form.ShowDialog();
  
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
