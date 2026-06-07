namespace Pharmacy_Project
{
    public partial class Ctrlcntr : Form
    {
        private Meds medz;

        public Ctrlcntr(Meds inmeds)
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

        public Ctrlcntr()
        {
            InitializeComponent();
        }

        private void CtrlPnl_Load(object sender, EventArgs e)
        {
        }

        private void CtrlPnl_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void Slsbtn_Click(object sender, EventArgs e)
        {
            Chkout pnl = new Chkout(this.medz);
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

        private void Stockbtn_Click(object sender, EventArgs e)
        {
            Stock pnl = new Stock(this.medz);
            pnl.Show();
            this.Hide();
        }

        private void Expbtn_Click(object sender, EventArgs e)
        {
            Exp pnl = new Exp(this.medz);
            pnl.Show();
            this.Hide();
        }

        private void Acntbtn_Click(object sender, EventArgs e)
        {
            Rec pnl = new Rec(this.medz);
            pnl.Show();
            this.Hide();
        }
    }
}