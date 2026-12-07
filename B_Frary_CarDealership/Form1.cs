namespace B_Frary_CarDealership
{
    public partial class Form1 : Form
    {
        //this is used in multiple procedures so must be class leve
        private string add_On_Type;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            rdoStandard.Checked = true;
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            // add code  from your project 
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtCarBasePrice.Clear();
            txtCustomerName.Clear();
            lstOutput.Items.Clear();
            rdoStandard.Checked = true;
            txtCustomerName.Focus();
        }

        
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            decimal baseCarPrice;
            string customerName;
           
        }
        private void rdoStandard_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoStandard.Checked)
            {
                add_On_Type = BFCarDealership.STANDARD;
            }
        }

        private void rdoExtras_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoExtras.Checked)
            {
                add_On_Type = BFCarDealership.EXTRAS;
            }
        }

      

        private void rdoLuxury_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoLuxury.Checked)
            {
                add_On_Type = BFCarDealership.LUXURY;
            }
        }
    }
}
