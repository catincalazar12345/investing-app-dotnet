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
    public partial class SellForm : Form
    {
        public Portfolio _portfolio;
        public PortfolioStocksRepository _psRepo=new PortfolioStocksRepository();
        public SellForm(Portfolio portfolio)
        {
            InitializeComponent();
            _portfolio = portfolio;
            dgvStocks.SelectionMode = DataGridViewSelectionMode.RowHeaderSelect; 
            dgvStocks.DataSource = _psRepo.GetStocksByPortfolioId(_portfolio.PortfolioId);
            foreach (DataGridViewColumn col in dgvStocks.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            dgvStocks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        }

        private void dgvStocks_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvStocks.SelectedRows.Count == 0) return;

            StockView selected = (StockView)dgvStocks.SelectedRows[0].DataBoundItem;
            numQty.Maximum = selected.Quantity;
        }

        private void btnSell_Click(object sender, EventArgs e)
        {
            if (dgvStocks.SelectedRows.Count == 0 || (int)numQty.Value == 0)
            {
                MessageBox.Show("Please select a stock.", "Warning");
                return;
            }
            StockView selected = (StockView)dgvStocks.SelectedRows[0].DataBoundItem;
            int quantity = (int)numQty.Value;
            decimal total = quantity * selected.CurrentPrice;
            DialogResult result = MessageBox.Show("Are you sure you want to sell?", "Warning",
                                                 MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                _portfolio.Balance += total;
                var portRepo = new PortfolioRepository();
                portRepo.UpdatePortfolio(_portfolio);
                if (quantity == selected.Quantity)
                {
                    _psRepo.RemoveStockFromPortfolio(_portfolio.PortfolioId, selected.StockId);
                }
                else
                {
                    _psRepo.UpdateQuantity(_portfolio.PortfolioId, selected.StockId, selected.Quantity - quantity);
                }
                this.Close();

                var transaction = new Transaction()
                {
                    PortfolioId = _portfolio.PortfolioId,
                    StockId = selected.StockId,
                    Type = "Sell",
                    Quantity = quantity,
                    Price =total,
                    Date = DateTime.Now,
                };
                var transRepo= new TransactionRepository();
                transRepo.CreateTransaction(transaction);
            }
        }
    }
}
