using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Jobportal.Models;


namespace Jobportal.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        MVCprojectEntities objdb = new MVCprojectEntities();

        // Page Load
        public ActionResult Index()
        {
            return View("Login_click");
        }

        // Login Button Click
        [HttpPost]
        public ActionResult Login_click(Login objcls)
        {
            var user = objdb.Regi_tab
                            .Where(x => x.Email == objcls.Email &&
                                        x.Password == objcls.Password)
                            .FirstOrDefault();

            if (user != null)
            {
                Session["userid"] = user.User_id;
                Session["role"] = user.Role;

                // Candidate Login
                if (user.Role != null &&
                    user.Role.Trim().ToLower() == "candidate")
                {
                    Session["Candidate_id"] = user.User_id;

                    return RedirectToAction("ViewJobs", "Job");
                }

                // Employer Login
                if (user.Role != null &&
                    user.Role.Trim().ToLower() == "employer")
                {
                    return RedirectToAction("Index", "Empdas");
                }

                ViewBag.Message = "Invalid Role";
                return View("Login_click");
            }

            ViewBag.Message = "Invalid Login";
            return View("Login_click");
        }
    }
    
}

    
