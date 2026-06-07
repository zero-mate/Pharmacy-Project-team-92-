using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pharmacy_Project
{
    public partial class Stock : Form
    {
        private Meds medz;

        public Stock(Meds inmeds)
        {
            InitializeComponent();
            if (inmeds == null)
            {
                this.medz = new Meds();
            }
            else
            {
                this.medz = inmeds;
            }
        }

        private void ctrlbtn_Click(object sender, EventArgs e)
        {
            Ctrlcntr pnl = new Ctrlcntr(this.medz);
            pnl.Show();
            this.Hide();
        }

        private void Addbtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(CCnmbx.Text) || string.IsNullOrEmpty(Snmbx.Text) || string.IsNullOrEmpty(Cnmbx.Text) || string.IsNullOrEmpty(Prbx.Text) || string.IsNullOrEmpty(Qnbx.Text) || string.IsNullOrEmpty(Spnumbx.Text))
            {
                MessageBox.Show("Please fill in all fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DialogResult result = MessageBox.Show("Do you want to add this medicine?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                result = MessageBox.Show("Are you sure you want to cancel adding this medicine?\nIf you proceed all information will be lost", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    CCnmbx.Clear();
                    Snmbx.Clear();
                    Cnmbx.Clear();
                    Prbx.Clear();
                    Qnbx.Clear();
                    Spnumbx.Clear();
                    Datebx.Value = DateTime.Now;
                }
                else
                {
                    return;
                }
            }
            else
            {
                string cname = CCnmbx.Text;
                string sname = Snmbx.Text;
                string company = Cnmbx.Text;
                double price = double.Parse(Prbx.Text);
                double quantity = double.Parse(Qnbx.Text);
                double spnumber = double.Parse(Spnumbx.Text);
                DateTime date = Datebx.Value;
                Med med = new Med(sname, cname, company, price, quantity, spnumber, date);
                medz.Add(med);
                MessageBox.Show("Medicine added successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CCnmbx.Clear();
                Snmbx.Clear();
                Cnmbx.Clear();
                Prbx.Clear();
                Qnbx.Clear();
                Spnumbx.Clear();
                Datebx.Value = DateTime.Now;
            }
        }

        private void Stock_Load(object sender, EventArgs e)
        {
        }

        private void Qnbx_KeyPress(object sender, KeyPressEventArgs e)
        {
            //done with AI
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void Prbx_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void Spnumbx_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '-'))
            {
                e.Handled = true;
            }
        }

        private void show_Click(object sender, EventArgs e)
        {
            Stcksh.Clear();
            foreach (Med item in medz.meds)
            {
                Stcksh.Text += $"{item.SName} , {item.CName} , {item.Company} , {item.Price} , {item.Quantity} , {item.Spnumber} , {item.Date}";
                Stcksh.Text = Environment.NewLine;
            }
        }

        //radio buttons done with AI
        private void guna2RadioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (guna2RadioButton1.Checked)
            {
                Stcksh.Clear();
                foreach (Med item in medz.meds.OrderBy(m => m.Company))
                {
                    Stcksh.Text += $"{item.SName} - {item.CName} - {item.Company} - {item.Price} - {item.Quantity} - {item.Spnumber} - {item.Date}";
                    Stcksh.Text += Environment.NewLine;
                }
            }
        }

        private void guna2RadioButton2_CheckedChanged(object sender, EventArgs e)
        {
            Stcksh.Clear();
            foreach (Med item in medz.meds.OrderBy(m => m.Price))
            {
                Stcksh.Text += $"{item.SName} - {item.CName} - {item.Company} - {item.Price} - {item.Quantity} - {item.Spnumber} - {item.Date}";
                Stcksh.Text += Environment.NewLine;
            }
        }

        private void guna2RadioButton3_CheckedChanged(object sender, EventArgs e)
        {
            Stcksh.Clear();
            var nonexp = medz.meds.Where(m => m.Date >= DateTime.Now).OrderBy(m => m.Date);
            foreach (Med item in nonexp)
            {
                Stcksh.Text += $"{item.SName} - {item.CName} - {item.Company} - {item.Price} - {item.Quantity} - {item.Spnumber} - {item.Date}";
                Stcksh.Text += Environment.NewLine;
            }
        }
    }
}