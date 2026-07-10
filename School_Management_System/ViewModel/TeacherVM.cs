using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School_Management_System.ViewModel
{
     public class TeacherVM
    {
        public int t_id { get; set; }
        public string name_ { get; set; }
        public string f_name { get; set; }
        public Nullable<System.DateTime> dob { get; set; }
        public Nullable<System.DateTime> join_date { get; set; }
        public string qualification { get; set; }
        public string cell_no { get; set; }
        public string cnic { get; set; }
    }
}
