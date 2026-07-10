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
using School_Management_System.ViewModel;

namespace School_Management_System.Class
{
    public partial class Class_Details : Form
    {
        public Class_Details()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (Add_Class cls = new Add_Class(this))
            {

                cls.lbl = "Add New Class";
                cls.ShowDialog();




            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (Add_Class cls = new Add_Class())
            {
                cls.lbl = "Update Class";
                cls.ShowDialog();


            }
        }

        public void ClassDataGridView()
        {
            using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            {

                var test = schoolManagementSystemEntities.classes.Select(x => new ClassVM
                {
                    class_id = x.class_id,
                    name = x.name,
                    no_of_std = x.no_of_std,
                    no_of_chairs = x.no_of_chairs,
                    no_of_tables = x.no_of_tables,
                    section_ = x.section_

                }).ToList();

                class_dataGridView.DataSource = test;

            }
        }

        private void class_dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Class_Details_Load(object sender, EventArgs e)
        {
            ClassDataGridView();
        }

        private void class_dataGridView_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void class_dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (class_dataGridView.Columns[e.ColumnIndex].HeaderText == "Edit")
            {
                Class_Details classDetail = new Class_Details();
                int editClassId = Convert.ToInt32(class_dataGridView.Rows[e.RowIndex].Cells["classId"].Value);
                Edit_Class editForm = new Edit_Class(editClassId, classDetail);
                editForm.ShowDialog();
            }
            if (class_dataGridView.Columns[e.ColumnIndex].HeaderText == "Delete")

            {
                string message = "Are you sure to delete this record";
                string title = "Delete Fee";
                MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                DialogResult result = MessageBox.Show(message, title, buttons);
                if (result == DialogResult.Yes)
                {
                    int deleteClassId = Convert.ToInt32(class_dataGridView.Rows[e.RowIndex].Cells["classId"].Value);
                    if (deleteClassId != null && deleteClassId != 0)
                    {
                        using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
                        {
                            var getClassDetail = schoolManagementSystemEntities.classes.Where(x => x.class_id == deleteClassId).FirstOrDefault();
                            if (getClassDetail != null)
                            {
                                schoolManagementSystemEntities.classes.Remove(getClassDetail);
                                schoolManagementSystemEntities.SaveChanges();

                            }
                            else
                            {
                                MessageBox.Show("Record does not exists");
                            }



                        }
                    }
                }
              
                MessageBox.Show("Deleted");
                ClassDataGridView();
            }


        }

        //private void Class_Details_Activated(object sender, EventArgs e)
        //{
        //    ClassDataGridView();
        //}

        private void searchClass_btn_Click(object sender, EventArgs e)
        {
            using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            {
                var test = schoolManagementSystemEntities.classes.Select(x => new ClassVM
                {
                    class_id = x.class_id,
                    name = x.name,
                    no_of_std = x.no_of_std,
                    no_of_chairs = x.no_of_chairs,
                    no_of_tables = x.no_of_tables,
                    section_ = x.section_

                }).Where(x => x.name.Contains(searchClass_txtbox.Text)).ToList();

                class_dataGridView.DataSource = test;
            }
        }

        private void searchClass_txtbox_TextChanged(object sender, EventArgs e)
        {
            using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            {
                var test = schoolManagementSystemEntities.classes.Select(x => new ClassVM
                {
                    class_id = x.class_id,
                    name = x.name,
                    no_of_std = x.no_of_std,
                    no_of_chairs = x.no_of_chairs,
                    no_of_tables = x.no_of_tables,
                    section_ = x.section_

                }).Where(x => x.name.Contains(searchClass_txtbox.Text)).ToList();

                class_dataGridView.DataSource = test;
            }
        }

        private void classMutiDelete_btn_Click(object sender, EventArgs e)
        {
            string message = "Are you sure to delete this record";
            string title = "Delete Fee";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(message, title, buttons);
            if (result == DialogResult.Yes)
            {
                List<string> selectedItem = new List<string>();
                DataGridViewRow drow = new DataGridViewRow();
                for (int i = 0; i <= class_dataGridView.Rows.Count - 1; i++)
                {
                    drow = class_dataGridView.Rows[i];
                    if (Convert.ToBoolean(drow.Cells[0].Value) == true) //checking if  checked or not.  
                    {
                        string id = drow.Cells[3].Value.ToString();
                        selectedItem.Add(id); //If checked adding it to the list  
                    }
                }
                using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
                {
                    foreach (string s in selectedItem) //using foreach loop to delete the records stored in list.  
                    {
                        int classId = Convert.ToInt16(s);
                        var getClassRecord = schoolManagementSystemEntities.classes.Where(x => x.class_id == classId).Include(x => x.students).Include(x => x.fees).FirstOrDefault();
                        schoolManagementSystemEntities.classes.Remove(getClassRecord);
                        schoolManagementSystemEntities.SaveChanges();
                    }
                    MessageBox.Show("Record Deleted");
                    ClassDataGridView();
                }
            }

        }
    }
}
