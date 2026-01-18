namespace Temp
{
    public partial class Form1 : Form
    {
        int count = 0;
        Random rnd = new Random();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnClicker_Click(object sender, EventArgs e)
        {
            count++;
            lblCount.Text = count.ToString();
            if (count % 10 == 0)
            {
                this.BackColor = Color.FromArgb(
                    rnd.Next(0, 256),
                    rnd.Next(0, 256),
                    rnd.Next(0, 256)
                );
                lblCount.ForeColor = Color.FromArgb(
                    rnd.Next(0, 256),
                    rnd.Next(0, 256),
                    rnd.Next(0, 256)
                );
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            count = 0;
            lblCount.Text = count.ToString();
            this.BackColor = Color.White;
            lblCount.ForeColor = Color.Black;
        }

        private void lblCount_Click(object sender, EventArgs e)
        {

        }
    }
}
