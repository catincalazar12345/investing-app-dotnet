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
    public partial class LoginForm : Form
    {

        public LoginForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var repo = new InvestorsRepository();
            var investor = repo.GetInvestorByEmail(txtEmail.Text);
            if (investor!=null)
            {
                if (investor.Password == txtPassword.Text)
                {
                    Session.CurrentInvestor= investor;

                    var form = new Homepage();
                    form.ShowDialog();
                    this.Hide();
                }

            }
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            var formSign = new SignupForm();
            formSign.ShowDialog();
        }
    }
}
