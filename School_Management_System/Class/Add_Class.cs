using Devart.Data.PostgreSql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace School_Management_System.Class
{
    public partial class Add_Class : Form
    {
        public Add_Class()
        {
            InitializeComponent();
        }
        Class_Details classDetailForm;
        public Add_Class(Class_Details _f1) : this()
        {
            this.classDetailForm = _f1;
        }

        public delegate void DoEvent();
        public event DoEvent ClassDataGridView;
        public string lbl;

        private void Add_Class_Load(object sender, EventArgs e)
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
            
            lblclass.Text = lbl;
            if (lblclass.Text == "Add New Class")
            {
                classAdd_Btn.Text = "Add Class";
            }
            else if (lblclass.Text == "Update Class")
            {
                classAdd_Btn.Text = "Update Class";
            }

        }

        // remove this from there and add in new class also remove both buttons
        private void button1_Click(object sender, EventArgs e)
        {
            

        }

        private void button2_Click(object sender, EventArgs e)
        {
           
        }

        private void classAdd_Btn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(className_Txtbox.Text))
            {
                errorClassName_lbl.Visible = true;
                return;
            }
            else
            {
                errorClassName_lbl.Visible = false;
            }
            if (string.IsNullOrEmpty(section_Txtbox.Text))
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

            
            @class classObj = new @class
            {
                name = className_Txtbox.Text,
                section_ = section_Txtbox.Text,
                class_fee=Convert.ToInt16(classFee_txtbox.Text),
                no_of_chairs=Convert.ToInt16(NoChairs_Txtbox.Text=="" ? "0": NoChairs_Txtbox.Text),
                no_of_std= Convert.ToInt16(noStd_Txtbox.Text == "" ? "0" : noStd_Txtbox.Text),
                no_of_tables= Convert.ToInt16(noOfTables_txtbox.Text == "" ? "0" : noOfTables_txtbox.Text)

            };
            using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            {
               
                schoolManagementSystemEntities.classes.Add(classObj);
                schoolManagementSystemEntities.SaveChanges();
                MessageBox.Show("Class Added Successfully");
                this.Close();
                this.Hide();
                classDetailForm.ClassDataGridView();



            }
        }

        private void NoChairs_Txtbox_TextChanged(object sender, EventArgs e)
        {
        }

        private void className_Txtbox_TextChanged(object sender, EventArgs e)
        {

        }
        private void className_Txtbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar);
        }

        private void classFee_txtbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            classFeeError_lbl.Visible = false;
        }

        private void noStd_Txtbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void NoChairs_Txtbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void noOfTables_txtbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void className_Txtbox_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            errorClassName_lbl.Visible = false;
        }

        private void section_Txtbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            errorSection_lbl.Visible = false;
        }
    }
}
