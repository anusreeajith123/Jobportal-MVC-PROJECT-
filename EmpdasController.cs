using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Jobportal.Models;

namespace Jobportal.Controllers
{
    public class EmpdasController : Controller
    {
        MVCprojectEntities objdb = new MVCprojectEntities();
        // GET: Empdas
        public ActionResult Index()
        {
            if (Session["userid"] == null)
                return RedirectToAction("Index", "Login");

            if (Session["role"] == null ||
                Session["role"].ToString() != "Employer")
                return RedirectToAction("Index", "Login");

            return View();
        }

        // GET: Add Job
        public ActionResult AddJob()
        {
            return View();
        }

        // POST: Add Job
        [HttpPost]
        public ActionResult AddJob(job_tab job)
        {
            job.Employee_id = Convert.ToInt32(Session["userid"]);

            objdb.job_tab.Add(job);
            objdb.SaveChanges();

            return RedirectToAction("Index");
        }
        public ActionResult MyJobs()
        {
            if (Session["userid"] == null)
                return RedirectToAction("Index", "Login");

            int empid = Convert.ToInt32(Session["userid"]);

            var jobs = objdb.job_tab
                            .Where(x => x.Employee_id == empid)
                            .ToList();

            return View(jobs);
        }
        public ActionResult ViewApplicants(int id)
        {
            var applicants = (from a in objdb.appli_tab
                              join r in objdb.Regi_tab
                              on a.Candidate_id equals r.User_id
                              where a.Job_id == id
                              select new Applicantview
                              {
                                  Application_id = a.Application_id,
                                  CandidateName = r.Name,
                                  Email = r.Email,
                                  ApplyDate = a.Apply_date,
                                  Status = a.Status
                              }).ToList();

            return View(applicants);
        }
        public ActionResult UpdateStatus(int id)
        {
            var application = objdb.appli_tab.Find(id);

            return View(application);
        }

        // POST: Update Status
        [HttpPost]
        public ActionResult UpdateStatus(appli_tab app)
        {
            var application = objdb.appli_tab.Find(app.Application_id);

            if (application != null)
            {
                application.Status = app.Status;
                objdb.SaveChanges();

                TempData["Message"] = "Status updated successfully to " + app.Status;
            }

            return RedirectToAction("MyJobs");
        }
    }
}

    