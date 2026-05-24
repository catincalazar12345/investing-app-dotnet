using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace investing_app
{
    public class PortfolioRepository
    {
        private const string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;" +
    @"AttachDbFilename=C:\Users\catin\source\repos\investing-app\investing-app\Database.mdf;" +
    @"Integrated Security=True";
        public List<Portfolio> GetAllPortfolios()
        {
            List<Portfolio> portfolios = new List<Portfolio>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Portfolios";
                SqlCommand command = new SqlCommand(query, conn);
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Portfolio portfolio = new Portfolio
                    {
                        PortfolioId = (int)reader["PortfolioId"],
                        InvestorId = (int)reader["InvestorId"],
                        CreatedAt = (DateTime)reader["CreatedAt"],
                        Balance = (decimal)reader["Balance"],
                        PortfolioName = reader["PortfolioName"].ToString()
                    };
                    portfolios.Add(portfolio);
                }
            }
            return portfolios;
        }
        public Portfolio GetPortfolioById(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Portfolios WHERE PortfolioId = @Id";
                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@Id", id);

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new Portfolio
                    {
                        PortfolioId = (int)reader["PortfolioId"],
                        InvestorId = (int)reader["InvestorId"],
                        CreatedAt = (DateTime)reader["CreatedAt"],
                        Balance = (decimal)reader["Balance"],
                        PortfolioName = reader["PortfolioName"].ToString()
                    };
                }
            }
            return null;
        }
        public List<Portfolio> GetPortfoliosByInvestorId(int investorId)
        {
            List<Portfolio> portfolios = new List<Portfolio>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Portfolios WHERE InvestorId = @InvestorId";
                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@InvestorId", investorId);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Portfolio portfolio = new Portfolio
                    {
                        PortfolioId = (int)reader["PortfolioId"],
                        InvestorId = (int)reader["InvestorId"],
                        CreatedAt = (DateTime)reader["CreatedAt"],
                        Balance = (decimal)reader["Balance"],
                        PortfolioName = reader["PortfolioName"].ToString()
                    };
                    portfolios.Add(portfolio);
                }
            }
            return portfolios;
        }
        public void CreatePortfolio(Portfolio portfolio)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Portfolios (InvestorId, CreatedAt, Balance, PortfolioName) 
                           VALUES (@InvestorId, @CreatedAt, @Balance, @PortfolioName)";

                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@InvestorId", portfolio.InvestorId);
                command.Parameters.AddWithValue("@CreatedAt", portfolio.CreatedAt);
                command.Parameters.AddWithValue("@Balance", portfolio.Balance);
                command.Parameters.AddWithValue("@PortfolioName", portfolio.PortfolioName);

                command.ExecuteNonQuery();
            }
        }
        public void UpdatePortfolio(Portfolio portfolio)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"UPDATE Portfolios 
                           SET InvestorId = @InvestorId, 
                               CreatedAt = @CreatedAt, 
                               Balance=@Balance,
                               PortfolioName = @PortfolioName 
                           WHERE PortfolioId = @Id";

                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@Id", portfolio.PortfolioId);
                command.Parameters.AddWithValue("@InvestorId", portfolio.InvestorId);
                command.Parameters.AddWithValue("@CreatedAt", portfolio.CreatedAt);
                command.Parameters.AddWithValue("@Balance", portfolio.Balance);
                command.Parameters.AddWithValue("@PortfolioName", portfolio.PortfolioName);

                command.ExecuteNonQuery();
            }
        }

        public void DeletePortfolio(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Portfolios WHERE PortfolioId = @Id";

                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@Id", id);

                command.ExecuteNonQuery();
            }
        }
    }
}
