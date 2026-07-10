using School_Management_System.ViewModel;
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

namespace School_Management_System.Test
{
    public partial class TestResult : Form
    {
        public TestResult()
        {
            InitializeComponent();
        }

        private void TestResult_Load(object sender, EventArgs e)
        {
            testResultClass_comboBox.SelectedItem = null;
            testResultClass_comboBox.SelectedText = "--Select Class--";
            testResultTest_comboBox.SelectedItem = null;
            testResultTest_comboBox.SelectedText = "--Select Test--";
            GetAllClasses();

        }
        public void GetAllClasses()
        {
            using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            {
                var getAllClasses = schoolManagementSystemEntities.classes.ToList();
                if (getAllClasses.Count() > 0)
                {

                    testResultClass_comboBox.DataSource = getAllClasses;
                    testResultClass_comboBox.DisplayMember = "name";
                    testResultClass_comboBox.ValueMember = "class_id";
                }
            }
        }
        int selectedClassId;
        int x = 0;
        private void testResultClass_comboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (x > 0)
            {
                @class classobj = new @class();
                classobj = (@class)testResultClass_comboBox.SelectedItem;
                selectedClassId = Convert.ToInt32(classobj.class_id);
            }
            else
            {
                x = 1;
                testResultTest_comboBox.SelectedItem = null;
                testResultTest_comboBox.SelectedText = "--Select Test--";

            }
            using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            {
                var getSelectedClassTests = schoolManagementSystemEntities.tests.Where(x => x.cls_id == selectedClassId).ToList();
                if (getSelectedClassTests.Count() > 0)
                {

                    testResultTest_comboBox.DataSource = getSelectedClassTests;
                    testResultTest_comboBox.DisplayMember = "type";
                    testResultTest_comboBox.ValueMember = "t_id";
                    FillStudentGridView(selectedClassId);

                }
            }
        }
        public void FillStudentGridView(int classId)
        {
            using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            {
                var studentData = schoolManagementSystemEntities.students.Where(x => x.class_id == classId).Select(x => new StudentResultVM
                {
                    name_ = x.name_,
                    std_id = x.std_id
                }).ToList();
                StudentRecord_dataGridView.DataSource = studentData;
            }
        }

        private void testResultTeacher_comboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        int selectedTestsId;
        int y = 0;
        private void testResultTest_comboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (y > 0)
            //{
            //    selectedTestsId = Convert.ToInt32(testResultTest_comboBox.SelectedValue);
            //}
            //else
            //{
            //    y = 1;
            //}
            //using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            //{
            //    var getSelectedTestTeacher = schoolManagementSystemEntities.tests.Where(x => x.t_id == selectedTestsId).FirstOrDefault();
            //    if (getSelectedTestTeacher!=null)
            //    {
            //        testResultTeacher_comboBox.SelectedItem = null;
            //        testResultTeacher_comboBox.SelectedText = getSelectedTestTeacher.teacher.name_;
            //        //testResultTest_comboBox.DataSource = getSelectedClassTests;
            //        //testResultTest_comboBox.DisplayMember = "type";
            //        //testResultTest_comboBox.ValueMember = "t_id";

