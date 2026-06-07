using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharmacy_Project
{
    //rebuilding from array to list for better performance and flexibility (used AI)

    public class TempRecD
    {
        public DateTime OrdrDate { get; set; }
        public string OrdrDetls { get; set; }
    }

    public class Meds
    {
        public List<TempRecD> temprec = new List<TempRecD>();
        public List<Med> meds = new List<Med>();

        private string sname;
        private string cname;
        private string company;
        private double price;
        private double quantity;
        private double spnumber;
        private DateTime date;

        public Meds()
        {
            Add(new Med(sname = "Paracetamol", cname = "Panadol Advance", company = "GSK", price = 20000, quantity = 30, spnumber = 628100701124, date = DateTime.Parse("01/01/2027")));
            Add(new Med(sname = "Ibuprofen", cname = "Advil", company = "Pfizer", price = 15000, quantity = 20, spnumber = 628100701125, date = DateTime.Parse("12/25/2026")));
            Add(new Med(sname = "Amoxicillin", cname = "Amoxil", company = "GlaxoSmithKline", price = 30000, quantity = 10, spnumber = 628100701126, date = DateTime.Parse("05/03/2026")));
            Add(new Med(sname = "Lisinopril", cname = "Zestril", company = "AstraZeneca", price = 25000, quantity = 15, spnumber = 628100701127, date = DateTime.Parse("07/15/2026")));
            Add(new Med(sname = "Metformin", cname = "Glucophage", company = "Bristol-Myers Squibb", price = 18000, quantity = 25, spnumber = 628100701128, date = DateTime.Parse("02/28/2027")));
        }

        public Med Dnc(double spnumber)
        {
            return meds.FirstOrDefault(m => m.Spnumber == spnumber);
        }

        public void Add(Med med)
        {
            meds.Add(med);
        }

        public Med TakeMed(double spnumber, double quantity)
        {
            Med fmed = Dnc(spnumber);
            if (fmed == null)
            {
                MessageBox.Show("The special number you entered either wrong or not available in stock", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            if (fmed.Quantity < quantity)
            {
                MessageBox.Show("The quantity you entered exceeds the available stock", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            fmed.Quantity -= quantity;
            double totalPrice = quantity * fmed.Price;

            if (fmed.Quantity == 0)
            {
                meds.Remove(fmed);
            }
            return fmed;
        }

        public string ToText()
        {
            string result = "";
            foreach (Med item in meds)
            {
                result += item.ToText;

                result += Environment.NewLine;
            }
            return result;
        }

        public Med Exp()
        {
            DateTime currentDate = DateTime.Now;
            foreach (Med item in meds)
            {
                if (item.Date < currentDate)
                {
                    return item;
                }
            }
            return null;
        }

        public void Disp()
        {
            Med expitem = Exp();

            while (expitem != null)
            {
                meds.Remove(expitem);
                expitem = Exp();
            }
            MessageBox.Show($"All expired medicines has been removed from stock", "Expired Medicine Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}