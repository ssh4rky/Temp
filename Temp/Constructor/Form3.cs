using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Temp.Constructor
{
    public partial class Form3 : Form
    {
        Random rnd = new Random();
        public Form3()
        {
            InitializeComponent();
            cbAll.Items.AddRange(new string[]
            {
                "Button",
                "Label",
                "CheckBox",
                "TextBox",
                "RadioButton"
            });

            cbAll.SelectedIndex = 0;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            Control control = null;

            string text = txtControl.Text;

            switch (cbAll.SelectedItem.ToString())
            {
                case "Button":
                    control = new Button();
                    break;

                case "Label":
                    control = new Label();
                    break;

                case "CheckBox":
                    control = new CheckBox();
                    break;

                case "TextBox":
                    control = new TextBox();
                    break;

                case "RadioButton":
                    control = new RadioButton();
                    break;
            }

            if (control != null && !string.IsNullOrEmpty(text))
            {
                control.Text = text;

                control.Location = new Point(
                    rnd.Next(0, this.ClientSize.Width - 100),
                    rnd.Next(0, this.ClientSize.Height - 30)
                );

                this.Controls.Add(control);
            }
            else{
                MessageBox.Show("Couldn't be null!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtControl_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
