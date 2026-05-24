using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace investing_app
{
    public partial class TransactionForm : Form
    {
        Portfolio _portfolio;
        
        public TransactionForm(Portfolio portfolio)
        {
            InitializeComponent();
            _portfolio = portfolio;
            var transRepo = new TransactionRepository();
            
            dgvTransactions.DataSource= transRepo.GetTransactionsByPortfolioId(_portfolio.PortfolioId);
        }

        private void btnSerialize_Click(object sender, EventArgs e)
        {
            var transRepo = new TransactionRepository();
            using (var saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Binary files|*.bin|All files|*.*";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    var fileName = saveFileDialog.FileName;
                    using (var stream = new FileStream(fileName, FileMode.OpenOrCreate))
                    {
                        var formatter = new BinaryFormatter();
                        formatter.Serialize(stream, transRepo.GetTransactionsByPortfolioId(_portfolio.PortfolioId));
                        MessageBox.Show("Transactions successfully serialized", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }
    }
}
