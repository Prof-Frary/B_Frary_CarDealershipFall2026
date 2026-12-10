namespace B_Frary_CarDealership
{
    partial class Form2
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            lblError = new Label();
            txtStandardPrice = new TextBox();
            txtExtrasPrice = new TextBox();
            txtLuxuryPrice = new TextBox();
            btnReturn = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(47, 38);
            label1.Name = "label1";
            label1.Size = new Size(334, 21);
            label1.TabIndex = 0;
            label1.Text = "This is where you can change prices of add ons";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(47, 89);
            label2.Name = "label2";
            label2.Size = new Size(83, 15);
            label2.TabIndex = 1;
            label2.Text = "Standard Price";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(55, 144);
            label3.Name = "label3";
            label3.Size = new Size(67, 15);
            label3.TabIndex = 2;
            label3.Text = "Extras Price";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(55, 214);
            label4.Name = "label4";
            label4.Size = new Size(72, 15);
            label4.TabIndex = 3;
            label4.Text = "Luxury Price";
            // 
            // lblError
            // 
            lblError.Location = new Point(158, 355);
            lblError.Name = "lblError";
            lblError.Size = new Size(100, 23);
            lblError.TabIndex = 4;
            // 
            // txtStandardPrice
            // 
            txtStandardPrice.Location = new Point(217, 86);
            txtStandardPrice.Name = "txtStandardPrice";
            txtStandardPrice.Size = new Size(100, 23);
            txtStandardPrice.TabIndex = 5;
            // 
            // txtExtrasPrice
            // 
            txtExtrasPrice.Location = new Point(217, 136);
            txtExtrasPrice.Name = "txtExtrasPrice";
            txtExtrasPrice.Size = new Size(100, 23);
            txtExtrasPrice.TabIndex = 6;
            // 
            // txtLuxuryPrice
            // 
            txtLuxuryPrice.Location = new Point(217, 206);
            txtLuxuryPrice.Name = "txtLuxuryPrice";
            txtLuxuryPrice.Size = new Size(100, 23);
            txtLuxuryPrice.TabIndex = 7;
            // 
            // btnReturn
            // 
            btnReturn.Location = new Point(183, 280);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(75, 23);
            btnReturn.TabIndex = 8;
            btnReturn.Text = "&Return";
            btnReturn.UseVisualStyleBackColor = true;
            btnReturn.Click += btnReturn_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(498, 450);
            Controls.Add(btnReturn);
            Controls.Add(txtLuxuryPrice);
            Controls.Add(txtExtrasPrice);
            Controls.Add(txtStandardPrice);
            Controls.Add(lblError);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form2";
            Text = "Add-On Price Settings";
            Shown += Form2_Shown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lblError;
        private TextBox txtStandardPrice;
        private TextBox txtExtrasPrice;
        private TextBox txtLuxuryPrice;
        private Button btnReturn;
    }
}