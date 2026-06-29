using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Jobportal.Models;

namespace Jobportal.Controllers
{
    public class ViewApplController : Controller
    {
        // GET: ViewAppl
        MVCprojectEntities objdb = new MVCprojectEntities();
        public ActionResult MyApplications()
        {
            if (Session["Candidate_id"] == null)
                return RedirectToAction("Index", "Login");

            int cid = Convert.ToInt32(Session["Candidate_id"]);

            var data = (from a in objdb.appli_tab
                        join j in objdb.job_tab
                        on a.Job_id equals j.Job_id
                        where a.Candidate_id == cid
                        select new Jobportal.Models.Application
                        {
                            JobTitle = j.Jobtitle,     // FIXED
                            Location = j.Location,
                            Status = a.Status,
                            ApplyDate = a.Apply_date   // FIXED
                        }).ToList();

            return View(data);
        }
    }
}