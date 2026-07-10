
namespace School_Management_System.Fee
{
    partial class Edit_Fee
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
            this.feePaidError_lbl = new System.Windows.Forms.Label();
            this.feeMonthError_lbl = new System.Windows.Forms.Label();
            this.feeStdError_lbl = new System.Windows.Forms.Label();
            this.feeClassError_lbl = new System.Windows.Forms.Label();
            this.generateFeeSlip_btn = new System.Windows.Forms.Button();
            this.feeMonth_txtbox = new System.Windows.Forms.TextBox();
            this.lblfee = new System.Windows.Forms.Label();
            this.feeEdit_btn = new System.Windows.Forms.Button();
            this.feeRemaining_lbl = new System.Windows.Forms.Label();
            this.feeSubTotal_lbl = new System.Windows.Forms.Label();
            this.feePaid_lbl = new System.Windows.Forms.Label();
            this.feeTotal_lbl = new System.Windows.Forms.Label();
            this.feeDiscount_lbl = new System.Windows.Forms.Label();
            this.feeLastMonthCharges_lbl = new System.Windows.Forms.Label();
            this.feeDate_lbl = new System.Windows.Forms.Label();
            this.feeMoth_lbl = new System.Windows.Forms.Label();
            this.feeDate_txtbox = new System.Windows.Forms.DateTimePicker();
            this.feeClassId_lbl = new System.Windows.Forms.Label();
            this.feeRemaining_txtbox = new System.Windows.Forms.TextBox();
            this.feeStd_comboBox = new System.Windows.Forms.ComboBox();
            this.feeSubTotal_txtbox = new System.Windows.Forms.TextBox();
            this.feeClassId_comboBox = new System.Windows.Forms.ComboBox();
            this.feeTotal_txtbox = new System.Windows.Forms.TextBox();
            this.feePaid_txtbox = new System.Windows.Forms.TextBox();
            this.feeDiscount_txtbox = new System.Windows.Forms.TextBox();
            this.feeLastMonthCharges_txtbox = new System.Windows.Forms.TextBox();
            this.feeStd_lbl = new System.Windows.Forms.Label();
            this.feeId_txtbox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // feePaidError_lbl
            // 
            this.feePaidError_lbl.AutoSize = true;
            this.feePaidError_lbl.Location = new System.Drawing.Point(182, 326);
            this.feePaidError_lbl.Name = "feePaidError_lbl";
            this.feePaidError_lbl.Size = new System.Drawing.Size(127, 13);
            this.feePaidError_lbl.TabIndex = 44;
            this.feePaidError_lbl.Text = "Please enter paid amount";
            this.feePaidError_lbl.Visible = false;
            // 
            // feeMonthError_lbl
            // 
            this.feeMonthError_lbl.AutoSize = true;
            this.feeMonthError_lbl.Location = new System.Drawing.Point(182, 165);
            this.feeMonthError_lbl.Name = "feeMonthError_lbl";
            this.feeMonthError_lbl.Size = new System.Drawing.Size(98, 13);
            this.feeMonthError_lbl.TabIndex = 43;
            this.feeMonthError_lbl.Text = "Please enter month";
            this.feeMonthError_lbl.Visible = false;
            // 
            // feeStdError_lbl
            // 
            this.feeStdError_lbl.AutoSize = true;
            this.feeStdError_lbl.Location = new System.Drawing.Point(579, 112);
            this.feeStdError_lbl.Name = "feeStdError_lbl";
            this.feeStdError_lbl.Size = new System.Drawing.Size(108, 13);
            this.feeStdError_lbl.TabIndex = 42;
            this.feeStdError_lbl.Text = "Please select student";
            this.feeStdError_lbl.Visible = false;
            // 
            // feeClassError_lbl
            // 
            this.feeClassError_lbl.AutoSize = true;
            this.feeClassError_lbl.Location = new System.Drawing.Point(182, 112);
            this.feeClassError_lbl.Name = "feeClassError_lbl";
            this.feeClassError_lbl.Size = new System.Drawing.Size(97, 13);
            this.feeClassError_lbl.TabIndex = 41;
            this.feeClassError_lbl.Text = "Please select class";
            this.feeClassError_lbl.Visible = false;
            // 
            // generateFeeSlip_btn
            // 
            this.generateFeeSlip_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.generateFeeSlip_btn.Location = new System.Drawing.Point(616, 22);
            this.generateFeeSlip_btn.Name = "generateFeeSlip_btn";
            this.generateFeeSlip_btn.Size = new System.Drawing.Size(155, 35);
            this.generateFeeSlip_btn.TabIndex = 40;
            this.generateFeeSlip_btn.Text = "Generate Slip";
            this.generateFeeSlip_btn.UseVisualStyleBackColor = true;
            this.generateFeeSlip_btn.Click += new System.EventHandler(this.generateFeeSlip_btn_Click);
            // 
            // feeMonth_txtbox
            // 
            this.feeMonth_txtbox.Location = new System.Drawing.Point(177, 136);
            this.feeMonth_txtbox.Name = "feeMonth_txtbox";
            this.feeMonth_txtbox.Size = new System.Drawing.Size(203, 20);
            this.feeMonth_txtbox.TabIndex = 39;
            this.feeMonth_txtbox.TextChanged += new System.EventHandler(this.feeMonth_txtbox_TextChanged);
            // 
            // lblfee
            // 
            this.lblfee.AutoSize = true;
            this.lblfee.Font = new System.Drawing.Font("Century Gothic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblfee.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.lblfee.Location = new System.Drawing.Point(350, 22);
            this.lblfee.Name = "lblfee";
            this.lblfee.Size = new System.Drawing.Size(90, 25);
            this.lblfee.TabIndex = 38;
            this.lblfee.Text = "Edit Fee";
            // 
            // feeEdit_btn
            // 
            this.feeEdit_btn.BackColor = System.Drawing.Color.SteelBlue;
            this.feeEdit_btn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.feeEdit_btn.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.feeEdit_btn.ForeColor = System.Drawing.Color.White;
            this.feeEdit_btn.Location = new System.Drawing.Point(296, 378);
            this.feeEdit_btn.Name = "feeEdit_btn";
            this.feeEdit_btn.Size = new System.Drawing.Size(257, 52);
            this.feeEdit_btn.TabIndex = 37;
            this.feeEdit_btn.Text = "Edit Fee";
            this.feeEdit_btn.UseVisualStyleBackColor = false;
            this.feeEdit_btn.Click += new System.EventHandler(this.feeEdit_btn_Click);
            // 
            // feeRemaining_lbl
            // 
            this.feeRemaining_lbl.AutoSize = true;
            this.feeRemaining_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.feeRemaining_lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.feeRemaining_lbl.Location = new System.Drawing.Point(469, 300);
            this.feeRemaining_lbl.Name = "feeRemaining_lbl";
            this.feeRemaining_lbl.Size = new System.Drawing.Size(95, 20);
            this.feeRemaining_lbl.TabIndex = 36;
            this.feeRemaining_lbl.Text = "Remaning:";
            // 
            // feeSubTotal_lbl
            // 
            this.feeSubTotal_lbl.AutoSize = true;
            this.feeSubTotal_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.feeSubTotal_lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.feeSubTotal_lbl.Location = new System.Drawing.Point(81, 240);
            this.feeSubTotal_lbl.Name = "feeSubTotal_lbl";
            this.feeSubTotal_lbl.Size = new System.Drawing.Size(91, 20);
            this.feeSubTotal_lbl.TabIndex = 35;
            this.feeSubTotal_lbl.Text = "Sub Total:";
            // 
            // feePaid_lbl
            // 
            this.feePaid_lbl.AutoSize = true;
            this.feePaid_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.feePaid_lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.feePaid_lbl.Location = new System.Drawing.Point(104, 300);
            this.feePaid_lbl.Name = "feePaid_lbl";
            this.feePaid_lbl.Size = new System.Drawing.Size(56, 20);
            this.feePaid_lbl.TabIndex = 32;
            this.feePaid_lbl.Text = "Paid*:";
            // 
            // feeTotal_lbl
            // 
            this.feeTotal_lbl.AutoSize = true;
            this.feeTotal_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.feeTotal_lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.feeTotal_lbl.Location = new System.Drawing.Point(79, 191);
            this.feeTotal_lbl.Name = "feeTotal_lbl";
            this.feeTotal_lbl.Size = new System.Drawing.Size(90, 20);
            this.feeTotal_lbl.TabIndex = 34;
            this.feeTotal_lbl.Text = "Total Fee:";
            // 
            // feeDiscount_lbl
            // 
            this.feeDiscount_lbl.AutoSize = true;
            this.feeDiscount_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.feeDiscount_lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.feeDiscount_lbl.Location = new System.Drawing.Point(479, 200);
            this.feeDiscount_lbl.Name = "feeDiscount_lbl";
            this.feeDiscount_lbl.Size = new System.Drawing.Size(85, 20);
            this.feeDiscount_lbl.TabIndex = 33;
            this.feeDiscount_lbl.Text = "Discount:";
            // 
            // feeLastMonthCharges_lbl
            // 
            this.feeLastMonthCharges_lbl.AutoSize = true;
            this.feeLastMonthCharges_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.feeLastMonthCharges_lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.feeLastMonthCharges_lbl.Location = new System.Drawing.Point(388, 243);
            this.feeLastMonthCharges_lbl.Name = "feeLastMonthCharges_lbl";
            this.feeLastMonthCharges_lbl.Size = new System.Drawing.Size(176, 20);
            this.feeLastMonthCharges_lbl.TabIndex = 31;
            this.feeLastMonthCharges_lbl.Text = "Last Month Charges:";
            // 
            // feeDate_lbl
            // 
            this.feeDate_lbl.AutoSize = true;
            this.feeDate_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.feeDate_lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.feeDate_lbl.Location = new System.Drawing.Point(500, 142);
            this.feeDate_lbl.Name = "feeDate_lbl";
            this.feeDate_lbl.Size = new System.Drawing.Size(53, 20);
            this.feeDate_lbl.TabIndex = 30;
            this.feeDate_lbl.Text = "Date:";
            // 
            // feeMoth_lbl
            // 
            this.feeMoth_lbl.AutoSize = true;
            this.feeMoth_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.feeMoth_lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.feeMoth_lbl.Location = new System.Drawing.Point(104, 136);
            this.feeMoth_lbl.Name = "feeMoth_lbl";
            this.feeMoth_lbl.Size = new System.Drawing.Size(71, 20);
            this.feeMoth_lbl.TabIndex = 29;
            this.feeMoth_lbl.Text = "Month*:";
            // 
            // feeDate_txtbox
            // 
            this.feeDate_txtbox.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.feeDate_txtbox.Location = new System.Drawing.Point(568, 136);
            this.feeDate_txtbox.Name = "feeDate_txtbox";
            this.feeDate_txtbox.Size = new System.Drawing.Size(203, 20);
            this.feeDate_txtbox.TabIndex = 27;
            // 
            // feeClassId_lbl
            // 
            this.feeClassId_lbl.AutoSize = true;
            this.feeClassId_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.feeClassId_lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.feeClassId_lbl.Location = new System.Drawing.Point(28, 89);
            this.feeClassId_lbl.Name = "feeClassId_lbl";
            this.feeClassId_lbl.Size = new System.Drawing.Size(141, 20);
            this.feeClassId_lbl.TabIndex = 28;
            this.feeClassId_lbl.Text = "Class Name-ID*:";
            // 
            // feeRemaining_txtbox
            // 
            this.feeRemaining_txtbox.Location = new System.Drawing.Point(570, 295);
            this.feeRemaining_txtbox.Name = "feeRemaining_txtbox";
            this.feeRemaining_txtbox.Size = new System.Drawing.Size(203, 20);
            this.feeRemaining_txtbox.TabIndex = 23;
            // 
            // feeStd_comboBox
            // 
            this.feeStd_comboBox.FormattingEnabled = true;
            this.feeStd_comboBox.Location = new System.Drawing.Point(568, 81);
            this.feeStd_comboBox.Name = "feeStd_comboBox";
            this.feeStd_comboBox.Size = new System.Drawing.Size(203, 21);
            this.feeStd_comboBox.TabIndex = 26;
            // 
            // feeSubTotal_txtbox
            // 
            this.feeSubTotal_txtbox.Location = new System.Drawing.Point(178, 237);
            this.feeSubTotal_txtbox.Name = "feeSubTotal_txtbox";
            this.feeSubTotal_txtbox.Size = new System.Drawing.Size(203, 20);
            this.feeSubTotal_txtbox.TabIndex = 22;
            // 
            // feeClassId_comboBox
            // 
            this.feeClassId_comboBox.FormattingEnabled = true;
            this.feeClassId_comboBox.Location = new System.Drawing.Point(177, 81);
            this.feeClassId_comboBox.Name = "feeClassId_comboBox";
            this.feeClassId_comboBox.Size = new System.Drawing.Size(203, 21);
            this.feeClassId_comboBox.TabIndex = 25;
            // 
            // feeTotal_txtbox
            // 
            this.feeTotal_txtbox.Location = new System.Drawing.Point(178, 188);
            this.feeTotal_txtbox.Name = "feeTotal_txtbox";
            this.feeTotal_txtbox.Size = new System.Drawing.Size(203, 20);
            this.feeTotal_txtbox.TabIndex = 21;
            this.feeTotal_txtbox.TextChanged += new System.EventHandler(this.feeTotal_txtbox_TextChanged);
            // 
            // feePaid_txtbox
            // 
            this.feePaid_txtbox.Location = new System.Drawing.Point(178, 297);
            this.feePaid_txtbox.Name = "feePaid_txtbox";
            this.feePaid_txtbox.Size = new System.Drawing.Size(203, 20);
            this.feePaid_txtbox.TabIndex = 20;
            this.feePaid_txtbox.TextChanged += new System.EventHandler(this.feePaid_txtbox_TextChanged);
            // 
            // feeDiscount_txtbox
            // 
            this.feeDiscount_txtbox.Location = new System.Drawing.Point(569, 194);
            this.feeDiscount_txtbox.Name = "feeDiscount_txtbox";
            this.feeDiscount_txtbox.Size = new System.Drawing.Size(203, 20);
            this.feeDiscount_txtbox.TabIndex = 19;
            this.feeDiscount_txtbox.TextChanged += new System.EventHandler(this.feeDiscount_txtbox_TextChanged_1);
            // 
            // feeLastMonthCharges_txtbox
            // 
            this.feeLastMonthCharges_txtbox.Location = new System.Drawing.Point(569, 243);
            this.feeLastMonthCharges_txtbox.Name = "feeLastMonthCharges_txtbox";
            this.feeLastMonthCharges_txtbox.Size = new System.Drawing.Size(203, 20);
            this.feeLastMonthCharges_txtbox.TabIndex = 24;
            // 
            // feeStd_lbl
            // 
            this.feeStd_lbl.AutoSize = true;
            this.feeStd_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.feeStd_lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.feeStd_lbl.Location = new System.Drawing.Point(405, 82);
            this.feeStd_lbl.Name = "feeStd_lbl";
            this.feeStd_lbl.Size = new System.Drawing.Size(161, 20);
            this.feeStd_lbl.TabIndex = 18;
            this.feeStd_lbl.Text = "Student Name-ID*:";
            // 
            // feeId_txtbox
            // 
            this.feeId_txtbox.Location = new System.Drawing.Point(112, 37);
            this.feeId_txtbox.Name = "feeId_txtbox";
            this.feeId_txtbox.Size = new System.Drawing.Size(203, 20);
            this.feeId_txtbox.TabIndex = 46;
            this.feeId_txtbox.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.label2.Location = new System.Drawing.Point(39, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 20);
            this.label2.TabIndex = 45;
            this.label2.Text = "Fee Id:";
            this.label2.Visible = false;
            // 
            // Edit_Fee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.feeId_txtbox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.feePaidError_lbl);
            this.Controls.Add(this.feeMonthError_lbl);
            this.Controls.Add(this.feeStdError_lbl);
            this.Controls.Add(this.feeClassError_lbl);
            this.Controls.Add(this.generateFeeSlip_btn);
            this.Controls.Add(this.feeMonth_txtbox);
            this.Controls.Add(this.lblfee);
            this.Controls.Add(this.feeEdit_btn);
            this.Controls.Add(this.feeRemaining_lbl);
            this.Controls.Add(this.feeSubTotal_lbl);
            this.Controls.Add(this.feePaid_lbl);
            this.Controls.Add(this.feeTotal_lbl);
            this.Controls.Add(this.feeDiscount_lbl);
            this.Controls.Add(this.feeLastMonthCharges_lbl);
            this.Controls.Add(this.feeDate_lbl);
            this.Controls.Add(this.feeMoth_lbl);
            this.Controls.Add(this.feeDate_txtbox);
            this.Controls.Add(this.feeClassId_lbl);
            this.Controls.Add(this.feeRemaining_txtbox);
            this.Controls.Add(this.feeStd_comboBox);
            this.Controls.Add(this.feeSubTotal_txtbox);
            this.Controls.Add(this.feeClassId_comboBox);
            this.Controls.Add(this.feeTotal_txtbox);
            this.Controls.Add(this.feePaid_txtbox);
            this.Controls.Add(this.feeDiscount_txtbox);
            this.Controls.Add(this.feeLastMonthCharges_txtbox);
            this.Controls.Add(this.feeStd_lbl);
            this.Name = "Edit_Fee";
            this.Text = "Edit_Fee";
            this.Load += new System.EventHandler(this.Edit_Fee_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label feePaidError_lbl;
        private System.Windows.Forms.Label feeMonthError_lbl;
        private System.Windows.Forms.Label feeStdError_lbl;
        private System.Windows.Forms.Label feeClassError_lbl;
        private System.Windows.Forms.Button generateFeeSlip_btn;
        private System.Windows.Forms.TextBox feeMonth_txtbox;
        private System.Windows.Forms.Label lblfee;
        private System.Windows.Forms.Button feeEdit_btn;
        private System.Windows.Forms.Label feeRemaining_lbl;
        private System.Windows.Forms.Label feeSubTotal_lbl;
        private System.Windows.Forms.Label feePaid_lbl;
        private System.Windows.Forms.Label feeTotal_lbl;
        private System.Windows.Forms.Label feeDiscount_lbl;
        private System.Windows.Forms.Label feeLastMonthCharges_lbl;
        private System.Windows.Forms.Label feeDate_lbl;
        private System.Windows.Forms.Label feeMoth_lbl;
        private System.Windows.Forms.DateTimePicker feeDate_txtbox;
        private System.Windows.Forms.Label feeClassId_lbl;
        private System.Windows.Forms.TextBox feeRemaining_txtbox;
        private System.Windows.Forms.ComboBox feeStd_comboBox;
        private System.Windows.Forms.TextBox feeSubTotal_txtbox;
        private System.Windows.Forms.ComboBox feeClassId_comboBox;
        private System.Windows.Forms.TextBox feeTotal_txtbox;
        private System.Windows.Forms.TextBox feePaid_txtbox;
        private System.Windows.Forms.TextBox feeDiscount_txtbox;
        private System.Windows.Forms.TextBox feeLastMonthCharges_txtbox;
        private System.Windows.Forms.Label feeStd_lbl;
        private System.Windows.Forms.TextBox feeId_txtbox;
        private System.Windows.Forms.Label label2;
    }
}