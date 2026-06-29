using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Jobportal.Models
{
    public class Job
    {
        public int Job_id { get; set; }

        public int Employee_id { get; set; }

        public string Jobtitle { get; set; }

        public string Job_des { get; set; }

        public string Skills_req { get; set; }

        public string Experience { get; set; }

        public decimal Salary { get; set; }

        public string Location { get; set; }
    }
}