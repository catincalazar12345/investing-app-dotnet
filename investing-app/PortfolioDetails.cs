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
    public partial class PortfolioDetails : Form
    {
        private Portfolio _portfolio;

        public PortfolioDetails(Portfolio portfolio)
        {
            InitializeComponent();
            _portfolio = portfolio;
            var rep = new PortfolioStocksRepository();
            dgvStocks.DataSource = rep.GetStocksByPortfolioId(portfolio.PortfolioId);

            lblName.Text = portfolio.PortfolioName;
            lblDate.Text = portfolio.CreatedAt.ToString();
            lblValue.Text=portfolio.Balance.ToString();
        }
        private void ReloadStocks()
        {
            var rep = new PortfolioStocksRepository();
            dgvStocks.DataSource = rep.GetStocksByPortfolioId(_portfolio.PortfolioId);
            foreach (DataGridViewColumn col in dgvStocks.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        private void btnBuy_Click(object sender, EventArgs e)
        {
            var form = new BuyForm(_portfolio);
            form.ShowDialog();
            form.Hide();
            RefreshBalance();
            ReloadStocks();
        }
        private void RefreshBalance()
        {
            lblValue.Text = _portfolio.Balance.ToString();
        }

        private void btnSell_Click(object sender, EventArgs e)
        {
            var form = new SellForm(_portfolio);
            form.ShowDialog();
            form.Hide();
            RefreshBalance();
            ReloadStocks();
        }

        private void btnSimulate_Click(object sender, EventArgs e)
        {
            var form=new MarketForm(_portfolio);
            form.ShowDialog();
        }

        private void btnTransactions_Click(object sender, EventArgs e)
        {
            var form = new TransactionForm(_portfolio);
            form.ShowDialog();
        }
    }
}
