using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace School_Management_System.Class
{
    public partial class Edit_Class : Form
    {
        int classId;
        Class_Details classDetailForm;
        public Edit_Class(int editClassId, Class_Details _f1)
        {
            InitializeComponent();
            classId = editClassId;
            this.classDetailForm = _f1;
        }


        public delegate void DoEvent();
        public event DoEvent ClassDataGridView;
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void classId_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Edit_Class_Load(object sender, EventArgs e)
        {
            string path = Application.StartupPath.Substring(0, Application.StartupPath.Length - 10) + "\\Data\\Icon\\ManagementIcon.jpg";
            var filePath = path;
            if (File.Exists(filePath))
            {
                ManagementIcon_pictureBox.Image = Image.FromFile(@"..\..\Data\Icon\ManagementIcon.jpg");
                ManagementIcon_pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
                GraphicsPath gp = new GraphicsPath();
                gp.AddEllipse(ManagementIcon_pictureBox.DisplayRectangle);
                ManagementIcon_pictureBox.Region = new Region(gp);
            }
            using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            {

                var getClassDetail = schoolManagementSystemEntities.classes.Where(x => x.class_id == classId).FirstOrDefault();
                if (getClassDetail != null)
                {
                    classId_txtbox.Text = getClassDetail.class_id.ToString();
                    className_txtbox.Text = getClassDetail.name.ToString();
                    section_txtbox.Text = getClassDetail.section_.ToString();
                    noChairs_txtbox.Text = getClassDetail.no_of_chairs.ToString();
                    noStd_txtbox.Text = getClassDetail.no_of_std.ToString();
                    noTables_txtbox.Text = getClassDetail.no_of_tables.ToString();
                    classFee_txtbox.Text = getClassDetail.class_fee.ToString();

                }
            }
        }

        private void className_lbl_Click(object sender, EventArgs e)
        {

        }

        private void className_txtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void noStd_lbl_Click(object sender, EventArgs e)
        {

        }

        private void noStd_txtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void noChairs_txtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void noTable_lbl_Click(object sender, EventArgs e)
        {

        }

        private void noTables_txtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void classEdit_Btn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(className_txtbox.Text))
            {
                errorClassName_lbl.Visible = true;
                return;
            }
            else
            {
                errorClassName_lbl.Visible = false;
            }
            if (string.IsNullOrEmpty(section_txtbox.Text))
            {
                errorSection_lbl.Visible = true;
                return;
            }
            else
            {
                errorSection_lbl.Visible = false;
            }

            if (string.IsNullOrEmpty(classFee_txtbox.Text))
            {
                classFeeError_lbl.Visible = true;
                return;
            }
            else
            {
                classFeeError_lbl.Visible = false;
            }
            using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            {
                var editClassDetail = schoolManagementSystemEntities.classes.Where(x => x.class_id == classId).FirstOrDefault();
                if (editClassDetail != null)
                {

                    editClassDetail.name = className_txtbox.Text;
                    editClassDetail.section_ = section_txtbox.Text;
                    editClassDetail.no_of_std = Convert.ToInt32(noStd_txtbox.Text);
                    editClassDetail.no_of_chairs = Convert.ToInt32(noChairs_txtbox.Text);
                    editClassDetail.no_of_tables = Convert.ToInt32(noTables_txtbox.Text);
                    editClassDetail.class_fee = Convert.ToInt32(classFee_txtbox.Text);
                    schoolManagementSystemEntities.Entry(editClassDetail).State = EntityState.Modified;
                    schoolManagementSystemEntities.SaveChanges();
                    MessageBox.Show("Record Update Successfully");
                    this.Close();
                    this.Hide();
                    classDetailForm.ClassDataGridView();

                }
            }
        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void classFee_txtbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            classFeeError_lbl.Visible = false;
        }

        private void noStd_txtbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void noChairs_txtbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void noTables_txtbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void className_txtbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            errorClassName_lbl.Visible = false;
        }

        private void section_txtbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            errorSection_lbl.Visible = false;
        }
    }
}