            //    }
            //}
        }

        private void testResultClass_comboBox_TextUpdate(object sender, EventArgs e)
        {
            //selectedClassId = Convert.ToInt32(testResultClass_comboBox.SelectedValue);

            //using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            //{
            //    var getSelectedClassTests = schoolManagementSystemEntities.tests.Where(x => x.cls_id == selectedClassId).ToList();
            //    if (getSelectedClassTests.Count() > 0)
            //    {
            //        testResultTest_comboBox.SelectedItem = null;
            //        testResultTest_comboBox.SelectedText = "--Select Test--";
            //        testResultTest_comboBox.DataSource = getSelectedClassTests;
            //        testResultTest_comboBox.DisplayMember = "type";
            //        testResultTest_comboBox.ValueMember = "t_id";

            //    }
            //}
        }

        private void testResultTest_comboBox_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (y > 0)
            {
                test testObj = new test();
                testObj = (test)testResultTest_comboBox.SelectedItem;
                selectedTestsId = Convert.ToInt32(testObj.t_id);
            }
            else
            {
                y = 1;
            }
            using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            {
                var getSelectedTestTeacher = (test)schoolManagementSystemEntities.tests.Where(x => x.t_id == selectedTestsId).FirstOrDefault();
                if (getSelectedTestTeacher != null)
                {
                    testResultTeacher_comboBox.SelectedItem = null;
                    testResultTeacher_comboBox.SelectedText = getSelectedTestTeacher.teacher1.name_;
                    testResultDate_comboBox.SelectedItem = null;
                    testResultDate_comboBox.SelectedText = getSelectedTestTeacher.date_.ToString();
                    //testResultTest_comboBox.DataSource = getSelectedClassTests;
                    //testResultTest_comboBox.DisplayMember = "type";
                    //testResultTest_comboBox.ValueMember = "t_id";

                }
            }

        }

        private void addStdResult_btn_Click(object sender, EventArgs e)
        {
            test_result studentResult = new test_result();
            //foreach (DataGridViewRow row in StudentRecord_dataGridView.Rows)
            //{

            //    foreach (DataGridViewCell cell in row.Cells)
            //    {
            //        var test = cell.Value;
            //    }
            //}
            using (SchoolManagementSystemEntities schoolManagementSystemEntities = new SchoolManagementSystemEntities())
            {
                int testId = Convert.ToInt16(testResultTest_comboBox.SelectedValue);
                var getTestDate = schoolManagementSystemEntities.tests.Where(x => x.t_id == testId).Select(x=>x.date_).FirstOrDefault();
                DateTime dt = Convert.ToDateTime(testResultDate_comboBox.Text);
                var getTestResult = schoolManagementSystemEntities.test_result.Where(x => x.test_id == testId && x.test_date == dt).FirstOrDefault();
                if (getTestResult == null)
                {
                    for (int item = 0; item <= StudentRecord_dataGridView.Rows.Count - 1; item++)
                    {
                        studentResult.std_id = Convert.ToInt16(StudentRecord_dataGridView.Rows[item].Cells[0].Value);
                        studentResult.class_id = Convert.ToInt16(testResultClass_comboBox.SelectedValue);
                        studentResult.test_id = Convert.ToInt16(testResultTest_comboBox.SelectedValue);
                        studentResult.total_marks = Convert.ToInt32(StudentRecord_dataGridView.Rows[item].Cells[3].Value);
                        studentResult.obtained_marks = Convert.ToInt32(StudentRecord_dataGridView.Rows[item].Cells[4].Value);
                        studentResult.test_date = getTestDate;
                        schoolManagementSystemEntities.test_result.Add(studentResult);
                        schoolManagementSystemEntities.SaveChanges();
                    }
                }
                else
                {
                    for (int item = 0; item <= StudentRecord_dataGridView.Rows.Count - 1; item++)
                    {
                        getTestResult.std_id = Convert.ToInt16(StudentRecord_dataGridView.Rows[item].Cells[0].Value);
                        getTestResult.class_id = Convert.ToInt16(testResultClass_comboBox.SelectedValue);
                        getTestResult.test_id = Convert.ToInt16(testResultTest_comboBox.SelectedValue);
                        getTestResult.total_marks = Convert.ToInt32(StudentRecord_dataGridView.Rows[item].Cells[3].Value);
                        getTestResult.obtained_marks = Convert.ToInt32(StudentRecord_dataGridView.Rows[item].Cells[4].Value);
                        getTestResult.test_date = getTestDate;
                        schoolManagementSystemEntities.Entry(getTestResult).State = EntityState.Modified;
                        schoolManagementSystemEntities.SaveChanges();
                    }
                }
            }
                    //studentResult.std_id = StudentRecord_dataGridView.Rows[item].Cells[1].Value;
                
            //foreach (DataGridViewColumn col in StudentRecord_dataGridView.Columns)
            //{
            //    if (col.Name == "ID")
            //    {
            //        //DO your Stuff here..
            //    }
            //    if (col.Name == "StudentName")
            //    {

            //    }
            //    if (col.Name == "RollNo")
            //    {
                    
            //    }
            //    if(col.Name=="TotalMarks")
            //    {

            //    }
            //    if(col.Name=="Obtained_Marks")
            //    {

            //    }
            //}
        }


    }
}

