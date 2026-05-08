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
        public string PhoneNumber { get; set; }
        public decimal InitialBudget { get; set; }

        public Investor() { }
        public Investor(int id, string name, string email, string phone, decimal init)
        {
            InvestorId = id;
            Name = name;
            if (email.Contains('@') && email.Contains('.'))
            {
                Email = email;
            }
            else
            {
                throw new ArgumentException("Invalid email format.");
            }
            if (phone.Length==10)
            {
                PhoneNumber=phone;
            }
            else
            {
                throw new ArgumentException("Invalid phone number");
            }
            InitialBudget = init;
        }

        public override string ToString()//afisez info complete
        {
            return $"{Name} {Email} {PhoneNumber} {InitialBudget}";
        }
    }
}
