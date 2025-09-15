using System;
using System.Drawing; 
using System.Windows.Forms;

namespace Assignment1
{
    public partial class Form1 : Form
    {
       
        private const decimal HOURLY_RATE = 10.50m;

        public Form1()
        {
            InitializeComponent();
        }

        
        private void btnSummarize_Click(object sender, EventArgs e)
        {
            
            string fName = txtFname.Text;
            string lName = txtLname.Text;

            try
            {
               
                int hours = int.Parse(txtHrs.Text);

               
                decimal pay = hours * HOURLY_RATE;

                
                sumDisp.ForeColor = Color.Black;

                
                sumDisp.Text = $"{fName} {lName} worked {hours} hours at {HOURLY_RATE:C} an hour for a total of {pay:C}.";
            }
            catch (Exception)
            {
               
                sumDisp.ForeColor = Color.Red;
                sumDisp.Text = "Please enter a valid whole number of hours.";
            }
        }

        
        private void btnClear_Click(object sender, EventArgs e)
        {
           
            txtFname.Text = "";
            txtLname.Text = "";
            txtHrs.Text = "";
            sumDisp.Text = "";

           
            sumDisp.ForeColor = Color.Black;

           
            txtFname.Focus();
        }
    }
}
