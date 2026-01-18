namespace Temp.TextRedactor
{
    partial class Form4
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
            txtBox = new TextBox();
            btnClear = new Button();
            btnFont = new Button();
            btnColor = new Button();
            SuspendLayout();
            // 
            // txtBox
            // 
            txtBox.Location = new Point(243, 74);
            txtBox.Multiline = true;
            txtBox.Name = "txtBox";
            txtBox.Size = new Size(308, 194);
            txtBox.TabIndex = 0;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(243, 39);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(92, 29);
            btnClear.TabIndex = 1;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnFont
            // 
            btnFont.Location = new Point(352, 39);
            btnFont.Name = "btnFont";
            btnFont.Size = new Size(92, 29);
            btnFont.TabIndex = 2;
            btnFont.Text = "Font";
            btnFont.UseVisualStyleBackColor = true;
            btnFont.Click += btnFont_Click;
            // 
            // btnColor
            // 
            btnColor.Location = new Point(459, 39);
            btnColor.Name = "btnColor";
            btnColor.Size = new Size(92, 29);
            btnColor.TabIndex = 3;
            btnColor.Text = "Color";
            btnColor.UseVisualStyleBackColor = true;
            btnColor.Click += btnColor_Click;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnColor);
            Controls.Add(btnFont);
            Controls.Add(btnClear);
            Controls.Add(txtBox);
            Name = "Form4";
            Text = "Form4";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtBox;
        private Button btnClear;
        private Button btnFont;
        private Button btnColor;
    }
}