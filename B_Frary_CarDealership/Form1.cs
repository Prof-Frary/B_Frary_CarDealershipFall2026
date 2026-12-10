
namespace B_Frary_CarDealership
{
    public partial class Form1 : Form
    {
        // part 1
        //this is used in multiple procedures so must be class leve
      
       private string add_On_Type;
        // declaring the second Form object

        //part 2
        private Form2 settingsForm;

        private string CarTransOutput = "CarTransactionOutput.txt";

        private const int LISTBOX = 1;
        private const int FILE = 2;
        private const int BOTH = 3;
        
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // part 1
            rdoStandard.Checked = true;

            //part 2
            // creation of the second Form object
            settingsForm = new Form2();
            StreamReader sr;
            bool fileExists = false;
            int numTries = 0;
            const int MAX_TRIES = 3;
            do // post Test loop
            {
                try // try catch block to handle file not found exception
                {
                    numTries++;
                    sr = File.OpenText(settingsForm.AddOnPricesFile);
                    // if file exists the rest of this code runs 
                    fileExists = true;

                    string temp = sr.ReadLine();
                   // DogWalker.WalkServiceCost = decimal.Parse(temp);
                   BFCarDealership.StandardAddOnPrice = decimal.Parse(temp);
                    temp = sr.ReadLine();
                  //  DogWalker.ParkServiceCost = decimal.Parse(temp);
                  BFCarDealership.ExtrasAddOnPrice = decimal.Parse(temp);
                    temp = sr.ReadLine();
                  //  DogWalker.SittingServiceCost = decimal.Parse(temp);
                  BFCarDealership.LuxuryAddOnPrice = decimal.Parse(temp);
                    sr.Close();
                }
                catch (FileNotFoundException ex)
                {
                    // If the user tries to open the file more than a certain amount assume
                    // the file doesn't exist and populate the values with hardcoded values 
                    if (numTries <= MAX_TRIES)
                    {
                        // need the message box otherwise the user might be confused why they are getting the 
                        // OPenFile Dialog box
                        MessageBox.Show("The configuration file " + 
                            //secondForm.petServiceCFG +
                            settingsForm.AddOnPricesFile +
                            " was not found. Please select the file. \n The message was " + ex.Message,
                            "File Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        openFileDialog1.FileName = settingsForm.AddOnPricesFile;
                        openFileDialog1.InitialDirectory = Directory.GetCurrentDirectory();
                        openFileDialog1.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                        openFileDialog1.ShowDialog();
                        settingsForm.AddOnPricesFile = openFileDialog1.FileName;
                    }
                    else
                    {

                        // set default values and add message to listbox to let user know the default values are being used


                        fileExists = true;
                        outputMsg("The configuration file " + settingsForm.AddOnPricesFile +
                            " was not found after " + MAX_TRIES + " tries. Default values will be used.", LISTBOX);
                    }

                }
            } while (!fileExists);

        }


        private void btnQuit_Click(object sender, EventArgs e)
        {
            //part 1
            // add code  from your project 
            DialogResult buttonSelected;
            buttonSelected = MessageBox.Show("Are you sure you want to quit?", "Quitting...",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (buttonSelected == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // part 1
           
            txtCarBasePrice.Clear();
            txtCustomerName.Clear();
            lstOutput.Items.Clear();
            rdoStandard.Checked = true;
            txtCustomerName.Focus();
        }


        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // part 1
            decimal baseCarPrice;
            string customerName;

            // part 2
            bool isBasePriceValid = false;

            // 
            customerName = txtCustomerName.Text.Trim();
            isBasePriceValid = decimal.TryParse(txtCarBasePrice.Text, out baseCarPrice);
            if (isBasePriceValid)
            {
                BFCarDealership carDealership = new BFCarDealership(customerName, baseCarPrice, add_On_Type);
                outputMsg(carDealership.ToString(), BOTH);
            }
            else
            {
                outputMsg("Please enter a valid base price.", LISTBOX);
                txtCarBasePrice.Focus();
            }

        }
        // part 2
        private void outputMsg(string msg, int type)
        {
            StreamWriter sw;
            if (type == FILE || type == BOTH)
            {
                sw = File.AppendText(CarTransOutput);
                sw.WriteLine(msg);
                sw.Close();
            }
            if (type == LISTBOX || type == BOTH)
            {
                // this allows the code to use the tostring output without multiple calls to ope the file
                string[] lines = msg.Split('\n');
                for (int i = 0; i < lines.Length; i++)
                {
                    lstOutput.Items.Add(lines[i]);
                }

            }
        }
        //part 1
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

        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            settingsForm.ShowDialog();
        }

       
    }
}
