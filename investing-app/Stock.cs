    using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace investing_app
{
    public class Stock
    {
        public int StockId { get; set; }
        public string Symbol { get; set; }
        public string CompanyName { get; set; }
        public decimal CurrentPrice { get; set; }
        public string Sector { get; set; }

        public Stock()
        {
        }

        public Stock(int idStock, string symbol, string companyName,
            decimal currPrice, string sector)
        {
            StockId= idStock;
            Symbol= symbol;
            CompanyName= companyName;
            CurrentPrice= currPrice;
            Sector= sector;
        }
    }
}
