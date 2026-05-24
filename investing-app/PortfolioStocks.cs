using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace investing_app
{
    public class PortfolioStocks
    {
        public int PortfolioStockId { get; set; }
        public int PortfolioId { get; set; }
        public int StockId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public PortfolioStocks() { }
        public PortfolioStocks(int portfolioStockId, int portfolioId, int stockId, int quantity, decimal price)
        {

            PortfolioStockId = portfolioStockId;
            PortfolioId = portfolioId;
            StockId = stockId;
            Quantity = quantity;
            Price = price;
        }

        public decimal calculateCurrentValue(decimal currPrice)
        {
            return Quantity * currPrice;
        }

        public decimal calculateProfit(decimal currPrice)
        {
            return (currPrice - Price) * Quantity;
        }
    }
}
