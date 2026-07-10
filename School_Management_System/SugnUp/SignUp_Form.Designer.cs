
namespace School_Management_System.SugnUp
{
    partial class SignUp_Form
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.errorConfirmPass_lbl = new System.Windows.Forms.Label();
            this.errorPassword_lbl = new System.Windows.Forms.Label();
            this.errorUserName_lbl = new System.Windows.Forms.Label();
            this.passNotMatch_lbl = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.confirmPassword_txtbox = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.password_txtbox = new System.Windows.Forms.TextBox();
            this.SignUp_btn = new System.Windows.Forms.Button();
            this.Username_txtbox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.errorConfirmPass_lbl);
            this.groupBox1.Controls.Add(this.errorPassword_lbl);
            this.groupBox1.Controls.Add(this.errorUserName_lbl);
            this.groupBox1.Controls.Add(this.passNotMatch_lbl);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.confirmPassword_txtbox);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.password_txtbox);
            this.groupBox1.Controls.Add(this.SignUp_btn);
            this.groupBox1.Controls.Add(this.Username_txtbox);
            this.groupBox1.ForeColor = System.Drawing.Color.Black;
            this.groupBox1.Location = new System.Drawing.Point(3, 79);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(502, 322);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "SignUp Here";
            // 
            // errorConfirmPass_lbl
            // 
            this.errorConfirmPass_lbl.AutoSize = true;
            this.errorConfirmPass_lbl.Location = new System.Drawing.Point(345, 178);
            this.errorConfirmPass_lbl.Name = "errorConfirmPass_lbl";
            this.errorConfirmPass_lbl.Size = new System.Drawing.Size(154, 13);
            this.errorConfirmPass_lbl.TabIndex = 9;
            this.errorConfirmPass_lbl.Text = "Confirm Password is Mandatory";
            this.errorConfirmPass_lbl.Visible = false;
            // 
            // errorPassword_lbl
            // 
            this.errorPassword_lbl.AutoSize = true;
            this.errorPassword_lbl.Location = new System.Drawing.Point(345, 133);
            this.errorPassword_lbl.Name = "errorPassword_lbl";
            this.errorPassword_lbl.Size = new System.Drawing.Size(116, 13);
            this.errorPassword_lbl.TabIndex = 8;
            this.errorPassword_lbl.Text = "Password is Mandatory";
            this.errorPassword_lbl.Visible = false;
            // 
            // errorUserName_lbl
            // 
            this.errorUserName_lbl.AutoSize = true;
            this.errorUserName_lbl.Location = new System.Drawing.Point(345, 79);
            this.errorUserName_lbl.Name = "errorUserName_lbl";
            this.errorUserName_lbl.Size = new System.Drawing.Size(123, 13);
            this.errorUserName_lbl.TabIndex = 7;
            this.errorUserName_lbl.Text = "User Name is Mandatory";
            this.errorUserName_lbl.Visible = false;
            // 
            // passNotMatch_lbl
            // 
            this.passNotMatch_lbl.AutoSize = true;
            this.passNotMatch_lbl.ForeColor = System.Drawing.Color.Maroon;
            this.passNotMatch_lbl.Location = new System.Drawing.Point(157, 207);
            this.passNotMatch_lbl.Name = "passNotMatch_lbl";
            this.passNotMatch_lbl.Size = new System.Drawing.Size(129, 13);
            this.passNotMatch_lbl.TabIndex = 6;
            this.passNotMatch_lbl.Text = "Password does not match";
            this.passNotMatch_lbl.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(32, 175);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(94, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "Confirm Password:";
            // 
            // confirmPassword_txtbox
            // 
            this.confirmPassword_txtbox.Location = new System.Drawing.Point(136, 175);
            this.confirmPassword_txtbox.Name = "confirmPassword_txtbox";
            this.confirmPassword_txtbox.Size = new System.Drawing.Size(194, 20);
            this.confirmPassword_txtbox.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(32, 126);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Password:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(32, 76);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "User Name:";
            // 
            // password_txtbox
            // 
            this.password_txtbox.Location = new System.Drawing.Point(136, 126);
            this.password_txtbox.Name = "password_txtbox";
            this.password_txtbox.Size = new System.Drawing.Size(194, 20);
            this.password_txtbox.TabIndex = 0;
            // 
            // SignUp_btn
            // 
            this.SignUp_btn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.SignUp_btn.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SignUp_btn.Location = new System.Drawing.Point(126, 239);
            this.SignUp_btn.Name = "SignUp_btn";
            this.SignUp_btn.Size = new System.Drawing.Size(175, 46);
            this.SignUp_btn.TabIndex = 1;
            this.SignUp_btn.Text = "SignUp";
            this.SignUp_btn.UseVisualStyleBackColor = true;
            this.SignUp_btn.Click += new System.EventHandler(this.SignUp_btn_Click);
            // 
            // Username_txtbox
            // 
            this.Username_txtbox.Location = new System.Drawing.Point(136, 76);
            this.Username_txtbox.Name = "Username_txtbox";
            this.Username_txtbox.Size = new System.Drawing.Size(194, 20);
            this.Username_txtbox.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(115, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(302, 25);
            this.label1.TabIndex = 2;
            this.label1.Text = "School Management System";
            // 
            // SignUp_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(506, 398);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Name = "SignUp_Form";
            this.Text = "SignUp_Form";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label passNotMatch_lbl;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox confirmPassword_txtbox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox password_txtbox;
        private System.Windows.Forms.Button SignUp_btn;
        private System.Windows.Forms.TextBox Username_txtbox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label errorConfirmPass_lbl;
        private System.Windows.Forms.Label errorPassword_lbl;
        private System.Windows.Forms.Label errorUserName_lbl;
    }
}