using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Jobportal.Models;

namespace Jobportal.Controllers
{
    public class JobController : Controller
    {
        MVCprojectEntities objdb = new MVCprojectEntities();

        // GET: Job
        public ActionResult ViewJobs()
        {
            var jobs = objdb.job_tab.ToList();
            return View(jobs);
        }
    }
}