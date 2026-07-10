using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace School_Management_System.Teacher
{
    public partial class Teacher : Form
    {
        public Teacher()
        {
            InitializeComponent();
        }
        Teacher_Details teacherDetailForm;
        public Teacher(Teacher_Details _f1) : this()
        {
            this.teacherDetailForm = _f1;
        }
        public delegate void DoEvent();
        public event DoEvent TeacherDetail_Load;
        public string lbl;
        private void Teacher_Load(object sender, EventArgs e)
        {
            lbltchr.Text = lbl;
            if (lbltchr.Text== "Add New Teacher")
            {
                teacherAdd_btn.Text = "Add Teacher";
            }
            else if (lbltchr.Text== "Update Teacher")
            {
                teacherAdd_btn.Text = "Update";
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }


        byte[] FileName;

        byte[] ImageToByteArray(Image img, PictureBox px)
        {

            System.IO.MemoryStream ms = new System.IO.MemoryStream();
            if (px != null)
            {
                img.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);

            }
            return ms.ToArray();

        }


        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog fileDialog = new OpenFileDialog();
            DialogResult result = fileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                teacherImage_pictureBox.BackgroundImage = Image.FromFile(fileDialog.FileName);
                teacherImage_pictureBox.BackgroundImageLayout = ImageLayout.Zoom;
                FileName = ImageToByteArray(teacherImage_pictureBox.BackgroundImage, teacherImage_pictureBox);
            }
        }

        private void teacherAdd_btn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(teacherName_txtbox.Text))
            {
                errorTeacherName_lbl.Visible = true;
                return;
            }
            else
            {
                errorTeacherName_lbl.Visible = false;
            }
            
            if (string.IsNullOrEmpty(teacherJoiinDate_dateTimePicker.Text))
            {
                errorTeacherJoinDate_lbl.Visible = true;
                return;
            }
            else
            {
                errorTeacherJoinDate_lbl.Visible = false;
            }
            if (string.IsNullOrEmpty(teacherCellNo_maskedTextBox.Text))
            {
                errorTeacherCellNo_lbl.Visible = true;
                return;
            }
            else
            {
                errorTeacherCellNo_lbl.Visible = false;
            }
            if (string.IsNullOrEmpty(teacherQualification_txtbox.Text))
            {
                errorTeacherQualification_lbl.Visible = true;
                return;
            }
            else
            {
                errorTeacherQualification_lbl.Visible = false;
            }
            if (string.IsNullOrEmpty(teacherCnic_maskedTextBox.Text))
            {
                errorTeacherCnic_lbl.Visible = true;
                return;
            }
            else
            {
                errorTeacherCnic_lbl.Visible = false;
            }
            teacher teacherAdd = new teacher
            {
                name_ = teacherName_txtbox.Text,
                f_name = teacherFather_txtbox.Text,
                cell_no = teacherCellNo_maskedTextBox.Text,
                cnic = teacherCnic_maskedTextBox.Text,
                descripition = teacherDescription_richTextBox.Text,
                dob = teacherDob_dateTimePicker.Value,
                qualification = teacherQualification_txtbox.Text,
                image = FileName,
                join_date=teacherJoiinDate_dateTimePicker.Value
            };
            using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            {
                schoolManagementSystemEntities.teachers.Add(teacherAdd);
                schoolManagementSystemEntities.SaveChanges();
                MessageBox.Show("Record Added");
                this.Hide();
                this.Close();
                teacherDetailForm.TeacherDetail_Load();
            }
                //fee feeAdd = new fee
                //{
                //    class_id = Convert.ToInt16(feeClassId_comboBox.SelectedValue),
                //    student_id = Convert.ToInt16(feeStd_comboBox.SelectedValue),
                //    discount = Convert.ToInt16(feeDiscount_txtbox.Text),
                //    issue_date = Convert.ToDateTime(feeDate_txtbox.Text),
                //    Month_ = feeMonth_txtbox.Text,
                //    last_month_chrg = Convert.ToInt16(feeLastMonthCharges_txtbox.Text),
                //    paid = Convert.ToInt32(feePaid_txtbox.Text),
                //    remaning = Convert.ToInt32(feeRemaining_txtbox.Text),
                //    sub_total = Convert.ToInt32(feeSubTotal_txtbox.Text),
                //    total_fee = Convert.ToInt32(feeTotal_txtbox.Text)
                //};
            }

        private void teacherName_txtbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            errorTeacherName_lbl.Visible = false;
        }

        private void teacherCnic_maskedTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            errorTeacherCnic_lbl.Visible = false;
        }

        private void teacherJoiinDate_dateTimePicker_KeyPress(object sender, KeyPressEventArgs e)
        {
            errorTeacherJoinDate_lbl.Visible = false;
        }

        private void teacherCellNo_maskedTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            errorTeacherCellNo_lbl.Visible = false;
        }

        private void teacherQualification_txtbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            errorTeacherQualification_lbl.Visible = false;
        }
    }
}
