using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Temp.Calculator
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form5_Load(object sender, EventArgs e)
        {

        }

        private void btnSum_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtNumber1.Text) && !string.IsNullOrEmpty(txtNumber2.Text))
            {
                try
                {
                    int number1 = Int32.Parse(txtNumber1.Text);
                    int number2 = Int32.Parse(txtNumber2.Text);
                    int result = number1 + number2;
                    lblResult.Text = result.ToString();
                }
                catch
                {
                    MessageBox.Show("Couldn't parse!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("The text is null!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtNumber1.Text) && !string.IsNullOrEmpty(txtNumber2.Text))
            {
                try
                {
                    int number1 = Int32.Parse(txtNumber1.Text);
                    int number2 = Int32.Parse(txtNumber2.Text);
                    int result = number1 - number2;
                    lblResult.Text = result.ToString();
                }
                catch
                {
                    MessageBox.Show("Couldn't parse!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("The text is null!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void butMlt_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtNumber1.Text) && !string.IsNullOrEmpty(txtNumber2.Text))
            {
                try
                {
                    int number1 = Int32.Parse(txtNumber1.Text);
                    int number2 = Int32.Parse(txtNumber2.Text);
                    int result = number1 * number2;
                    lblResult.Text = result.ToString();
                }
                catch
                {
                    MessageBox.Show("Couldn't parse!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("The text is null!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtNumber1.Text) && !string.IsNullOrEmpty(txtNumber2.Text))
            {
                try
                {
                    int number1 = Int32.Parse(txtNumber1.Text);
                    int number2 = Int32.Parse(txtNumber2.Text);
                    if (number2 != 0)
                    {
                        double result = (double)number1 / number2;
                        lblResult.Text = result.ToString("0.##");
                    }
                    else
                    {
                        MessageBox.Show("Zero division error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch
                {
                    MessageBox.Show("Couldn't parse!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("The text is null!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
