using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace investing_app
{
    public class PortfolioStocksRepository
    {
        private const string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;" +
    @"AttachDbFilename=C:\Users\catin\source\repos\investing-app\investing-app\Database.mdf;" +
    @"Integrated Security=True";

        public BindingList<StockView> GetStocksByPortfolioId(int portfolioId)
        {
            BindingList<StockView> stocks = new BindingList<StockView>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT s.StockId, s.Symbol, s.CompanyName, s.CurrentPrice, 
                                    s.Sector, ps.Quantity, ps.Price
                             FROM PortfolioStocks ps
                             JOIN Stocks s ON ps.StockId = s.StockId
                             WHERE ps.PortfolioId = @PortfolioId";
                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@PortfolioId", portfolioId);
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    stocks.Add(new StockView
                    {
                        StockId = (int)reader["StockId"],
                        Symbol = reader["Symbol"].ToString(),
                        CompanyName = reader["CompanyName"].ToString(),
                        Sector = reader["Sector"].ToString(),
                        CurrentPrice = (decimal)reader["CurrentPrice"],
                        Quantity = (int)reader["Quantity"],
                        PurchasePrice = (decimal)reader["Price"]
                    });
                }
            }
            return stocks;
        }

        public void AddStock(PortfolioStocks ps)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO PortfolioStocks (PortfolioId, StockId, Quantity, Price) 
                             VALUES (@PortfolioId, @StockId, @Quantity, @Price)";
                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@PortfolioId", ps.PortfolioId);
                command.Parameters.AddWithValue("@StockId", ps.StockId);
                command.Parameters.AddWithValue("@Quantity", ps.Quantity);
                command.Parameters.AddWithValue("@Price", ps.Price);
                command.ExecuteNonQuery();
            }
        }

        public void RemoveStockFromPortfolio(int portfolioId, int stockId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM PortfolioStocks WHERE PortfolioId = @PortfolioId AND StockId = @StockId";
                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@PortfolioId", portfolioId);
                command.Parameters.AddWithValue("@StockId", stockId);
                command.ExecuteNonQuery();
            }
        }

        public void UpdateQuantity(int portfolioId, int stockId, int newValue)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"UPDATE PortfolioStocks SET Quantity = @Quantity 
                             WHERE PortfolioId = @Id 
                             AND StockId=@SId";
                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@Quantity", newValue);
                command.Parameters.AddWithValue("@Id", portfolioId);
                command.Parameters.AddWithValue("@SId", stockId);
                command.ExecuteNonQuery();
            }
        }
    }
}
