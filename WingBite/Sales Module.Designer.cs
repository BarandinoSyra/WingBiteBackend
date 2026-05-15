namespace WingBite
{
    partial class Sales_Module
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
            this.panelSalesTransaction = new System.Windows.Forms.Panel();
            this.btnOrderEntry = new System.Windows.Forms.Button();
            this.btnPayment = new System.Windows.Forms.Button();
            this.btnTransactionHistory = new System.Windows.Forms.Button();
            this.lblSalesTransaction = new System.Windows.Forms.Label();
            this.picboxSalesTransaction = new System.Windows.Forms.PictureBox();
            this.btnBack = new System.Windows.Forms.Button();
            this.panelSalesTransaction.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picboxSalesTransaction)).BeginInit();
            this.SuspendLayout();
            // 
            // panelSalesTransaction
            // 
            this.panelSalesTransaction.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(48)))), ((int)(((byte)(79)))));
            this.panelSalesTransaction.Controls.Add(this.btnOrderEntry);
            this.panelSalesTransaction.Controls.Add(this.btnPayment);
            this.panelSalesTransaction.Controls.Add(this.btnTransactionHistory);
            this.panelSalesTransaction.Location = new System.Drawing.Point(264, 153);
            this.panelSalesTransaction.Name = "panelSalesTransaction";
            this.panelSalesTransaction.Size = new System.Drawing.Size(234, 149);
            this.panelSalesTransaction.TabIndex = 11;
            // 
            // btnOrderEntry
            // 
            this.btnOrderEntry.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(237)))), ((int)(((byte)(221)))));
            this.btnOrderEntry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrderEntry.Font = new System.Drawing.Font("Book Antiqua", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOrderEntry.Location = new System.Drawing.Point(18, 18);
            this.btnOrderEntry.Name = "btnOrderEntry";
            this.btnOrderEntry.Size = new System.Drawing.Size(200, 33);
            this.btnOrderEntry.TabIndex = 6;
            this.btnOrderEntry.Text = "ORDER ENTRY FORM";
            this.btnOrderEntry.UseVisualStyleBackColor = false;
            this.btnOrderEntry.Click += new System.EventHandler(this.btnOrderEntry_Click);
            // 
            // btnPayment
            // 
            this.btnPayment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(237)))), ((int)(((byte)(221)))));
            this.btnPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPayment.Font = new System.Drawing.Font("Book Antiqua", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPayment.Location = new System.Drawing.Point(18, 57);
            this.btnPayment.Name = "btnPayment";
            this.btnPayment.Size = new System.Drawing.Size(200, 33);
            this.btnPayment.TabIndex = 5;
            this.btnPayment.Text = "PAYMENT FORM";
            this.btnPayment.UseVisualStyleBackColor = false;
            this.btnPayment.Click += new System.EventHandler(this.btnPayment_Click);
            // 
            // btnTransactionHistory
            // 
            this.btnTransactionHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(237)))), ((int)(((byte)(221)))));
            this.btnTransactionHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTransactionHistory.Font = new System.Drawing.Font("Book Antiqua", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTransactionHistory.Location = new System.Drawing.Point(18, 96);
            this.btnTransactionHistory.Name = "btnTransactionHistory";
            this.btnTransactionHistory.Size = new System.Drawing.Size(200, 33);
            this.btnTransactionHistory.TabIndex = 4;
            this.btnTransactionHistory.Text = "TRANSACTION HISTORY";
            this.btnTransactionHistory.UseVisualStyleBackColor = false;
            this.btnTransactionHistory.Click += new System.EventHandler(this.btnTransactionHistory_Click);
            // 
            // lblSalesTransaction
            // 
            this.lblSalesTransaction.AutoSize = true;
            this.lblSalesTransaction.Font = new System.Drawing.Font("Stencil", 19F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSalesTransaction.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(79)))));
            this.lblSalesTransaction.Location = new System.Drawing.Point(306, 55);
            this.lblSalesTransaction.Name = "lblSalesTransaction";
            this.lblSalesTransaction.Size = new System.Drawing.Size(266, 31);
            this.lblSalesTransaction.TabIndex = 13;
            this.lblSalesTransaction.Text = "SALES TRANSACTION";
            // 
            // picboxSalesTransaction
            // 
            this.picboxSalesTransaction.Image = global::WingBite.Properties.Resources.asdfdg_removebg_preview1;
            this.picboxSalesTransaction.Location = new System.Drawing.Point(198, 34);
            this.picboxSalesTransaction.Name = "picboxSalesTransaction";
            this.picboxSalesTransaction.Size = new System.Drawing.Size(102, 74);
            this.picboxSalesTransaction.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picboxSalesTransaction.TabIndex = 14;
            this.picboxSalesTransaction.TabStop = false;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.Maroon;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(21, 499);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(96, 35);
            this.btnBack.TabIndex = 25;
            this.btnBack.Text = "BACK";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // Sales_Module
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(237)))), ((int)(((byte)(221)))));
            this.ClientSize = new System.Drawing.Size(800, 550);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.picboxSalesTransaction);
            this.Controls.Add(this.lblSalesTransaction);
            this.Controls.Add(this.panelSalesTransaction);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Sales_Module";
            this.Text = "Sales_Module";
            this.panelSalesTransaction.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picboxSalesTransaction)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel panelSalesTransaction;
        private System.Windows.Forms.Button btnOrderEntry;
        private System.Windows.Forms.Button btnPayment;
        private System.Windows.Forms.Button btnTransactionHistory;
        private System.Windows.Forms.PictureBox picboxSalesTransaction;
        private System.Windows.Forms.Label lblSalesTransaction;
        private System.Windows.Forms.Button btnBack;
    }
}