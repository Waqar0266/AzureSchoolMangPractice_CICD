using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School_Management_System.ViewModel
{
    public class FeeVM
    {
        public int fee_id { get; set; }
        public string studentName { get; set; }
        public string className { get; set; }
        public string month_ { get; set; }
      //  public Nullable<decimal> last_month_chrg { get; set; }
        public Nullable<decimal> total_fee { get; set; }
       // public Nullable<decimal> discount { get; set; }
        public Nullable<decimal> sub_total { get; set; }
        public Nullable<decimal> paid { get; set; }
        public Nullable<decimal> remaining { get; set; }
       // public Nullable<System.DateTime> issue_date { get; set; }
    }
}
