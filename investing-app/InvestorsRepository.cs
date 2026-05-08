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
                SqlDataReader reader =
               command.ExecuteReader();

                while (reader.Read())
                {
                    Investor investor = new Investor();

                    investor.InvestorId =
                        (int)reader["InvestorId"];

                    investor.Name =
                        reader["Name"].ToString();

                    investor.Email =
                        reader["Email"].ToString();

                    investor.PhoneNumber =
                        reader["PhoneNumber"].ToString();

                    investor.InitialBudget =
                        (decimal)reader["InitialBudget"];

                    investors.Add(investor);
                }
            }
            return investors;
        }

    }
}
