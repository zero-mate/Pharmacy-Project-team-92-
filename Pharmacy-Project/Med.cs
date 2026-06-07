using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharmacy_Project
{
    public class Med
    {
        public string SName { get; set; }
        public string CName { get; set; }
        public string Company { get; set; }
        public double Price { get; set; }
        public double Quantity { get; set; }
        public double Spnumber { get; set; }
        public DateTime Date { get; set; }
        public int Stock { get; set; } = 50;

        public Med()
        {
        }

        public Med(string sname, string cname, string company, double price, double quantity, double spnumber, DateTime date)
        {
            SName = sname;
            CName = cname;
            Company = company;
            Price = price;
            Quantity = quantity;
            Spnumber = spnumber;
            Date = date;
        }

        public string ToText()
        {
            return $"Commercial name:{CName} , Scientific name:{SName} , Company:{Company} , Price{Price} , Quantity:{Quantity} ,Special number:{Spnumber} , Expiry date:{Date}";
        }
    }
}