namespace Pharmacy_Project
{
    public partial class LgnScrn : Form
    {
        private Meds medz = new Meds();

        public LgnScrn()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Prgrsbar.Visible = false;
        }

        private void Lgnbx_Click(object sender, EventArgs e)
        {
            string usr = Usrbx.Text;
            string pswrd = Passbx.Text;
            if (string.IsNullOrEmpty(usr) || string.IsNullOrEmpty(pswrd))
            {
                MessageBox.Show("IDENTIFICATION REQUIRED", "EMPTY FIELDS", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (usr == "Zero" && pswrd == "GH@$$@N1977")
            {
                Prgrsbar.Visible = true;
                Lgnbx.Enabled = false;
                timer1.Start();
                Cursor = Cursors.WaitCursor;
            }
            else
            {
                MessageBox.Show("ACCESS DENIED", "ID NOT VALID", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void timer1_tick(object sender, EventArgs e)
        {
            if (Prgrsbar.Value < 100)
            {
                Prgrsbar.Value += 1;
            }
            else
            {
                timer1.Stop();
                Chkout pnl = new Chkout(this.medz);
                pnl.Show();
                this.Hide();
            }
        }

        private void Prgrsbar_ValueChanged(object sender, EventArgs e)
        {
            if (Prgrsbar.Value < 30)
            {
                Prgrslbl.Text = "Authenticating";
            }
            else if (Prgrsbar.Value < 50)
            {
                Prgrslbl.Left = 315;
                Prgrslbl.Text = "Loading medical data";
            }
            else if (Prgrsbar.Value < 90)
            {
                Prgrslbl.Text = "Almost there...";
            }
        }

        private void LgnScrn_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}