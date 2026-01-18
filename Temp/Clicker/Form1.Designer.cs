namespace Temp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblCount = new Label();
            btnClicker = new Button();
            btnReset = new Button();
            SuspendLayout();
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Magneto", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCount.Location = new Point(380, 146);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(27, 25);
            lblCount.TabIndex = 0;
            lblCount.Text = "0";
            lblCount.Click += lblCount_Click;
            // 
            // btnClicker
            // 
            btnClicker.Location = new Point(283, 213);
            btnClicker.Name = "btnClicker";
            btnClicker.Size = new Size(94, 29);
            btnClicker.TabIndex = 1;
            btnClicker.Text = "Click";
            btnClicker.UseVisualStyleBackColor = true;
            btnClicker.Click += btnClicker_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(404, 213);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(94, 29);
            btnReset.TabIndex = 2;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnReset);
            Controls.Add(btnClicker);
            Controls.Add(lblCount);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCount;
        private Button btnClicker;
        private Button btnReset;
    }
}
