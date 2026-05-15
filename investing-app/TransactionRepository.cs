using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace investing_app
{
    public class TransactionRepository
    {
        private const string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;" +
            @"AttachDbFilename=|DataDirectory|\Database.mdf;" +
            @"Integrated Security=True";
        public List<Transaction> GetAllTransactions()
        {
            List<Transaction> transactions = new List<Transaction>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Transactions";
                SqlCommand command = new SqlCommand(query, conn);
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Transaction transaction = new Transaction
                    {
                        IdTransaction = (int)reader["IdTransaction"],
                        PortfolioId = (int)reader["PortfolioId"],
                        StockId = (int)reader["StockId"],
                        Type = reader["Type"].ToString(),
                        Quantity = (int)reader["Quantity"],
                        Price = (decimal)reader["Price"],
                        Date = (DateTime)reader["Date"]
                    };
                    transactions.Add(transaction);
                }
            }
            return transactions;
        }
        public Transaction GetTransactionById(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Transactions WHERE IdTransaction = @Id";
                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@Id", id);

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new Transaction
                    {
                        IdTransaction = (int)reader["IdTransaction"],
                        PortfolioId = (int)reader["PortfolioId"],
                        StockId = (int)reader["StockId"],
                        Type = reader["Type"].ToString(),
                        Quantity = (int)reader["Quantity"],
                        Price = (decimal)reader["Price"],
                        Date = (DateTime)reader["Date"]
                    };
                }
            }
            return null;
        }
        public List<Transaction> GetTransactionsByPortfolioId(int portfolioId)
        {
            List<Transaction> transactions = new List<Transaction>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Transactions WHERE PortfolioId = @PortfolioId";
                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@PortfolioId", portfolioId);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Transaction transaction = new Transaction
                    {
                        IdTransaction = (int)reader["IdTransaction"],
                        PortfolioId = (int)reader["PortfolioId"],
                        StockId = (int)reader["StockId"],
                        Type = reader["Type"].ToString(),
                        Quantity = (int)reader["Quantity"],
                        Price = (decimal)reader["Price"],
                        Date = (DateTime)reader["Date"]
                    };
                    transactions.Add(transaction);
                }
            }
            return transactions;
        }
        public void CreateTransaction(Transaction transaction)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Transactions (PortfolioId, StockId, Type, Quantity, Price, Date) 
                           VALUES (@PortfolioId, @StockId, @Type, @Quantity, @Price, @Date)";

                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@PortfolioId", transaction.PortfolioId);
                command.Parameters.AddWithValue("@StockId", transaction.StockId);
                command.Parameters.AddWithValue("@Type", transaction.Type);
                command.Parameters.AddWithValue("@Quantity", transaction.Quantity);
                command.Parameters.AddWithValue("@Price", transaction.Price);
                command.Parameters.AddWithValue("@Date", transaction.Date);

                command.ExecuteNonQuery();
            }
        }
        public void UpdateTransaction(Transaction transaction)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"UPDATE Transactions 
                           SET PortfolioId = @PortfolioId, 
                               StockId = @StockId, 
                               Type = @Type, 
                               Quantity = @Quantity, 
                               Price = @Price, 
                               Date = @Date 
                           WHERE IdTransaction = @Id";

                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@Id", transaction.IdTransaction);
                command.Parameters.AddWithValue("@PortfolioId", transaction.PortfolioId);
                command.Parameters.AddWithValue("@StockId", transaction.StockId);
                command.Parameters.AddWithValue("@Type", transaction.Type);
                command.Parameters.AddWithValue("@Quantity", transaction.Quantity);
                command.Parameters.AddWithValue("@Price", transaction.Price);
                command.Parameters.AddWithValue("@Date", transaction.Date);

                command.ExecuteNonQuery();
            }
        }
        public void DeleteTransaction(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Transactions WHERE IdTransaction = @Id";

                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@Id", id);

                command.ExecuteNonQuery();
            }
        }
    }
}
