using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace investing_app
{
    public class Portfolio
    {
        public int PortfolioId { get; set; }    
        public int InvestorId { get; set; }
        public DateTime CreatedAt {  get; set; }
        public decimal Balance { get; set; }
        public string PortfolioName {  get; set; }

        public Portfolio() { }
        public Portfolio(int idPortfolio, int idInvestor, 
            DateTime createdAt, decimal balance, string portfolioName)
        {
            PortfolioId = idPortfolio;
            InvestorId = idInvestor;
            CreatedAt = createdAt;
            Balance = balance;
            PortfolioName = portfolioName;
        }
    }
}
