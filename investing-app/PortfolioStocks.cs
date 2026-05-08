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
        public decimal Price { get; set; } //selling price

        public PortfolioStocks() { }
        public PortfolioStocks(int portfolioStockId, int portfolioId, int stockId, int quantity, decimal price)
        {
            if (portfolioId <= 0)
                throw new ArgumentException("Invalid Portfolio ID.");

            if (stockId <= 0)
                throw new ArgumentException("Invalid Stock ID.");

            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than 0.");

            if (price <= 0)
                throw new ArgumentException("Price must be greater than 0.");

            PortfolioStockId = portfolioStockId;
            PortfolioId = portfolioId;
            StockId = stockId;
            Quantity = quantity;
            Price = price;
        }

        public decimal calculateCurrentValue(decimal currPrice) //current price of stock
        {
            return Quantity * currPrice;
        }

        public decimal calculateProfit(decimal currPrice)
        {
            return (currPrice - Price) * Quantity;
        }
    }
}
