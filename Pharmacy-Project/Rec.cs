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
    public partial class Rec : Form
    {
        private Meds medz;

        public Rec(Meds inmeds)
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

        private void Rec_Load(object sender, EventArgs e)
        {
        }

        private void datebx_ValueChanged(object sender, EventArgs e)
        {
            FltrbyClndr();
        }

        private void FltrbyClndr()
        {
            if (medz == null || medz.temprec == null)
            {
                return;
            }

            recbx.Clear();
            DateTime sdate = datebx.Value.Date;
            bool found = false;
            foreach (TempRecD rec in medz.temprec)
            {
                if (rec.OrdrDate.Date == sdate.Date)
                {
                    recbx.AppendText(rec.OrdrDetls + Environment.NewLine);
                    found = true;
                }
            }

            if (!found)
            {
                MessageBox.Show("No records found for the selected date.", "No Records", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ctrlbtn_Click(object sender, EventArgs e)
        {
            Ctrlcntr pnl = new Ctrlcntr();
            pnl.Show();
            this.Hide();
        }

        private void Rec_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}