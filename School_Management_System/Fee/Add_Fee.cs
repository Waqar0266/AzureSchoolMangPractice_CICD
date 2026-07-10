using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace School_Management_System.Fee
{
    public partial class Add_Fee : Form
    {
        public Add_Fee()
        {
            InitializeComponent();
            GetAllClasses();
           
        }
        Fee_Details feeDetailForm;
        public Add_Fee(Fee_Details _f1) : this()
        {
            this.feeDetailForm = _f1;
        }
        
        public delegate void DoEvent();
        public event DoEvent FeeDataLoad;
        int x = 0;
        int y = 0;
        public string lbl;
        public int selectedClassId;
        public int? classFee;
        public int? studentFeeDiscount;
        public int selectedStudentId;
        public void GetAllClasses()
        {
            using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            {
                var getClasses = schoolManagementSystemEntities.classes.ToList();
                if (getClasses.Count() > 0)
                {
                    feeClassId_comboBox.DataSource = getClasses;
                    feeClassId_comboBox.DisplayMember = "name";
                    feeClassId_comboBox.ValueMember = "class_id";
                }
            }
        }

        public void GetClassFee(int classId)
        {
            using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            {
                classFee = schoolManagementSystemEntities.classes.Where(x => x.class_id == classId).Select(x => x.class_fee).FirstOrDefault();
                feeTotal_txtbox.Text = Convert.ToString(classFee);
            }
        }

        public void GetStudentDiscount(int studentId)
        {
            using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            {
                studentFeeDiscount = schoolManagementSystemEntities.students.Where(x => x.std_id == studentId).Select(x => x.discount).FirstOrDefault();
                feeDiscount_txtbox.Text = Convert.ToString(studentFeeDiscount);
            }
        }

        private void Add_Fee_Load(object sender, EventArgs e)
        {
            lblfee.Text = lbl;
            feeClassId_comboBox.SelectedItem = null;
            feeClassId_comboBox.SelectedText = "--select--";
            feeStd_comboBox.SelectedItem = null;
            feeStd_comboBox.SelectedText = "--select--";
            if (lblfee.Text == "Add New Fee")
            {
                feeAdd_btn.Text = "Add Fee";
            }
            else if (lblfee.Text == "Update Fee")
            {
                feeAdd_btn.Text = "Update Fee";
            }

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (x > 0)
            {
                selectedClassId = Convert.ToInt32(feeClassId_comboBox.SelectedValue);
            }
            else
            {
                x = 1;
              
            }
            if (selectedClassId > 0)
            {
                GetClassFee(selectedClassId);
                using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
                {
                    var studentListOnClassSelected = schoolManagementSystemEntities.students.Where(x => x.class_id == selectedClassId).ToList();
                    if (studentListOnClassSelected.Count() > 0)
                    {
                        feeStd_comboBox.DataSource = studentListOnClassSelected;
                        feeStd_comboBox.DisplayMember = "name_";
                        feeStd_comboBox.ValueMember = "std_id";
                    }
               
                    
                }
                
            }
        }

        private void feePaid_txtbox_TextChanged(object sender, EventArgs e)
        {
            if(feePaid_txtbox.Text == "")
            {
                feePaid_txtbox.Text = "0";
            }
            if (feeLastMonthCharges_txtbox.Text == "")
            {
                feeLastMonthCharges_txtbox.Text = "0";
            }
            if(feePaid_txtbox.Text!="" && feeLastMonthCharges_txtbox.Text != "")
            {
                feeRemaining_txtbox.Text = Convert.ToString((Convert.ToInt32(feePaid_txtbox.Text) - Convert.ToInt32(feeSubTotal_txtbox.Text)) - Convert.ToInt32(feeLastMonthCharges_txtbox.Text));
            }
            
        }

        private void feeDiscount_txtbox_TextChanged(object sender, EventArgs e)
        {
            if (feeDiscount_txtbox.Text == "")
            {
                feeDiscount_txtbox.Text = "0";
            }
            if (feeTotal_txtbox.Text == "")
            {
                feeTotal_txtbox.Text = "0";
            }
            feeSubTotal_txtbox.Text = Convert.ToString(Convert.ToInt32(feeTotal_txtbox.Text) - Convert.ToInt32(feeDiscount_txtbox.Text));
        }
        private void feeDiscount_txtbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void feeStd_comboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (y > 0)
            {
                student student = new student();
                student = (student)feeStd_comboBox.SelectedItem;
                if (student != null)
                {
                    GetStudentDiscount(student.std_id);
                }
                
            }
            else
            {
                y = 1;
                feeStd_comboBox.SelectedItem = null;
                feeStd_comboBox.SelectedText = "--select--";
            }
            feeLastMonthCharges_txtbox.Text = "";
            feePaid_txtbox.Text = "";
            feeRemaining_txtbox.Text = "";
            
        }

        private void feeTotal_txtbox_TextChanged(object sender, EventArgs e)
        {
            if (feeDiscount_txtbox.Text == "")
            {
                feeDiscount_txtbox.Text = "0";
            }
            if (feeTotal_txtbox.Text == "")
            {
                feeTotal_txtbox.Text = "0";
            }
            feeSubTotal_txtbox.Text = Convert.ToString(Convert.ToInt32(feeTotal_txtbox.Text) - Convert.ToInt32(feeDiscount_txtbox.Text));

        }


        private void feeSubTotal_txtbox_TextChanged(object sender, EventArgs e)
        {

        }
       

        private void feeLastMonthCharges_txtbox_TextChanged(object sender, EventArgs e)
        {

        }
       

        private void feeRemaining_txtbox_TextChanged(object sender, EventArgs e)
        {
           
        }
       

        private void generateFeeSlip_btn_Click(object sender, EventArgs e)
        {
            PrintFee_Form printFee_Form = new PrintFee_Form(feeStd_comboBox.Text, feeClassId_comboBox.Text, feeDate_txtbox.Value.ToString(), Convert.ToInt32(feeTotal_txtbox.Text), Convert.ToInt32(feeDiscount_txtbox.Text), Convert.ToInt32(feeSubTotal_txtbox.Text), Convert.ToInt32(feeLastMonthCharges_txtbox.Text), Convert.ToInt32(feePaid_txtbox.Text), Convert.ToInt32(feeRemaining_txtbox.Text));
            printFee_Form.ShowDialog();
        }

        private void feeTotal_txtbox_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void feeDiscount_txtbox_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void feeSubTotal_txtbox_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void feeLastMonthCharges_txtbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void feePaid_txtbox_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void feeRemaining_txtbox_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void feeAdd_btn_Click(object sender, EventArgs e)
        {
            if (feeClassId_comboBox.SelectedValue==null)
            {
                feeClassError_lbl.Visible = true;
                return;
            }
            if (feeStd_comboBox.SelectedValue==null)
            {
                feeStdError_lbl.Visible = true;
                return;
            }
            if (string.IsNullOrEmpty(feeMonth_txtbox.Text))
            {
                feeMonthError_lbl.Visible = true;
                return;
            }
            if (string.IsNullOrEmpty(feePaid_txtbox.Text))
            {
                feePaidError_lbl.Visible = true;
                return;
            }
            fee feeAdd = new fee
            {
                class_id = Convert.ToInt16(feeClassId_comboBox.SelectedValue),
                student_id = Convert.ToInt16(feeStd_comboBox.SelectedValue),
                discount = Convert.ToInt16(feeDiscount_txtbox.Text),
                issue_date = Convert.ToDateTime(feeDate_txtbox.Text),
                Month_ = feeMonth_txtbox.Text,
                last_month_chrg = Convert.ToInt16(feeLastMonthCharges_txtbox.Text),
                paid = Convert.ToInt32(feePaid_txtbox.Text),
                remaning = Convert.ToInt32(feeRemaining_txtbox.Text),
                sub_total = Convert.ToInt32(feeSubTotal_txtbox.Text),
                total_fee = Convert.ToInt32(feeTotal_txtbox.Text)
            };
            using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            {
                schoolManagementSystemEntities.fees.Add(feeAdd);
                schoolManagementSystemEntities.SaveChanges();
                MessageBox.Show("Fee Added Successfully");
               // SendSMSUsingTwilio(feeAdd.student_id);
                
                this.Close();
                this.Hide();
                feeDetailForm.FeeDataLoad();
            }
            }
      
        //public void SendSMSUsingTwilio(int? studentId)
        //{
        //    using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
        //    {
        //        var getStudentParent = schoolManagementSystemEntities.students.Where(x => x.std_id == studentId).FirstOrDefault();
        //        if (getStudentParent != null)
        //        {
        //            try
        //            {
        //                var accountSid = "";
        //                var authToken = "";
        //                TwilioClient.Init(accountSid, authToken);
        //                var to = new PhoneNumber(getStudentParent.parent.cell_no);
        //                var from = new PhoneNumber("twilio Number");
        //                var message = MessageResource.Create(
        //                    to: to,
        //                    from: from,
        //                    body: "Hi, This is the message from Accademy your Son" + getStudentParent.name_ + " has been submitted"
        //                    );
        //                MessageBox.Show(message.Sid);
        //            }
        //            catch(Exception ex)
        //            {
        //                MessageBox.Show(ex.Message);
        //            }
        //        }
        //    }
        //    }
        
        private void feeMonth_txtbox_KeyPress(object sender, KeyPressEventArgs e)
        {

        }
    }
}
