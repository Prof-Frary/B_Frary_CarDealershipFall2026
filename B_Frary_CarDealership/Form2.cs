using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace B_Frary_CarDealership
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        // part 2
        public string AddOnPricesFile = "AddOnPrices.txt";
        

        private void btnReturn_Click(object sender, EventArgs e)
        {
            BFCarDealership.StandardAddOnPrice = decimal.Parse(txtStandardPrice.Text);  
            BFCarDealership.ExtrasAddOnPrice = decimal.Parse(txtExtrasPrice.Text);
            BFCarDealership.LuxuryAddOnPrice = decimal.Parse(txtLuxuryPrice.Text);

            StreamWriter sw = File.CreateText(AddOnPricesFile);
            sw.WriteLine(BFCarDealership.StandardAddOnPrice);
            sw.WriteLine(BFCarDealership.ExtrasAddOnPrice);
            sw.WriteLine(BFCarDealership.LuxuryAddOnPrice);
            sw.Close();
            this.Hide();
        }

        private void Form2_Shown(object sender, EventArgs e)
        {
            txtStandardPrice.Text = BFCarDealership.StandardAddOnPrice.ToString();
            txtExtrasPrice.Text = BFCarDealership.ExtrasAddOnPrice.ToString();
            txtLuxuryPrice.Text = BFCarDealership.LuxuryAddOnPrice.ToString();
        }
    }
}
