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
    public partial class BuyForm : Form
    {
        private Portfolio _portfolio;
        private StockRepository stocksRepo = new StockRepository();
        public BuyForm(Portfolio portfolio)
        {
            InitializeComponent();
            _portfolio = portfolio;
            dgvStocks.DataSource = stocksRepo.GetAllStocks();
            lblValue.Text = "0";
        }

        private void dgvStocks_SelectionChanged(object sender, EventArgs e)
        {
            UpdateTotalCost();
        }

        private void numQty_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotalCost();
        }

        private void UpdateTotalCost()
        {
            if (dgvStocks.SelectedRows.Count == 0) return;
            Stock selected = (Stock)dgvStocks.SelectedRows[0].DataBoundItem;
            lblValue.Text = (selected.CurrentPrice * (int)numQty.Value).ToString();
        }

        private void btnBuy_Click(object sender, EventArgs e)
        {
            if (dgvStocks.SelectedRows.Count == 0 || (int)numQty.Value==0)
            {
                MessageBox.Show("Please select a stock.", "Warning");
                return;
            }
            Stock selected = (Stock)dgvStocks.SelectedRows[0].DataBoundItem;
            int quantity = (int)numQty.Value;
            decimal totalCost = selected.CurrentPrice * quantity;

            if (totalCost > _portfolio.Balance)
            {
                MessageBox.Show("Insufficient balance.");
                return;
            }
            var psRepo = new PortfolioStocksRepository();
            var ps = new PortfolioStocks()
            {
                PortfolioId = _portfolio.PortfolioId,
                StockId = selected.StockId,
                Quantity = quantity,
                Price = selected.CurrentPrice
            };
            psRepo.AddStock(ps);

            _portfolio.Balance -= totalCost;
            var portRepo = new PortfolioRepository();//im now updating teh portfolio
            portRepo.UpdatePortfolio(_portfolio);
            //InvestorsRepository invRepo = new InvestorsRepository();
            //invRepo.UpdateInvestor(Session.CurrentInvestor);

            MessageBox.Show($"Bought {quantity} shares of {selected.Symbol} for {totalCost:C}");
            this.Close();

            var transaction = new Transaction()
            {
                PortfolioId = _portfolio.PortfolioId,
                StockId = selected.StockId,
                Type = "Buy",
                Quantity = quantity,
                Price = totalCost,
                Date = DateTime.Now,
            };
            var transRepo = new TransactionRepository();
            transRepo.CreateTransaction(transaction);
        }
    }
}
