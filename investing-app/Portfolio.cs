using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace investing_app
{
    public class Portfolio
    {
        public int IdPortfolio { get; set; }    
        public int IdInvestor { get; set; }
        public DateTime CreatedAt {  get; set; }
        public string PortfolioName {  get; set; }

        public Portfolio() { }
        public Portfolio(int idPortfolio, int idInvestor, 
            DateTime createdAt, string portfolioName)
        {
            IdPortfolio = idPortfolio;
            IdInvestor = idInvestor;
            CreatedAt = createdAt;
            PortfolioName = portfolioName;
        }
    }
}
