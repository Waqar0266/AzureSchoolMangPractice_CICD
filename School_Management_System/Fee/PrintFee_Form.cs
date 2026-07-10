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

namespace School_Management_System.Fee
{
    public partial class PrintFee_Form : Form
    {
        public string studentId;
        public string classId;
        public string date;
        public int totalFee;
        public int discount;
        public int subTotal;
        public int lastMonthCharges;
        public int paid;
        public int remaining;
        public PrintFee_Form(string studentId, string classId, string date, int totalFee, int discount, int subTotal, int lastMonthCharges, int paid, int remaining)
        {
            InitializeComponent();
            this.studentId = studentId;
            this.classId = classId;
            this.date = date;
            this.totalFee = totalFee;
            this.discount = discount;
            this.subTotal = subTotal;
            this.lastMonthCharges = lastMonthCharges;
            this.paid = paid;
            this.remaining = remaining;
            SetValues();
        }

        public void SetValues()
        {
            slipStudentName_lbl.Text = studentId.ToString();
            slipClassName_lbl.Text = classId.ToString();
            slipDiscount_lbl.Text = discount.ToString();
            slipLastCharges_lbl.Text = lastMonthCharges.ToString();
            slipPaid_lbl.Text = paid.ToString();
            slipSubTotal.Text = subTotal.ToString();
            slipTotalFee_lbl.Text = totalFee.ToString();
            slipRemaining_lbl.Text = remaining.ToString();
            slipDate_lbl.Text = date.ToString();
        }
        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawImage(memoryImage, 0, 0);
        }
        [System.Runtime.InteropServices.DllImport("gdi32.dll")]
        public static extern long BitBlt(IntPtr hdcDest, int nXDest, int nYDest, int nWidth, int nHeight, IntPtr hdcSrc, int nXSrc, int nYSrc, int dwRop);
        private Bitmap memoryImage;

        private void PrintScreen()
        {
            Graphics mygraphics = this.CreateGraphics();
            Size s = this.Size;
            memoryImage = new Bitmap(s.Width, s.Height, mygraphics);
            Graphics memoryGraphics = Graphics.FromImage(memoryImage);
            IntPtr dc1 = mygraphics.GetHdc();
            IntPtr dc2 = memoryGraphics.GetHdc();
            BitBlt(dc2, 0, 0, this.ClientRectangle.Width, this.ClientRectangle.Height, dc1, 0, 0, 13369376);
            mygraphics.ReleaseHdc(dc1);
            memoryGraphics.ReleaseHdc(dc2);
        }

        private void Print_btn_Click(object sender, EventArgs e)
        {
            Print_btn.Visible = false;
            PrintScreen();
            printPreviewDialog1.ShowDialog();
            Print_btn.Visible = true;
        }

        private void PrintFee_Form_Load(object sender, EventArgs e)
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
        }
    }
}
