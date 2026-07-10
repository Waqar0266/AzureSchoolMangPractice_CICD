using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace School_Management_System.Employee
{
    public partial class Employee : Form
    {
        public Employee()
        {
            InitializeComponent();
        }

        public string lbl = "";
        private void Employee_Load(object sender, EventArgs e)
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
            lblemp.Text = lbl;
            if (lblemp.Text== "Add New Employee")
            {
                btnadd.Text = "Add Employee";
            }
            else if (lblemp.Text== "Update Employee")
            {
                btnadd.Text = "Update Employee";
            }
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
                pictureBox1.BackgroundImage = Image.FromFile(fileDialog.FileName);
                pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
                FileName = ImageToByteArray(pictureBox1.BackgroundImage, pictureBox1);
            }
        }
    }
}
