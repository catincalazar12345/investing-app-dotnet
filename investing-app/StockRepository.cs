using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace investing_app
{
    public class StockRepository
    {
        private const string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;" +
    @"AttachDbFilename=C:\Users\catin\source\repos\investing-app\investing-app\Database.mdf;" +
    @"Integrated Security=True";

        public BindingList<Stock> GetAllStocks()
        {
            BindingList<Stock> stocks = new BindingList<Stock>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Stocks";
                SqlCommand command = new SqlCommand(query, conn);
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Stock stock = new Stock
                    {
                        StockId = (int)reader["StockId"],
                        Symbol = reader["Symbol"].ToString(),
                        CompanyName = reader["CompanyName"].ToString(),
                        CurrentPrice = (decimal)reader["CurrentPrice"],
                        Sector = reader["Sector"].ToString()
                    };
                    stocks.Add(stock);
                }
            }
            return stocks;
        }

        public Stock GetStockById(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Stocks WHERE StockId = @Id";
                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@Id", id);

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new Stock
                    {
                        StockId = (int)reader["StockId"],
                        Symbol = reader["Symbol"].ToString(),
                        CompanyName = reader["CompanyName"].ToString(),
                        CurrentPrice = (decimal)reader["CurrentPrice"],
                        Sector = reader["Sector"].ToString()
                    };
                }
            }
            return null;
        }

        public Stock GetStockBySymbol(string symbol)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Stocks WHERE Symbol = @Symbol";
                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@Symbol", symbol);

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new Stock
                    {
                        StockId = (int)reader["StockId"],
                        Symbol = reader["Symbol"].ToString(),
                        CompanyName = reader["CompanyName"].ToString(),
                        CurrentPrice = (decimal)reader["CurrentPrice"],
                        Sector = reader["Sector"].ToString()
                    };
                }
            }
            return null;
        }
        public void CreateStock(Stock stock)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Stocks (Symbol, CompanyName, CurrentPrice, Sector) 
                           VALUES (@Symbol, @CompanyName, @CurrentPrice, @Sector)";

                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@Symbol", stock.Symbol);
                command.Parameters.AddWithValue("@CompanyName", stock.CompanyName);
                command.Parameters.AddWithValue("@CurrentPrice", stock.CurrentPrice);
                command.Parameters.AddWithValue("@Sector", stock.Sector);

                command.ExecuteNonQuery();
            }
        }
        public void UpdateStock(Stock stock)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"UPDATE Stocks 
                           SET Symbol = @Symbol, 
                               CompanyName = @CompanyName, 
                               CurrentPrice = @CurrentPrice, 
                               Sector = @Sector 
                           WHERE StockId = @Id";

                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@Id", stock.StockId);
                command.Parameters.AddWithValue("@Symbol", stock.Symbol);
                command.Parameters.AddWithValue("@CompanyName", stock.CompanyName);
                command.Parameters.AddWithValue("@CurrentPrice", stock.CurrentPrice);
                command.Parameters.AddWithValue("@Sector", stock.Sector);

                command.ExecuteNonQuery();
            }
        }
        public void DeleteStock(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Stocks WHERE StockId = @Id";

                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@Id", id);

                command.ExecuteNonQuery();
            }
        }
    }
}
