using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace School_Management_System.SugnUp
{
    public partial class SignUp_Form : Form
    {
        public SignUp_Form()
        {
            InitializeComponent();
        }

        private void SignUp_btn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Username_txtbox.Text))
            {
                errorUserName_lbl.Visible = true;
                return;
            }
            else
            {
                errorUserName_lbl.Visible = false;
            }
            if (string.IsNullOrEmpty(password_txtbox.Text))
            {
                errorPassword_lbl.Visible = true;
                return;
            }
            else
            {
                errorPassword_lbl.Visible = false;
            }
            if (string.IsNullOrEmpty(confirmPassword_txtbox.Text))
            {
                errorConfirmPass_lbl.Visible = true;
                return;
            }
            else
            {
                errorConfirmPass_lbl.Visible = false;
            }
            if (password_txtbox.Text != confirmPassword_txtbox.Text)
            {
                passNotMatch_lbl.Visible = true;
                return;
            }
            else
            {
                passNotMatch_lbl.Visible = false;
            }
            using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            {
                var getUserData = schoolManagementSystemEntities.Operators.Where(x => x.user_name == Username_txtbox.Text && x.password_ == password_txtbox.Text).FirstOrDefault();
                if (getUserData == null)
                {
                    Operator user = new Operator
                    {
                        user_name = Username_txtbox.Text,
                        password_ = password_txtbox.Text
                    };
                    schoolManagementSystemEntities.Operators.Add(user);
                    schoolManagementSystemEntities.SaveChanges();
                    MessageBox.Show("User Created");
                    this.Close();
                    this.Hide();
                    Login loginForm = new Login();
                    loginForm.ShowDialog();
                }
                else
                {
                    MessageBox.Show("User Already Exists !");
                }
            }

        }
    }
}
