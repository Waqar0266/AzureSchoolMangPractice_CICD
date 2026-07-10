
namespace School_Management_System.Test
{
    partial class TestResult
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
            this.label3 = new System.Windows.Forms.Label();
            this.testResultClass_comboBox = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.testResultTest_comboBox = new System.Windows.Forms.ComboBox();
            this.StudentRecord_dataGridView = new System.Windows.Forms.DataGridView();
            this.filterStudents_btn = new System.Windows.Forms.Button();
            this.addStdResult_btn = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.testResultTeacher_comboBox = new System.Windows.Forms.ComboBox();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StudentName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RollNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalMarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Obtained_Marks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label4 = new System.Windows.Forms.Label();
            this.testResultDate_comboBox = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.StudentRecord_dataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.label3.Location = new System.Drawing.Point(0, 78);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(109, 19);
            this.label3.TabIndex = 6;
            this.label3.Text = "Select Class:*";
            // 
            // testResultClass_comboBox
            // 
            this.testResultClass_comboBox.FormattingEnabled = true;
            this.testResultClass_comboBox.Location = new System.Drawing.Point(115, 80);
            this.testResultClass_comboBox.Name = "testResultClass_comboBox";
            this.testResultClass_comboBox.Size = new System.Drawing.Size(153, 21);
            this.testResultClass_comboBox.TabIndex = 5;
            this.testResultClass_comboBox.SelectedIndexChanged += new System.EventHandler(this.testResultClass_comboBox_SelectedIndexChanged);
            this.testResultClass_comboBox.TextUpdate += new System.EventHandler(this.testResultClass_comboBox_TextUpdate);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.label1.Location = new System.Drawing.Point(284, 80);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 19);
            this.label1.TabIndex = 8;
            this.label1.Text = "Select Test:*";
            // 
            // testResultTest_comboBox
            // 
            this.testResultTest_comboBox.FormattingEnabled = true;
            this.testResultTest_comboBox.Location = new System.Drawing.Point(399, 82);
            this.testResultTest_comboBox.Name = "testResultTest_comboBox";
            this.testResultTest_comboBox.Size = new System.Drawing.Size(153, 21);
            this.testResultTest_comboBox.TabIndex = 7;
            this.testResultTest_comboBox.SelectedIndexChanged += new System.EventHandler(this.testResultTest_comboBox_SelectedIndexChanged_1);
            // 
            // StudentRecord_dataGridView
            // 
            this.StudentRecord_dataGridView.AllowUserToOrderColumns = true;
            this.StudentRecord_dataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.StudentRecord_dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.StudentRecord_dataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.StudentName,
            this.RollNo,
            this.TotalMarks,
            this.Obtained_Marks});
            this.StudentRecord_dataGridView.Location = new System.Drawing.Point(4, 200);
            this.StudentRecord_dataGridView.Name = "StudentRecord_dataGridView";
            this.StudentRecord_dataGridView.Size = new System.Drawing.Size(800, 249);
            this.StudentRecord_dataGridView.TabIndex = 11;
            // 
            // filterStudents_btn
            // 
            this.filterStudents_btn.Location = new System.Drawing.Point(4, 171);
            this.filterStudents_btn.Name = "filterStudents_btn";
            this.filterStudents_btn.Size = new System.Drawing.Size(75, 23);
            this.filterStudents_btn.TabIndex = 12;
            this.filterStudents_btn.Text = "Filter Students";
            this.filterStudents_btn.UseVisualStyleBackColor = true;
            // 
            // addStdResult_btn
            // 
            this.addStdResult_btn.Location = new System.Drawing.Point(425, 171);
            this.addStdResult_btn.Name = "addStdResult_btn";
            this.addStdResult_btn.Size = new System.Drawing.Size(127, 23);
            this.addStdResult_btn.TabIndex = 13;
            this.addStdResult_btn.Text = "Add Student Results";
            this.addStdResult_btn.UseVisualStyleBackColor = true;
            this.addStdResult_btn.Click += new System.EventHandler(this.addStdResult_btn_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.label2.Location = new System.Drawing.Point(0, 133);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(133, 19);
            this.label2.TabIndex = 15;
            this.label2.Text = "Select Teacher:*";
            // 
            // testResultTeacher_comboBox
            // 
            this.testResultTeacher_comboBox.FormattingEnabled = true;
            this.testResultTeacher_comboBox.Location = new System.Drawing.Point(135, 135);
            this.testResultTeacher_comboBox.Name = "testResultTeacher_comboBox";
            this.testResultTeacher_comboBox.Size = new System.Drawing.Size(153, 21);
            this.testResultTeacher_comboBox.TabIndex = 14;
            // 
            // ID
            // 
            this.ID.DataPropertyName = "std_id";
            this.ID.HeaderText = "ID";
            this.ID.Name = "ID";
            // 
            // StudentName
            // 
            this.StudentName.DataPropertyName = "name_";
            this.StudentName.HeaderText = "StudentName";
            this.StudentName.Name = "StudentName";
            // 
            // RollNo
            // 
            this.RollNo.DataPropertyName = "roll_no";
            this.RollNo.HeaderText = "RollNo";
            this.RollNo.Name = "RollNo";
            // 
            // TotalMarks
            // 
            this.TotalMarks.DataPropertyName = "total_marks";
            this.TotalMarks.HeaderText = "TotalMarks";
            this.TotalMarks.Name = "TotalMarks";
            // 
            // Obtained_Marks
            // 
            this.Obtained_Marks.DataPropertyName = "obtained_marks";
            this.Obtained_Marks.HeaderText = "Obtained_Marks";
            this.Obtained_Marks.Name = "Obtained_Marks";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(163)))));
            this.label4.Location = new System.Drawing.Point(304, 135);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(106, 19);
            this.label4.TabIndex = 17;
            this.label4.Text = "Select Date:*";
            // 
            // testResultDate_comboBox
            // 
            this.testResultDate_comboBox.FormattingEnabled = true;
            this.testResultDate_comboBox.Location = new System.Drawing.Point(419, 137);
            this.testResultDate_comboBox.Name = "testResultDate_comboBox";
            this.testResultDate_comboBox.Size = new System.Drawing.Size(153, 21);
            this.testResultDate_comboBox.TabIndex = 16;
            // 
            // TestResult
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(804, 450);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.testResultDate_comboBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.testResultTeacher_comboBox);
            this.Controls.Add(this.addStdResult_btn);
            this.Controls.Add(this.filterStudents_btn);
            this.Controls.Add(this.StudentRecord_dataGridView);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.testResultTest_comboBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.testResultClass_comboBox);
            this.Name = "TestResult";
            this.Text = "TestResult";
            this.Load += new System.EventHandler(this.TestResult_Load);
            ((System.ComponentModel.ISupportInitialize)(this.StudentRecord_dataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox testResultClass_comboBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox testResultTest_comboBox;
        private System.Windows.Forms.DataGridView StudentRecord_dataGridView;
        private System.Windows.Forms.Button filterStudents_btn;
        private System.Windows.Forms.Button addStdResult_btn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox testResultTeacher_comboBox;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn StudentName;
        private System.Windows.Forms.DataGridViewTextBoxColumn RollNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn TotalMarks;
        private System.Windows.Forms.DataGridViewTextBoxColumn Obtained_Marks;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox testResultDate_comboBox;
    }
}