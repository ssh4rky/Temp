using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;

namespace Temp.Controller
{
    public partial class Form2 : Form
    {
        Random rnd = new Random();
        public Form2()
        {
            InitializeComponent();
            this.Cursor = Cursors.Hand;
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void Form2_MouseMove(object sender, MouseEventArgs e)
        {
            this.BackColor = Color.FromArgb(
                e.X % 256,
                e.Y % 256,
                rnd.Next(0, 256)
            );
        }
    }
}
