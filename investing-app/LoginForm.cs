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
            if(!string.IsNullOrEmpty(txtPassword.Text)|| !string.IsNullOrEmpty(txtPassword.Text))
            {
                var investor = repo.GetInvestorByEmail(txtEmail.Text);
                if (investor != null)
                {
                    if (investor.Password == txtPassword.Text)
                    {
                        Session.CurrentInvestor = investor;

                        var form = new Homepage();
                        this.Hide();
                        form.ShowDialog();
                        this.Close();
                    }

                }
                else
                {
                    MessageBox.Show("Invalid email or password");
                    return;
                }
            }
            else
            {
                MessageBox.Show("Fields must not be empty.");
                return;
            }
            
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            var formSign = new SignupForm();
            formSign.ShowDialog();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            if (txtPassword.PasswordChar == '\0')
            {
                label3.Text = "Show password";
                txtPassword.PasswordChar = '*';
            }
            else
            {
                label3.Text = "Hide password";
                txtPassword.PasswordChar='\0';
            }
        }
    }
}
