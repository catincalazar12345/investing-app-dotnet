using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace investing_app
{
    public class InvestorsRepository
    {
        private const string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;" +
    @"AttachDbFilename=|DataDirectory|\Database.mdf;" +
    @"Integrated Security=True";
        public List<Investor> GetAllInvestors() {
            List<Investor> investors = new List<Investor>();
            using(SqlConnection conn=new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Investors";
                SqlCommand command = new SqlCommand(query, conn);
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Investor investor = new Investor();
                    investor.InvestorId = (int)reader["InvestorId"];
                    investor.Name =reader["Name"].ToString();
                    investor.Email =reader["Email"].ToString();
                    investor.PhoneNumber =reader["PhoneNumber"].ToString();
                    investor.InitialBudget =(decimal)reader["InitialBudget"];
                    investors.Add(investor);
                }
            }
            return investors;
        }

        public Investor GetInvestorById(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Investors WHERE InvestorId= @Id";
                SqlCommand command = new SqlCommand(query, conn);
                SqlDataReader reader =command.ExecuteReader();
                command.Parameters.AddWithValue("@Id", id);

                if (reader.Read()) //daca am gasit ceva
                {
                    Investor investor = new Investor();
                    investor.InvestorId = (int)reader["InvestorId"];
                    investor.Name = reader["Name"].ToString();
                    investor.Email = reader["Email"].ToString();
                    investor.PhoneNumber = reader["PhoneNumber"].ToString();
                    investor.InitialBudget = (decimal)reader["InitialBudget"];
                    return investor;
                }
                return null;
            }
        }

        public void CreateInvestor(Investor investor)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO Investors VALUES (@Name, @Email, @PhoneNumber, @InitialBudget)";
                SqlCommand command = new SqlCommand(query, conn);
                //SqlDataReader reader = command.ExecuteReader();
                command.Parameters.AddWithValue("@Name", investor.Name);
                command.Parameters.AddWithValue("@Email", investor.Email);
                command.Parameters.AddWithValue("@PhoneNumber", investor.PhoneNumber);
                command.Parameters.AddWithValue("@InitialBudget", investor.InitialBudget);

                command.ExecuteNonQuery();
            }
        }

        public void UpdateInvestor(Investor investor)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"UPDATE Investors SET Name = @Name, 
                               Email = @Email, 
                               PhoneNumber = @PhoneNumber, 
                               InitialBudget = @InitialBudget 
                               WHERE InvestorId = @Id";

                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@Id", investor.InvestorId);
                command.Parameters.AddWithValue("@Name", investor.Name);
                command.Parameters.AddWithValue("@Email", investor.Email);
                command.Parameters.AddWithValue("@PhoneNumber", investor.PhoneNumber);
                command.Parameters.AddWithValue("@InitialBudget", investor.InitialBudget);

                command.ExecuteNonQuery();
            }
        }

        public void DeleteInvestor(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Investors WHERE InvestorId=@Id";

                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@Id", id);
                command.ExecuteNonQuery();
            }
        }

    }
}
