using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Jobportal.Models
{
    public class Candidate
    {
        public int User_id { get; set; }

        public string Qualification { get; set; }

        public string Skills { get; set; }

        public string Resume { get; set; }
    }
}