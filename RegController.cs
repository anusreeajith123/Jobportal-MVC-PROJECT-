using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Jobportal.Models;

namespace Jobportal.Controllers
{
    public class RegController : Controller
    {
        // GET: Reg
        MVCprojectEntities objdb = new MVCprojectEntities();
        public ActionResult Index()
        {
            return View("Register_click");
        }
        [HttpPost]
        public ActionResult Register_click(Regjo objcls)
        {
            if (ModelState.IsValid)
            {
                objdb.sp_InsertReg
                (
                    objcls.Name,
                    objcls.Email,
                    objcls.Password,
                    objcls.Phone,
                    objcls.Role
                );

                ViewBag.Message = "Registration Successful";
            }

            return View("Register_click");
        }



    }
}