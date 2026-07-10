namespace School_Management_System.Teacher
{
    partial class Teacher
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
            this.lbltchr = new System.Windows.Forms.Label();
            this.teacherName_txtbox = new System.Windows.Forms.TextBox();
            this.teacherDob_dateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.teacherFather_txtbox = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.teacherJoiinDate_dateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.teacherQualification_txtbox = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.teacherCellNo_maskedTextBox = new System.Windows.Forms.MaskedTextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.teacherCnic_maskedTextBox = new System.Windows.Forms.MaskedTextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.teacherDescription_richTextBox = new System.Windows.Forms.RichTextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.teacherImage_pictureBox = new System.Windows.Forms.PictureBox();
            this.teacherAdd_btn = new System.Windows.Forms.Button();
            this.teacherImage_button = new System.Windows.Forms.Button();
            this.errorTeacherName_lbl = new System.Windows.Forms.Label();
            this.errorTeacherJoinDate_lbl = new System.Windows.Forms.Label();
            this.errorTeacherQualification_lbl = new System.Windows.Forms.Label();
            this.errorTeacherCellNo_lbl = new System.Windows.Forms.Label();
            this.errorTeacherCnic_lbl = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.teacherImage_pictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // lbltchr
            // 
            this.lbltchr.AutoSize = true;
            this.lbltchr.Font = new System.Drawing.Font("Century Gothic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltchr.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.lbltchr.Location = new System.Drawing.Point(283, 19);
            this.lbltchr.Name = "lbltchr";
            this.lbltchr.Size = new System.Drawing.Size(196, 25);
            this.lbltchr.TabIndex = 0;
            this.lbltchr.Text = "Add New Teacher";
            // 
            // teacherName_txtbox
            // 
            this.teacherName_txtbox.Location = new System.Drawing.Point(118, 88);
            this.teacherName_txtbox.Name = "teacherName_txtbox";
            this.teacherName_txtbox.Size = new System.Drawing.Size(169, 27);
            this.teacherName_txtbox.TabIndex = 2;
            this.teacherName_txtbox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.teacherName_txtbox_KeyPress);
            // 
            // teacherDob_dateTimePicker
            // 
            this.teacherDob_dateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.teacherDob_dateTimePicker.Location = new System.Drawing.Point(457, 149);
            this.teacherDob_dateTimePicker.Name = "teacherDob_dateTimePicker";
            this.teacherDob_dateTimePicker.Size = new System.Drawing.Size(169, 27);
            this.teacherDob_dateTimePicker.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.label2.Location = new System.Drawing.Point(50, 92);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 19);
            this.label2.TabIndex = 4;
            this.label2.Text = "Name*:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // teacherFather_txtbox
            // 
            this.teacherFather_txtbox.Location = new System.Drawing.Point(459, 92);
            this.teacherFather_txtbox.Name = "teacherFather_txtbox";
            this.teacherFather_txtbox.Size = new System.Drawing.Size(169, 27);
            this.teacherFather_txtbox.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.label3.Location = new System.Drawing.Point(339, 92);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(114, 19);
            this.label3.TabIndex = 4;
            this.label3.Text = "Father Name:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.label5.Location = new System.Drawing.Point(405, 155);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(46, 19);
            this.label5.TabIndex = 6;
            this.label5.Text = "DOB:";
            // 
            // teacherJoiinDate_dateTimePicker
            // 
            this.teacherJoiinDate_dateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.teacherJoiinDate_dateTimePicker.Location = new System.Drawing.Point(116, 207);
            this.teacherJoiinDate_dateTimePicker.Name = "teacherJoiinDate_dateTimePicker";
            this.teacherJoiinDate_dateTimePicker.Size = new System.Drawing.Size(169, 27);
            this.teacherJoiinDate_dateTimePicker.TabIndex = 3;
            this.teacherJoiinDate_dateTimePicker.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.teacherJoiinDate_dateTimePicker_KeyPress);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.label6.Location = new System.Drawing.Point(18, 211);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(92, 19);
            this.label6.TabIndex = 6;
            this.label6.Text = "Join Date*:";
            // 
            // teacherQualification_txtbox
            // 
            this.teacherQualification_txtbox.Location = new System.Drawing.Point(457, 207);
            this.teacherQualification_txtbox.Name = "teacherQualification_txtbox";
            this.teacherQualification_txtbox.Size = new System.Drawing.Size(169, 27);
            this.teacherQualification_txtbox.TabIndex = 2;
            this.teacherQualification_txtbox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.teacherQualification_txtbox_KeyPress);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.label7.Location = new System.Drawing.Point(332, 213);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(119, 19);
            this.label7.TabIndex = 4;
            this.label7.Text = "Qualification*:";
            // 
            // teacherCellNo_maskedTextBox
            // 
            this.teacherCellNo_maskedTextBox.Location = new System.Drawing.Point(117, 275);
            this.teacherCellNo_maskedTextBox.Mask = "0000-0000000";
            this.teacherCellNo_maskedTextBox.Name = "teacherCellNo_maskedTextBox";
            this.teacherCellNo_maskedTextBox.Size = new System.Drawing.Size(169, 27);
            this.teacherCellNo_maskedTextBox.TabIndex = 7;
            this.teacherCellNo_maskedTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.teacherCellNo_maskedTextBox_KeyPress);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.label8.Location = new System.Drawing.Point(42, 282);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(76, 19);
            this.label8.TabIndex = 8;
            this.label8.Text = "Cell No*:";
            // 
            // teacherCnic_maskedTextBox
            // 
            this.teacherCnic_maskedTextBox.Location = new System.Drawing.Point(116, 146);
            this.teacherCnic_maskedTextBox.Mask = "00000-0000000-0";
            this.teacherCnic_maskedTextBox.Name = "teacherCnic_maskedTextBox";
            this.teacherCnic_maskedTextBox.Size = new System.Drawing.Size(169, 27);
            this.teacherCnic_maskedTextBox.TabIndex = 7;
            this.teacherCnic_maskedTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.teacherCnic_maskedTextBox_KeyPress);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.label9.Location = new System.Drawing.Point(50, 155);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(60, 19);
            this.label9.TabIndex = 8;
            this.label9.Text = "CNIC*:";
            // 
            // teacherDescription_richTextBox
            // 
            this.teacherDescription_richTextBox.Location = new System.Drawing.Point(118, 343);
            this.teacherDescription_richTextBox.Name = "teacherDescription_richTextBox";
            this.teacherDescription_richTextBox.Size = new System.Drawing.Size(510, 96);
            this.teacherDescription_richTextBox.TabIndex = 9;
            this.teacherDescription_richTextBox.Text = "";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.label10.Location = new System.Drawing.Point(12, 367);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(102, 19);
            this.label10.TabIndex = 10;
            this.label10.Text = "Descripition:";
            // 
            // teacherImage_pictureBox
            // 
            this.teacherImage_pictureBox.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.teacherImage_pictureBox.Location = new System.Drawing.Point(654, 92);
            this.teacherImage_pictureBox.Name = "teacherImage_pictureBox";
            this.teacherImage_pictureBox.Size = new System.Drawing.Size(193, 156);
            this.teacherImage_pictureBox.TabIndex = 11;
            this.teacherImage_pictureBox.TabStop = false;
            // 
            // teacherAdd_btn
            // 
            this.teacherAdd_btn.BackColor = System.Drawing.Color.SteelBlue;
            this.teacherAdd_btn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.teacherAdd_btn.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.teacherAdd_btn.ForeColor = System.Drawing.Color.White;
            this.teacherAdd_btn.Location = new System.Drawing.Point(252, 454);
            this.teacherAdd_btn.Name = "teacherAdd_btn";
            this.teacherAdd_btn.Size = new System.Drawing.Size(200, 52);
            this.teacherAdd_btn.TabIndex = 12;
            this.teacherAdd_btn.Text = "Add Teacher";
            this.teacherAdd_btn.UseVisualStyleBackColor = false;
            this.teacherAdd_btn.Click += new System.EventHandler(this.teacherAdd_btn_Click);
            // 
            // teacherImage_button
            // 
            this.teacherImage_button.BackColor = System.Drawing.Color.SteelBlue;
            this.teacherImage_button.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.teacherImage_button.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.teacherImage_button.ForeColor = System.Drawing.Color.White;
            this.teacherImage_button.Location = new System.Drawing.Point(668, 264);
            this.teacherImage_button.Name = "teacherImage_button";
            this.teacherImage_button.Size = new System.Drawing.Size(167, 54);
            this.teacherImage_button.TabIndex = 13;
            this.teacherImage_button.Text = "Upload";
            this.teacherImage_button.UseVisualStyleBackColor = false;
            this.teacherImage_button.Click += new System.EventHandler(this.button1_Click);
            // 
            // errorTeacherName_lbl
            // 
            this.errorTeacherName_lbl.AutoSize = true;
            this.errorTeacherName_lbl.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errorTeacherName_lbl.ForeColor = System.Drawing.Color.Red;
            this.errorTeacherName_lbl.Location = new System.Drawing.Point(115, 118);
            this.errorTeacherName_lbl.Name = "errorTeacherName_lbl";
            this.errorTeacherName_lbl.Size = new System.Drawing.Size(162, 17);
            this.errorTeacherName_lbl.TabIndex = 14;
            this.errorTeacherName_lbl.Text = "Teacher Name is Required";
            this.errorTeacherName_lbl.Visible = false;
            // 
            // errorTeacherJoinDate_lbl
            // 
            this.errorTeacherJoinDate_lbl.AutoSize = true;
            this.errorTeacherJoinDate_lbl.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errorTeacherJoinDate_lbl.ForeColor = System.Drawing.Color.Red;
            this.errorTeacherJoinDate_lbl.Location = new System.Drawing.Point(114, 237);
            this.errorTeacherJoinDate_lbl.Name = "errorTeacherJoinDate_lbl";
            this.errorTeacherJoinDate_lbl.Size = new System.Drawing.Size(201, 17);
            this.errorTeacherJoinDate_lbl.TabIndex = 16;
            this.errorTeacherJoinDate_lbl.Text = "Teacher Joining Date is Required";
            this.errorTeacherJoinDate_lbl.Visible = false;
            // 
            // errorTeacherQualification_lbl
            // 
            this.errorTeacherQualification_lbl.AutoSize = true;
            this.errorTeacherQualification_lbl.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errorTeacherQualification_lbl.ForeColor = System.Drawing.Color.Red;
            this.errorTeacherQualification_lbl.Location = new System.Drawing.Point(445, 237);
            this.errorTeacherQualification_lbl.Name = "errorTeacherQualification_lbl";
            this.errorTeacherQualification_lbl.Size = new System.Drawing.Size(203, 17);
            this.errorTeacherQualification_lbl.TabIndex = 17;
            this.errorTeacherQualification_lbl.Text = "Teacher Qualification is Required";
            this.errorTeacherQualification_lbl.Visible = false;
            // 
            // errorTeacherCellNo_lbl
            // 
            this.errorTeacherCellNo_lbl.AutoSize = true;
            this.errorTeacherCellNo_lbl.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errorTeacherCellNo_lbl.ForeColor = System.Drawing.Color.Red;
            this.errorTeacherCellNo_lbl.Location = new System.Drawing.Point(118, 305);
            this.errorTeacherCellNo_lbl.Name = "errorTeacherCellNo_lbl";
            this.errorTeacherCellNo_lbl.Size = new System.Drawing.Size(169, 17);
            this.errorTeacherCellNo_lbl.TabIndex = 18;
            this.errorTeacherCellNo_lbl.Text = "Teacher Cell No is Required";
            this.errorTeacherCellNo_lbl.Visible = false;
            // 
            // errorTeacherCnic_lbl
            // 
            this.errorTeacherCnic_lbl.AutoSize = true;
            this.errorTeacherCnic_lbl.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errorTeacherCnic_lbl.ForeColor = System.Drawing.Color.Red;
            this.errorTeacherCnic_lbl.Location = new System.Drawing.Point(114, 177);
            this.errorTeacherCnic_lbl.Name = "errorTeacherCnic_lbl";
            this.errorTeacherCnic_lbl.Size = new System.Drawing.Size(153, 17);
            this.errorTeacherCnic_lbl.TabIndex = 19;
            this.errorTeacherCnic_lbl.Text = "Teacher Cnic is Required";
            this.errorTeacherCnic_lbl.Visible = false;
            // 
            // Teacher
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(859, 510);
            this.Controls.Add(this.errorTeacherCnic_lbl);
            this.Controls.Add(this.errorTeacherCellNo_lbl);
            this.Controls.Add(this.errorTeacherQualification_lbl);
            this.Controls.Add(this.errorTeacherJoinDate_lbl);
            this.Controls.Add(this.errorTeacherName_lbl);
            this.Controls.Add(this.teacherImage_button);
            this.Controls.Add(this.teacherAdd_btn);
            this.Controls.Add(this.teacherImage_pictureBox);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.teacherDescription_richTextBox);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.teacherCnic_maskedTextBox);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.teacherCellNo_maskedTextBox);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.teacherJoiinDate_dateTimePicker);
            this.Controls.Add(this.teacherFather_txtbox);
            this.Controls.Add(this.teacherQualification_txtbox);
            this.Controls.Add(this.teacherDob_dateTimePicker);
            this.Controls.Add(this.teacherName_txtbox);
            this.Controls.Add(this.lbltchr);
            this.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "Teacher";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Teacher";
            this.Load += new System.EventHandler(this.Teacher_Load);
            ((System.ComponentModel.ISupportInitialize)(this.teacherImage_pictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbltchr;
        private System.Windows.Forms.TextBox teacherName_txtbox;
        private System.Windows.Forms.DateTimePicker teacherDob_dateTimePicker;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox teacherFather_txtbox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker teacherJoiinDate_dateTimePicker;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox teacherQualification_txtbox;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.MaskedTextBox teacherCellNo_maskedTextBox;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.MaskedTextBox teacherCnic_maskedTextBox;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.RichTextBox teacherDescription_richTextBox;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.PictureBox teacherImage_pictureBox;
        private System.Windows.Forms.Button teacherAdd_btn;
        private System.Windows.Forms.Button teacherImage_button;
        private System.Windows.Forms.Label errorTeacherName_lbl;
        private System.Windows.Forms.Label errorTeacherJoinDate_lbl;
        private System.Windows.Forms.Label errorTeacherQualification_lbl;
        private System.Windows.Forms.Label errorTeacherCellNo_lbl;
        private System.Windows.Forms.Label errorTeacherCnic_lbl;
    }
}