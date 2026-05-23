using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace investing_app
{
    public class Investor
    {
        public int InvestorId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password{ get; set; }
        public string PhoneNumber { get; set; }
        public decimal Balance { get; set; }

        public Investor() { }
        public Investor(int id, string name, string email, string password, string phone, decimal balance)
        {
            InvestorId = id;
            Name = name;
            Email = email;
            Password = password;
            PhoneNumber = phone;
            Balance = balance;
        }

        public override string ToString()//afisez info complete
        {
            return $"{Name} {Email} {PhoneNumber} {Balance}";
        }
    }
}
