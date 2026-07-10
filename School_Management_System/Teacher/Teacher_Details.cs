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

namespace School_Management_System.Teacher
{
    public partial class Teacher_Details : Form
    {
        public Teacher_Details()
        {
            InitializeComponent();
        }
       

        private void btnadd_Click(object sender, EventArgs e)
        {
            using (Teacher tchr = new Teacher(this))
            {
                tchr.lbl = "Add New Teacher";
                tchr.ShowDialog();
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            using (Teacher tchr = new Teacher(this))
            {
                tchr.lbl = "Update Teacher";
                tchr.ShowDialog();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Teacher_Details_Load(object sender, EventArgs e)
        {
            TeacherDetail_Load();
        }
        public void TeacherDetail_Load()
        {
            using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            {
                var teacherDetails = schoolManagementSystemEntities.teachers.Select(x => new TeacherVM
                {
                    t_id=x.t_id,
                    f_name=x.f_name,
                    cell_no=x.cell_no,
                    cnic=x.cnic,
                    dob=x.dob,
                    join_date=x.join_date,
                    name_=x.name_,
                    qualification=x.qualification
                }).ToList();
                teacher_dataGridView.DataSource = teacherDetails;
            }


        }

        private void button3_Click(object sender, EventArgs e)
        {
            string message = "Are you sure to delete this record";
            string title = "Delete Teacher";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(message, title, buttons);
            if (result == DialogResult.Yes)
            {


                List<string> selectedItem = new List<string>();
                DataGridViewRow drow = new DataGridViewRow();
                for (int i = 0; i <= teacher_dataGridView.Rows.Count - 1; i++)
                {
                    drow = teacher_dataGridView.Rows[i];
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
                        int teacherId = Convert.ToInt16(s);
                        var getStudentRecord = schoolManagementSystemEntities.teachers.Where(x => x.t_id == teacherId).FirstOrDefault();
                        schoolManagementSystemEntities.teachers.Remove(getStudentRecord);
                        schoolManagementSystemEntities.SaveChanges();
                        MessageBox.Show("Record Deleted Successfully");
                    }

                    TeacherDetail_Load();

                }
            }
        }

        private void teacher_dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (teacher_dataGridView.Columns[e.ColumnIndex].HeaderText == "Edit")
            {

                int editTeacherId = Convert.ToInt32(teacher_dataGridView.Rows[e.RowIndex].Cells["t_id"].Value);
                Edit_Teacher editForm = new Edit_Teacher(editTeacherId, this);
                editForm.ShowDialog();
            }
            if (teacher_dataGridView.Columns[e.ColumnIndex].HeaderText == "Delete")
            {
                int teacherId = Convert.ToInt32(teacher_dataGridView.Rows[e.RowIndex].Cells["t_id"].Value);
                string message = "Are you sure to delete this record";
                string title = "Delete Teacher";
                MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                DialogResult result = MessageBox.Show(message, title, buttons);
                if (result == DialogResult.Yes)
                {
                    DeleteTeacher(teacherId);
                }
            }
        }
        public void DeleteTeacher(int teacherId)
        {
            using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            {
                var getTeacherRecord = schoolManagementSystemEntities.teachers.Where(x => x.t_id == teacherId).FirstOrDefault();
                if (getTeacherRecord != null)
                {
                    schoolManagementSystemEntities.teachers.Remove(getTeacherRecord);
                    schoolManagementSystemEntities.SaveChanges();
                    MessageBox.Show("Record deleted");
                    TeacherDetail_Load();
                }
                else
                {
                    MessageBox.Show("Record doesn't exists");
                }
            }
        }


    }
}
