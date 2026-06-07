using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace Pharmacy_Project
{
    public partial class Exp : Form
    {
        private Meds medz;

        public Exp(Meds inmeds)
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

        private void Exp_Load(object sender, EventArgs e)
        {
        }

        private void show_Click(object sender, EventArgs e)
        {
            Med expitem = medz.Exp();

            if (expitem != null)
            {
                Expsh.Text = $"Scientific Name: {expitem.SName} , Commercial Name: {expitem.CName} , Company: {expitem.Company} , Price: {expitem.Price} , Quantity: {expitem.Quantity} , Supplier Number: {expitem.Spnumber} , Expiration Date: {expitem.Date.ToShortDateString()}";
                Expsh.Text += Environment.NewLine;
            }
            else
            {
                MessageBox.Show("No expired medicines found.");
            }
        }

        private void disp_Click(object sender, EventArgs e)
        {
            medz.Disp();
            Expsh.Clear();
        }

        private void Exp_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}