using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Diagnostics;

namespace investing_app
{
    public class InvestorsRepository
    {
        private const string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;" +
    @"AttachDbFilename=C:\Users\catin\source\repos\investing-app\investing-app\Database.mdf;" +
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
                    investor.Password = reader["Password"].ToString();
                    investor.PhoneNumber =reader["Phone"].ToString();
                    investor.Balance =(decimal)reader["Balance"];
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
                command.Parameters.AddWithValue("@Id", id);
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read()) //daca am gasit ceva
                {
                    Investor investor = new Investor();
                    investor.InvestorId = (int)reader["InvestorId"];
                    investor.Name = reader["Name"].ToString();
                    investor.Email = reader["Email"].ToString();
                    investor.Password = reader["Password"].ToString();
                    investor.PhoneNumber = reader["Phone"].ToString();
                    investor.Balance = (decimal)reader["Balance"];
                    return investor;
                }
                return null;
            }
        }

        public Investor GetInvestorByEmail(string email)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Investors WHERE Email= @Email";
                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@Email", email);
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read()) //daca am gasit ceva
                {
                    Investor investor = new Investor();
                    investor.InvestorId = (int)reader["InvestorId"];
                    investor.Name = reader["Name"].ToString();
                    investor.Email = reader["Email"].ToString();
                    investor.Password= reader["Password"].ToString();
                    investor.PhoneNumber = reader["Phone"].ToString();
                    investor.Balance = (decimal)reader["Balance"];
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
                string query = "INSERT INTO Investors VALUES (@Name, @Email, " +
                    "@PhoneNumber, @Balance, @Password); SELECT SCOPE_IDENTITY();";
                SqlCommand command = new SqlCommand(query, conn);
                //SqlDataReader reader = command.ExecuteReader();
                command.Parameters.AddWithValue("@Name", investor.Name);
                command.Parameters.AddWithValue("@Email", investor.Email);
                command.Parameters.AddWithValue("@Password", investor.Password);
                command.Parameters.AddWithValue("@PhoneNumber", investor.PhoneNumber);
                command.Parameters.AddWithValue("@Balance", investor.Balance);

                investor.InvestorId = Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public void UpdateInvestor(Investor investor)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"UPDATE Investors SET Name = @Name, 
                               Email = @Email, 
                               Password=@Password,
                               Phone = @PhoneNumber, 
                               Balance = @Balance 
                               WHERE InvestorId = @Id";

                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@Id", investor.InvestorId);
                command.Parameters.AddWithValue("@Name", investor.Name);
                command.Parameters.AddWithValue("@Email", investor.Email);
                command.Parameters.AddWithValue("@Password", investor.Password);
                command.Parameters.AddWithValue("@PhoneNumber", investor.PhoneNumber);
                command.Parameters.AddWithValue("@Balance", investor.Balance);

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
