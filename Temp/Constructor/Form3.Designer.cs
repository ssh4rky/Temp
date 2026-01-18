namespace Temp.Constructor
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cbAll = new ComboBox();
            btnCreate = new Button();
            txtControl = new TextBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // cbAll
            // 
            cbAll.FormattingEnabled = true;
            cbAll.Location = new Point(322, 250);
            cbAll.Name = "cbAll";
            cbAll.Size = new Size(151, 28);
            cbAll.TabIndex = 0;
            cbAll.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(348, 359);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(94, 29);
            btnCreate.TabIndex = 1;
            btnCreate.Text = "Create";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // txtControl
            // 
            txtControl.Location = new Point(331, 176);
            txtControl.Name = "txtControl";
            txtControl.Size = new Size(125, 27);
            txtControl.TabIndex = 2;
            txtControl.TextChanged += txtControl_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(348, 142);
            label1.Name = "label1";
            label1.Size = new Size(87, 20);
            label1.TabIndex = 3;
            label1.Text = "Enter Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(357, 216);
            label2.Name = "label2";
            label2.Size = new Size(78, 20);
            label2.TabIndex = 4;
            label2.Text = "Enter Type";
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(798, 588);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtControl);
            Controls.Add(btnCreate);
            Controls.Add(cbAll);
            Name = "Form3";
            Text = "Form3";
            Load += Form3_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbAll;
        private Button btnCreate;
        private TextBox txtControl;
        private Label label1;
        private Label label2;
    }
}