using School_Management_System.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace School_Management_System.Fee
{
    public partial class Fee_Details : Form
    {
        public Fee_Details()
        {
            InitializeComponent();
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (feeDataGridView.Columns[e.ColumnIndex].HeaderText == "Edit")
            {

                int editFeeId = Convert.ToInt32(feeDataGridView.Rows[e.RowIndex].Cells["fee_id"].Value);
                Edit_Fee editFeeForm = new Edit_Fee(editFeeId, this);
                editFeeForm.ShowDialog();
            }
            if (feeDataGridView.Columns[e.ColumnIndex].HeaderText == "Delete")
            {
                int feeId = Convert.ToInt32(feeDataGridView.Rows[e.RowIndex].Cells["fee_id"].Value);
                string message = "Are you sure to delete this record";
                string title = "Delete Fee";
                MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                DialogResult result = MessageBox.Show(message, title, buttons);
                if (result == DialogResult.Yes)
                {
                    DeleteFee(feeId);
                }
            }
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            using (Add_Fee fee = new Add_Fee(this))
            {
                fee.lbl = "Add New Fee";
                fee.ShowDialog();
            }

        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            using (Add_Fee fee = new Add_Fee(this))
            {
                fee.lbl = "Update Fee";
                fee.ShowDialog();
            }
        }
        public void FeeDataLoad()
        {
            using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            {
                var feeData = schoolManagementSystemEntities.fees.Select(x => new FeeVM
                {
                    fee_id = x.fee_id,
                    studentName = x.student.name_,
                    className = x.@class.name,
                    month_ = x.Month_,
                    total_fee = x.total_fee,

                  //  discount = x.discount,
                    sub_total = x.sub_total,
                    paid = x.paid,
                    remaining = x.remaning,
                  //  issue_date = x.issue_date

                }).ToList();
                feeDataGridView.DataSource = feeData;
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Fee_Details_Load(object sender, EventArgs e)
        {
            FeeDataLoad();
            //last_month_chrg.DisplayIndex = 4;
            //Edit.DisplayIndex = 10;
            //Delete.DisplayIndex = 11;

            //editColumn.DisplayIndex = 3;
        }


        public void DeleteFee(int feeId)
        {
            using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            {
                var getFeeRecord = schoolManagementSystemEntities.fees.Where(x => x.fee_id == feeId).FirstOrDefault();
                if (getFeeRecord != null)
                {
                    schoolManagementSystemEntities.fees.Remove(getFeeRecord);
                    schoolManagementSystemEntities.SaveChanges();
                    MessageBox.Show("Record deleted");
                    FeeDataLoad();
                }
                else
                {
                    MessageBox.Show("Record doesn't exists");
                }
            }
        }

        private void feeSearch_txtbox_TextChanged(object sender, EventArgs e)
        {
            using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            {
                var feeData = schoolManagementSystemEntities.fees.Select(x => new FeeVM
                {
                    fee_id = x.fee_id,
                    studentName = x.student.name_,
                    className = x.@class.name,
                    month_ = x.Month_,
                    total_fee = x.total_fee,

                    //discount = x.discount,
                    sub_total = x.sub_total,
                    paid = x.paid,
                    remaining = x.remaning,
                    //issue_date = x.issue_date

                }).Where(x => x.studentName.Contains(feeSearch_txtbox.Text)).ToList();
                feeDataGridView.DataSource = feeData;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }
    }
}
