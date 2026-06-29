using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Jobportal.Models
{
    public class Application
    {
        public string JobTitle { get; set; }
        public string Location { get; set; }
        public string Status { get; set; }
        public DateTime ApplyDate { get; set; }
    }
}