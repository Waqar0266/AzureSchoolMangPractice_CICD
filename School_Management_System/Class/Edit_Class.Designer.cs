
namespace School_Management_System.Class
{
    partial class Edit_Class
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
            this.classId_lbl = new System.Windows.Forms.Label();
            this.classId_txtbox = new System.Windows.Forms.TextBox();
            this.className_txtbox = new System.Windows.Forms.TextBox();
            this.className_lbl = new System.Windows.Forms.Label();
            this.section_txtbox = new System.Windows.Forms.TextBox();
            this.section_lbl = new System.Windows.Forms.Label();
            this.noStd_txtbox = new System.Windows.Forms.TextBox();
            this.noStd_lbl = new System.Windows.Forms.Label();
            this.noChairs_txtbox = new System.Windows.Forms.TextBox();
            this.noChairs_lbl = new System.Windows.Forms.Label();
            this.noTables_txtbox = new System.Windows.Forms.TextBox();
            this.noTable_lbl = new System.Windows.Forms.Label();
            this.classEdit_Btn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.classFee_txtbox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.classFeeError_lbl = new System.Windows.Forms.Label();
            this.errorSection_lbl = new System.Windows.Forms.Label();
            this.errorClassName_lbl = new System.Windows.Forms.Label();
            this.ManagementIcon_pictureBox = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.ManagementIcon_pictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // classId_lbl
            // 
            this.classId_lbl.AutoSize = true;
            this.classId_lbl.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.classId_lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.classId_lbl.Location = new System.Drawing.Point(210, 103);
            this.classId_lbl.Name = "classId_lbl";
            this.classId_lbl.Size = new System.Drawing.Size(67, 19);
            this.classId_lbl.TabIndex = 0;
            this.classId_lbl.Text = "Class Id";
            this.classId_lbl.Visible = false;
            this.classId_lbl.Click += new System.EventHandler(this.classId_Click);
            // 
            // classId_txtbox
            // 
            this.classId_txtbox.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.classId_txtbox.Location = new System.Drawing.Point(311, 103);
            this.classId_txtbox.Name = "classId_txtbox";
            this.classId_txtbox.ReadOnly = true;
            this.classId_txtbox.Size = new System.Drawing.Size(225, 27);
            this.classId_txtbox.TabIndex = 1;
            this.classId_txtbox.Visible = false;
            this.classId_txtbox.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // className_txtbox
            // 
            this.className_txtbox.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.className_txtbox.Location = new System.Drawing.Point(311, 153);
            this.className_txtbox.Name = "className_txtbox";
            this.className_txtbox.Size = new System.Drawing.Size(225, 27);
            this.className_txtbox.TabIndex = 3;
            this.className_txtbox.TextChanged += new System.EventHandler(this.className_txtbox_TextChanged);
            this.className_txtbox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.className_txtbox_KeyPress);
            // 
            // className_lbl
            // 
            this.className_lbl.AutoSize = true;
            this.className_lbl.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.className_lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.className_lbl.Location = new System.Drawing.Point(176, 153);
            this.className_lbl.Name = "className_lbl";
            this.className_lbl.Size = new System.Drawing.Size(112, 19);
            this.className_lbl.TabIndex = 2;
            this.className_lbl.Text = "Class Name:*";
            this.className_lbl.Click += new System.EventHandler(this.className_lbl_Click);
            // 
            // section_txtbox
            // 
            this.section_txtbox.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.section_txtbox.Location = new System.Drawing.Point(311, 204);
            this.section_txtbox.Name = "section_txtbox";
            this.section_txtbox.Size = new System.Drawing.Size(225, 27);
            this.section_txtbox.TabIndex = 5;
            this.section_txtbox.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            this.section_txtbox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.section_txtbox_KeyPress);
            // 
            // section_lbl
            // 
            this.section_lbl.AutoSize = true;
            this.section_lbl.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.section_lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.section_lbl.Location = new System.Drawing.Point(210, 207);
            this.section_lbl.Name = "section_lbl";
            this.section_lbl.Size = new System.Drawing.Size(76, 19);
            this.section_lbl.TabIndex = 4;
            this.section_lbl.Text = "Section:*";
            this.section_lbl.Click += new System.EventHandler(this.label2_Click);
            // 
            // noStd_txtbox
            // 
            this.noStd_txtbox.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.noStd_txtbox.Location = new System.Drawing.Point(311, 296);
            this.noStd_txtbox.Name = "noStd_txtbox";
            this.noStd_txtbox.Size = new System.Drawing.Size(225, 27);
            this.noStd_txtbox.TabIndex = 7;
            this.noStd_txtbox.TextChanged += new System.EventHandler(this.noStd_txtbox_TextChanged);
            this.noStd_txtbox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.noStd_txtbox_KeyPress);
            // 
            // noStd_lbl
            // 
            this.noStd_lbl.AutoSize = true;
            this.noStd_lbl.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.noStd_lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.noStd_lbl.Location = new System.Drawing.Point(176, 296);
            this.noStd_lbl.Name = "noStd_lbl";
            this.noStd_lbl.Size = new System.Drawing.Size(119, 19);
            this.noStd_lbl.TabIndex = 6;
            this.noStd_lbl.Text = "No Of Students";
            this.noStd_lbl.Click += new System.EventHandler(this.noStd_lbl_Click);
            // 
            // noChairs_txtbox
            // 
            this.noChairs_txtbox.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.noChairs_txtbox.Location = new System.Drawing.Point(311, 351);
            this.noChairs_txtbox.Name = "noChairs_txtbox";
            this.noChairs_txtbox.Size = new System.Drawing.Size(225, 27);
            this.noChairs_txtbox.TabIndex = 9;
            this.noChairs_txtbox.TextChanged += new System.EventHandler(this.noChairs_txtbox_TextChanged);
            this.noChairs_txtbox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.noChairs_txtbox_KeyPress);
            // 
            // noChairs_lbl
            // 
            this.noChairs_lbl.AutoSize = true;
            this.noChairs_lbl.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.noChairs_lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.noChairs_lbl.Location = new System.Drawing.Point(191, 351);
            this.noChairs_lbl.Name = "noChairs_lbl";
            this.noChairs_lbl.Size = new System.Drawing.Size(104, 19);
            this.noChairs_lbl.TabIndex = 8;
            this.noChairs_lbl.Text = "No Of Chairs";
            this.noChairs_lbl.Click += new System.EventHandler(this.label4_Click);
            // 
            // noTables_txtbox
            // 
            this.noTables_txtbox.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.noTables_txtbox.Location = new System.Drawing.Point(311, 397);
            this.noTables_txtbox.Name = "noTables_txtbox";
            this.noTables_txtbox.Size = new System.Drawing.Size(225, 27);
            this.noTables_txtbox.TabIndex = 11;
            this.noTables_txtbox.TextChanged += new System.EventHandler(this.noTables_txtbox_TextChanged);
            this.noTables_txtbox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.noTables_txtbox_KeyPress);
            // 
            // noTable_lbl
            // 
            this.noTable_lbl.AutoSize = true;
            this.noTable_lbl.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.noTable_lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.noTable_lbl.Location = new System.Drawing.Point(191, 397);
            this.noTable_lbl.Name = "noTable_lbl";
            this.noTable_lbl.Size = new System.Drawing.Size(105, 19);
            this.noTable_lbl.TabIndex = 10;
            this.noTable_lbl.Text = "No Of Tables";
            this.noTable_lbl.Click += new System.EventHandler(this.noTable_lbl_Click);
            // 
            // classEdit_Btn
            // 
            this.classEdit_Btn.BackColor = System.Drawing.Color.SteelBlue;
            this.classEdit_Btn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.classEdit_Btn.Font = new System.Drawing.Font("Century Gothic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.classEdit_Btn.ForeColor = System.Drawing.Color.White;
            this.classEdit_Btn.Location = new System.Drawing.Point(311, 455);
            this.classEdit_Btn.Name = "classEdit_Btn";
            this.classEdit_Btn.Size = new System.Drawing.Size(200, 52);
            this.classEdit_Btn.TabIndex = 12;
            this.classEdit_Btn.Text = "Edit";
            this.classEdit_Btn.UseVisualStyleBackColor = false;
            this.classEdit_Btn.Click += new System.EventHandler(this.classEdit_Btn_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.label1.Location = new System.Drawing.Point(340, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 25);
            this.label1.TabIndex = 13;
            this.label1.Text = "Edit Class";
            // 
            // classFee_txtbox
            // 
            this.classFee_txtbox.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.classFee_txtbox.Location = new System.Drawing.Point(312, 250);
            this.classFee_txtbox.Name = "classFee_txtbox";
            this.classFee_txtbox.Size = new System.Drawing.Size(225, 27);
            this.classFee_txtbox.TabIndex = 15;
            this.classFee_txtbox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.classFee_txtbox_KeyPress);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.label2.Location = new System.Drawing.Point(195, 258);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 19);
            this.label2.TabIndex = 14;
            this.label2.Text = "Class Fee:*";
            this.label2.Click += new System.EventHandler(this.label2_Click_1);
            // 
            // classFeeError_lbl
            // 
            this.classFeeError_lbl.AutoSize = true;
            this.classFeeError_lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.classFeeError_lbl.Location = new System.Drawing.Point(566, 258);
            this.classFeeError_lbl.Name = "classFeeError_lbl";
            this.classFeeError_lbl.Size = new System.Drawing.Size(112, 13);
            this.classFeeError_lbl.TabIndex = 18;
            this.classFeeError_lbl.Text = "Class fee is mandatory";
            this.classFeeError_lbl.Visible = false;
            // 
            // errorSection_lbl
            // 
            this.errorSection_lbl.AutoSize = true;
            this.errorSection_lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.errorSection_lbl.Location = new System.Drawing.Point(566, 212);
            this.errorSection_lbl.Name = "errorSection_lbl";
            this.errorSection_lbl.Size = new System.Drawing.Size(105, 13);
            this.errorSection_lbl.TabIndex = 17;
            this.errorSection_lbl.Text = "Section is mandatory";
            this.errorSection_lbl.Visible = false;
            // 
            // errorClassName_lbl
            // 
            this.errorClassName_lbl.AutoSize = true;
            this.errorClassName_lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.errorClassName_lbl.Location = new System.Drawing.Point(561, 153);
            this.errorClassName_lbl.Name = "errorClassName_lbl";
            this.errorClassName_lbl.Size = new System.Drawing.Size(126, 13);
            this.errorClassName_lbl.TabIndex = 16;
            this.errorClassName_lbl.Text = "Class name is mandatory ";
            this.errorClassName_lbl.Visible = false;
            // 
            // ManagementIcon_pictureBox
            // 
            this.ManagementIcon_pictureBox.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ManagementIcon_pictureBox.Location = new System.Drawing.Point(1, 12);
            this.ManagementIcon_pictureBox.Name = "ManagementIcon_pictureBox";
            this.ManagementIcon_pictureBox.Size = new System.Drawing.Size(100, 50);
            this.ManagementIcon_pictureBox.TabIndex = 19;
            this.ManagementIcon_pictureBox.TabStop = false;
            // 
            // Edit_Class
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 501);
            this.Controls.Add(this.ManagementIcon_pictureBox);
            this.Controls.Add(this.classFeeError_lbl);
            this.Controls.Add(this.errorSection_lbl);
            this.Controls.Add(this.errorClassName_lbl);
            this.Controls.Add(this.classFee_txtbox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.classEdit_Btn);
            this.Controls.Add(this.noTables_txtbox);
            this.Controls.Add(this.noTable_lbl);
            this.Controls.Add(this.noChairs_txtbox);
            this.Controls.Add(this.noChairs_lbl);
            this.Controls.Add(this.noStd_txtbox);
            this.Controls.Add(this.noStd_lbl);
            this.Controls.Add(this.section_txtbox);
            this.Controls.Add(this.section_lbl);
            this.Controls.Add(this.className_txtbox);
            this.Controls.Add(this.className_lbl);
            this.Controls.Add(this.classId_txtbox);
            this.Controls.Add(this.classId_lbl);
            this.Name = "Edit_Class";
            this.Text = "Edit_Class";
            this.Load += new System.EventHandler(this.Edit_Class_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ManagementIcon_pictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label classId_lbl;
        private System.Windows.Forms.TextBox classId_txtbox;
        private System.Windows.Forms.TextBox className_txtbox;
        private System.Windows.Forms.Label className_lbl;
        private System.Windows.Forms.TextBox section_txtbox;
        private System.Windows.Forms.Label section_lbl;
        private System.Windows.Forms.TextBox noStd_txtbox;
        private System.Windows.Forms.Label noStd_lbl;
        private System.Windows.Forms.TextBox noChairs_txtbox;
        private System.Windows.Forms.Label noChairs_lbl;
        private System.Windows.Forms.TextBox noTables_txtbox;
        private System.Windows.Forms.Label noTable_lbl;
        private System.Windows.Forms.Button classEdit_Btn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox classFee_txtbox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label classFeeError_lbl;
        private System.Windows.Forms.Label errorSection_lbl;
        private System.Windows.Forms.Label errorClassName_lbl;
        private System.Windows.Forms.PictureBox ManagementIcon_pictureBox;
    }
}