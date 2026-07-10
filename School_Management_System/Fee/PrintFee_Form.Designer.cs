
namespace School_Management_System.Fee
{
    partial class PrintFee_Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PrintFee_Form));
            this.slipStudentName_lbl = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.slipClassName_lbl = new System.Windows.Forms.Label();
            this.printFeeClassName_lbl = new System.Windows.Forms.Label();
            this.slipDate_lbl = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.slipTotalFee_lbl = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.slipDiscount_lbl = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.slipSubTotal = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.slipLastCharges_lbl = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.slipPaid_lbl = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.slipRemaining_lbl = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.richTextBox2 = new System.Windows.Forms.RichTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.Print_btn = new System.Windows.Forms.Button();
            this.ManagementIcon_pictureBox = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.ManagementIcon_pictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // slipStudentName_lbl
            // 
            this.slipStudentName_lbl.AutoSize = true;
            this.slipStudentName_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.slipStudentName_lbl.Location = new System.Drawing.Point(207, 104);
            this.slipStudentName_lbl.Name = "slipStudentName_lbl";
            this.slipStudentName_lbl.Size = new System.Drawing.Size(102, 18);
            this.slipStudentName_lbl.TabIndex = 5;
            this.slipStudentName_lbl.Text = "Student Name";
            this.slipStudentName_lbl.Click += new System.EventHandler(this.label5_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(53, 100);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(148, 24);
            this.label6.TabIndex = 4;
            this.label6.Text = "Student Name:";
            // 
            // slipClassName_lbl
            // 
            this.slipClassName_lbl.AutoSize = true;
            this.slipClassName_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.slipClassName_lbl.Location = new System.Drawing.Point(680, 104);
            this.slipClassName_lbl.Name = "slipClassName_lbl";
            this.slipClassName_lbl.Size = new System.Drawing.Size(90, 18);
            this.slipClassName_lbl.TabIndex = 7;
            this.slipClassName_lbl.Text = "Class Name";
            this.slipClassName_lbl.Click += new System.EventHandler(this.label7_Click);
            // 
            // printFeeClassName_lbl
            // 
            this.printFeeClassName_lbl.AutoSize = true;
            this.printFeeClassName_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.printFeeClassName_lbl.Location = new System.Drawing.Point(547, 100);
            this.printFeeClassName_lbl.Name = "printFeeClassName_lbl";
            this.printFeeClassName_lbl.Size = new System.Drawing.Size(127, 24);
            this.printFeeClassName_lbl.TabIndex = 6;
            this.printFeeClassName_lbl.Text = "Class Name:";
            // 
            // slipDate_lbl
            // 
            this.slipDate_lbl.AutoSize = true;
            this.slipDate_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.slipDate_lbl.Location = new System.Drawing.Point(207, 151);
            this.slipDate_lbl.Name = "slipDate_lbl";
            this.slipDate_lbl.Size = new System.Drawing.Size(39, 18);
            this.slipDate_lbl.TabIndex = 9;
            this.slipDate_lbl.Text = "Date";
            this.slipDate_lbl.Click += new System.EventHandler(this.label9_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.label10.Location = new System.Drawing.Point(85, 145);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(58, 24);
            this.label10.TabIndex = 8;
            this.label10.Text = "Date:";
            // 
            // slipTotalFee_lbl
            // 
            this.slipTotalFee_lbl.AutoSize = true;
            this.slipTotalFee_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.slipTotalFee_lbl.Location = new System.Drawing.Point(691, 149);
            this.slipTotalFee_lbl.Name = "slipTotalFee_lbl";
            this.slipTotalFee_lbl.Size = new System.Drawing.Size(70, 18);
            this.slipTotalFee_lbl.TabIndex = 11;
            this.slipTotalFee_lbl.Text = "Total Fee";
            this.slipTotalFee_lbl.Click += new System.EventHandler(this.label11_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.label12.Location = new System.Drawing.Point(547, 145);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(105, 24);
            this.label12.TabIndex = 10;
            this.label12.Text = "Total Fee:";
            // 
            // slipDiscount_lbl
            // 
            this.slipDiscount_lbl.AutoSize = true;
            this.slipDiscount_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.slipDiscount_lbl.Location = new System.Drawing.Point(207, 204);
            this.slipDiscount_lbl.Name = "slipDiscount_lbl";
            this.slipDiscount_lbl.Size = new System.Drawing.Size(67, 18);
            this.slipDiscount_lbl.TabIndex = 13;
            this.slipDiscount_lbl.Text = "Discount";
            this.slipDiscount_lbl.Click += new System.EventHandler(this.label13_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.label14.Location = new System.Drawing.Point(66, 198);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(97, 24);
            this.label14.TabIndex = 12;
            this.label14.Text = "Discount:";
            // 
            // slipSubTotal
            // 
            this.slipSubTotal.AutoSize = true;
            this.slipSubTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.slipSubTotal.Location = new System.Drawing.Point(691, 204);
            this.slipSubTotal.Name = "slipSubTotal";
            this.slipSubTotal.Size = new System.Drawing.Size(71, 18);
            this.slipSubTotal.TabIndex = 15;
            this.slipSubTotal.Text = "Sub Total";
            this.slipSubTotal.Click += new System.EventHandler(this.label15_Click);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.label16.Location = new System.Drawing.Point(547, 200);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(105, 24);
            this.label16.TabIndex = 14;
            this.label16.Text = "Sub Total:";
            // 
            // slipLastCharges_lbl
            // 
            this.slipLastCharges_lbl.AutoSize = true;
            this.slipLastCharges_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.slipLastCharges_lbl.Location = new System.Drawing.Point(207, 256);
            this.slipLastCharges_lbl.Name = "slipLastCharges_lbl";
            this.slipLastCharges_lbl.Size = new System.Drawing.Size(96, 18);
            this.slipLastCharges_lbl.TabIndex = 17;
            this.slipLastCharges_lbl.Text = "Last Charges";
            this.slipLastCharges_lbl.Click += new System.EventHandler(this.label17_Click);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.label18.Location = new System.Drawing.Point(28, 252);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(201, 24);
            this.label18.TabIndex = 16;
            this.label18.Text = "Last Month Charges:";
            // 
            // slipPaid_lbl
            // 
            this.slipPaid_lbl.AutoSize = true;
            this.slipPaid_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.slipPaid_lbl.Location = new System.Drawing.Point(691, 262);
            this.slipPaid_lbl.Name = "slipPaid_lbl";
            this.slipPaid_lbl.Size = new System.Drawing.Size(37, 18);
            this.slipPaid_lbl.TabIndex = 19;
            this.slipPaid_lbl.Text = "Paid";
            this.slipPaid_lbl.Click += new System.EventHandler(this.label19_Click);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.label20.Location = new System.Drawing.Point(565, 256);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(57, 24);
            this.label20.TabIndex = 18;
            this.label20.Text = "Paid:";
            // 
            // slipRemaining_lbl
            // 
            this.slipRemaining_lbl.AutoSize = true;
            this.slipRemaining_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.slipRemaining_lbl.Location = new System.Drawing.Point(210, 317);
            this.slipRemaining_lbl.Name = "slipRemaining_lbl";
            this.slipRemaining_lbl.Size = new System.Drawing.Size(78, 18);
            this.slipRemaining_lbl.TabIndex = 21;
            this.slipRemaining_lbl.Text = "Remaining";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(66, 313);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 24);
            this.label2.TabIndex = 20;
            this.label2.Text = "Remaining:";
            // 
            // richTextBox1
            // 
            this.richTextBox1.Location = new System.Drawing.Point(660, 337);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(236, 112);
            this.richTextBox1.TabIndex = 22;
            this.richTextBox1.Text = "";
            // 
            // richTextBox2
            // 
            this.richTextBox2.Location = new System.Drawing.Point(769, 337);
            this.richTextBox2.Name = "richTextBox2";
            this.richTextBox2.Size = new System.Drawing.Size(8, 24);
            this.richTextBox2.TabIndex = 23;
            this.richTextBox2.Text = "";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(536, 317);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 24);
            this.label1.TabIndex = 24;
            this.label1.Text = "Signature:";
            // 
            // printPreviewDialog1
            // 
            this.printPreviewDialog1.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.ClientSize = new System.Drawing.Size(400, 300);
            this.printPreviewDialog1.Document = this.printDocument1;
            this.printPreviewDialog1.Enabled = true;
            this.printPreviewDialog1.Icon = ((System.Drawing.Icon)(resources.GetObject("printPreviewDialog1.Icon")));
            this.printPreviewDialog1.Name = "printPreviewDialog1";
            this.printPreviewDialog1.Visible = false;
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // Print_btn
            // 
            this.Print_btn.Location = new System.Drawing.Point(725, 29);
            this.Print_btn.Name = "Print_btn";
            this.Print_btn.Size = new System.Drawing.Size(104, 23);
            this.Print_btn.TabIndex = 25;
            this.Print_btn.Text = "Print";
            this.Print_btn.UseVisualStyleBackColor = true;
            this.Print_btn.Click += new System.EventHandler(this.Print_btn_Click);
            // 
            // ManagementIcon_pictureBox
            // 
            this.ManagementIcon_pictureBox.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ManagementIcon_pictureBox.Location = new System.Drawing.Point(2, 2);
            this.ManagementIcon_pictureBox.Name = "ManagementIcon_pictureBox";
            this.ManagementIcon_pictureBox.Size = new System.Drawing.Size(100, 50);
            this.ManagementIcon_pictureBox.TabIndex = 26;
            this.ManagementIcon_pictureBox.TabStop = false;
            // 
            // PrintFee_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(903, 450);
            this.Controls.Add(this.ManagementIcon_pictureBox);
            this.Controls.Add(this.Print_btn);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.richTextBox2);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.slipRemaining_lbl);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.slipPaid_lbl);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.slipLastCharges_lbl);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.slipSubTotal);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.slipDiscount_lbl);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.slipTotalFee_lbl);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.slipDate_lbl);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.slipClassName_lbl);
            this.Controls.Add(this.printFeeClassName_lbl);
            this.Controls.Add(this.slipStudentName_lbl);
            this.Controls.Add(this.label6);
            this.Name = "PrintFee_Form";
            this.Text = "PrintFee_Form";
            this.Load += new System.EventHandler(this.PrintFee_Form_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ManagementIcon_pictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label printFeeClassName_lbl;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.RichTextBox richTextBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
        private System.Drawing.Printing.PrintDocument printDocument1;
        public System.Windows.Forms.Label slipStudentName_lbl;
        public System.Windows.Forms.Label slipClassName_lbl;
        public System.Windows.Forms.Label slipDate_lbl;
        public System.Windows.Forms.Label slipTotalFee_lbl;
        public System.Windows.Forms.Label slipDiscount_lbl;
        public System.Windows.Forms.Label slipSubTotal;
        public System.Windows.Forms.Label slipLastCharges_lbl;
        public System.Windows.Forms.Label slipPaid_lbl;
        public System.Windows.Forms.Label slipRemaining_lbl;
        private System.Windows.Forms.Button Print_btn;
        private System.Windows.Forms.PictureBox ManagementIcon_pictureBox;
    }
}