using School_Management_System.Student;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace School_Management_System.Fee
{
    public partial class Edit_Fee : Form
    {
        int feeId;
        Fee_Details feeDetailForm;
        public Edit_Fee()
        {
            InitializeComponent();
        }
        public Edit_Fee(int editFeeId, Fee_Details _f1) : this()
        {

            feeId = editFeeId;
            feeDetailForm = _f1;
        }
        public delegate void DoEvent();
        public event DoEvent FeeDataLoad;
        List<student> studentList = new List<student>();
        List<@class> classList = new List<@class>();
        public void getStudentAndClassData()
        {
            using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            {
                studentList = schoolManagementSystemEntities.students.ToList();
                classList = schoolManagementSystemEntities.classes.ToList();
            }
        }

        private void feeEdit_btn_Click(object sender, EventArgs e)
         {
            if (string.IsNullOrEmpty(feeClassId_comboBox.Text))
            {
                feeClassError_lbl.Visible = true;
                return;
            }
            if (string.IsNullOrEmpty(feeStd_comboBox.Text))
            {
                feeStdError_lbl.Visible = true;
                return;
            }
            if (string.IsNullOrEmpty(feeMonth_txtbox.Text))
            {
                feeMonthError_lbl.Visible = true;
                return;
            }
            if (string.IsNullOrEmpty(feePaid_txtbox.Text) || feePaid_txtbox.Text=="0")
            {
                feePaidError_lbl.Visible = true;
                return;
            }

            using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            {
                var getFeeData = schoolManagementSystemEntities.fees.Where(x => x.fee_id == feeId).FirstOrDefault();
                if (getFeeData != null)
                {
                    getFeeData.class_id = Convert.ToInt32(feeClassId_comboBox.SelectedValue);
                    getFeeData.student_id = Convert.ToInt32(feeStd_comboBox.SelectedValue);
                    getFeeData.last_month_chrg = Convert.ToDecimal(feeLastMonthCharges_txtbox.Text);
                    getFeeData.issue_date = Convert.ToDateTime(feeDate_txtbox.Text);
                    getFeeData.Month_ = feeMonth_txtbox.Text;
                    getFeeData.paid = Convert.ToDecimal(feePaid_txtbox.Text);
                    getFeeData.remaning = Convert.ToDecimal(feeRemaining_txtbox.Text);
                    getFeeData.sub_total = Convert.ToDecimal(feeSubTotal_txtbox.Text);
                    getFeeData.total_fee = Convert.ToDecimal(feeTotal_txtbox.Text);
                    getFeeData.discount = Convert.ToDecimal(feeDiscount_txtbox.Text);

                }
                schoolManagementSystemEntities.Entry(getFeeData).State = EntityState.Modified;
                schoolManagementSystemEntities.SaveChanges();
                MessageBox.Show("Record Updated Successfully");
                this.Close();
                this.Hide();
                feeDetailForm.FeeDataLoad();
            }
        }

        private void Edit_Fee_Load(object sender, EventArgs e)
        {
            getStudentAndClassData();
            MapFeeEntries();
        }
        public void MapFeeEntries()
        {
            using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            {
                ///asad
                ///waqar if
                var getfeeDetails = schoolManagementSystemEntities.fees.Where(x => x.fee_id == feeId).FirstOrDefault();
                if (getfeeDetails != null)
                {
                    feeId_txtbox.Text = Convert.ToString(getfeeDetails.fee_id);
                    
                    feeStd_comboBox.DataSource = studentList;
                    feeStd_comboBox.DisplayMember = "name_";
                    feeStd_comboBox.ValueMember = "std_id";
                    if(getfeeDetails.student!=null)
                    {
                        feeStd_comboBox.SelectedValue = getfeeDetails.student.std_id;
                    }
                    else
                    {
                        feeStd_comboBox.SelectedItem = null;
                        feeStd_comboBox.SelectedText = "--select--";
                    }
                    
                    feeClassId_comboBox.DataSource = classList;
                    feeClassId_comboBox.DisplayMember = "name";
                    feeClassId_comboBox.ValueMember = "class_id";
                    if (getfeeDetails.@class != null)
                    {
                        feeClassId_comboBox.SelectedValue = getfeeDetails.@class.class_id;
                    }
                    else
                    {
                        feeClassId_comboBox.SelectedItem = null;
                        feeClassId_comboBox.SelectedText = "--select--";
                    }
                    feeDate_txtbox.Text = Convert.ToString(getfeeDetails.issue_date);
                    feeMonth_txtbox.Text = Convert.ToString(getfeeDetails.Month_);
                    feeTotal_txtbox.Text = Convert.ToInt32(getfeeDetails.total_fee).ToString();
                    feeSubTotal_txtbox.Text = Convert.ToInt32(getfeeDetails.sub_total).ToString();
                    feeDiscount_txtbox.Text = Convert.ToInt32(getfeeDetails.discount).ToString();
                    feeLastMonthCharges_txtbox.Text = Convert.ToInt32(getfeeDetails.last_month_chrg).ToString();
                    feePaid_txtbox.Text = Convert.ToInt32(getfeeDetails.paid).ToString();
                    feeRemaining_txtbox.Text = Convert.ToInt32(getfeeDetails.remaning).ToString();

                }
            }
        }

        private void feeMonth_txtbox_TextChanged(object sender, EventArgs e)
        {

        }
        private void feeDiscount_txtbox_KeyPress(object sender, KeyPressEventArgs e)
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
        private void feePaid_txtbox_TextChanged_1(object sender, EventArgs e)
        {
            if (feePaid_txtbox.Text == "")
            {
                feePaid_txtbox.Text = "0";
            }
            if (feeLastMonthCharges_txtbox.Text == "")
            {
                feeLastMonthCharges_txtbox.Text = "0";
            }
            if (feePaid_txtbox.Text != "" && feeLastMonthCharges_txtbox.Text != "")
            {
                feeRemaining_txtbox.Text = Convert.ToString((Convert.ToInt32(feePaid_txtbox.Text) - Convert.ToInt32(feeSubTotal_txtbox.Text)) - Convert.ToInt32(feeLastMonthCharges_txtbox.Text));
            }

        }

        private void feeDiscount_txtbox_TextChanged_1(object sender, EventArgs e)
        {
            if (feeDiscount_txtbox.Text == "")
            {
                feeDiscount_txtbox.Text = "0";
            }
    
            
                feeSubTotal_txtbox.Text = Convert.ToString(Convert.ToDecimal(feeTotal_txtbox.Text) - Convert.ToDecimal(feeDiscount_txtbox.Text));

            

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
                feeSubTotal_txtbox.Text = Convert.ToString(Convert.ToDecimal(feeTotal_txtbox.Text) - Convert.ToDecimal(feeDiscount_txtbox.Text));

            
        }

        private void feePaid_txtbox_TextChanged(object sender, EventArgs e)
        {
            if (feePaid_txtbox.Text == "")
            {
                feePaid_txtbox.Text = "0";
            }
            if (feeLastMonthCharges_txtbox.Text == "")
            {
                feeLastMonthCharges_txtbox.Text = "0";
            }
            if (feePaid_txtbox.Text != "" && feeLastMonthCharges_txtbox.Text != "")
            {
                feeRemaining_txtbox.Text = Convert.ToString((Convert.ToDecimal(feePaid_txtbox.Text) - Convert.ToDecimal(feeSubTotal_txtbox.Text)) - Convert.ToDecimal(feeLastMonthCharges_txtbox.Text));
            }


        }

        private void generateFeeSlip_btn_Click(object sender, EventArgs e)
        {
            PrintFee_Form printFee_Form = new PrintFee_Form(feeStd_comboBox.Text, feeClassId_comboBox.Text, feeDate_txtbox.Value.ToString(), Convert.ToInt32(feeTotal_txtbox.Text), Convert.ToInt32(feeDiscount_txtbox.Text), Convert.ToInt32(feeSubTotal_txtbox.Text), Convert.ToInt32(feeLastMonthCharges_txtbox.Text), Convert.ToInt32(feePaid_txtbox.Text), Convert.ToInt32(feeRemaining_txtbox.Text));
            printFee_Form.ShowDialog();
        }
    }
}
