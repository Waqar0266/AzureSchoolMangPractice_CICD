using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace School_Management_System.ManagementSetting
{
    public partial class ManagementSettingForm : Form
    {
        public ManagementSettingForm()
        {
            InitializeComponent();
        }
        OpenFileDialog open = new OpenFileDialog();
        private void saveSettings_btn_Click(object sender, EventArgs e)
        {
            //string path = Server.MapPath("~/ManagementName.txt");
            using (StreamWriter write = new StreamWriter(@"..\..\Data\ManagementName.txt"))
            {

                write.Write(managementSytemName_txtbox.Text);
                //write.Flush();
            }
            if (open.FileName != "")
            {
                string path = Application.StartupPath.Substring(0, Application.StartupPath.Length - 10) + "\\Data\\Icon\\ManagementIcon.jpg";
                var filePath = path;
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    
                }
                string fileName = open.FileName;
                string file = "ManagementIcon.jpg";
                string path2 = Application.StartupPath.Substring(0, Application.StartupPath.Length - 10);
                File.Copy(fileName, path2 + @"\\Data\\Icon\\" + file);

            }

        }
        byte[] FileName;
        private void uploadLogo_btn_Click(object sender, EventArgs e)
        {

            // image filters  
            //  open.Filter = "Image Files(*.jpg; *.jpeg; *.gif; *.bmp)|*.jpg; *.jpeg; *.gif; *.bmp";
            if (open.ShowDialog() == DialogResult.OK)
            {
                // display image in picture box  
                ManagemntIcon_pictureBox.Image = new Bitmap(open.FileName);
                ManagemntIcon_pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
                // image file path  
                FileName = ImageToByteArray(ManagemntIcon_pictureBox.Image, ManagemntIcon_pictureBox);
            }
        }
        byte[] ImageToByteArray(Image img, PictureBox px)
        {

            System.IO.MemoryStream ms = new System.IO.MemoryStream();
            if (px != null)
            {
                img.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);

            }
            return ms.ToArray();

        }

        private void ManagementSettingForm_Load(object sender, EventArgs e)
        {
            string textFile = @"..\..\Data\Icon\ManagementName.txt";
            if (File.Exists(textFile))
            {
                ManagemntIcon_pictureBox.Image = Image.FromFile(@"..\..\Data\Icon\ManagementIcon.jpg");
                ManagemntIcon_pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }
    }
}
