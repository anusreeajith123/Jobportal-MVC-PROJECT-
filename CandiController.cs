using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Web;
using System.Web.Mvc;
using Jobportal.Models;

namespace Jobportal.Controllers
{
    public class CandiController : Controller
    {
        // GET: Candi
        MVCprojectEntities objdb = new MVCprojectEntities();
        public ActionResult Index()
        {
            return View("Candidate_click");
        }
        [HttpPost]
        public ActionResult Candidate_click(Candidate objcls, HttpPostedFileBase resumefile)
        {
            string path = "";

            if (resumefile != null && resumefile.ContentLength > 0)
            {
                string folder = Server.MapPath("~/Resume/");

                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                string filename = Path.GetFileName(resumefile.FileName);

                path = "~/Resume/" + filename;

                resumefile.SaveAs(Server.MapPath(path));
            }

            int userid = Convert.ToInt32(Session["userid"]);

            objdb.sp_InsertCandidate
            (
                userid,
                objcls.Qualification,
                objcls.Skills,
                path
            );

            ViewBag.Message = "Profile Saved Successfully";

            return View("Candidate_click");
        }
    }
}