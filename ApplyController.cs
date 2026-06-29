using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Jobportal.Controllers
{
    public class ApplyController : Controller
    {
        // GET: Apply
        MVCprojectEntities objdb = new MVCprojectEntities();
        public ActionResult ApplyJob(int? id)
        {
            if (id == null || id == 0)
                return Content("Invalid Job - ID not received");

            if (Session["Candidate_id"] == null)
                return RedirectToAction("Index", "Login");

            int cid = Convert.ToInt32(Session["Candidate_id"]);

            appli_tab apply = new appli_tab
            {
                Job_id = id.Value,
                Candidate_id = cid,
                Apply_date = DateTime.Now,
                Status = "Applied"
            };

            objdb.appli_tab.Add(apply);
            objdb.SaveChanges();

            return RedirectToAction("ViewJobs", "Job");
        }
    }
}