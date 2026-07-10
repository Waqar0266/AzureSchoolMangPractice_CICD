
namespace School_Management_System.ManagementSetting
{
    partial class ManagementSettingForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.managementSytemName_txtbox = new System.Windows.Forms.TextBox();
            this.saveSettings_btn = new System.Windows.Forms.Button();
            this.uploadLogo_btn = new System.Windows.Forms.Button();
            this.ManagemntIcon_pictureBox = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.ManagemntIcon_pictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 72);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(149, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Name of Management System";
            // 
            // managementSytemName_txtbox
            // 
            this.managementSytemName_txtbox.Location = new System.Drawing.Point(167, 69);
            this.managementSytemName_txtbox.Name = "managementSytemName_txtbox";
            this.managementSytemName_txtbox.Size = new System.Drawing.Size(174, 20);
            this.managementSytemName_txtbox.TabIndex = 1;
            // 
            // saveSettings_btn
            // 
            this.saveSettings_btn.Location = new System.Drawing.Point(167, 237);
            this.saveSettings_btn.Name = "saveSettings_btn";
            this.saveSettings_btn.Size = new System.Drawing.Size(193, 49);
            this.saveSettings_btn.TabIndex = 3;
            this.saveSettings_btn.Text = "Save Settings";
            this.saveSettings_btn.UseVisualStyleBackColor = true;
            this.saveSettings_btn.Click += new System.EventHandler(this.saveSettings_btn_Click);
            // 
            // uploadLogo_btn
            // 
            this.uploadLogo_btn.Location = new System.Drawing.Point(368, 141);
            this.uploadLogo_btn.Name = "uploadLogo_btn";
            this.uploadLogo_btn.Size = new System.Drawing.Size(85, 49);
            this.uploadLogo_btn.TabIndex = 4;
            this.uploadLogo_btn.Text = "Upload Logo";
            this.uploadLogo_btn.UseVisualStyleBackColor = true;
            this.uploadLogo_btn.Click += new System.EventHandler(this.uploadLogo_btn_Click);
            // 
            // ManagemntIcon_pictureBox
            // 
            this.ManagemntIcon_pictureBox.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ManagemntIcon_pictureBox.Location = new System.Drawing.Point(167, 114);
            this.ManagemntIcon_pictureBox.Name = "ManagemntIcon_pictureBox";
            this.ManagemntIcon_pictureBox.Size = new System.Drawing.Size(181, 93);
            this.ManagemntIcon_pictureBox.TabIndex = 8;
            this.ManagemntIcon_pictureBox.TabStop = false;
            // 
            // ManagementSettingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(499, 304);
            this.Controls.Add(this.ManagemntIcon_pictureBox);
            this.Controls.Add(this.uploadLogo_btn);
            this.Controls.Add(this.saveSettings_btn);
            this.Controls.Add(this.managementSytemName_txtbox);
            this.Controls.Add(this.label1);
            this.Name = "ManagementSettingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ManagementSetting";
            this.Load += new System.EventHandler(this.ManagementSettingForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ManagemntIcon_pictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox managementSytemName_txtbox;
        private System.Windows.Forms.Button saveSettings_btn;
        private System.Windows.Forms.Button uploadLogo_btn;
        private System.Windows.Forms.PictureBox ManagemntIcon_pictureBox;
    }
}