using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace investing_app
{
    public class Transaction
    {
        public int IdTransaction { get; set; }
        public int PortfolioId { get; set; }
        public int StockId { get; set; }
        public string Type { get; set; } //buy or sell
        public int Quantity { get; set; }
        public decimal Price { get; set; } //selling price, when tranaction took place
        public DateTime Date { get; set; }

        public Transaction() { }

        public Transaction(int portfolioId, int stockId, string type, int quantity, decimal price, DateTime date)
        {
            if (portfolioId <= 0)
                throw new ArgumentException("Invalid Portfolio ID.");

            if (stockId <= 0)
                throw new ArgumentException("Invalid Stock ID.");

            if (type != "BUY" && type != "SELL")
                throw new ArgumentException("Type must be BUY or SELL.");

            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than 0.");

            if (price <= 0)
                throw new ArgumentException("Price must be greater than 0.");

            PortfolioId = portfolioId;
            StockId = stockId;
            Type = type;
            Quantity = quantity;
            Price = price;
            Date = date;
        }

        public decimal GetTransactionValue()
        {
            return Quantity * Price;
        }
    }
}
