using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace School_Management_System.Teacher
{
    public partial class Edit_Teacher : Form
    {
        int teacherId;
        Teacher_Details teacherDetailForm;
        public Edit_Teacher()
        {
            InitializeComponent();
        }
        public Edit_Teacher(int editTeacherId, Teacher_Details _f1) : this()
        {

            teacherId = editTeacherId;
            teacherDetailForm = _f1;
        }
        public delegate void DoEvent();
        public event DoEvent TeacherDetail_Load;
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

        private void teacherEdit_btn_Click(object sender, EventArgs e)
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

                using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
                {
                var getTeacherDetails = schoolManagementSystemEntities.teachers.Where(x => x.t_id == teacherId).FirstOrDefault();
                if (getTeacherDetails != null)
                {
                    getTeacherDetails.name_ = teacherName_txtbox.Text;
                    getTeacherDetails.f_name = teacherFather_txtbox.Text;
                    getTeacherDetails.descripition = teacherDescription_richTextBox.Text;
                    getTeacherDetails.dob = teacherDob_dateTimePicker.Value;
                    getTeacherDetails.cell_no = teacherCellNo_maskedTextBox.Text;
                    getTeacherDetails.cnic = teacherCnic_maskedTextBox.Text;
                    getTeacherDetails.join_date = teacherJoiinDate_dateTimePicker.Value;
                    getTeacherDetails.qualification = teacherQualification_txtbox.Text;
                    if (FileName == null)
                    {
                        byte[] imgData = getTeacherDetails.image;
                        MemoryStream stream = new MemoryStream(imgData);
                        teacherImage_pictureBox.BackgroundImage = Image.FromStream(stream);
                        FileName = ImageToByteArray(teacherImage_pictureBox.BackgroundImage, teacherImage_pictureBox);

                    }
                    getTeacherDetails.image = FileName;
                    schoolManagementSystemEntities.Entry(getTeacherDetails).State = EntityState.Modified;
                    schoolManagementSystemEntities.SaveChanges();
                    MessageBox.Show("Record Updated Successfully");
                    this.Close();
                    this.Hide();
                    teacherDetailForm.TeacherDetail_Load();
                }
                   
                }
               
            }

        private void teacherImage_button_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            // image filters  
            //  open.Filter = "Image Files(*.jpg; *.jpeg; *.gif; *.bmp)|*.jpg; *.jpeg; *.gif; *.bmp";
            if (open.ShowDialog() == DialogResult.OK)
            {
                // display image in picture box  
                teacherImage_pictureBox.Image = new Bitmap(open.FileName);

                // image filegetStudentDetails path  
                FileName = ImageToByteArray(teacherImage_pictureBox.Image, teacherImage_pictureBox);
            }
        }

        public void MapTeacherEntries()
        {
            using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            {
                ///asad
                ///waqar if
                var getTeacherDetails = schoolManagementSystemEntities.teachers.Where(x => x.t_id == teacherId).FirstOrDefault();
                if (getTeacherDetails != null)
                {
                    teacherId_txtbox.Text = Convert.ToString(getTeacherDetails.t_id);
                    teacherName_txtbox.Text = getTeacherDetails.name_;
                    teacherFather_txtbox.Text = getTeacherDetails.f_name;
                    teacherCnic_maskedTextBox.Text = getTeacherDetails.cnic;
                    teacherDob_dateTimePicker.Value = Convert.ToDateTime(getTeacherDetails.dob);
                    teacherJoiinDate_dateTimePicker.Value = Convert.ToDateTime(getTeacherDetails.join_date);
                    teacherQualification_txtbox.Text = getTeacherDetails.qualification;
                    teacherCellNo_maskedTextBox.Text = getTeacherDetails.cell_no;
                    teacherDescription_richTextBox.Text = getTeacherDetails.descripition;
                    
                   
                    if (getTeacherDetails.image != null)
                    {
                        byte[] imgData = getTeacherDetails.image;
                        MemoryStream stream = new MemoryStream(imgData);
                        teacherImage_pictureBox.Image = Image.FromStream(stream);
                        teacherImage_pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;

                    }
                }
            }
        }

        private void Edit_Teacher_Load(object sender, EventArgs e)
        {
            MapTeacherEntries();
        }
    }
}
