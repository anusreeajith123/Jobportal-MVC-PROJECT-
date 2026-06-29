using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Jobportal.Models
{
    public class Applyjob
    {
        public int Application_id { get; set; }
        public int Job_id { get; set; }
        public int Candidate_id { get; set; }
        public string Status { get; set; }
        public System.DateTime Apply_date { get; set; }
    }
}
