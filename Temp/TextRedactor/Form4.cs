using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Temp.TextRedactor
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void btnFont_Click(object sender, EventArgs e)
        {
            FontDialog dlg = new FontDialog();
            dlg.ShowDialog();
            txtBox.Font = dlg.Font;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtBox.Text = string.Empty;
            txtBox.Font = this.Font;
            txtBox.ForeColor = Color.Black;
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            ColorDialog cdl = new ColorDialog();
            cdl.ShowDialog();
            txtBox.ForeColor = cdl.Color;
        }
    }
}
