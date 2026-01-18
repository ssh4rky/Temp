namespace Temp.Calculator
{
    partial class Form5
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
            label1 = new Label();
            txtNumber1 = new TextBox();
            txtNumber2 = new TextBox();
            btnSum = new Button();
            btnSub = new Button();
            butMlt = new Button();
            btnDiv = new Button();
            label2 = new Label();
            lblResult = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 89);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 0;
            // 
            // txtNumber1
            // 
            txtNumber1.Location = new Point(32, 68);
            txtNumber1.Name = "txtNumber1";
            txtNumber1.Size = new Size(186, 27);
            txtNumber1.TabIndex = 1;
            // 
            // txtNumber2
            // 
            txtNumber2.Location = new Point(32, 112);
            txtNumber2.Name = "txtNumber2";
            txtNumber2.Size = new Size(186, 27);
            txtNumber2.TabIndex = 2;
            // 
            // btnSum
            // 
            btnSum.Location = new Point(32, 156);
            btnSum.Name = "btnSum";
            btnSum.Size = new Size(90, 55);
            btnSum.TabIndex = 3;
            btnSum.Text = "+";
            btnSum.UseVisualStyleBackColor = true;
            btnSum.Click += btnSum_Click;
            // 
            // btnSub
            // 
            btnSub.Location = new Point(128, 156);
            btnSub.Name = "btnSub";
            btnSub.RightToLeft = RightToLeft.Yes;
            btnSub.Size = new Size(90, 55);
            btnSub.TabIndex = 4;
            btnSub.Text = "-";
            btnSub.UseVisualStyleBackColor = true;
            btnSub.Click += btnSub_Click;
            // 
            // butMlt
            // 
            butMlt.Location = new Point(32, 217);
            butMlt.Name = "butMlt";
            butMlt.Size = new Size(90, 55);
            butMlt.TabIndex = 5;
            butMlt.Text = "×";
            butMlt.UseVisualStyleBackColor = true;
            butMlt.Click += butMlt_Click;
            // 
            // btnDiv
            // 
            btnDiv.Location = new Point(128, 217);
            btnDiv.Name = "btnDiv";
            btnDiv.Size = new Size(90, 55);
            btnDiv.TabIndex = 6;
            btnDiv.Text = "÷";
            btnDiv.UseVisualStyleBackColor = true;
            btnDiv.Click += btnDiv_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(65, 45);
            label2.Name = "label2";
            label2.Size = new Size(0, 20);
            label2.TabIndex = 7;
            label2.Click += label2_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(105, 31);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(17, 20);
            lblResult.TabIndex = 8;
            lblResult.Text = "0";
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(256, 315);
            Controls.Add(lblResult);
            Controls.Add(label2);
            Controls.Add(btnDiv);
            Controls.Add(butMlt);
            Controls.Add(btnSub);
            Controls.Add(btnSum);
            Controls.Add(txtNumber2);
            Controls.Add(txtNumber1);
            Controls.Add(label1);
            Name = "Form5";
            Text = "Form5";
            Load += Form5_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNumber1;
        private TextBox txtNumber2;
        private Button btnSum;
        private Button btnSub;
        private Button butMlt;
        private Button btnDiv;
        private Label label2;
        private Label lblResult;
    }
}