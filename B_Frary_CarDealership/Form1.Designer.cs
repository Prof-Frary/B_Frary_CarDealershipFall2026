namespace B_Frary_CarDealership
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            groupBox1 = new GroupBox();
            rdoLuxury = new RadioButton();
            rdoExtras = new RadioButton();
            rdoStandard = new RadioButton();
            txtCustomerName = new TextBox();
            txtCarBasePrice = new TextBox();
            lstOutput = new ListBox();
            btnCalculateTotal = new Button();
            btnClear = new Button();
            btnQuit = new Button();
            menuStrip1 = new MenuStrip();
            settingsToolStripMenuItem = new ToolStripMenuItem();
            openFileDialog1 = new OpenFileDialog();
            groupBox1.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(183, 23);
            label1.Name = "label1";
            label1.Size = new Size(200, 21);
            label1.TabIndex = 0;
            label1.Text = "Car Purchase Transaction";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(38, 151);
            label2.Name = "label2";
            label2.Size = new Size(94, 15);
            label2.TabIndex = 1;
            label2.Text = "Customer Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 206);
            label3.Name = "label3";
            label3.Size = new Size(81, 15);
            label3.TabIndex = 2;
            label3.Text = "Car Base Price";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rdoLuxury);
            groupBox1.Controls.Add(rdoExtras);
            groupBox1.Controls.Add(rdoStandard);
            groupBox1.Location = new Point(38, 47);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(522, 67);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Add-On Packaages";
            // 
            // rdoLuxury
            // 
            rdoLuxury.AutoSize = true;
            rdoLuxury.Location = new Point(420, 32);
            rdoLuxury.Name = "rdoLuxury";
            rdoLuxury.Size = new Size(61, 19);
            rdoLuxury.TabIndex = 13;
            rdoLuxury.TabStop = true;
            rdoLuxury.Text = "Luxury";
            rdoLuxury.UseVisualStyleBackColor = true;
            rdoLuxury.CheckedChanged += rdoLuxury_CheckedChanged;
            // 
            // rdoExtras
            // 
            rdoExtras.AutoSize = true;
            rdoExtras.Location = new Point(229, 30);
            rdoExtras.Name = "rdoExtras";
            rdoExtras.Size = new Size(56, 19);
            rdoExtras.TabIndex = 12;
            rdoExtras.TabStop = true;
            rdoExtras.Text = "Extras";
            rdoExtras.UseVisualStyleBackColor = true;
            rdoExtras.CheckedChanged += rdoExtras_CheckedChanged;
            // 
            // rdoStandard
            // 
            rdoStandard.AutoSize = true;
            rdoStandard.Location = new Point(28, 32);
            rdoStandard.Name = "rdoStandard";
            rdoStandard.Size = new Size(72, 19);
            rdoStandard.TabIndex = 11;
            rdoStandard.TabStop = true;
            rdoStandard.Text = "Standard";
            rdoStandard.UseVisualStyleBackColor = true;
            rdoStandard.CheckedChanged += rdoStandard_CheckedChanged;
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(173, 143);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(100, 23);
            txtCustomerName.TabIndex = 0;
            // 
            // txtCarBasePrice
            // 
            txtCarBasePrice.Location = new Point(173, 206);
            txtCarBasePrice.Name = "txtCarBasePrice";
            txtCarBasePrice.Size = new Size(100, 23);
            txtCarBasePrice.TabIndex = 5;
            txtCarBasePrice.TextChanged += txtCarBasePrice_TextChanged;
            // 
            // lstOutput
            // 
            lstOutput.FormattingEnabled = true;
            lstOutput.Location = new Point(38, 291);
            lstOutput.Name = "lstOutput";
            lstOutput.Size = new Size(557, 94);
            lstOutput.TabIndex = 6;
            lstOutput.TabStop = false;
            // 
            // btnCalculateTotal
            // 
            btnCalculateTotal.Location = new Point(79, 417);
            btnCalculateTotal.Name = "btnCalculateTotal";
            btnCalculateTotal.Size = new Size(83, 57);
            btnCalculateTotal.TabIndex = 7;
            btnCalculateTotal.Text = "Calculate &Total";
            btnCalculateTotal.UseVisualStyleBackColor = true;
            btnCalculateTotal.Click += btnCalculate_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(253, 417);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(83, 57);
            btnClear.TabIndex = 8;
            btnClear.Text = "&Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnQuit
            // 
            btnQuit.Location = new Point(434, 420);
            btnQuit.Name = "btnQuit";
            btnQuit.Size = new Size(83, 57);
            btnQuit.TabIndex = 9;
            btnQuit.Text = "&Quit";
            btnQuit.UseVisualStyleBackColor = true;
            btnQuit.Click += btnQuit_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { settingsToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(627, 24);
            menuStrip1.TabIndex = 11;
            menuStrip1.Text = "menuStrip1";
            // 
            // settingsToolStripMenuItem
            // 
            settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            settingsToolStripMenuItem.Size = new Size(61, 20);
            settingsToolStripMenuItem.Text = "Settings";
            settingsToolStripMenuItem.Click += settingsToolStripMenuItem_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(627, 517);
            Controls.Add(btnQuit);
            Controls.Add(btnClear);
            Controls.Add(btnCalculateTotal);
            Controls.Add(lstOutput);
            Controls.Add(txtCarBasePrice);
            Controls.Add(txtCustomerName);
            Controls.Add(groupBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Farry's Car Dealership";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private GroupBox groupBox1;
        private RadioButton rdoLuxury;
        private RadioButton rdoExtras;
        private RadioButton rdoStandard;
        private TextBox txtCustomerName;
        private TextBox txtCarBasePrice;
        private ListBox lstOutput;
        private Button btnCalculateTotal;
        private Button btnClear;
        private Button btnQuit;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem settingsToolStripMenuItem;
        private OpenFileDialog openFileDialog1;
    }
}
