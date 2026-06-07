namespace Pharmacy_Project
{
    public partial class Chkout : Form
    {
        private Meds medz;
        private double grtotal = 0;
        private List<string> recitems = new List<string>();

        private string reclines = "";

        public Chkout(Meds inmeds)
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

        private void Chkout_Load(object sender, EventArgs e)
        {
        }

        private void Chkout_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            Ctrlcntr pnl = new Ctrlcntr();
            pnl.Show();
            this.Hide();
        }

        private void Lgoutbtn_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to log out?", "Log Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                LgnScrn pnl = new LgnScrn();
                pnl.Show();
                this.Hide();
            }
        }

        private void addbtn_Click(object sender, EventArgs e)
        {
            int quantity = (int)mednum.Value;
            double spnumber = double.Parse(Spbx.Text);
            string date = datebx.Value.ToShortDateString();
            Med smed = medz.Dnc(spnumber);
            if (string.IsNullOrWhiteSpace(Spbx.Text) || quantity == 0 || string.IsNullOrWhiteSpace(datebx.Value.ToShortDateString()))
            {
                MessageBox.Show("Please fill in all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (mednum.Value < 0)
            {
                MessageBox.Show("Quantity cannot be negative.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (quantity > smed.Quantity)
            {
                MessageBox.Show("Quantity exceeds available stock.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (smed == null)
            {
                return;
            }

            double itot = smed.Price * quantity;
            grtotal += itot;

            reclines += $"{smed.CName} ⨉ {quantity} item total price {itot}\r\n";

            Spbx.Clear();
            mednum.Value = 0;
            Spbx.Focus();
        }

        private void calcbtn_Click(object sender, EventArgs e)
        {
            if (grtotal == 0)
            {
                MessageBox.Show("No items have been added", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string fullrec = $"Receipt - {DateTime.Now}\r\n\r\n{reclines}\r\nTotal Amount: {grtotal}";
            medz.temprec.Add(new TempRecD { OrdrDate = DateTime.Now, OrdrDetls = fullrec });
            MessageBox.Show($"The total amount is: {grtotal}", "Total", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}