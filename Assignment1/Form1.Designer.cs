namespace Assignment1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblFirst = new Label();
            txtFname = new TextBox();
            lblLast = new Label();
            txtLname = new TextBox();
            lblHrs = new Label();
            txtHrs = new TextBox();
            btnSummarize = new Button();
            btnClear = new Button();
            sumDisp = new Label();
            SuspendLayout();
           
            lblFirst.AutoSize = true;
            lblFirst.Location = new Point(109, 43);
            lblFirst.Name = "lblFirst";
            lblFirst.Size = new Size(64, 15);
            lblFirst.TabIndex = 0;
            lblFirst.Text = "&First Name";
           
            txtFname.Location = new Point(109, 61);
            txtFname.Name = "txtFname";
            txtFname.Size = new Size(150, 23);
            txtFname.TabIndex = 1;
          
            lblLast.AutoSize = true;
            lblLast.Location = new Point(357, 43);
            lblLast.Name = "lblLast";
            lblLast.Size = new Size(63, 15);
            lblLast.TabIndex = 2;
            lblLast.Text = "&Last Name";
           
            txtLname.Location = new Point(357, 61);
            txtLname.Name = "txtLname";
            txtLname.Size = new Size(150, 23);
            txtLname.TabIndex = 3;
            
            lblHrs.AutoSize = true;
            lblHrs.Location = new Point(577, 43);
            lblHrs.Name = "lblHrs";
            lblHrs.Size = new Size(83, 15);
            lblHrs.TabIndex = 4;
            lblHrs.Text = "&Hours Worked";
            
            txtHrs.Location = new Point(577, 61);
            txtHrs.Name = "txtHrs";
            txtHrs.Size = new Size(100, 23);
            txtHrs.TabIndex = 5;
           
            btnSummarize.Location = new Point(115, 145);
            btnSummarize.Name = "btnSummarize";
            btnSummarize.Size = new Size(100, 30);
            btnSummarize.TabIndex = 6;
            btnSummarize.Text = "&Summarize";
            btnSummarize.UseVisualStyleBackColor = true;
            btnSummarize.Click += btnSummarize_Click;
            
            btnClear.Location = new Point(357, 145);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 30);
            btnClear.TabIndex = 7;
            btnClear.Text = "&Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
           
            sumDisp.AutoSize = false; 
            sumDisp.TextAlign = ContentAlignment.MiddleCenter;
            sumDisp.BorderStyle = BorderStyle.FixedSingle;
            sumDisp.Location = new Point(200, 250);
            sumDisp.Name = "sumDisp";
            sumDisp.Size = new Size(400, 50);
            sumDisp.TabIndex = 8;
            sumDisp.Text = "";
           
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(sumDisp);
            Controls.Add(btnClear);
            Controls.Add(btnSummarize);
            Controls.Add(txtHrs);
            Controls.Add(lblHrs);
            Controls.Add(txtLname);
            Controls.Add(lblLast);
            Controls.Add(txtFname);
            Controls.Add(lblFirst);
            Name = "Form1";
            Text = "Assignment 1 - Pay Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFirst;
        private TextBox txtFname;
        private Label lblLast;
        private TextBox txtLname;
        private Label lblHrs;
        private TextBox txtHrs;
        private Button btnSummarize;
        private Button btnClear;
        private Label sumDisp;
    }
}
