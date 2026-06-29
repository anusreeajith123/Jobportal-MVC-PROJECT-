using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Jobportal.Models
{
    public class Applicantview
    {
        public int Application_id { get; set; }
        public string CandidateName { get; set; }
        public string Email { get; set; }
        public DateTime ApplyDate { get; set; }
        public string Status { get; set; }
    }
}