using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Jobportal.Models
{
    public class Regjo
    {
        public int User_id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }

        public long Phone { get; set; }

        public string Status { get; set; }

        public DateTime RegisterDate { get; set; }

        public string Role { get; set; }
    }
}